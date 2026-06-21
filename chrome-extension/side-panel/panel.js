let currentOcrData = null;
let currentSupplierData = null;

// Tab switching
document.querySelectorAll('.tab').forEach(tab => {
  tab.addEventListener('click', () => {
    document.querySelectorAll('.tab, .tab-content').forEach(el => el.classList.remove('active'));
    tab.classList.add('active');
    document.getElementById(`tab-${tab.dataset.tab}`).classList.add('active');
  });
});

function setStatus(msg, loading = false) {
  const bar = document.getElementById('status-bar');
  bar.textContent = msg;
  bar.className = loading ? 'status-bar loading' : 'status-bar';
}

function showResult(id, html) {
  const el = document.getElementById(id);
  el.innerHTML = html;
  el.style.display = 'block';
}

// ─── OCR Tab ───────────────────────────────────────────

const dropZone = document.getElementById('dropZone');
const fileInput = document.getElementById('fileInput');
let currentBase64 = null;
let currentMime = null;

dropZone.addEventListener('click', () => fileInput.click());
dropZone.addEventListener('dragover', e => { e.preventDefault(); dropZone.classList.add('dragover'); });
dropZone.addEventListener('dragleave', () => dropZone.classList.remove('dragover'));
dropZone.addEventListener('drop', e => {
  e.preventDefault();
  dropZone.classList.remove('dragover');
  const file = e.dataTransfer.files[0];
  if (file) loadFile(file);
});
fileInput.addEventListener('change', () => { if (fileInput.files[0]) loadFile(fileInput.files[0]); });

function loadFile(file) {
  const reader = new FileReader();
  reader.onload = e => {
    const dataUrl = e.target.result;
    currentBase64 = dataUrl.split(',')[1];
    currentMime = file.type;
    document.getElementById('preview').src = dataUrl;
    document.getElementById('preview-wrap').style.display = 'block';
    document.getElementById('btnOcr').style.display = 'block';
    document.getElementById('ocr-result').style.display = 'none';
    document.getElementById('btnFill').style.display = 'none';
    setStatus(`画像読込完了: ${file.name}`);
  };
  reader.readAsDataURL(file);
}

document.getElementById('btnOcr').addEventListener('click', async () => {
  if (!currentBase64) return;
  setStatus('OCR解析中...', true);
  try {
    const data = await sendMessage({ type: 'OCR_EXTRACT', base64: currentBase64, mimeType: currentMime });
    currentOcrData = data;
    showResult('ocr-result', formatOcrResult(data));
    document.getElementById('btnFill').style.display = 'block';
    setStatus('解析完了');
  } catch (e) {
    setStatus(`エラー: ${e.message}`);
  }
});

document.getElementById('btnFill').addEventListener('click', async () => {
  if (!currentOcrData) return;
  const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
  await sendMessage({ type: 'FILL_FORM', tabId: tab.id, data: currentOcrData });
  setStatus('フォームへの入力完了');
});

function formatOcrResult(d) {
  const rows = [
    ['発注番号', d.orderNo], ['発注日', d.orderDate],
    ['取引先コード', d.supplierCode], ['取引先名', d.supplierName],
    ['品目', d.itemName], ['数量', d.quantity],
    ['単価', d.unitPrice ? `¥${Number(d.unitPrice).toLocaleString()}` : null],
    ['合計', d.totalAmount ? `¥${Number(d.totalAmount).toLocaleString()}` : null],
    ['備考', d.remarks]
  ];
  return rows.filter(([, v]) => v !== null && v !== undefined)
    .map(([k, v]) => `<div class="result-row"><span class="result-label">${k}:</span><span class="result-value">${v}</span></div>`)
    .join('') || '<div style="color:#999">情報を抽出できませんでした</div>';
}

// ─── Search Tab ──────────────────────────────────────

document.getElementById('btnSearchSupplier').addEventListener('click', async () => {
  const q = document.getElementById('supplierQuery').value.trim();
  if (!q) return;
  setStatus('Web検索中...', true);
  try {
    const data = await sendMessage({ type: 'SEARCH_SUPPLIER', query: q });
    currentSupplierData = data;
    showResult('supplier-result', formatSupplierResult(data));
    document.getElementById('btnFillSupplier').style.display = 'block';
    setStatus('検索完了');
  } catch (e) {
    setStatus(`エラー: ${e.message}`);
  }
});

document.getElementById('btnFillSupplier').addEventListener('click', async () => {
  if (!currentSupplierData) return;
  const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
  await sendMessage({ type: 'FILL_FORM', tabId: tab.id, data: {
    supplierName: currentSupplierData.supplierName
  }});
  setStatus('取引先名を入力しました');
});

document.getElementById('btnSearchPrice').addEventListener('click', async () => {
  const q = document.getElementById('priceQuery').value.trim();
  if (!q) return;
  setStatus('価格調査中...', true);
  try {
    const data = await sendMessage({ type: 'SEARCH_PRICE', query: q });
    showResult('price-result', `<pre>${JSON.stringify(data, null, 2)}</pre>`);
    setStatus('調査完了');
  } catch (e) {
    setStatus(`エラー: ${e.message}`);
  }
});

function formatSupplierResult(d) {
  const rows = [
    ['企業名', d.supplierName], ['住所', d.address],
    ['電話', d.phone], ['Email', d.email], ['Web', d.website]
  ];
  const body = rows.filter(([, v]) => v)
    .map(([k, v]) => `<div class="result-row"><span class="result-label">${k}:</span><span class="result-value">${v}</span></div>`)
    .join('');
  return body + (d.summary ? `<div style="margin-top:6px;color:#555;font-size:10px;">${d.summary}</div>` : '');
}

// ─── DB Tab ──────────────────────────────────────────

document.getElementById('btnStats').addEventListener('click', async () => {
  setStatus('DB参照中...', true);
  try {
    const data = await sendMessage({ type: 'DB_STATS' });
    showResult('stats-result', formatStats(data));
    setStatus('統計取得完了');
  } catch (e) {
    setStatus(`エラー: ${e.message}`);
  }
});

document.getElementById('btnDbSearch').addEventListener('click', async () => {
  const q = document.getElementById('dbSupplierSearch').value.trim();
  setStatus('検索中...', true);
  try {
    const data = await sendMessage({ type: 'DB_SUPPLIERS', search: q });
    showResult('db-supplier-result', formatDbSuppliers(data));
    setStatus(`${data.length}件取得`);
  } catch (e) {
    setStatus(`エラー: ${e.message}`);
  }
});

function formatStats(d) {
  return `
<div class="result-row"><span class="result-label">発注件数:</span><span class="result-value">${d.orders.total}件 (未処理:${d.orders.pending})</span></div>
<div class="result-row"><span class="result-label">発注総額:</span><span class="result-value">¥${Number(d.orders.totalAmount).toLocaleString()}</span></div>
<div class="result-row"><span class="result-label">請求書:</span><span class="result-value">${d.invoices.total}件 (未払:${d.invoices.unpaid})</span></div>
<div class="result-row"><span class="result-label">未払金額:</span><span class="result-value">¥${Number(d.invoices.unpaidAmount).toLocaleString()}</span></div>
<div class="result-row"><span class="result-label">取引先:</span><span class="result-value">${d.suppliers.total}社</span></div>`;
}

function formatDbSuppliers(list) {
  if (!list.length) return '<div style="color:#999">該当なし</div>';
  return list.map(s =>
    `<div class="result-row"><span class="result-label">${s.code}</span><span class="result-value">${s.name}</span></div>`
  ).join('');
}

// ─── Util ────────────────────────────────────────────

function sendMessage(msg) {
  return new Promise((resolve, reject) => {
    chrome.runtime.sendMessage(msg, (res) => {
      if (chrome.runtime.lastError) return reject(new Error(chrome.runtime.lastError.message));
      if (res?.error) return reject(new Error(res.error));
      resolve(res);
    });
  });
}
