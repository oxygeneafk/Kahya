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
            if (document.documentElement.classList.contains('dark-theme')) {
                toggle.checked = true;
            }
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

        // ============================================
        // Notification Bell Dropdown
        // ============================================
        var bell = document.getElementById('notificationBell');
        var dropdown = document.getElementById('notifDropdown');
        var dropdownBody = document.getElementById('notifDropdownBody');
        var badge = document.getElementById('notifBadge');
        var dropdownLoaded = false;

        function getNotifIcon(type) {
            var t = (type || '').toLowerCase();
            if (t.includes('deadline') || t.includes('overdue')) return ['bi-exclamation-triangle-fill', 'danger'];
            if (t.includes('task')) return ['bi-check2-square', 'success'];
            if (t.includes('contract')) return ['bi-file-earmark-text-fill', ''];
            if (t.includes('warning')) return ['bi-exclamation-circle-fill', 'warning'];
            return ['bi-bell-fill', ''];
        }

        function renderDropdownItems(items) {
            if (!items || items.length === 0) {
                dropdownBody.innerHTML = '<div class="notif-dropdown-empty"><i class="bi bi-bell-slash"></i><span>Bildirim yok</span></div>';
                return;
            }
            var html = '';
            items.forEach(function (n) {
                var icon = getNotifIcon(n.type);
                html += '<div class="notif-drop-item' + (n.isRead ? '' : ' unread') + '">';
                html += '<div class="notif-drop-icon ' + icon[1] + '"><i class="bi ' + icon[0] + '"></i></div>';
                html += '<div class="notif-drop-content">';
                html += '<div class="notif-drop-title">' + escapeHtml(n.title) + '</div>';
                html += '<div class="notif-drop-msg">' + escapeHtml(n.message) + '</div>';
                html += '</div>';
                html += '<div class="notif-drop-time">' + n.createdAt + '</div>';
                html += '</div>';
            });
            dropdownBody.innerHTML = html;
        }

        function escapeHtml(str) {
            var d = document.createElement('div');
            d.appendChild(document.createTextNode(str || ''));
            return d.innerHTML;
        }

        function loadDropdown() {
            dropdownBody.innerHTML = '<div class="notif-dropdown-loading"><i class="bi bi-arrow-clockwise spin"></i></div>';
            fetch('/Notifications/GetPreview')
                .then(function (r) { return r.json(); })
                .then(function (data) {
                    renderDropdownItems(data.items);
                    if (badge) {
                        if (data.unread > 0) {
                            badge.textContent = data.unread > 99 ? '99+' : data.unread;
                            badge.style.display = 'flex';
                        } else {
                            badge.style.display = 'none';
                        }
                    }
                })
                .catch(function () {
                    dropdownBody.innerHTML = '<div class="notif-dropdown-empty"><i class="bi bi-wifi-off"></i><span>Yüklenemedi</span></div>';
                });
        }

        if (bell && dropdown) {
            bell.addEventListener('click', function (e) {
                e.stopPropagation();
                var isOpen = dropdown.style.display !== 'none';
                if (isOpen) {
                    dropdown.style.display = 'none';
                } else {
                    dropdown.style.display = 'block';
                    loadDropdown();
                }
            });

            document.addEventListener('click', function (e) {
                var wrap = document.getElementById('notifDropdownWrap');
                if (wrap && !wrap.contains(e.target)) {
                    dropdown.style.display = 'none';
                }
            });

            document.addEventListener('keydown', function (e) {
                if (e.key === 'Escape') dropdown.style.display = 'none';
            });
        }

        // Notification badge polling (for count only)
        function updateNotifBadge() {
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

