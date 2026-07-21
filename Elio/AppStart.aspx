<%@ Page Language="C#" AutoEventWireup="true" %>
<!DOCTYPE html>
<html>
<head runat="server">
  <meta charset="utf-8" />
  <title>Launching…</title>

    <%--máy dayi--%>
<meta name="zalo-platform-site-verification" content="VSMt9AJZF19O_9GMhVWNDstJm3Q1fHTjEJ4u" />
  <script>
      // ==========================================================
      // THÊM VÀO ĐÂY: HÀM GỠ LỖI TRÊN MÀN HÌNH
      // ==========================================================
      //function screenLog(message) {
      //    const logEl = document.getElementById('debug-log');
      //    if (logEl) {
      //        // Chuyển object/array thành chuỗi JSON để dễ đọc
      //        const text = (typeof message === 'object' && message !== null)
      //            ? JSON.stringify(message, null, 2)
      //            : String(message);
      //        const timestamp = new Date().toLocaleTimeString();
      //        logEl.innerHTML += `[${timestamp}] ${text}\n\n`;
      //        // Tự động cuộn xuống dưới cùng
      //        logEl.scrollTop = logEl.scrollHeight;
      //    }
      //}

      // ==========================================================
      // CODE GỐC CỦA BẠN (với các lệnh screenLog được thêm vào)
      // ==========================================================
      //const ROOT_PATH = '<%= ResolveUrl("~/") %>';

      var appendStr = "<%= ConfigurationManager.AppSettings["appendStr"] %>";
      appendStr = appendStr.startsWith("/") ? appendStr : "/" + appendStr;


      //const ROOT_PATH = '/';
      const ROOT_PATH = appendStr;

      const DEFAULT_MOBILE = ROOT_PATH + 'Notify_mobile.aspx';
      const DEFAULT_PC = ROOT_PATH + 'dashboard.aspx';

      function toAppUrl(target) {
          if (!target) return null;
          if (/^https?:\/\//i.test(target)) return target;
          if (target.startsWith('/')) {
              return ROOT_PATH.replace(/\/$/, '') + target;
          }
          return ROOT_PATH + target;
      }

      const isiOS = /iphone|ipad|ipod/i.test(navigator.userAgent);
      const isStandalone = window.matchMedia('(display-mode: standalone)').matches || window.navigator.standalone;
      const isMobile = /iphone|ipad|ipod|android/i.test(navigator.userAgent);

      const sp = new URL(location.href).searchParams;
      const targetFromNotif = toAppUrl(sp.get('target'));

      async function clearBadgeEverywhere() {
          try { if (navigator.clearAppBadge) await navigator.clearAppBadge(); } catch { }
          try {
              const reg = await navigator.serviceWorker?.getRegistration?.();
              reg?.active?.postMessage?.({ action: 'clearBadge' });
          } catch { }
      }

      async function hasPushSubscription() {
          try {
              if (!('serviceWorker' in navigator)) return false;
              const reg = await navigator.serviceWorker.getRegistration();
              if (!reg) return false;
              const sub = await reg.pushManager.getSubscription();
              return !!sub;
          } catch { return false; }
      }

      async function getAuthStatus() {
          try {
              //screenLog('Đang gọi API /api/auth/status.ashx...');
              const resp = await fetch(ROOT_PATH + 'api/auth/status.ashx', {
                  credentials: 'include',
                  cache: 'no-store'
              });
              if (!resp.ok) {
                  //screenLog('Lỗi gọi API: ' + resp.status + ' ' + resp.statusText);
                  return { isAuth: false };
              }
              const data = await resp.json();
              //screenLog('Kết quả từ API auth status:');
              //screenLog(data); // In ra toàn bộ object { isAuth, account, ... }
              return data;
          } catch (e) {
              //screenLog('Lỗi nghiêm trọng khi fetch auth status: ' + e.message);
              return { isAuth: false };
          }
      }

      (async function main() {
          //screenLog('--- AppStart.aspx script started ---');
          //screenLog('User Agent: ' + navigator.userAgent);
          //screenLog('Is Standalone (A2HS): ' + isStandalone);

          if (sp.get('clearBadge') === '1') {
              //screenLog('Clear badge from notification click...');
              await clearBadgeEverywhere();
              history.replaceState({}, '', location.pathname);
          }

          if (isiOS && !isStandalone) {
              //screenLog('Redirect to iOS setup page...');
              location.replace(ROOT_PATH + 'WebPushSetup.aspx');
              return;
          }

          if (!('Notification' in window) || Notification.permission !== 'granted' || !(await hasPushSubscription())) {
              //screenLog('Permission not granted or no subscription. Redirecting to setup...');
              location.replace(ROOT_PATH + 'WebPushSetup.aspx');
              return;
          }

          const auth = await getAuthStatus();
          const defaultUrl = auth?.defaultUrl || (isMobile ? DEFAULT_MOBILE : DEFAULT_PC);


          <%--var appendStr2 = "<%= ConfigurationManager.AppSettings["appendStr"] %>";
          if (appendStr2.startsWith("/")) {
              appendStr2 = "";
          }--%>
          

          if (!auth.isAuth) {
              const ret = encodeURIComponent(targetFromNotif || defaultUrl);
              //screenLog('CHƯA ĐĂNG NHẬP. Chuyển đến login với ReturnUrl=' + ret);
              location.replace(ROOT_PATH + 'login.aspx?ReturnUrl=' + ret);
              //location.replace(ROOT_PATH + 'login.aspx?ReturnUrl=' + appendStr2 + ret);
              //location.replace(ROOT_PATH + 'login.aspx?ReturnUrl=bpm/' + ret);
              return;
          }

          // ĐÃ ĐĂNG NHẬP
          //screenLog('ĐÃ ĐĂNG NHẬP. Tài khoản: ' + (auth.account || 'N/A'));
          await clearBadgeEverywhere();

          if (targetFromNotif) {
              //screenLog('Có target từ notification. Chuyển đến: ' + targetFromNotif);
              location.replace(targetFromNotif);
              return;
          }

          //screenLog('Mở app bình thường. Chuyển đến trang mặc định: ' + defaultUrl);
          location.replace(defaultUrl);
      })();
  </script>
</head>
<body>
  <!-- THÊM VÀO ĐÂY: HỘP THOẠI HIỂN THỊ LOG -->
<%--  <pre id="debug-log" style="position: fixed; bottom: 0; left: 0; right: 0; height: 150px; overflow-y: scroll; background: rgba(0,0,0,0.8); color: lime; font-family: monospace; font-size: 12px; z-index: 9999; margin: 0; padding: 5px; box-sizing: border-box;"></pre>

  <noscript>Vui lòng bật JavaScript.</noscript>--%>
</body>
</html>