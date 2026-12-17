using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FileStoreController : ControllerBase
    {
        private readonly IStore _store;

        public FileStoreController(IStore store)
        {
            _store = store;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _store.UploadAsync(formFile);

            if (up is null)
            {
                return StatusCode(404,new { message = up });
            }

            return StatusCode(201, new { message = up });
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var download = await _store.DownloadAsync(id) as Models.File;

            if (download is null)
            {
                return StatusCode(404, new { message = download });
            }

            return File(download.FileData!,download.ContentType!,download.FileName);

        }

    }
}
