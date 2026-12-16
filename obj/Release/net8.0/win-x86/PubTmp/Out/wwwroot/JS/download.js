export async function baixarArquivo(nomeArquivo, referencia) {

    const arrayBuffer = await referencia.arrayBuffer();

    const blob = new Blob(
        [arrayBuffer],
        {
            type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        }
    );

    const url = URL.createObjectURL(blob);

    const link = document.createElement("a");

    link.href = url;
    link.download = nomeArquivo;

    document.body.appendChild(link);

    link.click();

    link.remove();

    URL.revokeObjectURL(url);
}