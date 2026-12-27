mergeInto(LibraryManager.library, {
    ValleyOpening: function() {
        var canvas = Module['canvas'];
        return canvas['valleyOpening'] == null ? -1 : canvas['valleyOpening'];
    },
    ValleyArtUrl: function(key) {
        var urls = Module['canvas']['valleyArt'];
        var url = urls && urls[UTF8ToString(key)];
        if (!url) return 0;
        var path = new URL(url, document.baseURI).href;
        var size = lengthBytesUTF8(path) + 1;
        var ptr = _malloc(size);
        stringToUTF8(path, ptr, size);
        return ptr;
    },
    ValleyInset: function(side) {
        var insets = Module['canvas']['valleyInsets'];
        return insets ? insets[side] : 0;
    }
});
