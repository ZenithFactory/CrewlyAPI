window.addEventListener('load', () => {
    const saveAccessToken = (accessToken) => {
        if (!accessToken) return;

        localStorage.setItem('swagger_jwt', accessToken);
        console.log('Saved access token:', accessToken);

        if (window.ui) {
            window.ui.preauthorizeApiKey('Bearer', accessToken);
        }
    };

    const saveRefreshToken = (refreshToken) => {
        if (!refreshToken) return;

        if (typeof refreshToken === 'string') {
            localStorage.setItem('swagger_refresh_token', refreshToken);
            console.log('Saved refresh token:', refreshToken);
            return;
        }

        if (refreshToken.token) {
            localStorage.setItem('swagger_refresh_token', refreshToken.token);
            console.log('Saved refresh token:', refreshToken.token);
        }
    };

    const savedToken = localStorage.getItem('swagger_jwt');
    if (savedToken) {
        setTimeout(() => {
            saveAccessToken(savedToken);
        }, 1000);
    }

    const originalFetch = window.fetch;

    window.fetch = async (...args) => {
        const response = await originalFetch(...args);

        const requestUrl = args[0] instanceof Request
            ? args[0].url
            : args[0]?.toString() || '';

        if (requestUrl.includes('/auth/login')) {
            const clone = response.clone();
            const data = await clone.json();

            if (data.accessToken) {
                saveAccessToken(data.accessToken);
            }

            if (data.refreshToken) {
                saveRefreshToken(data.refreshToken);
            }
        }

        if (requestUrl.includes('/auth/refresh')) {
            const clone = response.clone();
            const data = await clone.json();

            console.log('Refresh response access token:', data.accessToken);

            if (data.accessToken) {
                saveAccessToken(data.accessToken);
            }

            if (data.refreshToken) {
                saveRefreshToken(data.refreshToken);
            }

            console.log('Access token in localStorage after refresh:', localStorage.getItem('swagger_jwt'));
        }

        if (requestUrl.includes('/auth/logout')) {
            const clone = response.clone();
            const data = await clone.json();

            if (data.success) {
                localStorage.removeItem('swagger_jwt');
                localStorage.removeItem('swagger_refresh_token');

                if (window.ui) {
                    window.ui.preauthorizeApiKey('Bearer', '');
                }
            }
        }

        return response;
    };
});