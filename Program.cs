
using Microsoft.SemanticKernel.Embeddings;
using OllamaSharp;



var ollamaClient= new OllamaApiClient(
    uriString:"http://localhost:1434",
     defaultModel:"mxbai-embed-large");


var embeddingsServices = ollamaClient.AsTextEmbeddingGenerationService();
var embeddings = await embeddingsServices.GenerateEmbeddingsAsync(
    [
    "exemplo de texto 01",
    "exemplo de texto 02"
    ]
);

foreach(var item in embeddings)
{
    Console.Write(item);
}
