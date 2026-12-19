mergeInto(LibraryManager.library, {
    ValleyInset: function(side) {
        var insets = Module['canvas']['valleyInsets'];
        return insets ? insets[side] : 0;
    }
});
