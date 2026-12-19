(() => {
    const widget = document.getElementById('pbAiWidget');
    if (!widget) return;

    const endpoint = widget.dataset.endpoint || '/Assistant/Ask';
    const toggleBtn = document.getElementById('pbAiToggle');
    const closeBtn = document.getElementById('pbAiClose');
    const resetBtn = document.getElementById('pbAiReset');
    const panel = document.getElementById('pbAiPanel');
    const messagesEl = document.getElementById('pbAiMessages');
    const form = document.getElementById('pbAiForm');
    const input = document.getElementById('pbAiInput');
    const sendBtn = document.getElementById('pbAiSend');
    const suggestions = document.getElementById('pbAiSuggestions');
    const storageKey = 'pb-ai-assistant-history-v1';

    let history = [];
    let isBusy = false;

    const welcomeItem = {
        role: 'assistant',
        text: 'Xin chào! Tôi là Trợ lý ảo AI của Paintball League. Bạn có thể hỏi về giải đấu, lịch thi đấu, bảng xếp hạng, quy định an toàn hoặc cách đăng ký đội. Nếu vượt quá phạm vi hỗ trợ tự động, tôi sẽ chuyển bạn trực tiếp tới Bộ phận Hỗ trợ.',
        quickLinks: [
            { label: 'Lịch thi đấu', url: '/#schedule' },
            { label: 'Điều lệ giải', url: '/Home/Privacy' }
        ]
    };

    function loadHistory() {
        try {
            const raw = sessionStorage.getItem(storageKey);
            if (!raw) return [welcomeItem];
            const parsed = JSON.parse(raw);
            return Array.isArray(parsed) && parsed.length ? parsed : [welcomeItem];
        } catch {
            return [welcomeItem];
        }
    }

    function saveHistory() {
        try {
            sessionStorage.setItem(storageKey, JSON.stringify(history.slice(-20)));
        } catch { }
    }

    function scrollToBottom() {
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function createSupportCard(support, reason) {
        const card = document.createElement('div');
        card.className = 'pb-ai-support-card';

        const badge = document.createElement('div');
        badge.className = 'pb-ai-support-badge';
        badge.textContent = 'Chuyển tiếp sang Bộ phận CSND';
        card.appendChild(badge);

        if (reason) {
            const reasonEl = document.createElement('div');
            reasonEl.className = 'pb-ai-support-reason';
            reasonEl.textContent = reason;
            card.appendChild(reasonEl);
        }

        const meta = document.createElement('div');
        meta.className = 'pb-ai-support-meta';

        const dept = document.createElement('div');
        dept.innerHTML = '<strong></strong>';
        dept.querySelector('strong').textContent = support.departmentName || 'Bộ phận Hỗ trợ Paintball League';

        const info = document.createElement('div');
        info.textContent = `Hotline: ${support.hotline} • Email: ${support.email}`;

        const hours = document.createElement('div');
        hours.textContent = `Giờ hỗ trợ: ${support.workingHours}`;

        meta.append(dept, info, hours);
        card.appendChild(meta);

        const actions = document.createElement('div');
        actions.className = 'pb-ai-support-actions';

        if (support.mailtoUrl) {
            const mailLink = document.createElement('a');
            mailLink.className = 'pb-ai-support-btn primary';
            mailLink.href = support.mailtoUrl;
            mailLink.textContent = 'Gửi Email hỗ trợ';
            actions.appendChild(mailLink);
        }

        if (support.hotline) {
            const callLink = document.createElement('a');
            callLink.className = 'pb-ai-support-btn';
            callLink.href = `tel:${support.hotline.replace(/\s+/g, '')}`;
            callLink.textContent = 'Gọi Hotline';
            actions.appendChild(callLink);
        }

        if (support.prefilledSummary) {
            const copyBtn = document.createElement('button');
            copyBtn.type = 'button';
            copyBtn.className = 'pb-ai-support-btn';
            copyBtn.textContent = 'Sao chép yêu cầu';
            copyBtn.addEventListener('click', async () => {
                try {
                    await navigator.clipboard.writeText(support.prefilledSummary);
                    copyBtn.textContent = 'Đã sao chép ✓';
                    setTimeout(() => { copyBtn.textContent = 'Sao chép yêu cầu'; }, 2000);
                } catch {
                    copyBtn.textContent = 'Không thể sao chép';
                }
            });
            actions.appendChild(copyBtn);
        }

        card.appendChild(actions);
        return card;
    }

    function renderMessage(item) {
        const row = document.createElement('div');
        row.className = `pb-ai-msg ${item.role === 'user' ? 'is-user' : 'is-bot'}`;

        const bubble = document.createElement('div');
        bubble.className = 'pb-ai-bubble';
        bubble.textContent = item.text || '';
        row.appendChild(bubble);

        if (Array.isArray(item.quickLinks) && item.quickLinks.length > 0) {
            const linksWrap = document.createElement('div');
            linksWrap.className = 'pb-ai-links';
            item.quickLinks.forEach(link => {
                if (!link?.url || !link?.label) return;
                const a = document.createElement('a');
                a.className = 'pb-ai-link-pill';
                a.href = link.url;
                a.textContent = `${link.label} →`;
                linksWrap.appendChild(a);
            });
            row.appendChild(linksWrap);
        }

        if (item.needsSupport && item.supportContact) {
            row.appendChild(createSupportCard(item.supportContact, item.escalationReason));
        }

        messagesEl.appendChild(row);
    }

    function renderAll() {
        messagesEl.replaceChildren();
        history.forEach(renderMessage);
        scrollToBottom();
    }

    function setOpen(open) {
        panel.classList.toggle('is-open', open);
        panel.setAttribute('aria-hidden', open ? 'false' : 'true');
        toggleBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
        if (open) {
            scrollToBottom();
            window.setTimeout(() => input.focus(), 120);
        }
    }

    function createTypingIndicator() {
        const row = document.createElement('div');
        row.className = 'pb-ai-msg is-bot';
        const bubble = document.createElement('div');
        bubble.className = 'pb-ai-bubble pb-ai-typing';
        bubble.innerHTML = '<span></span><span></span><span></span>';
        row.appendChild(bubble);
        messagesEl.appendChild(row);
        scrollToBottom();
        return row;
    }

    async function sendMessage(text) {
        const cleaned = text.trim();
        if (!cleaned || isBusy) return;

        isBusy = true;
        sendBtn.disabled = true;
        input.value = '';

        const userItem = { role: 'user', text: cleaned };
        history.push(userItem);
        renderMessage(userItem);
        saveHistory();
        scrollToBottom();

        const typingRow = createTypingIndicator();

        try {
            const recentHistory = history
                .slice(0, -1)
                .slice(-6)
                .map(h => ({ role: h.role, text: h.text }));

            const res = await fetch(endpoint, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ message: cleaned, history: recentHistory })
            });

            const data = await res.json();
            typingRow.remove();

            const botItem = {
                role: 'assistant',
                text: data.answer || 'Xin lỗi, tôi chưa thể xử lý yêu cầu lúc này.',
                needsSupport: Boolean(data.needsSupport),
                escalationReason: data.escalationReason || null,
                quickLinks: Array.isArray(data.quickLinks) ? data.quickLinks : [],
                supportContact: data.supportContact || null
            };
            history.push(botItem);
            renderMessage(botItem);
            saveHistory();
            scrollToBottom();
        } catch {
            typingRow.remove();
            const fallbackItem = {
                role: 'assistant',
                text: 'Không thể kết nối tới máy chủ trợ lý AI lúc này. Bạn vui lòng liên hệ trực tiếp bộ phận hỗ trợ bên dưới.',
                needsSupport: true,
                escalationReason: 'Kết nối tới trợ lý AI tạm thời bị gián đoạn.',
                supportContact: {
                    departmentName: 'Bộ phận Hỗ trợ Paintball League',
                    email: 'btc@paintballleague.vn',
                    hotline: '0900 123 456',
                    workingHours: '07:30 – 18:00 hàng ngày',
                    mailtoUrl: `mailto:btc@paintballleague.vn?subject=${encodeURIComponent('[Paintball League] Yêu cầu hỗ trợ')}&body=${encodeURIComponent(cleaned)}`,
                    prefilledSummary: cleaned
                }
            };
            history.push(fallbackItem);
            renderMessage(fallbackItem);
            saveHistory();
            scrollToBottom();
        } finally {
            isBusy = false;
            sendBtn.disabled = false;
            input.focus();
        }
    }

    toggleBtn.addEventListener('click', () => setOpen(!panel.classList.contains('is-open')));
    closeBtn.addEventListener('click', () => setOpen(false));
    resetBtn.addEventListener('click', () => {
        history = [welcomeItem];
        saveHistory();
        renderAll();
    });

    form.addEventListener('submit', (e) => {
        e.preventDefault();
        sendMessage(input.value);
    });

    suggestions?.addEventListener('click', (e) => {
        const chip = e.target.closest('.pb-ai-chip');
        if (!chip) return;
        sendMessage(chip.dataset.prompt || chip.textContent || '');
    });

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && panel.classList.contains('is-open')) {
            setOpen(false);
        }
    });

    history = loadHistory();
    renderAll();
})();
