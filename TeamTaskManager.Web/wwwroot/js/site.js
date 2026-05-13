const i18n = {
    en: {
        dashboard: "Dashboard",
        projects: "Projects",
        myTasks: "My Tasks",
        calendar: "Calendar",
        team: "Team",
        settings: "Settings",
        notifications: "Notifications",
        clearAll: "Clear All",
        noNotifications: "No new notifications",
        searchPlaceholder: "Search...",
        signOut: "Sign Out",
        welcomeBack: "Welcome back!",
        kanbanView: "Kanban",
        listView: "List",
        calendarView: "Calendar",
        newTask: "New Task",
        newProject: "New Project",
        totalProjects: "Total Projects",
        completedTasks: "Completed Tasks",
        openTasks: "Open Tasks",
        recentActivity: "Recent Activity",
        loading: "Loading...",
        workspace: "WORKSPACE",
        newTeam: "TEAM"
    },
    tr: {
        dashboard: "Panel",
        projects: "Projeler",
        myTasks: "Görevlerim",
        calendar: "Takvim",
        team: "Ekip",
        settings: "Ayarlar",
        notifications: "Bildirimler",
        clearAll: "Tümünü Temizle",
        noNotifications: "Yeni bildirim yok",
        searchPlaceholder: "Ara...",
        signOut: "Çıkış Yap",
        welcomeBack: "Tekrar hoş geldin!",
        kanbanView: "Kanban",
        listView: "Liste",
        calendarView: "Takvim",
        newTask: "Yeni Görev",
        newProject: "Yeni Proje",
        totalProjects: "Toplam Proje",
        completedTasks: "Tamamlananlar",
        openTasks: "Açık Görevler",
        recentActivity: "Son Etkinlikler",
        loading: "Yükleniyor...",
        workspace: "ÇALIŞMA ALANI",
        newTeam: "EKİP"
    }
};

let currentLang = localStorage.getItem('lang') || 'en';

window.setLanguage = function(lang) {
    currentLang = lang;
    localStorage.setItem('lang', lang);
    applyTranslations();
    // Update label
    const label = document.getElementById('currentLangLabel');
    if (label) label.textContent = lang.toUpperCase();
};

function applyTranslations() {
    document.querySelectorAll('[data-i18n]').forEach(el => {
        const key = el.getAttribute('data-i18n');
        if (i18n[currentLang][key]) {
            if (el.tagName === 'INPUT') el.placeholder = i18n[currentLang][key];
            else el.textContent = i18n[currentLang][key];
        }
    });

    // Sidebar text localization fallback logic
    const navItems = {
        'nav-dashboard': 'dashboard',
        'nav-projects': 'projects',
        'nav-mytasks': 'myTasks',
        'nav-calendar': 'calendar',
        'nav-team': 'team',
        'nav-settings': 'settings'
    };
    for (const [id, key] of Object.entries(navItems)) {
        const el = document.getElementById(id);
        if (el) {
            const span = el.querySelector('span[data-i18n]') || el.querySelector('span') || el.lastChild;
            if (span && span.nodeType === 3) {
                 span.textContent = i18n[currentLang][key]; // For text nodes
            } else if (span) {
                 span.textContent = i18n[currentLang][key];
            }
        }
    }
}

// ── Notifications (Real API Integrated) ──
let notifications = [];

window.loadNotifications = async function() {
    const list = document.getElementById('notifList');
    if (!list) return;

    try {
        const token = localStorage.getItem('token');
        if (!token) return;

        const res = await fetch(`${window.API_BASE_URL}/api/Notification`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (res.ok) {
            notifications = await res.json();
            // Handle wrapper if present (Scalar/EF Core might wrap in $values)
            if (notifications.$values) notifications = notifications.$values;
            updateNotificationsUI();
        }
    } catch(e) { console.error('Failed to load notifications', e); }
};

window.updateNotificationsUI = function() {
    const list = document.getElementById('notifList');
    const dot  = document.getElementById('notifDot');
    if (!list) return;

    if (notifications.length === 0) {
        list.innerHTML = `<div class="notif-empty" data-i18n="noNotifications">${i18n[currentLang].noNotifications}</div>`;
        if (dot) dot.style.display = 'none';
        return;
    }

    const unreadCount = notifications.filter(n => !n.isRead).length;
    if (dot) dot.style.display = unreadCount > 0 ? 'block' : 'none';

    list.innerHTML = notifications.map(n => `
        <div class="notif-item ${!n.isRead ? 'unread' : ''}" onclick="markNotifRead(${n.id})">
            <div class="notif-icon">
                <i class="bi ${n.type === 'task' ? 'bi-briefcase' : n.type === 'alert' ? 'bi-exclamation-triangle' : n.type === 'success' ? 'bi-check-circle' : 'bi-info-circle'}"></i>
            </div>
            <div class="notif-content">
                <div class="notif-title">${n.title}</div>
                <div class="notif-text">${n.message}</div>
                <div class="notif-time">${new Date(n.createdAt).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'})}</div>
            </div>
        </div>
    `).join('');
};

window.markNotifRead = async function(id) {
    try {
        const token = localStorage.getItem('token');
        const res = await fetch(`${window.API_BASE_URL}/api/Notification/${id}/read`, {
            method: 'PUT',
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (res.ok) {
            notifications = notifications.map(n => n.id === id ? { ...n, isRead: true } : n);
            updateNotificationsUI();
        }
    } catch(e) {}
};

window.clearNotifications = async function() {
    try {
        const token = localStorage.getItem('token');
        const res = await fetch(`${window.API_BASE_URL}/api/Notification/clear`, {
            method: 'DELETE',
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (res.ok) {
            notifications = [];
            updateNotificationsUI();
        }
    } catch(e) {}
};

document.addEventListener('DOMContentLoaded', () => {
    setLanguage(currentLang);
    loadNotifications(); // Fetch real data from server
});
