// Capacity depends on the actual available viewport, not a device model or fixed
// card count. Rows include a two-line caption and card padding.
export function sigilGridLayout(width, availableHeight) {
    const gap = 8;
    const minimumCardWidth = 116;
    const columns = Math.max(1, Math.min(8, Math.floor((width + gap) / (minimumCardWidth + gap))));
    const cardWidth = Math.max(0, (width - gap * (columns - 1)) / columns);
    const cardHeight = cardWidth + 50;
    const rows = Math.max(1, Math.min(8, Math.floor((availableHeight + gap) / (cardHeight + gap))));
    return { columns, rows, capacity: columns * rows };
}

if (typeof window !== "undefined") {
    const observers = new WeakMap();
    window.sigilLayout = {
        observe(root, dotnet) {
            const workshop = root.closest(".workshop");
            let previous;
            const update = () => {
                if (!root.isConnected) {
                    observer.disconnect();
                    return;
                }
                const style = getComputedStyle(workshop);
                const header = workshop.querySelector(".workshop-header");
                const verticalPadding = parseFloat(style.paddingTop) + parseFloat(style.paddingBottom);
                const layoutChrome = [...root.querySelectorAll(
                    ".sigil-header, .sigil-github, .sigil-toolbar, .sigil-pagination, .sigil-error")]
                    .reduce((height, element) => height + element.offsetHeight + 12, 0);
                const height = workshop.clientHeight - verticalPadding - (header?.offsetHeight ?? 0) - 12 - layoutChrome;
                const next = sigilGridLayout(root.clientWidth, height);
                const key = next.columns + ":" + next.capacity;
                if (key === previous) return;
                previous = key;
                dotnet.invokeMethodAsync("ResizeGallery", next.columns, next.capacity).catch(() => {});
            };
            const observer = new ResizeObserver(update);
            observer.observe(workshop);
            observer.observe(root);
            observers.set(root, observer);
            update();
        },
        disconnect(root) {
            observers.get(root)?.disconnect();
            observers.delete(root);
        }
    };
}
