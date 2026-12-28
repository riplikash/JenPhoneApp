import { tracks, reaction } from "./workshop-tracks.js";

customElements.define("workshop-jen", class extends HTMLElement {
    async connectedCallback() {
        const root = "assets/workshop/";
        const response = await fetch(root + "animation-map.json");
        const map = await response.json();
        const layers = tracks(map).map(track => {
            const image = new Image();
            image.alt = "";
            image.draggable = false;
            image.src = root + track.asset;
            image.style.width = track.columns * 100 + "%";
            image.style.transform = track.rest;
            return { image, track };
        });
        await Promise.all(layers.map(layer => layer.image.decode()));
        if (!this.isConnected || this.childElementCount) return;
        let tap = 0;
        let current;
        // A short, higher-priority animation masks the blink without resetting its clock.
        this.onclick = () => {
            current?.cancel();
            current = layers[1].image.animate(reaction(map, tap++), 1450);
        };
        this.onkeydown = event => {
            if (event.key === "Enter" || event.key === " ") {
                event.preventDefault();
                if (!event.repeat) this.click();
            }
        };
        for (const { image, track } of layers) {
            this.append(image);
            image.animate(track.frames, {
                duration: track.duration, delay: track.delay,
                easing: "linear", iterations: Infinity
            });
        }
    }
});
