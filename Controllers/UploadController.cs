using Microsoft.AspNetCore.Mvc;
using BookingApp.Shared;
using System.IO;

[ApiController]
[Route("api/upload")]
public class BusinessImageController : ControllerBase
{
    private readonly SftpService _sftpService;

    public BusinessImageController(SftpService sftpService)
    {
        _sftpService = sftpService;
    }

    [HttpPost("create-folders/{businessId}")]
    public IActionResult CreateBusinessFolders(Guid businessId)
    {
        _sftpService.CreateBusinessFolders(businessId);
        return Ok();
    }

    [HttpPost("upload/{businessId}/{folder}")]
    public async Task<IActionResult> UploadImage(Guid businessId, string folder)
    {
        var file = Request.Form.Files.FirstOrDefault();
        if (file == null) return BadRequest("No file uploaded.");

        using var stream = file.OpenReadStream();
        _sftpService.UploadImage(businessId, stream, file.FileName, folder);

        return Ok(new { file.FileName });
    }
}
