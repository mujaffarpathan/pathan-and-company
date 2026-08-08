import { useEffect, useState } from "react";
import { useNavigate, useParams } from 'react-router-dom';
import Litepicker from "../../../../base-components/Litepicker";
import { FormLabel, FormInput, FormTextarea, FormInline, } from "../../../../base-components/Form";
import Notification from "../../../../base-components/Notification";
import Lucide from "../../../../base-components/Lucide";
import Toastify from "toastify-js";
import clsx from "clsx";
import { yupResolver } from "@hookform/resolvers/yup";
import * as yup from "yup";
import React from "react";
import 'jspdf-autotable';
import { useSelector } from "react-redux";
import { RootState } from "../../../../stores/store";
import Button from "../../../../base-components/Button";
import { Dialog } from "../../../../base-components/Headless";
import { FormSelect } from "../../../../base-components/Form";
import { useForm } from "react-hook-form";
import './client.css'
import { useLoader } from "../../../../base-components/Loader";

function Main() {
    const { showLoader, hideLoader } = useLoader();
    const navigate = useNavigate();
    const { id } = useParams();
    const [freqName, setFreqName] = useState<any>()
    const eventId = useSelector((state: RootState) => state.eventId.eventId);

    const dateRange1 = useSelector((state: RootState) => state.dateRange.dateRange ?? "");

    const [dateRange, setDateRange] = useState(dateRange1);
    const [invalidAlert, setInvalidAlert] = useState(false);
    const [invalidAlert1, setInvalidAlert1] = useState(false);
    const initClient = { caseNo: '', partyName: '', gstNo: '',}
    const [planCreation, setPlanCraetion] = useState(initClient)

    const [btnText, setBtnText] = useState('Add Customer');

    const schema = yup.object().shape({
        caseNo: yup.string().trim().required().min(1),
        partyName: yup.string().trim().required().min(1),
        gstNo: yup.string().trim().required().min(15),
        
    }).required();

    const { register, trigger, formState: { errors }, } = useForm({//defaultValues: client,
        criteriaMode: 'all', mode: "onSubmit", shouldFocusError: true,
        values: planCreation, reValidateMode: 'onChange',
        resolver: yupResolver(schema),
    })
    const [mobileNumbers, setMobileNumbers] = useState([]); // Array to hold the numbers
    const [currentNumber, setCurrentNumber] = useState(""); // State to hold the current input

    const handleAddNumber = () => {
        const trimmedNumber = currentNumber.trim();

        if (trimmedNumber.length == 10 && !mobileNumbers.includes(trimmedNumber)) {
            // Add the number if it has at least 2 characters and is not already in the array
            setMobileNumbers([...mobileNumbers, trimmedNumber]);
            setCurrentNumber(""); // Clear the input
        } else {
            alert("number Is invalid Type only 10 Digit");
        }
    };

    const handleRemoveNumber = (numberToRemove) => {
        // Remove the selected number from the array
        setMobileNumbers(mobileNumbers.filter((num) => num !== numberToRemove));
    };
    //const calInterest = () => {
    //    if (planCreation.installation > 0 && planCreation.duration > 0 && planCreation.amt > 0) {
    //        var result = (planCreation.installation * planCreation.duration) - planCreation.amt;
    //        var inter = (result / (planCreation.amt * planCreation.duration)) * 100;
    //        //planCreation.interest = result;
    //        setInterest(Number((inter ?? 0).toFixed(2)))
    //    } else setInterest(0)
    //}
   // useEffect(() => { calInterest() }, [planCreation])

    const getdata = async () => {
        if (id) {
            try {
                const response = await fetch(`/api/customergetbyid/${id}`);
                if (response.ok) {
                    const data = await response.json();
                    console.log(data);

                    setPlanCraetion({
                        ...planCreation,
                        caseNo: data.caseNo,
                        partyName: data.partyName,
                        gstNo: data.gstNo
                    });

                    // Convert string to array if necessary
                    if (typeof data.mobileNumbers === "string") {
                        setMobileNumbers(data.mobileNumbers.split(",")); // Convert CSV string to array
                    } else if (Array.isArray(data.mobileNumbers)) {
                        setMobileNumbers(data.mobileNumbers); // If it's already an array, use it as-is
                    } else {
                        setMobileNumbers([]); // Default to empty array
                    }

                    setBtnText('Update Customer');
                } else if (response.status === 404) {
                    console.error("Customer not found");
                } else {
                    console.error(response.status, response.statusText);
                }
            } catch (error) {
                console.error("Error fetching data:", error);
            } finally {
                hideLoader();
            }
        }
    };

    useEffect(() => {
        getdata();
    }, [])

    const handleChange = (e) => {
        const name = e.target.value
        setPlanCraetion((recentData) => ({ ...recentData, [e.target.name]: name }))

 
    }
    function getFormValuesAsJson(form: HTMLFormElement): any {
        const formData = new FormData(form);
        const values: any = {};

        for (const entry of formData.entries()) {
            const [name, value] = entry;
            if (name === '') continue;
            if (Object.prototype.hasOwnProperty.call(values, name)) {
                if (typeof values[name] === 'string') values[name] = [values[name], value];
                else values[name].push(value);
            } else values[name] = value;
        }
        return values;
    }

    const onSubmit2 = async (event: React.ChangeEvent<HTMLFormElement>) => {
        event.preventDefault()
        try {
            // console.log(planid)
            if (mobileNumbers.length === 0) {
                alert("Please enter at least one mobile number before submitting.");
                return;  // Stop form submission if mobileNumbers is empty
            }
            const result = await trigger()
            if (result) {
                showLoader()
                setPlanCraetion(getFormValuesAsJson(event.target))

                const d = JSON.stringify({ ...planCreation, mobileNo: mobileNumbers,id:id })
                console.log(d)

                const f = await fetch('/api/add-monthly-customer', { method: 'POST', headers: { 'Content-Type': 'application/json', }, body: d, })
                if (f.ok) {
                    const data = await f.json()
                    setInvalidAlert(true);

                } else console.error(f.status, f.statusText)
            }
            //else setInvalidAlert(true)
        } catch (error) { console.error(error) } finally { hideLoader() }
    }

    //async function getCategories() {
    //    try {

    //        showLoader()
    //        const f = await fetch('/api/freq-list')
    //        if (f.ok) {
    //            const r = await f.json()
    //            if (r.e) alert(r.d)
    //            else {
    //                setFreqName(r.d)
    //                console.log(freqName);
    //            }
    //        } else console.error(f.status, f.statusText)
    //    } catch (e) { console.error(e) } finally { hideLoader() }
    //}
    //useEffect(() => {
    //    getCategories()
    //}, [])
    const [file, setFile] = useState<File | null>(null);
    const [message, setMessage] = useState("");

    const handleFileChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        const selectedFile = event.target.files ? event.target.files[0] : null;
        if (selectedFile) {
            setFile(selectedFile);
        }
    };

    const handleUpload = async () => {
        if (!file) {
            setMessage("Please select a file first!");
            return;
        }

        const formData = new FormData();
        formData.append("file", file);
        // console.log(formData);
        showLoader()
        try {
            const response = await fetch("/api/upload-excel", {
                method: "POST",
                body: formData,
            });

            const result = await response.json();
            console.log(result);
            if (response.ok) {
                setInvalidAlert1(false);
                alert(result.message);
                //setMessage("Customers and contacts added successfully!");
                navigate('/finance/monthlylist');
               
            } else {
                setMessage(`Error: ${result.message}`);
            }
        } catch (error) {
            console.log(error);
            setMessage( `Upload failed. Please try again.${error}`);
        } finally { hideLoader() }
    };


    return (
        <>
            
            <div className="flex items-center mt-8 intro-y">
                <h1 className="mr-auto text-lg font-medium">Monthaly GST Customer Add</h1>
                <div className="flex w-full mt-4 sm:w-auto sm:mt-0">
                    <Button variant="primary" className="mr-2 shadow-md" onClick={() => navigate('/finance/monthlylist')} >Customer List</Button>
                    <Button variant="primary" className="mr-2 shadow-md" onClick={() => setInvalidAlert1(true)} >Add Excel File</Button>
                </div>
            </div>
            <div className="grid grid-cols-12 gap-6 mt-5">
                <div className="col-span-12 intro-y lg:col-span-12">
                    <div className="p-5 intro-y box">
                        <form className="validate-form" onSubmit={onSubmit2}>
                            <div className="input-form mb-5">
                                <FormLabel htmlFor="fiName" className="flex flex-col w-full sm:flex-row"> Case Number
                                    {/*<span className="mt-1 text-xs sm:ml-auto sm:mt-0 text-slate-500">Required, at least 2 characters</span>*/}
                                </FormLabel>
                                <FormInput {...register("caseNo")} name="caseNo" value={planCreation.caseNo} placeholder="Enter Case No"
                                    onChange={handleChange} className={clsx({ "border-danger": errors.caseNo })} autoComplete='off' />

                                {errors.caseNo && (<div className="mt-2 text-danger">{typeof errors.caseNo.message === "string" && errors.caseNo.message}</div>)}
                                
                            </div>
                            
                            <div className="input-form mb-5">
                                <FormLabel className="flex flex-col w-full sm:flex-row"> Party Name
                                    {/*<span className="mt-1 text-xs sm:ml-auto sm:mt-0 text-slate-500">Required, at least 2 characters</span>*/}
                                </FormLabel>
                                <FormInput {...register("partyName")} value={planCreation.partyName} placeholder="Enter Party Name"
                                    onChange={handleChange} className={clsx({ "border-danger": errors.partyName })} autoComplete='off' />

                                {errors.partyName && (<div className="mt-2 text-danger">{typeof errors.partyName.message === "string" && errors.partyName.message}</div>)}
                               
                            </div>
                            <div className="input-form mb-5">
                                <FormLabel className="flex flex-col w-full sm:flex-row"> GST Number
                                    {/*<span className="mt-1 text-xs sm:ml-auto sm:mt-0 text-slate-500">Required, at least 2 characters</span>*/}
                                </FormLabel>
                                <FormInput {...register("gstNo")} value={planCreation.gstNo} placeholder="Enter installation"
                                    onChange={handleChange} className={clsx({ "border-danger": errors.gstNo })} autoComplete='off' />

                                {errors.gstNo && (<div className="mt-2 text-danger">{typeof errors.gstNo.message === "string" && errors.gstNo.message}</div>)}
                                
                            </div>
                            {/*<div className="input-form mb-5">*/}
                            {/*    <FormLabel className="flex flex-col w-full sm:flex-row"> Mobile No*/}
                            {/*        <span className="mt-1 text-xs sm:ml-auto sm:mt-0 text-slate-500">Required, at least 2 characters</span>*/}
                            {/*    </FormLabel>*/}
                            {/*    <FormInput {...register("MobileNo")} value={planCreation.MobileNo} placeholder="Enter installation"*/}
                            {/*        onChange={handleChange} className={clsx({ "border-danger": errors.MobileNo })} autoComplete='off' />*/}

                            {/*    {errors.MobileNo && (<div className="mt-2 text-danger">{typeof errors.MobileNo.message === "string" && errors.MobileNo.message}</div>)}*/}
                                
                            {/*</div>*/}
                            <div className="input-form mb-5">
                                <label className="flex flex-col w-full sm:flex-row">
                                    Mobile No
                                </label>
                                <div className="flex items-center">
                                    <input
                                        value={currentNumber}
                                        placeholder="Enter mobile number"
                                        onChange={(e) => setCurrentNumber(e.target.value)}
                                        className="border px-2 py-1 rounded"
                                        autoComplete="off"
                                    />
                                    <button
                                        type="button"
                                        onClick={handleAddNumber}
                                        className="ml-2 px-3 py-2 text-white bg-blue-500 rounded"
                                    >
                                        Add
                                    </button>
                                </div>
                                {mobileNumbers.length > 0 && (
                                    <div className="mt-3 p-2 text-sm bg-gray-100 border rounded">
                                        <strong>Added Numbers:</strong>
                                        <ul className="mt-2">
                                            {mobileNumbers.map((number, index) => (
                                                <li key={index} className="flex items-center justify-between mb-1">
                                                    <span>{number}</span>
                                                    <button
                                                        type="button"
                                                        onClick={() => handleRemoveNumber(number)}
                                                        className="ml-2 px-2 py-1 text-white bg-red-500 rounded text-xs"
                                                    >
                                                        Remove
                                                    </button>
                                                </li>
                                            ))}
                                        </ul>
                                    </div>
                                )}
                            </div>
                            
                           
                            <Button variant="primary" type="submit" className="m-2">{btnText}</Button>
                        </form>
                    </div>
                   
                    <Dialog id='failed-notification-content' staticBackdrop open={invalidAlert} onClose={() => { setInvalidAlert(false); }} >
                        <Dialog.Panel className="px-5 py-10">
                            <div className="text-center">
                                <div className="mb-5">{btnText} successfully..!</div>
                                <Button type="button" variant="primary" className="w-24 mr-2" onClick={() => {
                                    navigate('/finance/monthlylist')
                                    setInvalidAlert(false)
                                }}>Ok</Button>
                            </div>
                        </Dialog.Panel>
                    </Dialog>
                </div>
            </div>
            <Dialog id='failed-notification-content' staticBackdrop open={invalidAlert1} onClose={() => { setInvalidAlert1(false); }} >
                <Dialog.Panel className="px-5 py-10">
                    <div>
                        <input type="file" accept=".xlsx" onChange={handleFileChange} />
                        <br />
                        <br />

                        <Button type="button" variant="primary" className=" mr-2" onClick={handleUpload}>Upload Excel</Button>
                      
                        {message && <p style={{ color: "red" }}>{message}</p>}
                    </div>
                </Dialog.Panel>
            </Dialog>
        </>
    );
}

export default Main;