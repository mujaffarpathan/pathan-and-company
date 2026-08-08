
import _ from "lodash";
import clsx from "clsx";
import { useEffect, useRef, useState } from "react";
import fakerData from "../../../utils/faker";
import Button from "../../../base-components/Button";
import Pagination from "../../../base-components/Pagination";
import { FormInput, FormSelect } from "../../../base-components/Form";
import TinySlider, {
    TinySliderElement,
} from "../../../base-components/TinySlider";
import Lucide from "../../../base-components/Lucide";
import Tippy from "../../../base-components/Tippy";
import Litepicker from "../../../base-components/Litepicker";
import ReportDonutChart from "../../../components/ReportDonutChart";
import ReportLineChart from "../../../components/ReportLineChart";
import ReportPieChart from "../../../components/ReportPieChart";
import ReportDonutChart1 from "../../../components/ReportDonutChart1";
import SimpleLineChart1 from "../../../components/SimpleLineChart1";
import LeafletMap from "../../../components/LeafletMap";
import { Menu } from "../../../base-components/Headless";
import Table from "../../../base-components/Table";

function Main() {
    const [salesReportFilter, setSalesReportFilter] = useState<string>();
    const importantNotesRef = useRef<TinySliderElement>();
    const prevImportantNotes = () => {
        importantNotesRef.current?.tns.goTo("prev");
    };
    const nextImportantNotes = () => {
        importantNotesRef.current?.tns.goTo("next");
    };

    const [totalQuarterlyCustomer, setTotalQuarterlyCustomer] = useState(0);
    const [totalMonthlyCustomer, setTotalMonthlyCustomer] = useState(0);
    const [totalYearlyCustomer, setTotalYearlyCustomer] = useState(0);
   
    const LoadState = async () => {
        try {
           
            const f = await fetch('/api/stat')
            if (f.ok) {
                const data = await f.json();
                setTotalQuarterlyCustomer(data.totalQuarterlyCustomer);
                setTotalMonthlyCustomer(data.totalMonthlyCustomer);
                setTotalYearlyCustomer(data.totalYearlyCustomer);
                
                console.log("success", data);
            } else console.error(f.status, f.statusText)

        } catch (error) { console.error(error) } finally {  }
    }
    useEffect(() => { LoadState() })
    return (
        <div className="grid grid-cols-12 gap-6">
            <div className="col-span-12 2xl:col-span-9">
                <div className="grid grid-cols-12 gap-6">
                    {/* BEGIN: General Report */}
                    <div className="col-span-12 mt-8">
                        <div className="flex items-center h-10 intro-y">
                            <h2 className="mr-5 text-lg font-medium truncate">
                                General Report
                            </h2>
                            {/*<a href="" className="flex items-center ml-auto text-primary">*/}
                            {/*    <Lucide icon="RefreshCcw" className="w-4 h-4 mr-3" /> Reload*/}
                            {/*    Data*/}
                            {/*</a>*/}
                        </div>
                        <div className="grid grid-cols-12 gap-6 mt-5">
                            <div className="col-span-12 sm:col-span-6 xl:col-span-3 intro-y">
                                <div
                                    className={clsx([
                                        "relative zoom-in",
                                        "before:content-[''] before:w-[90%] before:shadow-[0px_3px_20px_#0000000b] before:bg-slate-50 before:h-full before:mt-3 before:absolute before:rounded-md before:mx-auto before:inset-x-0 before:dark:bg-darkmode-400/70",
                                    ])}
                                >
                                    <div className="p-5 box">
                                        <div className="flex">
                                            <Lucide
                                                icon="UserRoundCog"
                                                className="w-[28px] h-[28px] text-primary"
                                            />
                                            {/*<div className="ml-auto">*/}
                                            {/*    <Tippy*/}
                                            {/*        as="div"*/}
                                            {/*        className="cursor-pointer bg-success py-[3px] flex rounded-full text-white text-xs pl-2 pr-1 items-center font-medium"*/}
                                            {/*        content="33% Higher than last month"*/}
                                            {/*    >*/}
                                            {/*        33%*/}
                                            {/*        <Lucide icon="ChevronUp" className="w-4 h-4 ml-0.5" />*/}
                                            {/*    </Tippy>*/}
                                            {/*</div>*/}
                                        </div>
                                        <div className="mt-6 text-3xl font-medium leading-8">
                                            {totalMonthlyCustomer}
                                        </div>
                                        <div className="mt-1 text-base text-slate-500">
                                            Total Monthly Customer
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div className="col-span-12 sm:col-span-6 xl:col-span-3 intro-y">
                                <div
                                    className={clsx([
                                        "relative zoom-in",
                                        "before:content-[''] before:w-[90%] before:shadow-[0px_3px_20px_#0000000b] before:bg-slate-50 before:h-full before:mt-3 before:absolute before:rounded-md before:mx-auto before:inset-x-0 before:dark:bg-darkmode-400/70",
                                    ])}
                                >
                                    <div className="p-5 box">
                                        <div className="flex">
                                            <Lucide
                                                icon="UserRoundPlus"
                                                className="w-[28px] h-[28px] text-pending"
                                            />
                                            {/*<div className="ml-auto">*/}
                                            {/*    <Tippy*/}
                                            {/*        as="div"*/}
                                            {/*        className="cursor-pointer bg-danger py-[3px] flex rounded-full text-white text-xs pl-2 pr-1 items-center font-medium"*/}
                                            {/*        content="2% Lower than last month"*/}
                                            {/*    >*/}
                                            {/*        2%*/}
                                            {/*        <Lucide*/}
                                            {/*            icon="ChevronDown"*/}
                                            {/*            className="w-4 h-4 ml-0.5"*/}
                                            {/*        />*/}
                                            {/*    </Tippy>*/}
                                            {/*</div>*/}
                                        </div>
                                        <div className="mt-6 text-3xl font-medium leading-8">
                                            {totalQuarterlyCustomer}
                                        </div>
                                        <div className="mt-1 text-base text-slate-500">
                                            Total Quarterly Customer
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div className="col-span-12 sm:col-span-6 xl:col-span-3 intro-y">
                                <div
                                    className={clsx([
                                        "relative zoom-in",
                                        "before:content-[''] before:w-[90%] before:shadow-[0px_3px_20px_#0000000b] before:bg-slate-50 before:h-full before:mt-3 before:absolute before:rounded-md before:mx-auto before:inset-x-0 before:dark:bg-darkmode-400/70",
                                    ])}
                                >
                                    <div className="p-5 box">
                                        <div className="flex">
                                            <Lucide
                                                icon="Users"
                                                className="w-[28px] h-[28px] text-warning"
                                            />
                                            {/*<div className="ml-auto">*/}
                                            {/*    <Tippy*/}
                                            {/*        as="div"*/}
                                            {/*        className="cursor-pointer bg-success py-[3px] flex rounded-full text-white text-xs pl-2 pr-1 items-center font-medium"*/}
                                            {/*        content="12% Higher than last month"*/}
                                            {/*    >*/}
                                            {/*        12%{" "}*/}
                                            {/*        <Lucide icon="ChevronUp" className="w-4 h-4 ml-0.5" />*/}
                                            {/*    </Tippy>*/}
                                            {/*</div>*/}
                                        </div>
                                        <div className="mt-6 text-3xl font-medium leading-8">
                                            {totalYearlyCustomer}
                                        </div>
                                        <div className="mt-1 text-base text-slate-500">
                                            Total Yearly Customer
                                        </div>
                                    </div>
                                </div>
                            </div>
                            {/*<div className="col-span-12 sm:col-span-6 xl:col-span-3 intro-y">*/}
                            {/*    <div*/}
                            {/*        className={clsx([*/}
                            {/*            "relative zoom-in",*/}
                            {/*            "before:content-[''] before:w-[90%] before:shadow-[0px_3px_20px_#0000000b] before:bg-slate-50 before:h-full before:mt-3 before:absolute before:rounded-md before:mx-auto before:inset-x-0 before:dark:bg-darkmode-400/70",*/}
                            {/*        ])}*/}
                            {/*    >*/}
                            {/*        <div className="p-5 box">*/}
                            {/*            <div className="flex">*/}
                            {/*                <Lucide*/}
                            {/*                    icon="User"*/}
                            {/*                    className="w-[28px] h-[28px] text-success"*/}
                            {/*                />*/}
                            {/*                */}{/*<div className="ml-auto">*/}
                            {/*                */}{/*    <Tippy*/}
                            {/*                */}{/*        as="div"*/}
                            {/*                */}{/*        className="cursor-pointer bg-success py-[3px] flex rounded-full text-white text-xs pl-2 pr-1 items-center font-medium"*/}
                            {/*                */}{/*        content="22% Higher than last month"*/}
                            {/*                */}{/*    >*/}
                            {/*                */}{/*        22%{" "}*/}
                            {/*                */}{/*        <Lucide icon="ChevronUp" className="w-4 h-4 ml-0.5" />*/}
                            {/*                */}{/*    </Tippy>*/}
                            {/*                */}{/*</div>*/}
                            {/*            </div>*/}
                            {/*            <div className="mt-6 text-3xl font-medium leading-8">*/}
                            {/*                {loanUser}*/}
                            {/*            </div>*/}
                            {/*            <div className="mt-1 text-base text-slate-500">*/}
                            {/*               Total Loan Users*/}
                            {/*            </div>*/}
                            {/*        </div>*/}
                            {/*    </div>*/}
                            {/*</div>*/}
                        </div>
                    </div>
                   
                    <div className="grid grid-cols-12 col-span-12 gap-6 mt-8">
                        {/*<div className="col-span-12 sm:col-span-6 2xl:col-span-3 intro-y">*/}
                        {/*    <div className="p-5 box zoom-in">*/}
                        {/*        <div className="flex items-center">*/}
                        {/*            <div className="flex-none w-2/4">*/}
                        {/*                <div className="text-lg font-medium truncate flex">*/}
                        {/*                    {totDisAmt} */}
                        {/*                </div>*/}
                        {/*                <div className="mt-1 text-slate-500">Total Loan Disburse</div>*/}
                        {/*            </div>*/}
                        {/*            <div className="relative flex-none ml-auto">*/}
                        {/*               */}{/* <ReportDonutChart1 width={90} height={90} />*/}
                        {/*                */}{/*<div className="absolute top-0 left-0 flex items-center justify-center w-full h-full font-medium">*/}
                        {/*                */}{/*    100000*/}
                        {/*                */}{/*</div>*/}
                        {/*            </div>*/}
                        {/*        </div>*/}
                        {/*    </div>*/}
                        {/*</div>*/}
                       
                        {/*<div className="col-span-12 sm:col-span-6 2xl:col-span-3 intro-y">*/}
                        {/*    <div className="p-5 box zoom-in">*/}
                        {/*        <div className="flex items-center">*/}
                        {/*            <div className="flex-none w-2/4">*/}
                        {/*                <div className="text-lg font-medium truncate">*/}
                        {/*                    {totRecAmt}*/}
                        {/*                </div>*/}
                        {/*                <div className="mt-1 text-slate-500">Total Loan Recovered</div>*/}
                        {/*            </div>*/}
                        {/*            <div className="relative flex-none ml-auto">*/}
                        {/*                */}{/*<ReportDonutChart1 width={90} height={90} />*/}
                        {/*                */}{/*<div className="absolute top-0 left-0 flex items-center justify-center w-full h-full font-medium">*/}
                        {/*                */}{/*    45%*/}
                        {/*                */}{/*</div>*/}
                        {/*            </div>*/}
                        {/*        </div>*/}
                        {/*    </div>*/}
                        {/*</div>*/}
                       
                        {/*<div className="col-span-12 sm:col-span-6 2xl:col-span-3 intro-y">*/}
                        {/*    <div className="p-5 box zoom-in">*/}
                        {/*        <div className="flex items-center">*/}
                        {/*            <div className="flex-none w-2/4">*/}
                        {/*                <div className="text-lg font-medium truncate">*/}
                        {/*                    {totPenAmt}*/}
                        {/*                </div>*/}
                        {/*                <div className="mt-1 text-slate-500">Total Pending Loan</div>*/}
                        {/*            </div>*/}
                        {/*            <div className="relative flex-none ml-auto">*/}
                        {/*                */}{/*<ReportDonutChart1 width={90} height={90} />*/}
                        {/*                */}{/*<div className="absolute top-0 left-0 flex items-center justify-center w-full h-full font-medium">*/}
                        {/*                */}{/*    45%*/}
                        {/*                */}{/*</div>*/}
                        {/*            </div>*/}
                        {/*        </div>*/}
                        {/*    </div>*/}
                        {/*</div>*/}
                        {/*<div className="col-span-12 sm:col-span-6 2xl:col-span-3 intro-y">*/}
                        {/*    <div className="p-5 box zoom-in">*/}
                        {/*        <div className="flex items-center">*/}
                        {/*            <div className="flex-none w-2/4">*/}
                        {/*                <div className="text-lg font-medium truncate">*/}
                        {/*                    {totExpAmt}*/}
                        {/*                </div>*/}
                        {/*                <div className="mt-1 text-slate-500">Total Expenses</div>*/}
                        {/*            </div>*/}
                        {/*            <div className="relative flex-none ml-auto">*/}
                        {/*                */}{/*<ReportDonutChart1 width={90} height={90} />*/}
                        {/*                */}{/*<div className="absolute top-0 left-0 flex items-center justify-center w-full h-full font-medium">*/}
                        {/*                */}{/*    45%*/}
                        {/*                */}{/*</div>*/}
                        {/*            </div>*/}
                        {/*        </div>*/}
                        {/*    </div>*/}
                        {/*</div>*/}
                    </div>
                   
                </div>
            </div>
            
        </div>
    );
}

export default Main;
