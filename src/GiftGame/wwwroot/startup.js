(() => {
    const showStartupFailure = () => {
        const status = document.getElementById("startup-status");
        const retry = document.getElementById("startup-retry");
        if (status && retry) {
            status.textContent = "The game could not load. Try reloading the page.";
            retry.hidden = false;
        }
    };

    try {
        Blazor.start().catch(showStartupFailure);
    } catch {
        showStartupFailure();
    }
})();
