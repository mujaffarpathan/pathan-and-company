import DarkModeSwitcher from "../../components/DarkModeSwitcher";
import MainColorSwitcher from "../../components/MainColorSwitcher";
import errorIllustration from "../../assets/images/error-illustration.svg";
import Button from "../../base-components/Button";
import { useNavigate } from "react-router-dom";

function Main() {
	const nav = useNavigate()

	return (
		<>
			<div className="py-2">
				<DarkModeSwitcher />
				<MainColorSwitcher />
				<div className="container">
					<div className="flex flex-col items-center justify-center h-screen text-center error-page lg:flex-row lg:text-left">
						<div className="-intro-x lg:mr-20">
							<img alt="UKS Error Image" className="w-[450px] h-48 lg:h-auto" src={errorIllustration} />
						</div>
						<div className="mt-10 text-white lg:mt-0">
							<div className="font-medium intro-x text-8xl">404</div>
							<div className="mt-5 text-xl font-medium intro-x lg:text-3xl">
								Oops. This page has gone missing.
							</div>
							<div className="mt-3 text-lg intro-x">
								You may have mistyped the address or the page may have moved.
							</div>
							<Button className="px-4 py-3 mt-10 text-white border-white intro-x dark:border-darkmode-400 dark:text-slate-200" onClick={() => nav('/home')} >
								Back to Home
							</Button>
						</div>
					</div>
				</div>
			</div>
		</>
	);
}

export default Main;
