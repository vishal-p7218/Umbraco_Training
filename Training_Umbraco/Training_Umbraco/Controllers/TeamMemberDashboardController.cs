using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Web.BackOffice.Controllers;
using Umbraco.Cms.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace Training_Umbraco.Controllers
{
    public class TeamMemberDashboardController : UmbracoAuthorizedApiController
    {
        private readonly IContentService _contentService;
        private readonly IMediaService _mediaService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public TeamMemberDashboardController(
            IContentService contentService,
            IMediaService mediaService,
            IWebHostEnvironment webHostEnvironment)
        {
            _contentService = contentService;
            _mediaService = mediaService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPost]
        public IActionResult AddTeamMember([FromForm] TeamMemberModel model)
        {
            try
            {
                // Find the Teams node
                var teamsNode = _contentService.GetRootContent()
                    .FirstOrDefault(x => x.Name == "Teams");

                if (teamsNode == null)
                {
                    return NotFound(new { message = "Teams node not found" });
                }

                // Handle image upload if provided
                string mediaUdi = null;
                if (model.Image != null && model.Image.Length > 0)
                {
                    // Get or create media root folder
                    var mediaRoot = _mediaService.GetRootMedia().FirstOrDefault();
                    var parentId = mediaRoot?.Id ?? -1;

                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}_{model.Image.FileName}";

                    var media = _mediaService.CreateMedia(
                        Path.GetFileNameWithoutExtension(model.Image.FileName),
                        parentId,
                        Constants.Conventions.MediaTypes.Image
                    );

                    // Save file to wwwroot/media
                    var mediaPath = Path.Combine(_webHostEnvironment.WebRootPath, "media", fileName);
                    var mediaDirectory = Path.GetDirectoryName(mediaPath);

                    if (!Directory.Exists(mediaDirectory))
                    {
                        Directory.CreateDirectory(mediaDirectory);
                    }

                    using (var fileStream = new FileStream(mediaPath, FileMode.Create))
                    {
                        model.Image.CopyTo(fileStream);
                    }

                    // Set the media file path
                    var relativePath = $"/media/{fileName}";
                    media.SetValue(Constants.Conventions.Media.File, relativePath);

                    var saveResult = _mediaService.Save(media);

                    if (saveResult.Success)
                    {
                        mediaUdi = media.GetUdi().ToString();
                    }
                }

                // Create new team member content
                var teamMember = _contentService.Create(
                    model.Name,
                    teamsNode.Id,
                    "teamMember" // Your document type alias
                );

                // Set properties
                teamMember.SetValue("name", model.Name);
                teamMember.SetValue("position", model.Position);

                if (!string.IsNullOrEmpty(mediaUdi))
                {
                    teamMember.SetValue("image", mediaUdi);
                }

                teamMember.SetValue("facebook", model.Facebook ?? string.Empty);
                teamMember.SetValue("twitter", model.Twitter ?? string.Empty);
                teamMember.SetValue("linkedin", model.LinkedIn ?? string.Empty);
                teamMember.SetValue("instagram", model.Instagram ?? string.Empty);

                // Save and publish
                var result = _contentService.SaveAndPublish(teamMember);

                if (result.Success)
                {
                    return Ok(new
                    {
                        message = "Team member added successfully",
                        id = teamMember.Id
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        message = "Failed to publish team member",
                        errors = result.EventMessages
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    public class TeamMemberModel
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public IFormFile Image { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string LinkedIn { get; set; }
        public string Instagram { get; set; }
    }
}