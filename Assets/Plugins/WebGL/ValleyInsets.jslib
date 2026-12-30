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
    ValleyTouchPrimary: function() {
        var canvas = Module['canvas'];
        if (!canvas.valleyTouch) {
            // A touch-enabled desktop can also report a coarse pointer.
            var tabletMac = navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1;
            var mobile = tabletMac || /Android|iPhone|iPad|iPod/i.test(navigator.userAgent);
            canvas.valleyTouch = mobile ? window.matchMedia('(pointer: coarse) and (hover: none)') : {matches:false};
        }
        return canvas.valleyTouch.matches ? 1 : 0;
    },
    ValleyInset: function(side) {
        var insets = Module['canvas']['valleyInsets'];
        return insets ? insets[side] : 0;
    }
});
