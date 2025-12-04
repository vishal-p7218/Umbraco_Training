// Dashboard Controller
angular.module("umbraco").controller("Teams.DashboardController",
    function ($scope, teamsResource, notificationsService, overlayService) {

        $scope.loading = true;
        $scope.teamMembers = [];

        // Load all team members
        function loadTeamMembers() {
            $scope.loading = true;
            teamsResource.getAll().then(function (response) {
                $scope.teamMembers = response.data;
                $scope.loading = false;
            }, function (error) {
                notificationsService.error("Error", "Failed to load team members");
                $scope.loading = false;
            });
        }

        $scope.deleteMember = function (member) {
            var overlay = {
                view: "confirm",
                title: "Delete Team Member",
                content: "Are you sure you want to delete " + member.name + "?",
                submitButtonLabel: "Delete",
                submitButtonStyle: "danger",
                submit: function () {
                    teamsResource.delete(member.id).then(function () {
                        notificationsService.success("Success", member.name + " has been deleted");
                        loadTeamMembers();
                        overlayService.close();
                    }, function (error) {
                        notificationsService.error("Error", "Failed to delete team member");
                        overlayService.close();
                    });
                },
                close: function () {
                    overlayService.close();
                }
            };
            overlayService.open(overlay);
        };

        // Initialize
        loadTeamMembers();
    });

// Create Controller
angular.module("umbraco").controller("Teams.CreateController",
    function ($scope, $location, teamsResource, notificationsService, editorService) {

        $scope.teamMember = {
            id: 0,
            name: "",
            position: "",
            image: null,
            instagram: "",
            facebook: "",
            linkedIn: "",
            twitter: ""
        };

        $scope.mediaPickerOverlay = {
            show: false
        };

        $scope.openMediaPicker = function () {
            var mediaPickerOptions = {
                multiPicker: false,
                onlyImages: true,
                submit: function (model) {
                    var selected = model.selection[0];
                    $scope.teamMember.image = {
                        id: selected.id,
                        key: selected.key,
                        url: selected.image || selected.url
                    };
                    editorService.close();
                },
                close: function () {
                    editorService.close();
                }
            };

            editorService.mediaPicker(mediaPickerOptions);
        };

        $scope.removeImage = function () {
            $scope.teamMember.image = null;
        };

        $scope.save = function () {
            if (!$scope.teamMember.name || !$scope.teamMember.position) {
                notificationsService.error("Error", "Name and Position are required fields");
                return;
            }

            teamsResource.save($scope.teamMember).then(function (response) {
                notificationsService.success("Success", "Team member created and published successfully");
                $location.path("/teams/teamsTree/edit/" + response.data.id);
            }, function (error) {
                notificationsService.error("Error", "Failed to save team member: " + (error.data.message || "Unknown error"));
            });
        };
    });

// Edit Controller
angular.module("umbraco").controller("Teams.EditController",
    function ($scope, $routeParams, $location, teamsResource, notificationsService, editorService) {

        $scope.loading = true;
        $scope.teamMember = {};

        $scope.mediaPickerOverlay = {
            show: false
        };

        // Load team member data
        if ($routeParams.id && $routeParams.id !== "-1") {
            teamsResource.getById($routeParams.id).then(function (response) {
                $scope.teamMember = response.data;
                $scope.loading = false;
            }, function (error) {
                notificationsService.error("Error", "Failed to load team member");
                $scope.loading = false;
            });
        } else {
            // Redirect to create if -1
            $location.path("/teams/teamsTree/create");
        }

        $scope.openMediaPicker = function () {
            var mediaPickerOptions = {
                multiPicker: false,
                onlyImages: true,
                submit: function (model) {
                    var selected = model.selection[0];
                    $scope.teamMember.image = {
                        id: selected.id,
                        key: selected.key,
                        url: selected.image || selected.url
                    };
                    editorService.close();
                },
                close: function () {
                    editorService.close();
                }
            };

            editorService.mediaPicker(mediaPickerOptions);
        };

        $scope.removeImage = function () {
            $scope.teamMember.image = null;
        };

        $scope.save = function () {
            if (!$scope.teamMember.name || !$scope.teamMember.position) {
                notificationsService.error("Error", "Name and Position are required fields");
                return;
            }

            teamsResource.save($scope.teamMember).then(function (response) {
                $scope.teamMember = response.data;
                notificationsService.success("Success", "Team member saved and published successfully");
            }, function (error) {
                notificationsService.error("Error", "Failed to save team member: " + (error.data.message || "Unknown error"));
            });
        };
    });