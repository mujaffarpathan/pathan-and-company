import { createIcons, icons } from "lucide";
import { createRef, useEffect, useRef, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { GroupComponent, TabulatorFull as Tabulator } from "tabulator-tables";
import '../../../../assets/css/tabulator-edit.css';
import { useLoader } from "../../../../base-components/Loader";
import Dialog from "../../../../base-components/Headless/Dialog";
import Button from "../../../../base-components/Button";
import Menu from "../../../../base-components/Headless/Menu";
import Lucide from "../../../../base-components/Lucide";
import * as xlsx from "xlsx";
import jsPDF from "jspdf";
import Litepicker from "../../../../base-components/Litepicker";
import FormLabel from "../../../../base-components/Form/FormLabel";
//import 'jspdf-autotable';

export default function Main() {


	const navigate = useNavigate()
	const { showLoader, hideLoader } = useLoader();
	const { groupid } = useParams();
	const tableRef = createRef<HTMLDivElement>();
	const tabulator = useRef<Tabulator>();
	const [from, setFrom] = useState('')
	const [to, setTo] = useState('')
	const [areaName, setAreaName] = useState<any>()
	const [agentNameS, setAgentNameS] = useState<any>()
	const deleteButtonRef = useRef(null);
	const [deleteConfirmationModal, setDeleteConfirmationModal] = useState(false);
	const [basicModalPreview, setBasicModalPreview] = useState(false)
	const [deleteModalPreview, setDeleteModalPreview] = useState(false)
	const [totPages, setTotPages] = useState(0)
	const [areaId, setAreaId] = useState('')
	const [agentIdS, setAgentIdS] = useState('')
	const [id, setId] = useState('');
	const [messageId, setMessageId] = useState('');
	const [mode, setMode] = useState('0');
	
	const redrow = () => {
		if (tabulator.current) {
			tabulator.current.setData('/api/q-message-delevery-list', { from: from, to: to } )
			//console.log('redraw')
		}
	}
	const initTabulator = () => {
		if (tableRef.current) {
			// console.log(groupid);
			tabulator.current = new Tabulator(tableRef.current, {
				ajaxFiltering: true, groupBy: "customerId", groupHeader: (value: any, count: any, data: any, group: GroupComponent) => {
				                    //console.log(value, count, data, group.getKey(), data)
				                return `     ${data[0].name}`
				},

				ajaxURL: `/api/q-message-delevery-list`, paginationMode: "remote", filterMode: "remote", sortMode: "remote", 
				//ajaxParams: { from: from, to: to },
				movableColumns: true, ajaxResponse: (_url, p, res) => {
					//console.log('hello');
					setTotPages(res.last_page)
					const page = p.page, size = p.size
					const processedData = res.data.map((row, index) => ({ ...row, srno: ((page - 1) * size) + index + 1, }));

					res.data = processedData
					return res
				}, //placeholderHeaderFilter:"ijn",

				pagination: true, paginationSize: 10, paginationSizeSelector: [10, 20, 30, 40], paginationButtonCount: 10,
				reactiveData: true, height: 'auto', layout: "fitDataFill", placeholder: "No matching records found",
				columns: [
					{ title: "Sr.", field: "srno", print: true, hozAlign: "center", headerHozAlign: 'center', headerSort: false },
					{ title: "Case No", field: "caseNo", headerFilter: "input", minWidth: 200, headerFilterPlaceholder: "Search no", print: true, hozAlign: "center", headerSort: false, headerHozAlign: 'center', visible: true },
					{ title: "Party Name", field: "name", headerFilter: "input", headerFilterPlaceholder: "Search name", print: true, minWidth: 150, hozAlign: "center", headerHozAlign: 'center', visible: true, headerSort: false },
					{ title: "GST No", field: "gstNo", minWidth: 200, print: true, hozAlign: "center", headerHozAlign: 'center', validator: "required", headerSort: false },
					{ title: "Contact", field: "mobileNo", print: true, minWidth: 180, hozAlign: "center", headerHozAlign: 'center', visible: true, headerSort: false },
					{ title: "Status", field: "status", print: true, minWidth: 180, hozAlign: "center", headerHozAlign: 'center', visible: true, headerSort: false },
					//{ title: "Area", field: "area", print: true, minWidth: 180, hozAlign: "center", headerHozAlign: 'center', visible: true, headerSort: false },

					{
						title: 'Visit', minWidth: 100, headerSort: false,
						formatter: () => '<button class="bg-blue-500 hover:bg-green-700 text-white font-bold py-2 px-4 rounded-full">Visited</button>',
						cellClick: (e, cell) => {
							const planData = cell.getRow().getData();
							setBasicModalPreview(true);
							setId(planData.messageId);
						}
					},
					{
						title: 'Send Message', minWidth: 100, headerSort: false,
						formatter: () => '<button class="bg-blue-500 hover:bg-green-700 text-white font-bold py-2 px-4 rounded-full">Send Message</button>',
						cellClick: (e, cell) => {
							const planData = cell.getRow().getData();
							setMessageId(planData.messageId);
							setDeleteConfirmationModal(true);
						},
					},

				],
			});
		}

		tabulator.current?.on("renderComplete", () => { createIcons({ icons, attrs: { "stroke-width": 1.5, }, nameAttr: "data-lucide", }); });
	};
	// Redraw table onresize
	const reInitOnResizeWindow = () => {
		window.addEventListener("resize", () => {
			if (tabulator.current) {
				tabulator.current.redraw();
				createIcons({ icons, attrs: { "stroke-width": 1.5, }, nameAttr: "data-lucide", });
			}
		});
	};
	

	
	useEffect(() => {
		CheckStatus();
		initTabulator()
		reInitOnResizeWindow()
		setTo('')
		setFrom('')

		
		//console.log("toast")

	}, [])
	
	const onPrint = () => { if (tabulator.current) tabulator.current.print(); };
	//const onExportPdf = () => {
	//	if (tabulator.current) {
	//		const doc = new jsPDF({ orientation: 'portrait', unit: 'px', format: 'a4' })
	//		doc.autoTable({
	//			head: [['Sr.', 'Name', 'Group Name', 'Date', 'Disburment Amount', 'Installment Amount','Duration','Frequency','Processing Fee','Agent','Area']],
	//			body: tabulator.current.getData().map(row => [row.srno, row.name, row.groupName, row.date, row.disburseAmount,row.installmentAmount,row.duration,row.frequency,row.processingFee,row.agentName,row.area]),
	//		});

	//		doc.save('LoanApprovedList.pdf')
	//	}
	//	// tabulator.current.download("pdf", "data.pdf",{ jsPDF,orientation: 'portrait', title: '', autoTable: { styles: { fillColor: [255, 0, 0] } } });
	//};
	//const onExportPdf = () => {
	//	if (tabulator.current) {
	//		const doc = new jsPDF({ orientation: 'landscape', unit: 'px', format: 'a4' });

	//		doc.autoTable({
	//			head: [['Sr.', 'Name', 'Case No', 'Party Name', 'GST No', 'Mobile No', 'Status',]],
	//			body: tabulator.current.getData().map(row => [
	//				row.srno,
	//				row.caseNo,
	//				row.partyName,
	//				row.gstNo,
	//				row.mobileNo,
	//				row.status,
					
	//			]),
	//			margin: { top: 20, left: 20, right: 20, bottom: 20 }, // Adjust margins
	//			styles: {
	//				fontSize: 10, // Decrease font size to fit more data
	//				overflow: 'linebreak', // Handle long text overflow
	//			},
	//			columnStyles: {
	//				 // Adjust specific column widths if needed
	//				4: { cellWidth: 60 },
	//				//5: { cellWidth: 60 },
	//				//8: { cellWidth: 60 },
	//				// Add more column styles if needed
	//			},
	//			tableWidth: 'wrap', // Fit the table to the page
	//		});

	//		doc.save('message-delevery-list.pdf');
	//	}
	//};

	const onExportCsv = () => { if (tabulator.current) tabulator.current.download("csv", "v.csv"); };
	const onExportJson = () => { if (tabulator.current) tabulator.current.download("json", "q-message-delevery-list.json"); };
	const onExportHtml = () => { if (tabulator.current) tabulator.current.download("html", "q-message-delevery-list.html", { style: true, }); };

	const onExportXlsx = () => {
		if (tabulator.current) {
			(window as any).XLSX =  xlsx;
			tabulator.current.download("xlsx", "q-message-delevery-list.xlsx", { sheetName: "Products", });
		}
	};
	async function sendMessage() {
		try {

			showLoader()
			const f = await fetch(`/api/q-Send-followup-message/${messageId}`)
			if (f.ok) {
				const r = await f.json()
				if (r.e) {
					setDeleteConfirmationModal(false);
					alert(r.d);
					redrow();
				}
				else {
					setDeleteConfirmationModal(false);
					alert(r.msg);
					redrow()
					console.log(r);
				}
			} else console.error(f.status, f.statusText)
		} catch (e) { console.error(e) } finally { hideLoader() }
	}
	async function saveVisited() {
		try {

			showLoader()
			const f = await fetch(`/api/q-save-visited/${id}`)
			if (f.ok) {
				const r = await f.json()
				if (r.e) {
					
					setBasicModalPreview(false);
					alert(r.d);
					redrow();
				}
				else {
					
					setBasicModalPreview(false);
					alert(r.msg);
					redrow();
					//console.log(agentName);
				}
			} else console.error(f.status, f.statusText)
		} catch (e) { console.error(e) } finally { hideLoader() }
	}
	async function CheckStatus() {
		try {

			showLoader()
			const f = await fetch(`/api/q-check-message-status`)
			if (f.ok) {
				const r = await f.json()
				if (r.e) {
					console.log(r.msg);
				}
				else {
					console.log(r.msg);
				}
			} else console.error(f.status, f.statusText)
		} catch (e) { console.error(e) } finally { hideLoader() }
	}
	


	return <>

		<div className="flex flex-col items-center mt-8 intro-y sm:flex-row"><h2 className="mr-auto text-lg font-medium">Quarterly Customer Message List </h2>
			
		</div>
		<div className="grid grid-cols-12 gap-4 gap-y-3">
			<div className="col-span-12 lg:col-span-2">
				<FormLabel htmlFor="modal-datepicker-1">From</FormLabel>
				<div className="relative w-56 mx-auto">
					<div className="absolute flex items-center justify-center w-10 h-full border rounded-l bg-slate-100 text-slate-500 dark:bg-darkmode-700 dark:border-darkmode-800 dark:text-slate-400">
						<Lucide icon="Calendar" className="w-4 h-4" />
					</div>
					<Litepicker
						id="modal-datepicker-1"
						value={from}
						onChange={setFrom}
						options={{
							autoApply: false, format: 'DD/MM/YYYY',
							showWeekNumbers: true,
							dropdowns: {
								minYear: 1990,
								maxYear: null,
								months: true,
								years: true,
							},
						}}
						className="pl-12" />
				</div>

			</div>
			<div className="col-span-12 lg:col-span-2">
				<FormLabel htmlFor="modal-datepicker-2">To</FormLabel>
				<div className="relative w-56 mx-auto">
					<div className="absolute flex items-center justify-center w-10 h-full border rounded-l bg-slate-100 text-slate-500 dark:bg-darkmode-700 dark:border-darkmode-800 dark:text-slate-400">
						<Lucide icon="Calendar" className="w-4 h-4" />
					</div>
					<Litepicker
						id="modal-datepicker-2"
						value={to}
						onChange={setTo}
						options={{
							autoApply: false, format: 'DD/MM/YYYY',
							showWeekNumbers: true,
							dropdowns: {
								minYear: 1990,
								maxYear: null,
								months: true,
								years: true,
							},
						}}
						className="pl-12" />
				</div>

			</div>
			
			
			<div className="col-span-12 lg:col-span-2 flex items-end ">
				<Button className="mr-2 w-full" variant="primary" onClick={() => redrow()}>Search</Button>

			</div>
		</div>
		<div className="p-5 mt-5 intro-y box">
			<div className="flex flex-col sm:flex-row sm:items-end xl:items-start">
				<div className="xl:flex sm:mr-auto">

					<Button id="tabulator-print" className="w-1/2 mr-2 sm:w-auto" variant="outline-secondary" onClick={onPrint}><Lucide icon="Printer" className="w-4 h-4 mr-2" />Print</Button>
					<Menu className="w-1/2 sm:w-auto">
						<Menu.Button as={Button} variant="outline-secondary" className="w-full sm:w-auto">
							<Lucide icon="FileText" className="w-4 h-4 mr-2" /> Export
							<Lucide icon="ChevronDown" className="w-4 h-4 ml-auto sm:ml-2" />
						</Menu.Button>
						<Menu.Items className="w-40">
							{/*<Menu.Item onClick={onExportPdf}><Lucide icon="FileText" className="w-4 h-4 mr-2" />Export PDF</Menu.Item>*/}
							<Menu.Item onClick={onExportCsv}><Lucide icon="FileText" className="w-4 h-4 mr-2" />Export CSV</Menu.Item>
							<Menu.Item onClick={onExportJson}><Lucide icon="FileText" className="w-4 h-4 mr-2" />Export JSON</Menu.Item>
							<Menu.Item onClick={onExportXlsx}><Lucide icon="FileText" className="w-4 h-4 mr-2" />Export XLSX</Menu.Item>
							<Menu.Item onClick={onExportHtml}><Lucide icon="FileText" className="w-4 h-4 mr-2" />Export HTML</Menu.Item>
						</Menu.Items>
					</Menu>
				</div>
				<Button onClick={() => {

					if (tabulator.current) {
						tabulator.current.setData()
						setTo('')
						setFrom('')
					}

				}}><Lucide icon="RefreshCcw" className="w-4 h-4 mr-3" /></Button>
			</div>
			<div className="overflow-x-auto scrollbar-hidden">
				<div id="tabulator" ref={tableRef} className="mt-5"></div>
			</div>
			<div className='flex w-full'>
				<span className='ml-auto mr-10'><b>Total Pages: </b>{totPages}</span>
			</div>
		</div>
		{/*pyment mode*/}
		<Dialog open={basicModalPreview} onClose={() => { setBasicModalPreview(false); }}>
			<Dialog.Panel className="p-10 text-center">
				<div className="p-5 text-center">
					
					<div className="mt-5 text-3xl">Are you sure?</div>
					<div className="mt-2 text-slate-500">
						This Person Is visited Our Office !
					</div>
				</div>
				<div className="px-5 pb-8 text-center">
					<Button variant="outline-secondary" onClick={() => { setBasicModalPreview(false); }} className="w-24 mr-1">Cancel</Button>
					<Button variant="primary" className="w-24" ref={deleteButtonRef} onClick={saveVisited} >Save</Button>
				</div>
			</Dialog.Panel>
		</Dialog>
		<Dialog open={deleteConfirmationModal} initialFocus={deleteButtonRef} onClose={() => { setDeleteConfirmationModal(false); }}>
			<Dialog.Panel>
				<div className="p-5 text-center">
					<div className="mt-5 text-3xl">Are you sure?</div>
					<div className="mt-2 text-slate-500">
						Do You Really Want To Send Message ?
					</div>
				</div>
				<div className="px-5 pb-8 text-center">
					<Button variant="outline-secondary" onClick={() => { setDeleteConfirmationModal(false); }} className="w-24 mr-1">Cancel</Button>
					<Button variant="primary" className="w-24" ref={deleteButtonRef} onClick={sendMessage} >Send</Button>
				</div>
			</Dialog.Panel>
		</Dialog>

	</>
}