$(document).ready(function () {
	$('#txtFromDate,#txtToDate').change(function () { $(this).blur() }).focus(function () {
		if ($(this).val()) {
			const [day, month, year] = $(this).val().split('/');
			$(this).val(`${year}-${month}-${day}`)
		}
		$(this).attr('type', 'date')
		var v = $(this)
		setTimeout(function () { v.click() }, 100)
	}).blur(function () {
		let date = $(this).val() ? new Date($(this).val()).toLocaleDateString('en-GB') : ''
		$(this).attr('type', 'text')
		if ($(this).val()) $(this).val(date)
	})
})
function loadDataTable(url) {
	let dt = new DataTable("#example", {
		order: [[1, 'asc']], processing: true, serverSide: true,
		dom: 'Blfrtip', buttons: ['copy', 'csv', 'excel', 'pdf', 'print'],
		lengthMenu: [[10, 50, 100, 300, 500, -1], [10, 50, 100, 300, 500, "All"]],
		language: {
			search: "Search:", zeroRecords: "No records to display. Datewise Search can not be applied here",
			processing: "<center><div class='loader'><div class='preloader'><div class='spinner-layer pl-red'><div class='circle-clipper left'><div class='circle'></div></div><div class='circle-clipper right'><div class='circle'></div></div></div></div><h2 style=' position: absolute;top: 50%;left: 50%; transform: translate(-50%, -50%);  height:100%;  background-color: #00000059;width:100%;'>Please wait...</h2></div></center>"
		},
		formatNumber: function (toFormat) { return toFormat.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ","); },
		columnDefs: [{ orderable: false, targets: [0,] }],
		error: (error) => { console.log('datatable err: ', error); },
		scrollX: true, serverSide: true, searchDelay: 1500, length: 10, stateSave: false, paging: true, pagingType: "full_numbers", autoWidth: false, processing: true, destroy: true, deferRender: true,//"bSortClasses": true,
		timeout: 60000, ajax: {
			type: 'POST', url: url + new URLSearchParams(window.location.search).get('agentId'), dataType: 'json', contentType: 'application/json; charset=utf-8',
			data: function (d) { return JSON.stringify({ fromDate: $('#txtFromDate').val() ?? '', toDate: $('#txtToDate').val() ?? '', draw: d.draw, start: d.start, length: d.length, search: d.search.value, order: d.order, }) },
			dataFilter: function (data) {
				let json = JSON.parse(data)
				var p = dt.page.info().page, l = dt.page.info().length;
				json.data.forEach(function (item, index) { item.unshift(((p * l) + index + 1) + '') });
				return JSON.stringify(json)
			},
		},
		// drawCallback: function (settings) {
		// 	setTimeout(function () {
		// 		$('a[edit-data]').attr('title', 'Edit').attr('class', 'btn btn-warning').html(`<i class='tf-icons ri-store-2-line text-warning'></i> Edit`)
		// 		$('a[edit-data]').on('click', function () { confirmEdit($(this).attr('edit-data')) })
		// 		dt.columns.adjust()
		// 	}, 500)
		// },
	})
}