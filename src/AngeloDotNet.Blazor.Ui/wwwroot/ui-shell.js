// Avvisa la struttura dell'applicazione quando la finestra diventa larga.
// La soglia è la stessa di Layout/UiAppShell.razor.css
const watchers = new Map();
let lastWatcherId = 0;

export function watchWide(listener) {
    const query = window.matchMedia('(min-width: 960px)');
    const handler = event => {
        if (event.matches) {
            // Un rifiuto indica che il lato .NET non accetta più la chiamata: non c'è nulla da aggiornare
            listener.invokeMethodAsync('OnWideScreen').catch(() => false);
        }
    };

    query.addEventListener('change', handler);
    lastWatcherId += 1;
    watchers.set(lastWatcherId, { query, handler });

    return lastWatcherId;
}

export function unwatchWide(id) {
    const watcher = watchers.get(id);

    if (watcher) {
        watcher.query.removeEventListener('change', watcher.handler);
        watchers.delete(id);
    }
}
