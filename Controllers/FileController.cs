using Backend.Interfaces;
using Backend.Modules;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MimeMapping;
using System.IO;

namespace Backend.Controllers
{
    [Route("/api/file")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly string _connectionString;

        public FileController(IApplicationConfiguration appConfig)
        {
            _connectionString = appConfig.connectionString;
        }

        [HttpGet("allowed/topics")]
        public async Task<IActionResult> GetTopics()
        {
            return Ok(PredefinedInterests.InterestMap.Keys);
        }
        [HttpPost("upload/photo/profile")]
        public async Task<IActionResult> PostPicture([FromForm] IFormFile file)
        {
            //if (type != "profile" && type != "generic")
            //    return BadRequest(new { error = "Invalid picture type" });

            var mimeType = MimeMapping.MimeUtility.GetMimeMapping(file.FileName);
            if (mimeType != "image/jpeg" && mimeType != "image/png")
                return BadRequest(new { error = "Only .jpg, .jpeg, .png file formats are supported." });

            string fileExtension = Path.GetExtension(file.FileName);
            string stringGuid = Guid.NewGuid().ToString();

            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "files", stringGuid + fileExtension);
            using (var stream = new FileStream(savePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return Ok(new { fileName = stringGuid + fileExtension });
        }

        [HttpPost("/upload/video"), RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> PostVideo([FromForm] IFormFile file)
        {
            var mimeType = MimeMapping.MimeUtility.GetMimeMapping(file.FileName);
            if (mimeType != "video/mp4")
                return BadRequest(new { error = "Only .mp4 file format is supported." });

            string fileExtension = Path.GetExtension(file.FileName);
            string stringGuid = Guid.NewGuid().ToString();

            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "files", stringGuid + fileExtension);
            using (var stream = new FileStream(savePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return Ok(new { fileName = stringGuid + fileExtension });
        }

        [HttpPost("upload/pdf"), RequestSizeLimit(10_000_000)]
        public async Task<IActionResult> PostPdf([FromForm] IFormFile file)
        {
            var mimeType = MimeMapping.MimeUtility.GetMimeMapping(file.FileName);
            if (mimeType != "application/pdf")
                return BadRequest(new { error = "You can only upload .pdf files." });

            string fileExtension = Path.GetExtension(file.FileName);
            string stringGuid = Guid.NewGuid().ToString();

            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "files", stringGuid + fileExtension);
            using (var stream = new FileStream(savePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return Ok(new { fileName = stringGuid + fileExtension });
        }

        [HttpGet("download/{fileName}")]
        public async Task<IActionResult> FetchFile(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { error = "File not found." });

            var mimeType = MimeMapping.MimeUtility.GetMimeMapping(filePath);

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                await stream.CopyToAsync(memory);

            memory.Position = 0;
            return File(memory, mimeType, fileName);
        }
    }
}
