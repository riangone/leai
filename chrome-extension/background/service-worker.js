const API_BASE = 'http://localhost:5200';

chrome.runtime.onMessage.addListener((msg, sender, sendResponse) => {
  handleMessage(msg).then(sendResponse).catch(err => sendResponse({ error: err.message }));
  return true; // keep channel open for async
});

async function handleMessage(msg) {
  switch (msg.type) {
    case 'OCR_EXTRACT':
      return await ocrExtract(msg.base64, msg.mimeType);
    case 'SEARCH_SUPPLIER':
      return await searchSupplier(msg.query);
    case 'SEARCH_PRICE':
      return await searchPrice(msg.query);
    case 'DB_SUPPLIERS':
      return await dbSuppliers(msg.search);
    case 'DB_STATS':
      return await dbStats();
    case 'FILL_FORM':
      return await fillForm(msg.tabId, msg.data);
    default:
      throw new Error(`Unknown message type: ${msg.type}`);
  }
}

async function ocrExtract(base64, mimeType) {
  const res = await fetch(`${API_BASE}/api/ocr/extract-base64`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ base64Image: base64, mimeType: mimeType ?? 'image/jpeg' })
  });
  if (!res.ok) throw new Error(`OCR API error: ${res.status}`);
  return await res.json();
}

async function searchSupplier(query) {
  const res = await fetch(`${API_BASE}/api/search/supplier?q=${encodeURIComponent(query)}`);
  if (!res.ok) throw new Error(`Search API error: ${res.status}`);
  return await res.json();
}

async function searchPrice(query) {
  const res = await fetch(`${API_BASE}/api/search/product-price?q=${encodeURIComponent(query)}`);
  if (!res.ok) throw new Error(`Search API error: ${res.status}`);
  return await res.json();
}

async function dbSuppliers(search) {
  const url = search
    ? `${API_BASE}/api/db/suppliers?search=${encodeURIComponent(search)}`
    : `${API_BASE}/api/db/suppliers`;
  const res = await fetch(url);
  if (!res.ok) throw new Error(`DB API error: ${res.status}`);
  return await res.json();
}

async function dbStats() {
  const res = await fetch(`${API_BASE}/api/db/stats`);
  if (!res.ok) throw new Error(`DB API error: ${res.status}`);
  return await res.json();
}

async function fillForm(tabId, data) {
  await chrome.scripting.executeScript({
    target: { tabId },
    func: (formData) => {
      window.__leaiFillForm(formData);
    },
    args: [data]
  });
  return { success: true };
}
