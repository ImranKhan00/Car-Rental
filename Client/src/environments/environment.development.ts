// `ng serve`: an empty base URL makes requests relative (/api/...), and proxy.conf.json
// forwards them to the backend on http://localhost:5105, so no CORS setup is needed.
export const environment = {
  production: false,
  apiBaseUrl: '',
};
