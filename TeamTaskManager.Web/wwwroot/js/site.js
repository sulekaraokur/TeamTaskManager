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
        newTeam: "TEAM",
        settingsDesc: "Manage your account, notifications, and preferences.",
        profile: "Profile",
        password: "Password",
        appearance: "Appearance",
        profileInfo: "Profile Information",
        emailAddress: "Email Address",
        displayName: "Display Name",
        roleTitle: "Role / Title",
        saveChanges: "Save Changes",
        changePassword: "Change Password",
        currentPassword: "Current Password",
        newPassword: "New Password",
        confirmPassword: "Confirm New Password",
        updatePassword: "Update Password",
        notifPrefs: "Notification Preferences",
        theme: "Theme",
        accentColor: "Accent Color",
        notifTaskAssign: "Task Assignments",
        notifTaskAssignDesc: "Notify when a task is assigned to you",
        notifDue: "Due Date Reminders",
        notifDueDesc: "Alert 24 hours before task deadlines",
        notifComments: "Comments",
        notifCommentsDesc: "Notify when someone comments on your tasks",
        notifProjects: "Project Updates",
        notifProjectsDesc: "Get updates when project status changes",
        notifDigest: "Weekly Digest",
        notifDigestDesc: "Summary email of your week's activity",
        compactMode: "Compact Mode",
        compactModeDesc: "Reduces spacing for more content per screen",
        animations: "Animations",
        animationsDesc: "Enable smooth interface transitions",
        aboutTTM: "About TeamTaskManager"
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
        newTeam: "EKİP",
        settingsDesc: "Hesabınızı, bildirimlerinizi ve tercihlerinizi yönetin.",
        profile: "Profil",
        password: "Şifre",
        appearance: "Görünüm",
        profileInfo: "Profil Bilgileri",
        emailAddress: "E-posta Adresi",
        displayName: "Görünen Ad",
        roleTitle: "Rol / Ünvan",
        saveChanges: "Değişiklikleri Kaydet",
        changePassword: "Şifreyi Değiştir",
        currentPassword: "Mevcut Şifre",
        newPassword: "Yeni Şifre",
        confirmPassword: "Yeni Şifre (Tekrar)",
        updatePassword: "Şifreyi Güncelle",
        notifPrefs: "Bildirim Tercihleri",
        theme: "Tema",
        accentColor: "Vurgu Rengi",
        notifTaskAssign: "Görev Atamaları",
        notifTaskAssignDesc: "Size bir görev atandığında bildir",
        notifDue: "Teslim Tarihi Hatırlatıcıları",
        notifDueDesc: "Görev bitiş tarihinden 24 saat önce uyar",
        notifComments: "Yorumlar",
        notifCommentsDesc: "Görevlerinize yorum yapıldığında bildir",
        notifProjects: "Proje Güncellemeleri",
        notifProjectsDesc: "Proje durumu değiştiğinde güncellemeleri al",
        notifDigest: "Haftalık Özet",
        notifDigestDesc: "Haftalık etkinliklerinizin özet e-postası",
        compactMode: "Sıkı Mod",
        compactModeDesc: "Ekrana daha fazla içerik sığdırmak için boşlukları azaltır",
        animations: "Animasyonlar",
        animationsDesc: "Pürüzsüz arayüz geçişlerini etkinleştir",
        aboutTTM: "TeamTaskManager Hakkında"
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
var notifications = [];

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

window.markAllNotificationsReadLocally = function() {
    const unread = notifications.filter(n => !n.isRead);
    if (unread.length === 0) return;

    // Optimistically update locally
    notifications = notifications.map(n => ({ ...n, isRead: true }));
    updateNotificationsUI();

    // Background API calls (fire and forget)
    const token = localStorage.getItem('token');
    if (!token) return;
    unread.forEach(n => {
        fetch(`${window.API_BASE_URL}/api/Notification/${n.id}/read`, {
            method: 'PUT',
            headers: { 'Authorization': `Bearer ${token}` }
        }).catch(() => {});
    });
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
