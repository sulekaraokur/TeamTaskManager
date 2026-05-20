const fs = require('fs');

let text = fs.readFileSync('Pages/Settings.cshtml', 'utf8');

text = text.replace('<h1>Settings</h1>', '<h1 data-i18n="settings">Settings</h1>');
text = text.replace('<p>Manage your account, notifications, and preferences.</p>', '<p data-i18n="settingsDesc">Manage your account, notifications, and preferences.</p>');
text = text.replace('<i class="bi bi-person-circle"></i> Profile', '<i class="bi bi-person-circle"></i> <span data-i18n="profile">Profile</span>');
text = text.replace('<i class="bi bi-shield-lock"></i> Password', '<i class="bi bi-shield-lock"></i> <span data-i18n="password">Password</span>');
text = text.replace('<i class="bi bi-bell"></i> Notifications', '<i class="bi bi-bell"></i> <span data-i18n="notifications">Notifications</span>');
text = text.replace('<i class="bi bi-palette"></i> Appearance', '<i class="bi bi-palette"></i> <span data-i18n="appearance">Appearance</span>');

text = text.replace('<h3>Profile Information</h3>', '<h3 data-i18n="profileInfo">Profile Information</h3>');
text = text.replace('<label class="form-label">Email Address</label>', '<label class="form-label" data-i18n="emailAddress">Email Address</label>');
text = text.replace('<label class="form-label">Display Name</label>', '<label class="form-label" data-i18n="displayName">Display Name</label>');
text = text.replace('<label class="form-label">Role / Title</label>', '<label class="form-label" data-i18n="roleTitle">Role / Title</label>');
text = text.replace('<i class="bi bi-check2"></i> Save Changes', '<i class="bi bi-check2"></i> <span data-i18n="saveChanges">Save Changes</span>');

text = text.replace('<h3>Change Password</h3>', '<h3 data-i18n="changePassword">Change Password</h3>');
text = text.replace('<label class="form-label">Current Password</label>', '<label class="form-label" data-i18n="currentPassword">Current Password</label>');
text = text.replace('<label class="form-label">New Password</label>', '<label class="form-label" data-i18n="newPassword">New Password</label>');
text = text.replace('<label class="form-label">Confirm New Password</label>', '<label class="form-label" data-i18n="confirmPassword">Confirm New Password</label>');
text = text.replace('<i class="bi bi-key"></i> Update Password', '<i class="bi bi-key"></i> <span data-i18n="updatePassword">Update Password</span>');

text = text.replace('<h3>Notification Preferences</h3>', '<h3 data-i18n="notifPrefs">Notification Preferences</h3>');

text = text.replace('<h3>Appearance</h3>', '<h3 data-i18n="appearance">Appearance</h3>');
text = text.replace('<label class="form-label">Theme</label>', '<label class="form-label" data-i18n="theme">Theme</label>');
text = text.replace('<label class="form-label">Accent Color</label>', '<label class="form-label" data-i18n="accentColor">Accent Color</label>');

fs.writeFileSync('Pages/Settings.cshtml', text, 'utf8');

// Also update site.js
let js = fs.readFileSync('wwwroot/js/site.js', 'utf8');

const enInsert = `        newTeam: "TEAM",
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
        accentColor: "Accent Color"`;

const trInsert = `        newTeam: "EKİP",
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
        accentColor: "Vurgu Rengi"`;

js = js.replace('newTeam: "TEAM"', enInsert);
js = js.replace('newTeam: "EKİP"', trInsert);

fs.writeFileSync('wwwroot/js/site.js', js, 'utf8');
console.log("Done");
