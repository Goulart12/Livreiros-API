using System.Text.RegularExpressions;
using Azure.Storage.Blobs;

namespace Livreiros.Services;

public class FileService : IFileService
{
    public readonly IConfiguration _configuration;

    public FileService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string UploadBase64Image(string base64Image)
    {
        var blobConnection = _configuration["BlobConnection"];
        
        // Gera um nome randomico para imagem
        var fileName = Guid.NewGuid().ToString() + ".jpg";
    
        // Limpa o hash enviado
        var data = new Regex(@"^data:image\/[a-z]+;base64,").Replace(base64Image, ""); 
    
        // Gera um array de Bytes
        byte[] imageBytes = Convert.FromBase64String(data);
    
        // Define o BLOB no qual a imagem será armazenada
        var blobClient = new BlobClient(blobConnection, "imagens", fileName);

        // Envia a imagem
        using(var stream = new MemoryStream(imageBytes)) {
            blobClient.Upload(stream);
        }
    
        // Retorna a URL da imagem
        return blobClient.Uri.AbsoluteUri;
    }
}