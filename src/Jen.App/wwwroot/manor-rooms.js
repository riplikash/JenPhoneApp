window.manorRooms = {
    open(dialog) {
        if (!dialog.open) {
            dialog.showModal();
        }
    },
    dismissPanel() {
        const dialog = document.querySelector("dialog[open]");
        if (dialog) {
            const previous = dialog.querySelector("[data-panel-back]");
            if (previous) previous.click();
            else dialog.close();
            return true;
        }
        const workshopBack = document.querySelector("[data-workshop-back]");
        if (workshopBack) {
            workshopBack.click();
            return true;
        }
        const chats = document.querySelector('button[aria-controls="study-chats"][aria-expanded="true"]');
        if (!chats?.getClientRects().length) return false;
        chats.click();
        return true;
    },
    close(dialog) {
        dialog.close();
    }
};
