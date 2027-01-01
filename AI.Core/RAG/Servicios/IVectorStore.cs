using Microsoft.AspNetCore.Components.Forms;

namespace AI.Core.RAG.Servicios
{
    public interface IVectorStore
    {
        Task SubirArchivos(List<IBrowserFile> archivos, CancellationToken cancellationToken = default);
    }
}
