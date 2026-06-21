// フォームフィールドIDマッピング (レガシシステム対応)
const FIELD_MAP = {
  orderNo:      ['txtOrderNo', 'orderNo', 'order_no'],
  orderDate:    ['txtOrderDate', 'orderDate', 'order_date'],
  supplierCode: ['txtSupplierCode', 'supplierCode', 'supplier_code'],
  supplierName: ['txtSupplierName', 'supplierName', 'supplier_name'],
  itemName:     ['txtItemName', 'itemName', 'item_name'],
  quantity:     ['txtQuantity', 'quantity'],
  unitPrice:    ['txtUnitPrice', 'unitPrice', 'unit_price'],
  totalAmount:  ['txtTotalAmount', 'totalAmount', 'total_amount'],
  remarks:      ['txtRemarks', 'remarks']
};

function findElement(candidates) {
  for (const id of candidates) {
    const el = document.getElementById(id) || document.querySelector(`[name="${id}"]`);
    if (el) return el;
  }
  return null;
}

function setFieldValue(el, value) {
  if (!el || value === null || value === undefined) return false;
  const prev = el.value;
  el.value = String(value);
  if (prev !== el.value) {
    el.dispatchEvent(new Event('input', { bubbles: true }));
    el.dispatchEvent(new Event('change', { bubbles: true }));
    el.style.backgroundColor = '#fffacd'; // 入力済みハイライト
    setTimeout(() => { el.style.backgroundColor = ''; }, 3000);
  }
  return true;
}

window.__leaiFillForm = function(data) {
  const results = {};
  for (const [key, candidates] of Object.entries(FIELD_MAP)) {
    if (data[key] !== undefined && data[key] !== null) {
      const el = findElement(candidates);
      results[key] = setFieldValue(el, data[key]);
    }
  }
  // 合計計算トリガー
  const qtyEl = findElement(FIELD_MAP.quantity);
  if (qtyEl) qtyEl.dispatchEvent(new Event('change', { bubbles: true }));
  return results;
};

window.__leaiGetFormData = function() {
  const data = {};
  for (const [key, candidates] of Object.entries(FIELD_MAP)) {
    const el = findElement(candidates);
    if (el) data[key] = el.value;
  }
  return data;
};
