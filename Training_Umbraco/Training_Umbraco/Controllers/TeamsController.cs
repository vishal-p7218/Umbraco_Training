using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.BackOffice.Controllers;
using Umbraco.Cms.Web.Common.Attributes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core;
using System.Text.Json;

namespace Training_Umbraco.Controllers
{
    [PluginController("Teams")]
    public class TeamsController : UmbracoAuthorizedApiController
    {
        private readonly IContentService _contentService;
        private readonly IContentTypeService _contentTypeService;
        private readonly IMediaService _mediaService;

        public TeamsController(
            IContentService contentService,
            IContentTypeService contentTypeService,
            IMediaService mediaService)
        {
            _contentService = contentService;
            _contentTypeService = contentTypeService;
            _mediaService = mediaService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                // Find the Teams node under Home
                var teamsNode = FindTeamsNode();
                if (teamsNode == null)
                {
                    return Ok(new List<TeamMemberDto>());
                }

                var teamMembers = _contentService.GetPagedChildren(teamsNode.Id, 0, 1000, out long totalRecords)
                    .Where(x => x.ContentType.Alias == "teamMember")
                    .Select(x => MapToDto(x))
                    .ToList();

                return Ok(teamMembers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetById(int id)
        {
            try
            {
                var content = _contentService.GetById(id);
                if (content == null)
                    return NotFound();

                var dto = MapToDto(content);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Save([FromBody] TeamMemberDto dto)
        {
            try
            {
                IContent content;

                // Find the Teams node
                var teamsNode = FindTeamsNode();
                if (teamsNode == null)
                {
                    return BadRequest(new { message = "Teams node not found. Please create a Teams node under Home first." });
                }

                if (dto.Id > 0)
                {
                    content = _contentService.GetById(dto.Id);
                    if (content == null)
                        return NotFound();
                }
                else
                {
                    // Create new content under Teams node
                    var contentType = _contentTypeService.Get("teamMember");
                    if (contentType == null)
                    {
                        return BadRequest(new { message = "TeamMember content type not found." });
                    }

                    content = _contentService.Create(dto.Name, teamsNode.Id, "teamMember");
                }

                // Set properties - using correct property aliases from your model
                content.SetValue("memberName", dto.Name);
                content.SetValue("position", dto.Position);

                // Handle image
                if (dto.Image != null && dto.Image.Id > 0)
                {
                    var mediaUdi = Udi.Create(Constants.UdiEntityType.Media, dto.Image.Key);
                    content.SetValue("photo", mediaUdi.ToString());
                }

                // Handle social media links as Multi URL Picker format
                content.SetValue("instagram", CreateMultiUrlPickerJson(dto.Instagram));
                content.SetValue("facebook", CreateMultiUrlPickerJson(dto.Facebook));
                content.SetValue("linkedIn", CreateMultiUrlPickerJson(dto.LinkedIn));
                content.SetValue("twitter", CreateMultiUrlPickerJson(dto.Twitter));

                // Save and publish
                var result = _contentService.SaveAndPublish(content);

                if (!result.Success)
                {
                    return BadRequest(new { message = "Failed to save and publish team member" });
                }

                var savedDto = MapToDto(content);
                return Ok(savedDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            try
            {
                var content = _contentService.GetById(id);
                if (content == null)
                    return NotFound();

                _contentService.Delete(content);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private IContent FindTeamsNode()
        {
            // Get Home node (assuming it's at root)
            var homeNodes = _contentService.GetRootContent().Where(x => x.ContentType.Alias == "home");

            foreach (var home in homeNodes)
            {
                var children = _contentService.GetPagedChildren(home.Id, 0, 100, out long total);
                var teamsNode = children.FirstOrDefault(x => x.ContentType.Alias == "teams");
                if (teamsNode != null)
                {
                    return teamsNode;
                }
            }

            return null;
        }

        private string CreateMultiUrlPickerJson(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return "[]";

            var link = new[]
            {
                new
                {
                    name = url,
                    url = url,
                    target = "_blank",
                    type = "external"
                }
            };

            return JsonSerializer.Serialize(link);
        }

        private TeamMemberDto MapToDto(IContent content)
        {
            var dto = new TeamMemberDto
            {
                Id = content.Id,
                Name = content.GetValue<string>("memberName") ?? string.Empty,
                Position = content.GetValue<string>("position") ?? string.Empty,
                Instagram = ExtractUrlFromMultiUrlPicker(content.GetValue<string>("instagram")),
                Facebook = ExtractUrlFromMultiUrlPicker(content.GetValue<string>("facebook")),
                LinkedIn = ExtractUrlFromMultiUrlPicker(content.GetValue<string>("linkedIn")),
                Twitter = ExtractUrlFromMultiUrlPicker(content.GetValue<string>("twitter"))
            };

            // Handle image
            var photoValue = content.GetValue<string>("photo");
            if (!string.IsNullOrEmpty(photoValue))
            {
                GuidUdi imageUdi = null;

                if (photoValue.StartsWith("umb://media/"))
                {
                    imageUdi = Udi.Create(Constants.UdiEntityType.Media, photoValue) as GuidUdi;
                }

                if (imageUdi != null)
                {
                    var media = _mediaService.GetById(imageUdi.Guid);
                    if (media != null)
                    {
                        dto.Image = new MediaDto
                        {
                            Id = media.Id,
                            Key = media.Key,
                            Url = media.GetValue<string>("umbracoFile") ?? string.Empty
                        };
                    }
                }
            }

            return dto;
        }

        private string ExtractUrlFromMultiUrlPicker(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "[]")
                return string.Empty;

            try
            {
                var links = JsonSerializer.Deserialize<List<MultiUrlPickerLink>>(json);
                return links?.FirstOrDefault()?.Url ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    public class TeamMemberDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public MediaDto Image { get; set; }
        public string Instagram { get; set; }
        public string Facebook { get; set; }
        public string LinkedIn { get; set; }
        public string Twitter { get; set; }
    }

    public class MediaDto
    {
        public int Id { get; set; }
        public Guid Key { get; set; }
        public string Url { get; set; }
    }

    public class MultiUrlPickerLink
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Target { get; set; }
        public string Type { get; set; }
    }
}