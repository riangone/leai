// レガシシステム検出・AIアシストボタン注入
(function() {
  if (document.getElementById('leai-fab')) return;

  // フローティングAIボタンを追加
  const fab = document.createElement('div');
  fab.id = 'leai-fab';
  fab.innerHTML = '🤖 AI';
  fab.style.cssText = `
    position: fixed; bottom: 20px; right: 20px; z-index: 99999;
    background: #4a7eba; color: white; border-radius: 50px;
    padding: 8px 14px; cursor: pointer; font-size: 13px;
    font-family: sans-serif; box-shadow: 0 2px 8px rgba(0,0,0,0.3);
    user-select: none;
  `;
  fab.title = 'LeAI: OCR・Web検索で自動入力';
  fab.onclick = () => {
    chrome.runtime.sendMessage({ type: 'OPEN_PANEL' });
  };
  document.body.appendChild(fab);

  // 現在のフォームデータをパネルに送信
  window.addEventListener('message', (e) => {
    if (e.data?.type === 'LEAI_GET_FORM') {
      const data = window.__leaiGetFormData?.() ?? {};
      window.postMessage({ type: 'LEAI_FORM_DATA', data }, '*');
    }
  });

  // ページ情報を取得
  chrome.runtime.onMessage.addListener((msg) => {
    if (msg.type === 'GET_PAGE_INFO') {
      return {
        url: location.href,
        title: document.title,
        formData: window.__leaiGetFormData?.() ?? {}
      };
    }
  });
})();
