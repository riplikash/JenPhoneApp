window.sigilGrimoire = {
    async showImage(image, stream, mimeType) {
        const request = {};
        image.sigilRequest = request;
        const data = await stream.arrayBuffer();
        if (!image.isConnected || image.sigilRequest !== request) return;

        const url = URL.createObjectURL(new Blob([data], { type: mimeType }));
        try {
            image.src = url;
            await image.decode();
        } finally {
            URL.revokeObjectURL(url);
        }
    }
};
