using Renci.SshNet;
using Microsoft.Extensions.Configuration;

public class SftpService
{
    private readonly string host;
    private readonly string username;
    private readonly string password;
    private readonly string basePath;

    public SftpService(IConfiguration config)
    {
        host = config["Sftp:Host"];
        username = config["Sftp:Username"];
        password = config["Sftp:Password"];
        basePath = config["Sftp:BasePath"]; // e.g., /var/www/html/uploads/
    }

    public void CreateBusinessFolders(Guid businessId)
    {
        using var sftp = new SftpClient(host, username, password);
        sftp.Connect();

        var businessFolder = $"{basePath}{businessId}/";
        if (!sftp.Exists(businessFolder)) sftp.CreateDirectory(businessFolder);
        if (!sftp.Exists($"{businessFolder}Logo")) sftp.CreateDirectory($"{businessFolder}Logo");
        if (!sftp.Exists($"{businessFolder}CoverImage")) sftp.CreateDirectory($"{businessFolder}CoverImage");

        sftp.Disconnect();
    }

    public void UploadImage(Guid businessId, Stream imageStream, string fileName, string folder)
    {
        using var sftp = new SftpClient(host, username, password);
        sftp.Connect();

        var remotePath = $"{basePath}{businessId}/{folder}/{fileName}";
        sftp.UploadFile(imageStream, remotePath, true);

        sftp.Disconnect();
    }
}
