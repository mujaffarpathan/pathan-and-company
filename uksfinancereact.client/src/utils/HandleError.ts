
const handleError = (error, originalRequest,refreshToken1) => {
	if (error.response && error.response.status === 401) {
		// Refresh token and retry the request
		refreshToken(refreshToken1).then(() => { return fetch(originalRequest.url, originalRequest.options) }) // Retry the original request with the refreshed token
			.then((response) => response.json())
			.then((data) => { console.log(data) }) // Handle successful response after token refresh
			.catch((error) => { console.error(error) }) // Handle any errors that occur during token refresh or retry
	} else { console.log('else part error.response && error.response.status === 401')}// Handle other error types
}

const refreshToken = async (refreshToken1) => {
	fetch('/refresh', { method: 'POST', headers: { 'Content-Type': 'application/json', }, body: JSON.stringify({ refreshToken: refreshToken1 }), })
		.then(r => r.json()).then(data => {
			if (data.success) {
				localStorage.setItem('accessToken', data.accessToken);
				return true;
			} else return false;
		});
};

export default handleError