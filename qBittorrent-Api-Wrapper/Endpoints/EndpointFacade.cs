using qBittorrent_Api_Wrapper.Endpoints.Methods;

namespace qBittorrent_Api_Wrapper
{
    internal class EndpointFacade
    {
        public AuthEndpoint Auth { get; }
        public ApplicationEndpoint Application { get; }
        public LogEndpoint Log { get; }
        public TransferInfoEndpoint TransferInfo { get; }
        public SyncEndpoint Sync { get; }
        public TorrentManagement TorrentManagement { get; }
        public RssEndpoint Rss { get; }
        public SearchEndpoint Search { get; }

        public EndpointFacade(string host)
        {
            Auth = new AuthEndpoint(host);
            Application = new ApplicationEndpoint(host);
            Log = new LogEndpoint(host);
            TransferInfo = new TransferInfoEndpoint(host);
            Sync = new SyncEndpoint(host);
            TorrentManagement = new TorrentManagement(host);
            Rss = new RssEndpoint(host);
            Search = new SearchEndpoint(host);
        }
    }
}
