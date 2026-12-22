// Download di un file generato dalla libreria, per esempio un'esportazione CSV. Il file è un Blob creato nel browser:
// il collegamento temporaneo viene rimosso subito, e l'URL dell'oggetto è revocato dopo il clic.
export function save(fileName, bytes, mimeType) {
    const blob = new Blob([bytes], { type: mimeType });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
}
