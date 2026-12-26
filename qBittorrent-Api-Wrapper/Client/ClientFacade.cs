using qBittorrent_Api_Wrapper.Client.Methods;
using qBittorrent_Api_Wrapper.ClientRequests.Methods;

namespace qBittorrent_Api_Wrapper.ClientRequests
{
    internal class ClientFacade
    {
        public ApplicationClient Application { get; }
        public LogClient Log { get; }
        public SyncClient Sync { get; }
        public TorrentManagementClient TorrentManagement { get; }
        public TransferInfoClient TransferInfo { get; }
        public AuthenticateClient Authenticate { get; }
        public RssClient RssClient { get; }
        public SearchClient SearchClient { get; }

        public ClientFacade(ClientBase client)
        {
            Application = new ApplicationClient(client);
            Log = new LogClient(client);
            Sync = new SyncClient(client);
            TorrentManagement = new TorrentManagementClient(client);
            TransferInfo = new TransferInfoClient(client);
            Authenticate = new AuthenticateClient(client);
            RssClient = new RssClient(client);
            SearchClient = new SearchClient(client);
        }
    }
}
