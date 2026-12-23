window.tarotBoard = {
    offset: grid => grid.scrollTop,
    scroll: (grid, offset) => { if (grid) grid.scrollTop = offset; },
    resetPage: root => { root.closest(".workshop").scrollTop = 0; },
    connect(root, dotnet) {
        let gesture = null;
        let lastTap = null;
        let suppressClick = false;

        function destinationAt(x, y, source) {
            const hit = document.elementFromPoint(x, y);
            const deck = hit?.closest("[data-target='deck']");
            if (deck && root.contains(deck) && source.dataset.move)
                return { id: "deck", element: deck, x: 0, y: 0 };

            const board = root.querySelector(".tarot-board");
            if (!board) return null;
            const bounds = board.getBoundingClientRect();
            const px = (x - bounds.left - board.clientLeft) / board.clientWidth;
            const py = (y - bounds.top - board.clientTop) / board.clientHeight;
            if (px < 0 || px > 1 || py < 0 || py > 1) return null;

            const card = hit?.closest("[data-card-node]");
            let nearest = null;
            let closestDistance = Infinity;
            for (const zone of board.querySelectorAll("[data-node]")) {
                if (card?.dataset.cardNode === zone.dataset.node) {
                    nearest = zone;
                    break;
                }
                const area = zone.getBoundingClientRect();
                const distance = Math.hypot((x - area.left) / area.width - .5, (y - area.top) / area.height - .5);
                if (distance <= .5 && distance < closestDistance) {
                    nearest = zone;
                    closestDistance = distance;
                }
            }
            return {
                id: nearest?.dataset.node ?? "0",
                element: nearest ?? board,
                sideways: nearest?.dataset.occupied === "true" &&
                    nearest.dataset.node !== source.dataset.cardNode,
                x: px * 100, y: py * 100
            };
        }

        function moveGhost(event) {
            const current = gesture;
            const destination = destinationAt(event.clientX, event.clientY, current.source);
            if (current.destination?.element !== destination?.element) {
                current.destination?.element.classList.remove("is-over");
                destination?.element.classList.add("is-over");
            }
            current.destination = destination;
            current.ghost.style.left = event.clientX + "px";
            current.ghost.style.top = event.clientY + "px";
            const originalTurn = current.source.classList.contains("is-sideways") ? 90 :
                current.source.dataset.cardReversed === "true" ? 180 : 0;
            current.ghost.style.rotate = (destination?.sideways ? 90 : originalTurn) + "deg";
        }

        root.addEventListener("pointerdown", event => {
            if (!event.isPrimary || event.button !== 0) return;
            suppressClick = false;
            const source = event.target.closest("button[data-card-info]");
            if (!source || source.disabled) return;
            const current = {
                source, x: event.clientX, y: event.clientY, pointerId: event.pointerId,
                tray: source.closest(".tarot-picker-cards"),
                canDrag: Boolean(source.dataset.card || source.dataset.move)
            };
            gesture = current;
            current.holdTimer = setTimeout(() => {
                if (gesture !== current || !source.isConnected) return;
                current.held = true;
                suppressClick = true;
                lastTap = null;
                void dotnet.invokeMethodAsync("HoldCard", source.dataset.cardInfo);
            }, 480);
            if (!current.tray) source.setPointerCapture(event.pointerId);
        });

        root.addEventListener("pointermove", event => {
            if (!gesture || gesture.pointerId !== event.pointerId || gesture.held) return;
            if (!gesture.ghost) {
                const dx = Math.abs(event.clientX - gesture.x);
                const dy = Math.abs(event.clientY - gesture.y);
                if (Math.hypot(dx, dy) < 8) return;
                clearTimeout(gesture.holdTimer);
                if (!gesture.canDrag) return;
                if (gesture.tray && event.pointerType === "touch") {
                    const verticalTray = matchMedia("(min-width: 660px)").matches;
                    if (verticalTray ? dy >= dx : dx >= dy) return;
                }
                const image = gesture.source.querySelector("img");
                if (!image) return;
                const ghost = image.cloneNode();
                ghost.className = "tarot-ghost";
                ghost.alt = "";
                const board = root.querySelector(".tarot-board");
                ghost.style.width = (board ? board.clientWidth * .135 : image.getBoundingClientRect().width) + "px";
                gesture.source.setPointerCapture(event.pointerId);
                gesture.source.classList.add("is-picked-up");
                root.classList.add("is-dragging");
                document.body.append(ghost);
                gesture.ghost = ghost;
                lastTap = null;
            }
            moveGhost(event);
        });

        function finish(event, released) {
            if (!gesture || event.pointerId !== gesture.pointerId) return;
            const current = gesture;
            gesture = null;
            clearTimeout(current.holdTimer);
            if (current.ghost) {
                const destination = released && destinationAt(event.clientX, event.clientY, current.source);
                suppressClick = true;
                current.ghost.remove();
                current.source.classList.remove("is-picked-up");
                current.destination?.element.classList.remove("is-over");
                root.classList.remove("is-dragging");
                if (destination) void dotnet.invokeMethodAsync("Drop", current.source.dataset.card ?? null,
                    current.source.dataset.move ?? null, destination.id, destination.x, destination.y);
                return;
            }
            if (!released || current.held || !current.source.dataset.move) return;
            const now = performance.now();
            const id = current.source.dataset.cardInfo;
            if (lastTap?.id === id && now - lastTap.time < 330) {
                suppressClick = true;
                lastTap = null;
                void dotnet.invokeMethodAsync("DoubleTapCard", Number(current.source.dataset.cardNode), id);
            } else {
                lastTap = { id, time: now };
            }
        }

        root.addEventListener("pointerup", event => finish(event, true));
        root.addEventListener("pointercancel", event => finish(event, false));
        root.addEventListener("lostpointercapture", event => finish(event, false));
        root.addEventListener("dragstart", event => event.preventDefault());
        root.addEventListener("contextmenu", event => {
            if (event.target.closest("[data-card-info]")) event.preventDefault();
        });
        root.addEventListener("click", event => {
            if (!suppressClick || event.detail === 0) return;
            suppressClick = false;
            event.preventDefault();
            event.stopImmediatePropagation();
        }, true);
    }
};
