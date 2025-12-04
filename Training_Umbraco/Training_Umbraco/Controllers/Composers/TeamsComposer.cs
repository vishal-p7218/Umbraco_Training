using Training_Umbraco.Controllers.Sections;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Training_Umbraco.Composers
{
    public class TeamsComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            // Grant access to the Teams section for admins
            builder.Sections().Append<TeamsSection>();
        }
    }
}