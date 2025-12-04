using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Dashboards;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Models.Membership;
using Umbraco.Cms.Core.Services;

namespace Training_Umbraco.Composers
{
    public class DashboardComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Dashboards().Add<TeamMemberDashboard>();
        }
    }

    public class TeamMemberDashboard : IDashboard
    {
        public string Alias => "teamMemberDashboard";
        public string[] Sections => new[] { "content" };
        public string View => "/App_Plugins/TeamMemberDashboard/team-dashboard.html";
        public IAccessRule[] AccessRules => Array.Empty<IAccessRule>();
    }
}

    
