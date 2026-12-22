// Sceglie il tema prima del primo disegno, quando Blazor non è ancora partito. Script classico e bloccante,
// caricato in testa alla pagina. L'attributo è tolto dalla libreria quando la pagina è interattiva.
(function () {
    const { mode, default: fallback } = document.currentScript.dataset;
    const known = ['system', 'light', 'dark'];
    let chosen = mode;

    if (!chosen) {
        let saved = null;

        try {
            saved = window.localStorage.getItem('angelo-ui.theme');
        } catch {
            // Archiviazione negata dal browser: vale il tema predefinito
        }

        // Il valore salvato è un input non fidato: si accettano solo quelli noti
        chosen = known.includes(saved) ? saved : fallback;
    }

    const dark = chosen === 'dark'
        || (chosen === 'system' && window.matchMedia('(prefers-color-scheme: dark)').matches);

    document.documentElement.setAttribute('data-ui-theme', dark ? 'dark' : 'light');
})();
