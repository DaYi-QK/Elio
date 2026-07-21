<!DOCTYPE html>
<html>
<!-- File: WebPushSetup.aspx (Phiên bản Hard-code) -->
<head runat="server">
    <title>Caesar</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <!-- Các thẻ meta cho iOS (an toàn, không ảnh hưởng) -->
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-title" content="Caesar">


    <%
    string appendStr = ConfigurationManager.AppSettings["appendStr"]; // lấy value từ webconfig
    appendStr = appendStr.StartsWith("/") ? "" : "/" + appendStr;
%>



    <!-- Apple Touch Icon -->
<link rel="apple-touch-icon" href="<%= appendStr + "/icons/quickin_192.png" %>">

<!-- Manifest -->
<link rel="manifest" href="<%= appendStr + "/manifest.webmanifest?v=11" %>" />

    <!-- Script đăng ký Service Worker với đường dẫn tuyệt đối -->
    <script>

        var appendStr = "<%= ConfigurationManager.AppSettings["appendStr"] %>";
        appendStr = appendStr.startsWith("/") ? appendStr : "/" + appendStr;

        // Định nghĩa đường dẫn gốc một cách tường minh, không dùng C#
        //const ROOT_PATH = '/';
        const ROOT_PATH = appendStr;

        if ('serviceWorker' in navigator) {
            // Dùng đường dẫn tuyệt đối
            //const swUrl = '/sw.js?v=18'; // Giữ version SW của bạn
            //const scope = '/';
            const swUrl = appendStr + 'sw.js?v=18'; // Giữ version SW của bạn
            const scope = appendStr;

            navigator.serviceWorker.register(swUrl, { scope: scope })
                .then(() => console.log('SW registered with hard-coded scope:', scope))
                .catch(err => console.error('SW register FAILED:', err));
        }
    </script>
</head>
<body style="font-family:system-ui;padding:20px">
  <h3>WebPush Setup</h3>
  <p id="state">Permission: (đang kiểm tra…)</p>
  <div style="display:flex; gap:8px; margin:10px 0">
    <button id="btnEnableSub">Open & register device to get notifications</button>
    <button id="btnTest" disabled>Send test notify</button>
  </div>
  <p id="iosHint" style="color:#b45309; display:none">
    iOS need to <b>Add to Home Screen</b> and open by icon to open & register device get notifications.
  </p>



  <script runat="server">
    protected string CurrentUserAccount = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        var c = Request.Cookies["LoginUser"];
        if (c != null) CurrentUserAccount = c["Account"] ?? "";
    }
  </script>

  <script>
      // Các biến và hàm này không cần thay đổi
      const VAPID_PUBLIC_KEY = "<%= System.Configuration.ConfigurationManager.AppSettings["VAPID.PublicKey"] %>";
      const CURRENT_USER = "<%= CurrentUserAccount %>" || null;
      const $state = document.getElementById('state');
      const $btnEnableSub = document.getElementById('btnEnableSub');
      const $btnTest = document.getElementById('btnTest');
      const $iosHint = document.getElementById('iosHint');
      const isiOS = /iphone|ipad|ipod/i.test(navigator.userAgent);
      const isStandalone = window.matchMedia('(display-mode: standalone)').matches || window.navigator.standalone;
      if (isiOS && !isStandalone) $iosHint.style.display = 'block';

      function urlBase64ToUint8Array(base64String) {
          const padding = '='.repeat((4 - base64String.length % 4) % 4);
          const base64 = (base64String + padding).replace(/-/g, '+').replace(/_/g, '/');
          const raw = atob(base64);
          const out = new Uint8Array(raw.length);
          for (let i = 0; i < raw.length; ++i) out[i] = raw.charCodeAt(i);
          return out;
      }

      async function refreshUI() {
          const p = (window.Notification && Notification.permission) || 'unsupported';
          $state.textContent = 'Permission: ' + p;
          $btnTest.disabled = (p !== 'granted');
          if (p !== 'granted') {
              $btnEnableSub.disabled = false;
              $btnEnableSub.textContent = 'Open & Register notifications';
          } else {
              try {
                  const reg = await navigator.serviceWorker.ready;
                  const sub = await reg.pushManager.getSubscription();
                  $btnEnableSub.disabled = false;
                  $btnEnableSub.textContent = sub ? 'Registered (You can click again)' : 'Register device';
              } catch {
                  $btnEnableSub.textContent = 'Open & Register notifications';
              }
          }
      }

      async function ensurePermission() {
          if (!('Notification' in window)) { alert('Trình duyệt không hỗ trợ Notification.'); return false; }
          if (Notification.permission === 'granted') return true;
          if (Notification.permission === 'denied') { alert('You was not allow notification. Please open again by icon Homescreen.'); return false; }
          const res = await Notification.requestPermission();
          return res === 'granted';
      }

      async function ensureSubscribedAndSend() {
          if (isiOS && !isStandalone) {
              alert('iOS need to Add to Home Screen and open by icon to register.');
              return;
          }
          $btnEnableSub.disabled = true;
          try {
              const ok = await ensurePermission();
              if (!ok) return;

              const reg = await navigator.serviceWorker.ready;
              const key = urlBase64ToUint8Array(VAPID_PUBLIC_KEY);
              let sub = await reg.pushManager.getSubscription();
              if (!sub) {
                  sub = await reg.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: key });
              }

              const payload = {
                  userId: CURRENT_USER,
                  subscription: sub.toJSON(),
                  ua: navigator.userAgent,
                  ts: new Date().toISOString()
              };

              // Bước 3: Sửa đường dẫn fetch, sử dụng ROOT_PATH
              const apiUrl = ROOT_PATH + 'api/push/subscribe.ashx';
              const resp = await fetch(apiUrl, {
                  method: 'POST',
                  headers: { 'Content-Type': 'application/json' },
                  body: JSON.stringify(payload),
                  credentials: 'include'
              });
              if (!resp.ok) throw new Error('Server error ' + resp.status);
              const data = await resp.json();
              if (!data.ok) throw new Error(data.error || 'subscribe fail');

              alert('Register device success.');
              //location.replace('<%= ResolveUrl("~/AppStart.aspx") %>');
              location.replace(ROOT_PATH + 'AppStart.aspx');


          } catch (e) {
              alert('Error: ' + e.message);
              console.error(e);
          } finally {
              $btnEnableSub.disabled = false;
              refreshUI();
          }
      }

      $btnEnableSub.onclick = ensureSubscribedAndSend;

      if ($btnTest) {
          $btnTest.onclick = async () => {
              const reg = await navigator.serviceWorker.getRegistration();
              if (!reg) return alert('Dont have Service Worker.');

              // Bước 4: Sửa đường dẫn icon và data.url, sử dụng ROOT_PATH
              await reg.showNotification('Test Notify', {
                  body: 'Click to open.',
                  icon: ROOT_PATH + 'icons/icon-192.png',
                  badge: ROOT_PATH + 'icons/icon-192.png',
                  data: { url: ROOT_PATH + 'WebPushSetup.aspx' }
              });
          };
      }

      refreshUI();
      (async () => {
          if (Notification.permission === 'granted') {
              try {
                  const reg = await navigator.serviceWorker.ready;
                  let sub = await reg.pushManager.getSubscription();
                  if (!sub) {
                      const key = urlBase64ToUint8Array(VAPID_PUBLIC_KEY);
                      sub = await reg.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: key });

                      // Bước 5: Sửa đường dẫn fetch cho auto-subscribe, sử dụng ROOT_PATH
                      const apiUrl = ROOT_PATH + 'api/push/subscribe.ashx';
                      await fetch(apiUrl, {
                          method: 'POST',
                          headers: { 'Content-Type': 'application/json' },
                          body: JSON.stringify({
                              userId: CURRENT_USER,
                              subscription: sub.toJSON(),
                              ua: navigator.userAgent,
                              ts: new Date().toISOString()
                          }),
                          credentials: 'include'
                      });
                  }
              } catch (e) { console.warn('auto subscribe warn:', e); }
              refreshUI();
          }
      })();
  </script>


    <%--Clear cache badge--%>
    <script>
        (function () {
            async function setBadge(value) {
                try {
                    if (navigator.setAppBadge) {
                        if (typeof value === 'number') await navigator.setAppBadge(value);
                        else await navigator.setAppBadge(); // chấm nếu ko có số
                    }
                } catch (e) { /* ignore */ }
            }
            async function clearBadgeEverywhere() {
                try { if (navigator.clearAppBadge) await navigator.clearAppBadge(); } catch (e) { }
                try {
                    const reg = await navigator.serviceWorker?.getRegistration?.();
                    reg?.active?.postMessage?.({ action: 'clearBadge' }); // sync SW + DB
                } catch (e) { }
            }

            // nhận message từ SW
            if (navigator.serviceWorker && navigator.serviceWorker.addEventListener) {
                navigator.serviceWorker.addEventListener('message', (e) => {
                    const a = e.data?.action;
                    if (a === 'setBadge') setBadge(e.data?.value);
                    if (a === 'clearBadge') clearBadgeEverywhere();
                });
            }

            // Clear khi mở từ notification (SW sẽ thêm ?clearBadge=1)
            const sp = new URL(location.href).searchParams;
            if (sp.get('clearBadge') === '1') {
                clearBadgeEverywhere().then(() => {
                    history.replaceState({}, '', location.pathname + location.hash);
                });
            }

            // Clear khi tab về foreground & khi load (đề phòng)
            document.addEventListener('visibilitychange', () => { if (!document.hidden) clearBadgeEverywhere(); });
            window.addEventListener('load', clearBadgeEverywhere);
        })();
    </script>


</body>
</html>