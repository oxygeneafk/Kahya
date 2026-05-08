// ============================================
// KAHYA — Theme Toggle (Dark/Light)
// ============================================
(function () {
    var saved = localStorage.getItem('kahya-theme');
    if (saved === 'dark') {
        document.documentElement.classList.add('dark-theme');
    }

    document.addEventListener('DOMContentLoaded', function () {
        var toggle = document.getElementById('themeToggle');
        if (toggle) {
            // Sync checkbox state with saved theme (no animation)
            if (document.documentElement.classList.contains('dark-theme')) {
                toggle.checked = true;
            }
            // Re-enable transitions after initial state is set
            requestAnimationFrame(function () {
                requestAnimationFrame(function () {
                    document.documentElement.classList.remove('no-transition');
                });
            });
            toggle.addEventListener('change', function () {
                document.documentElement.classList.toggle('dark-theme');
                var isDark = document.documentElement.classList.contains('dark-theme');
                localStorage.setItem('kahya-theme', isDark ? 'dark' : 'light');
            });
        } else {
            document.documentElement.classList.remove('no-transition');
        }

        // Notification badge polling
        function updateNotifBadge() {
            var badge = document.getElementById('notifBadge');
            if (!badge) return;
            fetch('/Notifications/GetUnreadCount')
                .then(function (r) { return r.json(); })
                .then(function (data) {
                    if (data.count > 0) {
                        badge.textContent = data.count > 99 ? '99+' : data.count;
                        badge.style.display = 'flex';
                    } else {
                        badge.style.display = 'none';
                    }
                })
                .catch(function () { });
        }
        updateNotifBadge();
        setInterval(updateNotifBadge, 60000);
    });
})();
