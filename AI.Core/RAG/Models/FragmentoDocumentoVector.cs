using Microsoft.Extensions.VectorData;

namespace AI.Core.RAG.Models
{
    public class FragmentoDocumentoVector
    {
        [VectorStoreKey]
        public Guid Id { get; set; }

        [VectorStoreData(IsIndexed = true)]
        public string TituloDocumento { get; set; } = string.Empty;

        [VectorStoreData(IsFullTextIndexed = true)]
        public string Texto { get; set; } = string.Empty;

        [VectorStoreVector(dimensions:1536, DistanceFunction = DistanceFunction.CosineSimilarity)]
        public ReadOnlyMemory<float> Embedding { get; set; }

    }
}
