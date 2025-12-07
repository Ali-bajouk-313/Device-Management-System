angular.module('devicesApp', ['ui.bootstrap'])
    .controller('MainCtrl', ['$uibModal', '$http', function ($uibModal, $http) {
        var vm = this;

        vm.devices = [];
        vm.filteredDevices = [];
        vm.searchText = "";

        function loadDevices() {
            $http.get('/api/devices')
                .then(function (response) {
                    vm.devices = response.data;
                    vm.filteredDevices = angular.copy(vm.devices);
                }, function (error) {
                    alert('Error loading devices: ' + error.statusText);
                });
        }

        vm.isDuplicateName = function (name, excludeId) {
            name = name.trim().toLowerCase();
            return vm.devices.some(function (d) {
                return d.Name.toLowerCase() === name && d.Id !== excludeId;
            });
        };

        vm.search = function () {
            if (!vm.searchText) {
                vm.filteredDevices = angular.copy(vm.devices);
                return;
            }
            var search = vm.searchText.toLowerCase();
            vm.filteredDevices = vm.devices.filter(function (d) {
                return d.Name.toLowerCase().includes(search);
            });
        };

        vm.openAddModal = function () {
            var modalInstance = $uibModal.open({
                templateUrl: 'addModal.html',
                controller: ['$scope', '$uibModalInstance', function ($scope, $uibModalInstance) {
                    $scope.device = { Name: "" };

                    $scope.save = function () {
                        var newName = $scope.device.Name.trim();
                        if (!newName) {
                            alert('Please enter a device name.');
                            return;
                        }
                        if (vm.isDuplicateName(newName)) {
                            alert('Device name already exists!');
                            return;
                        }
                        $http.post('/api/devices', { Name: newName })
                            .then(function () {
                                $uibModalInstance.close();
                            }, function (error) {
                                alert('Error adding device: ' + error.statusText);
                            });
                    };

                    $scope.cancel = function () {
                        $uibModalInstance.dismiss();
                    };
                }]
            });

            modalInstance.result.then(function () {
                loadDevices();
                vm.searchText = '';
            });
        };

        vm.openEditModal = function (device) {
            var modalInstance = $uibModal.open({
                templateUrl: 'editModal.html',
                controller: ['$scope', '$uibModalInstance', function ($scope, $uibModalInstance) {
                    $scope.device = angular.copy(device);

                    $scope.update = function () {
                        var newName = $scope.device.Name.trim();
                        if (!newName) {
                            alert('Please enter a device name.');
                            return;
                        }
                        if (vm.isDuplicateName(newName, $scope.device.Id)) {
                            alert('Device name already exists!');
                            return;
                        }
                        $http.put('/api/devices/' + $scope.device.Id, { Name: newName })
                            .then(function () {
                                $uibModalInstance.close();
                            }, function (error) {
                                alert('Error updating device: ' + error.statusText);
                            });
                    };

                    $scope.cancel = function () {
                        $uibModalInstance.dismiss();
                    };
                }]
            });

            modalInstance.result.then(function () {
                loadDevices();
            });
        };

        // Initial load
        loadDevices();
    }]);
