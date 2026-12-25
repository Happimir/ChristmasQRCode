window.showChristmasIntro = dialog => {
    const play = dialog.querySelector(".play");
    const skip = dialog.querySelector(".skip");
    const mute = dialog.querySelector(".mute");
    const audio = dialog.querySelector("audio");
    const lines = [...dialog.querySelectorAll(".trailer p")];
    let timer;

    function finish() {
        clearInterval(timer);
        audio.pause();
        dialog.close();
        document.querySelector(".puzzle-panel h2")?.focus({ preventScroll: true });
    }

    dialog.oncancel = finish;
    skip.onclick = finish;
    audio.onerror = () => mute.hidden = true;
    mute.hidden = !!audio.error;
    mute.onclick = () => {
        audio.muted = !audio.muted;
        mute.textContent = audio.muted ? "Unmute" : "Mute";
    };

    play.onclick = () => {
        play.disabled = true;
        dialog.classList.add("opening");
        skip.focus();
        let lastTime = 0;
        let lastProgress = performance.now();
        let fallbackStart;
        function fallback() {
            if (!dialog.open || fallbackStart !== undefined)
                return;
            fallbackStart = performance.now() - lastTime * 1000;
            audio.pause();
            mute.hidden = true;
        }

        // Start playback inside the tap gesture, including on mobile Safari.
        audio.onerror = fallback;
        if (audio.error)
            fallback();
        else
            audio.play().catch(fallback);
        audio.onended = finish;
        function update() {
            const now = performance.now();
            if (audio.currentTime !== lastTime) {
                lastTime = audio.currentTime;
                lastProgress = now;
            }
            // Allow buffering without counting separate pauses against playback.
            if (now - lastProgress > 8_000)
                fallback();
            const time = fallbackStart === undefined ? lastTime : (now - fallbackStart) / 1000;
            lines.forEach((line, index) => {
                const next = lines[index + 1];
                line.hidden = time < Number(line.dataset.start) || (next && time >= Number(next.dataset.start));
            });
            if (time >= 15.5 && fallbackStart !== undefined)
                finish();
        }
        timer = setInterval(update, 100);
        update();
    };
    dialog.showModal();
};
