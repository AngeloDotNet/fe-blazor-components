// Preferenza di tema in localStorage. L'accesso può essere negato dal browser (per esempio
// con l'archiviazione disattivata): in quel caso la preferenza vale solo per la sessione.
const key = 'angelo-ui.theme';

export function read() {
    try {
        return window.localStorage.getItem(key);
    } catch {
        return null;
    }
}

export function write(value) {
    try {
        window.localStorage.setItem(key, value);
        return true;
    } catch {
        return false;
    }
}

const watchers = new Map();
let lastWatcherId = 0;

// Iscrizione e lettura avvengono nella stessa chiamata: un cambio precedente è nel valore
// restituito, uno successivo viene notificato. Non resta un intervallo in cui andare perso.
export function watchDevice(listener) {
    const query = window.matchMedia('(prefers-color-scheme: dark)');
    const handler = event => {
        // Un rifiuto indica che il lato .NET non accetta più la chiamata: non c'è nulla da aggiornare.
        // Se invece il collegamento col server è chiuso (pagina in uscita), l'errore lo segnala
        // Blazor come non gestito e da qui non si può intercettare
        listener.invokeMethodAsync('OnDeviceThemeChanged', event.matches).catch(() => false);
    };

    query.addEventListener('change', handler);
    lastWatcherId += 1;
    watchers.set(lastWatcherId, { query, handler });

    return { id: lastWatcherId, isDark: query.matches };
}

export function unwatchDevice(id) {
    const watcher = watchers.get(id);

    if (watcher) {
        watcher.query.removeEventListener('change', watcher.handler);
        watchers.delete(id);
    }
}

// Da qui i colori li decide il fornitore del tema: si toglie la scelta fatta dallo script di avvio
export function releaseBoot() {
    document.documentElement.removeAttribute('data-ui-theme');
}
