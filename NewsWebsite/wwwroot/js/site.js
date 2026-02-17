// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// ============================================================================
// 5 LinkedIn sharing mechanisms compared
// ============================================================================

// --- Reusable SVG icons for tooltips ---
var linkedInIcon = '🔗';

// ============================================================================
// 1. SHARE OFFSITE URL (ufficiale, solo link)
//    https://www.linkedin.com/sharing/share-offsite/?url=...
//    ✅ Desktop | ✅ Mobile browser | ⚠️ Mobile non apre l'app
// ============================================================================
function shareOffsite(articleUrl) {
    var url = 'https://www.linkedin.com/sharing/share-offsite/?url=' + encodeURIComponent(articleUrl);
    window.open(url, '_blank', 'noopener,noreferrer,width=600,height=600');
}

// ============================================================================
// 2. FEED + shareActive + text (non ufficiale, con testo precompilato)
//    https://www.linkedin.com/feed/?shareActive=true&text=...
//    ⚠️ Desktop | ❌ Mobile browser | ❌ Mobile app ignora parametri
// ============================================================================
function shareFeedText(text) {
    var url = 'https://www.linkedin.com/feed/?shareActive=true&text=' + encodeURIComponent(text);
    window.open(url, '_blank', 'noopener,noreferrer,width=600,height=600');
}

// ============================================================================
// 3. WEB SHARE API (API browser, non specifica LinkedIn)
//    navigator.share({ title, text, url })
//    ⚠️ Desktop parziale | ✅ Mobile | ⚠️ L'utente deve scegliere LinkedIn
// ============================================================================
function shareWebApi(articleUrl, title, text) {
    if (navigator.share) {
        navigator.share({
            title: title,
            text: text,
            url: articleUrl
        }).catch(function (err) {
            if (err.name !== 'AbortError') {
                alert('Sharing failed. Your browser may not support this feature.');
            }
        });
    } else {
        alert('Web Share API is not supported by this browser. Try from a mobile device.');
    }
}

// ============================================================================
// 4. DEEP LINK linkedin:// (non ufficiale, solo mobile)
//    linkedin://shareArticle?mini=true&url=...
//    ❌ Desktop | ⚠️ Mobile imprevedibile | Richiede fallback
// ============================================================================
function shareDeepLink(articleUrl, title, summary, fallbackUrl) {
    var isAndroid = /Android/i.test(navigator.userAgent);
    var isMobile = /Android|iPhone|iPad|iPod/i.test(navigator.userAgent);

    if (!isMobile) {
        alert('Deep links linkedin:// only work on mobile devices. On desktop, use another method.');
        return;
    }

    var deepLinkPath = 'shareArticle?mini=true&url=' + encodeURIComponent(articleUrl)
        + '&title=' + encodeURIComponent(title)
        + '&summary=' + encodeURIComponent(summary);

    if (isAndroid) {
        // Android intent:// con fallback automatico
        var intentUrl = 'intent://' + deepLinkPath
            + '#Intent;package=com.linkedin.android;scheme=linkedin;S.browser_fallback_url='
            + encodeURIComponent(fallbackUrl) + ';end';
        window.location.href = intentUrl;
    } else {
        // iOS: prova deep link, fallback dopo timeout
        var didLeave = false;
        function onBlur() { didLeave = true; window.removeEventListener('blur', onBlur); }
        window.addEventListener('blur', onBlur);

        window.location.href = 'linkedin://' + deepLinkPath;

        setTimeout(function () {
            window.removeEventListener('blur', onBlur);
            if (!didLeave && !document.hidden) {
                window.open(fallbackUrl, '_blank', 'noopener,noreferrer');
            }
        }, 1500);
    }
}

// ============================================================================
// 5. OAUTH 2.0 + POSTS API (ufficiale, server-side)
//    /api/linkedin/share/{newsId} → OAuth → Posts API
//    ✅ Desktop | ✅ Mobile browser | ✅ Mobile app
// ============================================================================
function shareOAuth(newsId) {
    window.location.href = '/api/linkedin/share/' + newsId;
}
