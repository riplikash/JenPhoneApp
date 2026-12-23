window.tarotBoard = {
    offset: grid => grid.scrollTop,
    scroll: (grid, offset) => { if (grid) grid.scrollTop = offset; },
    connect(root, dotnet) {
        let gesture = null;
        let suppressClick = false;

        function overTarget(x, y, move) {
            const target = document.elementFromPoint(x, y)?.closest("[data-target]");
            return target && root.contains(target) && (!move || target.dataset.target.endsWith(":0"))
                ? target : null;
        }

        root.addEventListener("pointerdown", event => {
            suppressClick = false;
            if (!event.isPrimary || event.button !== 0) return;
            const source = event.target.closest("button[data-card], button[data-move]");
            const image = event.target.closest("img");
            if (!source || source.disabled || !image) return;
            gesture = { source, image, x: event.clientX, y: event.clientY, id: event.pointerId };
        });

        root.addEventListener("pointermove", event => {
            if (!gesture || gesture.id !== event.pointerId) return;
            if (!gesture.ghost) {
                if (Math.hypot(event.clientX - gesture.x, event.clientY - gesture.y) < 8) return;
                const ghost = gesture.image.cloneNode();
                ghost.className = "tarot-ghost" + (gesture.image.classList.contains("is-reversed") ? " is-reversed" : "");
                ghost.alt = "";
                root.classList.add("is-dragging");
                root.append(ghost);
                root.setPointerCapture(event.pointerId);
                gesture.ghost = ghost;
            }
            gesture.ghost.style.left = event.clientX + "px";
            gesture.ghost.style.top = event.clientY + "px";
            gesture.target?.classList.remove("is-over");
            gesture.target = overTarget(event.clientX, event.clientY, gesture.source.dataset.move);
            gesture.target?.classList.add("is-over");
        });

        function finish(event, dropped) {
            if (!gesture || event.pointerId !== gesture.id) return;
            const { source, ghost, target } = gesture;
            gesture = null;
            if (!ghost) return;
            suppressClick = true;
            ghost.remove();
            target?.classList.remove("is-over");
            root.classList.remove("is-dragging");
            if (!dropped) return;
            if (target?.isConnected) dotnet.invokeMethodAsync("Drop",
                source.dataset.card ?? null, source.dataset.move ?? null, target.dataset.target);
        }

        root.addEventListener("pointerup", event => finish(event, true));
        root.addEventListener("pointercancel", event => finish(event, false));
        root.addEventListener("lostpointercapture", event => finish(event, false));
        root.addEventListener("dragstart", event => event.preventDefault());
        root.addEventListener("click", event => {
            if (!suppressClick || event.detail === 0) return;
            suppressClick = false;
            event.preventDefault();
            event.stopImmediatePropagation();
        }, true);
    }
};
