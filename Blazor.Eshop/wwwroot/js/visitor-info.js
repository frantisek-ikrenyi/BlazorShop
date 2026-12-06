export function readVisitorInfo(lang,shop,address,referrer) {
    return {
        userAgent: navigator.userAgent,
        platform: navigator.userAgentData?.platform ?? null,
        javascript: true,
        screenWidth: window.screen.width,
        screenHeight: window.screen.height,
        screenColor: window.screen.colorDepth,
        langCode: lang,
        shopId: shop,
        ipv4Address: address,
        externalReferrer: referrer
    };
}

export function readExternalReferrer() {
    if (!document.referrer) {
        return null;
    }

    const referrer = new URL(document.referrer);

    if (referrer.origin === window.location.origin ||
        (referrer.protocol !== "http:" && referrer.protocol !== "https:")) {
        return null;
    }

    // Keep the source site and omit the path and query string.
    return referrer.origin;
}


