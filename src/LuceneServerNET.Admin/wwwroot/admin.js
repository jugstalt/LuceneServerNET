// Ctrl+S (Cmd+S) for editor pages: calls the [JSInvokable] method "OnSaveShortcut" of the registered component.
window.adminShortcuts = {
    register(dotNetRef) {
        this.unregister();
        this.handler = e => {
            if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 's') {
                e.preventDefault();
                dotNetRef.invokeMethodAsync('OnSaveShortcut');
            }
        };
        document.addEventListener('keydown', this.handler);
    },
    unregister() {
        if (this.handler) document.removeEventListener('keydown', this.handler);
        this.handler = null;
    }
};
