(() => {
    function showToastMessages() {
        const container = document.getElementById('pbToastContainer');
        if (!container) return;

        const alerts = document.querySelectorAll(
            'main .alert.alert-success, main .alert.alert-danger, main .alert.alert-warning'
        );

        alerts.forEach((alert) => {
            const isError = alert.classList.contains('alert-danger');
            const isWarning = alert.classList.contains('alert-warning');
            const messageText = alert.textContent.trim();

            alert.className = `pb-toast ${isError ? 'pb-toast-error' : isWarning ? 'pb-toast-warning' : 'pb-toast-success'}`;
            alert.removeAttribute('style');
            alert.setAttribute('role', 'status');
            alert.setAttribute('aria-live', isError ? 'assertive' : 'polite');

            const dot = document.createElement('span');
            dot.className = 'pb-toast-dot';
            dot.setAttribute('aria-hidden', 'true');

            const message = document.createElement('span');
            message.className = 'pb-toast-message';
            message.textContent = messageText;

            const close = document.createElement('button');
            close.type = 'button';
            close.className = 'pb-toast-close';
            close.setAttribute('aria-label', 'Đóng thông báo');
            close.innerHTML = '&times;';

            alert.replaceChildren(dot, message, close);
            container.appendChild(alert);

            const dismiss = () => {
                if (alert.classList.contains('is-leaving')) return;
                alert.classList.add('is-leaving');
                window.setTimeout(() => alert.remove(), 280);
            };

            close.addEventListener('click', dismiss);
            window.requestAnimationFrame(() => alert.classList.add('is-visible'));
            window.setTimeout(dismiss, isError ? 7000 : 5000);
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', showToastMessages, { once: true });
    } else {
        showToastMessages();
    }
})();

(() => {
    const overlay = document.getElementById('pbConfirmModal');
    if (!overlay) return;

    const dialog = overlay.querySelector('.pb-confirm-dialog');
    const message = document.getElementById('pbConfirmMessage');
    const title = document.getElementById('pbConfirmTitle');
    const acceptButton = document.getElementById('pbConfirmAccept');
    let pendingAction = null;
    let previousFocus = null;

    function closeConfirm(accepted) {
        if (!overlay.classList.contains('is-open')) return;
        overlay.classList.remove('is-open');
        overlay.setAttribute('aria-hidden', 'true');
        document.body.classList.remove('pb-confirm-open');

        const action = pendingAction;
        pendingAction = null;
        if (accepted && action) action();
        else if (previousFocus?.isConnected) previousFocus.focus();
    }

    function openConfirm(text, action, heading = 'Xác nhận thao tác') {
        previousFocus = document.activeElement;
        title.textContent = heading;
        message.textContent = text;
        pendingAction = action;
        overlay.classList.add('is-open');
        overlay.setAttribute('aria-hidden', 'false');
        document.body.classList.add('pb-confirm-open');
        overlay.querySelector('.pb-confirm-cancel').focus();
    }

    overlay.addEventListener('click', event => {
        if (event.target.closest('[data-confirm-cancel]')) closeConfirm(false);
    });
    acceptButton.addEventListener('click', () => closeConfirm(true));

    document.addEventListener('keydown', event => {
        if (!overlay.classList.contains('is-open')) return;
        if (event.key === 'Escape') {
            event.preventDefault();
            closeConfirm(false);
            return;
        }
        if (event.key === 'Tab') {
            const focusable = Array.from(dialog.querySelectorAll('button:not([disabled])'));
            if (!focusable.length) return;
            const first = focusable[0];
            const last = focusable[focusable.length - 1];
            if (event.shiftKey && document.activeElement === first) {
                event.preventDefault();
                last.focus();
            } else if (!event.shiftKey && document.activeElement === last) {
                event.preventDefault();
                first.focus();
            }
        }
    });

    document.addEventListener('submit', event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) return;
        if (form.dataset.pbConfirmBypass === 'true') {
            delete form.dataset.pbConfirmBypass;
            return;
        }

        let confirmText = form.dataset.confirm;
        const selector = form.dataset.confirmSelector;
        if (selector) {
            const condition = form.querySelector(selector);
            if (condition?.checked) confirmText = form.dataset.confirmWhenChecked;
            else if (!confirmText) return;
        }
        if (!confirmText) return;

        event.preventDefault();
        const submitter = event.submitter;
        openConfirm(confirmText, () => {
            form.dataset.pbConfirmBypass = 'true';
            if (submitter && submitter.form === form) form.requestSubmit(submitter);
            else form.requestSubmit();
            queueMicrotask(() => delete form.dataset.pbConfirmBypass);
        });
    }, true);

    document.querySelectorAll('select[data-confirm-change]').forEach(select => {
        let acceptedValue = select.value;
        select.addEventListener('change', () => {
            const selectedValue = select.value;
            if (selectedValue === acceptedValue) return;
            select.value = acceptedValue;
            openConfirm(select.dataset.confirmChange, () => {
                select.value = selectedValue;
                acceptedValue = selectedValue;
                select.form?.requestSubmit();
            });
        });
    });
})();
