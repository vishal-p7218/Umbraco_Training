angular.module("umbraco").controller("TeamMemberDashboardController",
    function ($scope, $http, notificationsService) {

        $scope.model = {
            name: '',
            position: '',
            image: null,
            facebook: '',
            twitter: '',
            linkedin: '',
            instagram: ''
        };

        $scope.saving = false;
        $scope.message = '';
        $scope.messageType = '';

        // File model directive
        angular.module("umbraco").directive('fileModel', ['$parse', function ($parse) {
            return {
                restrict: 'A',
                link: function (scope, element, attrs) {
                    var model = $parse(attrs.fileModel);
                    var modelSetter = model.assign;

                    element.bind('change', function () {
                        scope.$apply(function () {
                            modelSetter(scope, element[0].files[0]);
                        });
                    });
                }
            };
        }]);

        $scope.saveTeamMember = function () {
            $scope.saving = true;
            $scope.message = '';

            var formData = new FormData();
            formData.append('Name', $scope.model.name);
            formData.append('Position', $scope.model.position);

            if ($scope.model.image) {
                formData.append('Image', $scope.model.image);
            }

            formData.append('Facebook', $scope.model.facebook || '');
            formData.append('Twitter', $scope.model.twitter || '');
            formData.append('LinkedIn', $scope.model.linkedin || '');
            formData.append('Instagram', $scope.model.instagram || '');

            $http.post('/umbraco/backoffice/api/TeamMemberDashboard/AddTeamMember', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined }
            })
                .then(function (response) {
                    $scope.saving = false;
                    notificationsService.success("Success", "Team member added successfully!");

                    // Reset form
                    $scope.model = {
                        name: '',
                        position: '',
                        image: null,
                        facebook: '',
                        twitter: '',
                        linkedin: '',
                        instagram: ''
                    };

                    // Reset file input
                    document.getElementById('imageUpload').value = '';

                    $scope.message = 'Team member added successfully!';
                    $scope.messageType = 'success';
                })
                .catch(function (error) {
                    $scope.saving = false;
                    notificationsService.error("Error", error.data.message || "Failed to add team member");

                    $scope.message = error.data.message || 'Failed to add team member';
                    $scope.messageType = 'error';
                });
        };
    }
);