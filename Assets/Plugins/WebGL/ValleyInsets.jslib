mergeInto(LibraryManager.library, {
    ValleyTakeMusic: function(enabled) {
        var take = Module['canvas']['valleyTakeMusic'];
        return take ? take(enabled<0 ? null : !!enabled) : (enabled ? 0 : -1);
    },
    ValleyRememberMusic: function(enabled) {
        var remember = Module['canvas']['valleyRememberMusic'];
        if (remember) remember(!!enabled);
    },
    ValleyFadeMusic: function(level) {
        var fade = Module['canvas']['valleyFadeMusic'];
        return fade ? fade(level) : 0;
    },
    ValleyNeedsGesture: function() {
        return typeof WEBAudio !== 'undefined' && WEBAudio.audioContext &&
            WEBAudio.audioContext.state === 'suspended' ? 1 : 0;
    },
    ValleyReady: function() {
        return Module['canvas']['valleyReady'] ? 1 : 0;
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
    ValleyCanvasWidth: function() {
        return Module['canvas'].clientWidth;
    },
    ValleyInset: function(side) {
        var insets = Module['canvas']['valleyInsets'];
        return insets ? insets[side] : 0;
    }
});
