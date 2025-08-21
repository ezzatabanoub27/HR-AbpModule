$(function () {
    var l = abp.localization.getResource('HR_Project'); 
    var createModal = new abp.ModalManager(abp.appPath + 'Employees/CreateModal')
    var updateModal = new abp.ModalManager(abp.appPath + 'Employees/UpdateModal')
    var requestVacationModal = new abp.ModalManager(abp.appPath+'Employees/RequestVacationModal')



    var canDelete = abp.auth.isGranted('HR_Project.Employees.Delete');
    var dataTable = $('#EmployeesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(hR_Project.employees.employee.getEmployeesList),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Edit'),
                                    action: function (data) {
                                        updateModal.open({ id: data.record.id });
                                    }
                                },



                                abp.auth.isGranted('HR_Project.Employees.Delete') ? {
                                    text: l('Delete'),
                                    confirmMessage: function (data) {
                                        return l('EmployeeDeletionConfirmationMessage', data.record.name);
                                    },
                                    action: function (data) {
                                        hR_Project.employees.employee
                                            .deleteEmployee(data.record.id)
                                            .then(function () {
                                                abp.notify.info(l('SuccessfullyDeleted'));
                                                dataTable.ajax.reload();
                                            })
                                            .catch(function (error) {
                                                abp.notify.error(l('DeletionFailed') + ': ' + error.message);

                                            });
                                    }

                                } : null,
                                
                                 {
                                    text: l('Request Vacation'),
                                    action: function (data) {
                                        requestVacationModal.open({ employeeId: data.record.id });
                                    }
                                }


                            ].filter(Boolean)
                    
                    }
                },
                
                {
                    title: l('FirstName'),
                    data: "firstName"
                },
                {
                    title: l('SecondName'),
                    data: "secondName"
                },
                {
                    title: l('JobTitle'),
                    data: "job_Title"
                },
                {
                    title: l('Department'),
                    data: "department"
                },
              
                //{
                //    title: l('CreatedDate'),
                //    data: "vacationBalancesCreateDate",
                //    render: function (data) {
                //        return luxon.DateTime.fromISO(data).toLocaleString(luxon.DateTime.DATE_SHORT);
                //    }
                //},
                //{
                //    title: l('UpdatedDate'),
                //    data: "vacationBalancesUpdateDate",
                //    render: function (data) {
                //        return luxon.DateTime.fromISO(data).toLocaleString(luxon.DateTime.DATE_SHORT);
                //    }
                //}
            ]
        })
    );

    createModal.onResult(function () {
        dataTable.ajax.reload();
    });
    updateModal.onResult(function () {
        dataTable.ajax.reload();
    });

    $('#NewEmployeeButton').on("click",function (e) {
        e.preventDefault();
        createModal.open();
    });
});

