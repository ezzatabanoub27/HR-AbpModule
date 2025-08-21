$(function () {
    var l = abp.localization.getResource('HR_Project');

    var dataTable = $('#BalancesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: false,
            paging: true,
            searching: false,
            scrollX: true,
            ajax: function (data, callback, settings) {
                abp.ajax({
                    url: abp.appPath + 'api/app/employee-balance/employee-balances',
                    type: 'GET'
                }).done(function (result) {
                    callback({ data: result });
                });
            },
            columnDefs: [
                {
                    title: l('Employee'),
                    data: "employeeName"
                },
                {
                    title: l('LeaveType'),
                    data: "balanceType"
                },
                {
                    title: l('TotalDays'),
                    data: "totalDays"
                },
                //{
                //    title: l('UsedDays'),
                //    data: "usedDays"
                //},
                {
                    title: l('RemainingDays'),
                    data: "remainingDays",
                    render: function (data) {
                        var cssClass = data < 5 ? 'text-danger' : (data < 10 ? 'text-warning' : 'text-success');
                        return `<span class="fw-bold ${cssClass}">${data}</span>`;
                    }
                },
                //{
                //    title: l('Actions'),
                //    rowAction: {
                //        items: [
                //            {
                //                text: l('AdjustBalance'),
                //                visible: abp.auth.isGranted('HR_Project.EmployeeBalances.Adjust'),
                //                action: function (data) {
                //                }
                //            }
                //        ]
                //    }
                //}
            ]
        })
    );

    $('#RefreshButton').on("click",function () {
        dataTable.ajax.reload();
    });
});
