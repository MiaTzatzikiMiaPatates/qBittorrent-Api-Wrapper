namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class ApplicationEndpoint : EndpointBase
    {
        public ApplicationEndpoint(string host) : base(host) { }

        public string GetApplicationVersion() => Format(ApiNames.application, "version");
        public string GetApiVersion() => Format(ApiNames.application, "webapiVersion");
        public string GetBuildInfo() => Format(ApiNames.application, "buildInfo");
        public string ShutdownApplication() => Format(ApiNames.application, "shutdown");
        public string GetApplicationPreferences() => Format(ApiNames.application, "preferences");
        public string SetApplicationPreferences() => Format(ApiNames.application, "setPreferences");
        public string GetDefaultSavePath() => Format(ApiNames.application, "defaultSavePath");
    }
}