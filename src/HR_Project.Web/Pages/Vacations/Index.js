$(function () {
    var l = abp.localization.getResource('HR_Project');

    var dataTable = $('#VacationsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: {
                url: '/api/app/employee-vacation/vacation-rquests',
                type: 'GET',
                dataSrc: ''
            },
            columnDefs: [
                {
                    targets: 0,
                    orderable: false,
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('Approve'),
                                visible: data => data.vacationStatus === 1,
                                action: function (data) {
                                    // Date validation before approval
                                    var startDate = luxon.DateTime.fromISO(data.record.vacationStart);
                                    var endDate = luxon.DateTime.fromISO(data.record.vacationEnd);

                                    if (!startDate.isValid || !endDate.isValid || startDate.year <= 1 || endDate.year <= 1) {
                                        abp.notify.error(l('Invalid vacation dates'));
                                        return;
                                    }

                                    if (startDate > endDate) {
                                        abp.notify.error(l('Vacation start date cannot be after end date.'));
                                        return;
                                    }

                                    abp.message.confirm(l('AreYouSureToApprove'), function (confirmed) {
                                        if (confirmed) {
                                            $.ajax({
                                                url: `/api/app/employee-vacation/approve-vacation-request?employeeId=${data.record.employeeId}&vacationId=${data.record.vacationId}`,
                                                method: 'POST'
                                            }).done(function () {
                                                abp.notify.success(l('SuccessfullyApproved'));
                                                dataTable.ajax.reload();
                                            }).fail(function (xhr) {
                                                abp.notify.error(l('ErrorApprovingVacation') + ': ' + xhr.responseText);
                                            });
                                        }
                                    });
                                }
                            },
                            {
                                text: l('Reject'),
                                visible: data => data.vacationStatus === 1,
                                action: function (data) {
                                    abp.message.confirm(l('AreYouSureToReject'), function (confirmed) {
                                        if (confirmed) {
                                            $.ajax({
                                                url: `/api/app/employee-vacation/reject-vacation-request?employeeId=${data.record.employeeId}&vacationId=${data.record.vacationId}`,
                                                method: 'POST'
                                            }).done(function () {
                                                abp.notify.success(l('SuccessfullyRejected'));
                                                dataTable.ajax.reload();
                                            }).fail(function (xhr) {
                                                abp.notify.error(l('ErrorRejectingVacation') + ': ' + xhr.responseText);
                                            });
                                        }
                                    });
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 1,
                    orderable: true,
                    title: l('FirstName'),
                    data: 'employeefirstName'
                },
                {
                    targets: 2,
                    orderable: true,
                    title: l('SecondName'),
                    data: 'employeesecondName'
                },
                {
                    targets: 3,
                    orderable: true,
                    title: l('JobTitle'),
                    data: 'employeeJob_Title'
                },
                {
                    targets: 4,
                    orderable: true,
                    title: l('Department'),
                    data: 'employeeDepartment'
                },
                {
                    targets: 5,
                    orderable: true,
                    title: l('Vacation Start'),
                    data: 'vacationStart',
                    render: function (data) {
                        return data ? luxon.DateTime.fromISO(data).toLocaleString(luxon.DateTime.DATE_SHORT) : '';
                    }
                },
                {
                    targets: 6,
                    orderable: true,
                    title: l('Vacation End'),
                    data: 'vacationEnd',
                    render: function (data) {
                        return data ? luxon.DateTime.fromISO(data).toLocaleString(luxon.DateTime.DATE_SHORT) : '';
                    }
                },
                {
                    targets: 7,
                    orderable: true,
                    title: l('Duration'),
                    data: 'vacationDuration',
                    render: function (data) {
                        return data + ' ' + l('Days');
                    }
                },
                {
                    targets: 8,
                    orderable: true,
                    title: l('Status'),
                    data: 'vacationStatus',
                    render: function (data) {
                        var statusMap = {
                            1: '<span class="badge bg-warning">' + l('Pending') + '</span>',
                            2: '<span class="badge bg-success">' + l('Approved') + '</span>',
                            3: '<span class="badge bg-danger">' + l('Rejected') + '</span>',
                            4: '<span class="badge bg-secondary">' + l('Cancelled') + '</span>'
                        };
                        return statusMap[data] || '<span class="badge bg-secondary">' + l('pending...') + '</span>';
                    }
                },
                {
                    targets: 9,
                    orderable: true,
                    title: l('Type'),
                    data: 'vacationType',
                    render: function (data) {
                        var typeMap = {
                            1: l('Annual'),
                            2: l('Sick'),
                        };
                        return typeMap[data] || l('Other');
                    }
                }
            ],
            error: function (xhr, error, thrown) {
                abp.notify.error(l('ErrorLoadingData'));
                console.error('Error loading data:', xhr, error, thrown);
            }
        })
    );

    $('#RefreshButton').on("click", function (e) {
        e.preventDefault();
        dataTable.ajax.reload();
    });
});
