using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Actions;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Trees;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Trees;
using Umbraco.Cms.Web.BackOffice.Trees;
using Umbraco.Cms.Web.Common.Attributes;

namespace Training_Umbraco.Controllers
{
    [Tree("teams", "teamsTree", TreeTitle = "Teams", TreeGroup = "teamsGroup", SortOrder = 1)]
    [PluginController("Teams")]
    public class TeamsTreeController : TreeController
    {
        private readonly IContentService _contentService;
        private readonly IMenuItemCollectionFactory _menuItemCollectionFactory;

        public TeamsTreeController(
            ILocalizedTextService localizedTextService,
            UmbracoApiControllerTypeCollection umbracoApiControllerTypeCollection,
            IEventAggregator eventAggregator,
            IContentService contentService,
            IMenuItemCollectionFactory menuItemCollectionFactory)
            : base(localizedTextService, umbracoApiControllerTypeCollection, eventAggregator)
        {
            _contentService = contentService;
            _menuItemCollectionFactory = menuItemCollectionFactory;
        }

        protected override ActionResult<TreeNodeCollection> GetTreeNodes(string id, FormCollection queryStrings)
        {
            var nodes = new TreeNodeCollection();

            if (id == Constants.System.RootString)
            {
                // Find Teams node under Home
                var teamsNode = FindTeamsNode();

                if (teamsNode != null)
                {
                    // Get all team members under Teams node
                    var teamMembers = _contentService.GetPagedChildren(teamsNode.Id, 0, 1000, out long totalRecords)
                        .Where(x => x.ContentType.Alias == "teamMember");

                    foreach (var member in teamMembers)
                    {
                        var node = CreateTreeNode(
                            member.Id.ToString(),
                            id,
                            queryStrings,
                            member.Name,
                            "icon-user",
                            false,
                            $"/teams/teams/backoffice/teamsTree/edit/{member.Id}");

                        nodes.Add(node);
                    }
                }
            }

            return nodes;
        }

        protected override ActionResult<MenuItemCollection> GetMenuForNode(string id, FormCollection queryStrings)
        {
            var menu = _menuItemCollectionFactory.Create();

            if (id == Constants.System.RootString)
            {
                // Create menu item
                var createItem = menu.Items.Add<ActionNew>(LocalizedTextService, hasSeparator: false, opensDialog: true);
                createItem.Name = "Create Team Member";
                createItem.Icon = "icon-add";

                menu.Items.Add(new RefreshNode(LocalizedTextService, true));
            }
            else
            {
                // Edit and Delete for individual nodes
                menu.Items.Add<ActionDelete>(LocalizedTextService, hasSeparator: false, opensDialog: true);
                menu.Items.Add(new RefreshNode(LocalizedTextService, true));
            }

            return menu;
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
    }
}