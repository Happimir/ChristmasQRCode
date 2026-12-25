(() => {
    const key = "christmasqr:gilmore:v3";

    window.giftProgress = {
        read: () => window.sessionStorage.getItem(key),
        write: (value) => window.sessionStorage.setItem(key, value)
    };
})();
