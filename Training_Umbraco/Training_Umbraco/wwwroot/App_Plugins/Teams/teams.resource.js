angular.module('umbraco.resources').factory('teamsResource', function ($http) {
    return {
        getAll: function () {
            return $http.get("/umbraco/backoffice/api/Teams/GetAll");
        },
        getById: function (id) {
            return $http.get("/umbraco/backoffice/api/Teams/GetById?id=" + id);
        },
        save: function (teamMember) {
            return $http.post("/umbraco/backoffice/api/Teams/Save", teamMember);
        },
        delete: function (id) {
            return $http.delete("/umbraco/backoffice/api/Teams/Delete?id=" + id);
        }
    };
});