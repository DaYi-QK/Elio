// SW v14
self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', e => e.waitUntil(self.clients.claim()));


//const APP_ROOT = '/';
const APP_ROOT = new URL(self.registration.scope).pathname.replace(/\/+$/, '/') || '/';

const DB_NAME = 'pwa-store';
const DB_VERSION = 1;
const STORE_NAME = 'keyval';

// -------- IndexedDB helpers --------
function getDB() {
    return new Promise((resolve, reject) => {
        const req = indexedDB.open(DB_NAME, DB_VERSION);
        req.onupgradeneeded = () => req.result.createObjectStore(STORE_NAME);
        req.onsuccess = () => resolve(req.result);
        req.onerror = () => reject(req.error);
    });
}
async function getVal(key) {
    const db = await getDB();
    return new Promise(resolve => {
        const tx = db.transaction(STORE_NAME, 'readonly');
        const r = tx.objectStore(STORE_NAME).get(key);
        r.onsuccess = () => resolve(r.result);
    });
}
async function setVal(key, value) {
    const db = await getDB();
    return new Promise(resolve => {
        const tx = db.transaction(STORE_NAME, 'readwrite');
        tx.objectStore(STORE_NAME).put(value, key);
        tx.oncomplete = () => resolve();
    });
}

// -------- Badging shim --------
function getBadgeFns() {
    const setFromReg = self.registration?.setAppBadge ? (v) => self.registration.setAppBadge(v) : null;
    const clearFromReg = self.registration?.clearAppBadge ? () => self.registration.clearAppBadge() : null;
    const setFromNav = self.navigator?.setAppBadge ? (v) => self.navigator.setAppBadge(v) : null;
    const clearFromNav = self.navigator?.clearAppBadge ? () => self.navigator.clearAppBadge() : null;
    const set = setFromReg || setFromNav;
    const clear = clearFromReg || clearFromNav;
    return { set, clear, supported: !!(set && clear) };
}

async function broadcastToClients(msg) {
    const all = await clients.matchAll({ type: 'window', includeUncontrolled: true });
    for (const c of all) c.postMessage(msg);
}

async function updateBadge() {
    try {
        const current = (await getVal('unreadCount')) || 0;
        const next = current + 1;
        await setVal('unreadCount', next);

        const { set, supported } = getBadgeFns();
        if (supported) {
            await set(next);
            console.log('[badge] SW set ->', next);
        } else {
            console.log('[badge] SW not supported, delegating to window');
        }

        // luôn gửi cho window để đồng bộ (và làm fallback)
        await broadcastToClients({ action: 'setBadge', value: next });
    } catch (e) {
        console.error('[badge] update failed:', e);
    }
}

async function clearBadge() {
    try {
        await setVal('unreadCount', 0);

        const { clear, supported } = getBadgeFns();
        if (supported) {
            await clear();
            console.log('[badge] SW cleared');
        } else {
            console.log('[badge] SW not supported, delegating clear to window');
        }

        // luôn báo cho window để đồng bộ
        //await broadcastToClients({ action: 'clearBadge' });
    } catch (e) {
        console.error('[badge] clear failed:', e);
    }
}





// -------- Listen from page --------
self.addEventListener('message', (event) => {
    if (event.data?.action === 'clearBadge') {
        console.log("SW <- 'clearBadge' from client");
        event.waitUntil(clearBadge());
    }
});

// --- Click notification: focus tab AppStart nếu có, nếu không mở mới ---
//self.addEventListener('notificationclick', (event) => {
//    event.notification.close();
//    const targetUrl = event.notification?.data?.url || APP_ROOT;

//    event.waitUntil((async () => {
//        await clearBadge();

//        const appStart = APP_ROOT + 'AppStart.aspx?clearBadge=1&target=' + encodeURIComponent(targetUrl);
//        const all = await clients.matchAll({ type: 'window', includeUncontrolled: true });

//        for (const c of all) {
//            const p = new URL(c.url).pathname;             // <— so sánh theo pathname
//            if (p.startsWith(APP_ROOT + 'AppStart.aspx') && 'focus' in c) return c.focus();
//        }
//        if (clients.openWindow) return clients.openWindow(appStart);
//    })());
//});

self.addEventListener('notificationclick', (event) => {
    event.notification.close();
    const targetUrl = event.notification?.data?.url || self.registration.scope;

    event.waitUntil((async () => {
        // Xóa badge trước
        await clearBadge();

        // Lấy danh sách tất cả các cửa sổ đang mở của PWA
        const clientList = await clients.matchAll({
            type: 'window',
            includeUncontrolled: true
        });

        // Tìm một cửa sổ đang hiển thị để focus
        let visibleClient = null;
        for (const client of clientList) {
            if (client.visibilityState === 'visible') {
                visibleClient = client;
                break;
            }
        }

        if (visibleClient) {
            // Nếu tìm thấy một cửa sổ đang mở:
            console.log('Found an existing window, navigating to target URL.');
            // 1. Điều hướng cửa sổ đó đến URL đích
            await visibleClient.navigate(targetUrl);
            // 2. Focus vào cửa sổ đó
            return visibleClient.focus();
        } else {
            // Nếu không có cửa sổ nào đang mở:
            console.log('No existing window found, opening a new one.');
            // Mở một cửa sổ mới đến URL đích
            return clients.openWindow(targetUrl);
        }
    })());
});



// --- Push: chỉ show notif + update badge (không openWindow ở đây) ---
self.addEventListener('push', (event) => {
    let data = {};
    try { if (event.data) data = event.data.json(); } catch { }

    const title = (data.aps?.alert?.title) || data.title || 'Thông báo';
    const body = (data.aps?.alert?.body) || data.body || 'Nhấn để xem chi tiết.';
    // data.url có thể là tuyệt đối hoặc tương đối — cứ để nguyên, AppStart sẽ chuẩn hoá
    const url = data.url || APP_ROOT;
    const tag = data.tag || 'notify';

    event.waitUntil(Promise.all([
        self.registration.showNotification(title, {
            body, tag, renotify: true,
            icon: APP_ROOT + 'icons/caesar-192.png',
            badge: APP_ROOT + 'icons/caesar-192.png',
            data: { url }
        }),
        updateBadge()
    ]));
});

