using qBittorrent_Api_Wrapper.ClientRequests;
using qBittorrent_Api_Wrapper.Models.Application;
using qBittorrent_Api_Wrapper.Models.Log;
using qBittorrent_Api_Wrapper.Models.Management;
using qBittorrent_Api_Wrapper.Models.Rss;
using qBittorrent_Api_Wrapper.Models.Search;
using qBittorrent_Api_Wrapper.Models.Sync;
using qBittorrent_Api_Wrapper.Models.TorrentManagement;
using qBittorrent_Api_Wrapper.Models.TorrentManagement.Parameters;
using qBittorrent_Api_Wrapper.Models.TransferInfo;
using System.Net;

namespace qBittorrent_Api_Wrapper
{
    public class qBittorrentApi
    {
        private readonly ClientFacade client;
        private readonly EndpointFacade endpoints;

        public qBittorrentApi(string user = "admin", string password = "adminadmin", string host = "http://localhost", string port = "8080")
        {
            endpoints = new EndpointFacade($"{host}:{port}");
            client = new ClientFacade(new ClientBase(user, password, endpoints.Auth.Login()));
        }

        #region Auth

        //public void Authenticate()
        //{
        //    _client.Authenticate(endpoints.Auth.Login());
        //}

        public void Logout()
        {
            client.Authenticate.Logout(endpoints.Auth.Logout());
        }

        #endregion

        #region Application

        public async Task<string?> GetApplicationVersion()
        {
            return await client.Application.GetApplicationVersion(endpoints.Application.GetApplicationVersion());
        }

        public async Task<string?> GetApiVersion()
        {
            return await client.Application.GetApiVersion(endpoints.Application.GetApiVersion());
        }

        public async Task<BuildInfo?> GetBuildInfo()
        {
            return await client.Application.GetBuildInfo(endpoints.Application.GetBuildInfo());
        }

        public async Task Shutdown()
        {
            await client.Application.ShutDown(endpoints.Application.ShutdownApplication());
        }

        public async Task<ApplicationPreferences?> GetApplicationPreferences()
        {
            return await client.Application.GetApplicationPreferences(endpoints.Application.GetApplicationPreferences());
        }

        public async Task<(HttpStatusCode, IReadOnlyDictionary<string, object>)?> SetApplicationPreferences(Dictionary<string, object> data)
        {
            return await client.Application.SetApplicationPreferences(endpoints.Application.SetApplicationPreferences(), data);
        }

        public async Task<string?> GetDefaultSavePath()
        {
            return await client.Application.GetDefaultSavePath(endpoints.Application.GetDefaultSavePath());
        }

        #endregion

        #region Log 

        public async Task<List<Log>?> GetLog(Dictionary<string, object>? data = null)
        {
            return await client.Log.GetLog(endpoints.Log.GetLog(), data);
        }

        public async Task<List<PeerLog>?> GetPeerLog()
        {
            return await client.Log.GetPeerLog(endpoints.Log.GetPeerLog());
        }

        #endregion

        #region Sync

        public async Task<MainData?> GetMainData()
        {
            return await client.Sync.GetMainData(endpoints.Sync.MainData());
        }

        public async Task<TorrentPeers?> GetTorrentPeersData(string hash)
        {
            return await client.Sync.GetTorrentPeersData(endpoints.Sync.TorrentPeersData(), hash);
        }

        #endregion

        #region Transfer Info

        public async Task<GlobalTransferInfo?> GetGlobalTransferInfo()
        {
            return await client.TransferInfo.GetGlobalTransferInfo(endpoints.TransferInfo.GlobalTransferInfo());
        }

        public async Task<string?> GetAlternativeSpeedLimit()
        {
            return await client.TransferInfo.GetAlternativeSpeedLimitState(endpoints.TransferInfo.AlternativeSpeedLimitsState());
        }

        public async Task ToggleAlternativeSpeedLimits()
        {
            await client.TransferInfo.ToggleAlternativeSpeedLimits(endpoints.TransferInfo.ToggleAlternativeSpeedLimits());
        }

        public async Task<string?> GetGlobalDownloadLimit()
        {
            return await client.TransferInfo.GetGlobalDownloadLimit(endpoints.TransferInfo.GetGlobalDownloadLimit());
        }

        public async Task<(HttpResponseMessage, IReadOnlyDictionary<string, string>)> SetGlobalDownloadLimit(int download_limit)
        {
            return await client.TransferInfo.SetGlobalDownloadLimit(endpoints.TransferInfo.SetGlobalDownloadLimit(), download_limit);
        }

        public async Task<string?> GetGlobalUploadLimit()
        {
            return await client.TransferInfo.GetGlobalUploadLimit(endpoints.TransferInfo.GetGlobalUploadLimit());
        }

        public async Task<(HttpResponseMessage, IReadOnlyDictionary<string, string>)> SetGlobalUploadLimit(int upload_limit)
        {
            return await client.TransferInfo.SetGlobalDownloadLimit(endpoints.TransferInfo.SetGlobalUpdateLimit(), upload_limit);
        }

        public async Task BanPeers<T>(T peers)
        {
            await client.TransferInfo.BanPeers(endpoints.TransferInfo.BanPeer(), peers);
        }

        #endregion

        #region Torrent Management

        public async Task<IEnumerable<TorrentList>?> GetTorrenList(IEnumerable<KeyValuePair<string, object>>? parameters = null)
        {
            return await client.TorrentManagement.GetTorrentList(endpoints.TorrentManagement.GetTorrentList(), parameters);
        }

        public async Task<TorrentGenericProperties?> GetTorrentGenericProperties(string hash)
        {
            return await client.TorrentManagement.GetTorrentGenericProperties(endpoints.TorrentManagement.GetTorrentGenericProperties(), hash);
        }

        public async Task<IEnumerable<TorrentTrackers>?> GetTorrentTrackers(string hash)
        {
            return await client.TorrentManagement.GetTorrentTracker(endpoints.TorrentManagement.GetTorrentTrackers(), hash);
        }

        public async Task<IEnumerable<TorrentWebSeeds>?> GetTorrentWebSeeds(string hash)
        {
            return await client.TorrentManagement.GetTorrentWebSeeds(endpoints.TorrentManagement.GetTorrentWebSeeds(), hash);
        }

        public async Task<IEnumerable<TorrentContents>?> GetTorrentContents(string hash)
        {
            return await client.TorrentManagement.GetTorrentContents(endpoints.TorrentManagement.GetTorrentContents(), hash);
        }

        public async Task<IEnumerable<int>?> GetTorrentPieceStates(string hash)
        {
            return await client.TorrentManagement.GetTorrentPieceStates(endpoints.TorrentManagement.GetTorrentPiecesStates(), hash);
        }

        public async Task<IEnumerable<string>?> GetTorrentPieceHashes(string hash)
        {
            return await client.TorrentManagement.GetTorrentPieceHashes(endpoints.TorrentManagement.GetTorrentPiecesHashes(), hash);
        }

        public async Task PauseTorrents()
        {
            await client.TorrentManagement.PauseTorrents(endpoints.TorrentManagement.PauseTorrents(), "all");
        }

        public async Task PauseTorrents(string hash)
        {
            await client.TorrentManagement.PauseTorrents(endpoints.TorrentManagement.PauseTorrents(), hash);
        }

        public async Task PauseTorrents(IEnumerable<string> hashes)
        {
            await client.TorrentManagement.PauseTorrents(endpoints.TorrentManagement.PauseTorrents(), hashes);
        }

        public async Task ResumeTorrents()
        {
            await client.TorrentManagement.ResumeTorrents(endpoints.TorrentManagement.ResumeTorrents(), "all");
        }

        public async Task ResumeTorrents(string hash)
        {
            await client.TorrentManagement.ResumeTorrents(endpoints.TorrentManagement.ResumeTorrents(), hash);
        }

        public async Task ResumeTorrents(IEnumerable<string> hashes)
        {
            await client.TorrentManagement.ResumeTorrents(endpoints.TorrentManagement.ResumeTorrents(), hashes);
        }

        public async Task DeleteTorrents(bool deleteFiles)
        {
            await client.TorrentManagement.DeleteTorrents(endpoints.TorrentManagement.DeleteTorrents(), "all", deleteFiles);
        }

        public async Task DeleteTorrents(string hash, bool deleteFiles)
        {
            await client.TorrentManagement.DeleteTorrents(endpoints.TorrentManagement.DeleteTorrents(), hash, deleteFiles);
        }

        public async Task DeleteTorrents(IEnumerable<string> hashes, bool deleteFiles)
        {
            await client.TorrentManagement.DeleteTorrents(endpoints.TorrentManagement.DeleteTorrents(), hashes, deleteFiles);
        }

        public async Task RecheckTorrenst()
        {
            await client.TorrentManagement.RecheckTorrents(endpoints.TorrentManagement.RecheckTorrents(), "all");
        }

        public async Task RecheckTorrenst(string hash)
        {
            await client.TorrentManagement.RecheckTorrents(endpoints.TorrentManagement.RecheckTorrents(), hash);
        }

        public async Task RecheckTorrenst(IEnumerable<string> hashes)
        {
            await client.TorrentManagement.RecheckTorrents(endpoints.TorrentManagement.RecheckTorrents(), hashes);
        }

        public async Task ReannounceTorrents()
        {
            await client.TorrentManagement.ReannounceTorrents(endpoints.TorrentManagement.ReannounceTorrents(), "all");
        }

        public async Task ReannounceTorrents(string hash)
        {
            await client.TorrentManagement.ReannounceTorrents(endpoints.TorrentManagement.ReannounceTorrents(), hash);
        }

        public async Task ReannounceTorrents(IEnumerable<string> hashes)
        {
            await client.TorrentManagement.ReannounceTorrents(endpoints.TorrentManagement.ReannounceTorrents(), hashes);
        }

        public async Task<HttpResponseMessage> AddTorrent(string torrent, IEnumerable<KeyValuePair<string, string>>? parameters = null)
        {
            return await client.TorrentManagement.AddTorrent(endpoints.TorrentManagement.AddNewTorrent(), torrent, parameters);
        }

        public async Task<HttpResponseMessage> AddTorrent(IEnumerable<string> torrents, IEnumerable<KeyValuePair<string, string>>? parameters = null)
        {
            return await client.TorrentManagement.AddTorrent(endpoints.TorrentManagement.AddNewTorrent(), torrents, parameters);
        }

        public async Task<HttpResponseMessage> AddTrackers(string hash, string tracker)
        {
            return await client.TorrentManagement.AddTrackers(endpoints.TorrentManagement.AddTrackersToTorrent(), hash, tracker);
        }

        public async Task AddTrackers(string hash, IEnumerable<string> trackers)
        {
            await client.TorrentManagement.AddTrackers(endpoints.TorrentManagement.AddTrackersToTorrent(), hash, trackers);
        }

        public async Task<HttpResponseMessage> EditTrackers(string hash, string oldUrl, string newUrl)
        {
            return await client.TorrentManagement.EditTrackers(endpoints.TorrentManagement.EditTrackers(), hash, oldUrl, newUrl);
        }

        public async Task<HttpResponseMessage> RemoveTrackers(string hash, string tracker)
        {
            return await client.TorrentManagement.RemoveTrackers(endpoints.TorrentManagement.RemoveTrackers(), hash, tracker);
        }

        public async Task<HttpResponseMessage> RemoveTrackers(string hash, IEnumerable<string> trackers)
        {
            return await client.TorrentManagement.RemoveTrackers(endpoints.TorrentManagement.RemoveTrackers(), hash, trackers);
        }

        public async Task<HttpResponseMessage> AddPeers(string hashes, string peers)
        {
            return await client.TorrentManagement.AddPeers(endpoints.TorrentManagement.AddPeers(), hashes, peers);
        }

        public async Task<HttpResponseMessage> AddPeers(string hashes, IEnumerable<string> peers)
        {
            return await client.TorrentManagement.AddPeers(endpoints.TorrentManagement.AddPeers(), hashes, peers);
        }

        public async Task<HttpResponseMessage> AddPeers(IEnumerable<string> hashes, string peers)
        {
            return await client.TorrentManagement.AddPeers(endpoints.TorrentManagement.AddPeers(), hashes, peers);
        }

        public async Task<HttpResponseMessage> AddPeers(IEnumerable<string> hashes, IEnumerable<string> peers)
        {
            return await client.TorrentManagement.AddPeers(endpoints.TorrentManagement.AddPeers(), hashes, peers);
        }

        public async Task<HttpResponseMessage> IncreaseTorrentPriority(string hashes)
        {
            return await client.TorrentManagement.IncreaseTorrentPriority(endpoints.TorrentManagement.IncreaseTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> IncreaseTorrentPriority(IEnumerable<string> hashes)
        {
            return await client.TorrentManagement.IncreaseTorrentPriority(endpoints.TorrentManagement.IncreaseTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> IncreaseTorrentPriority()
        {
            return await client.TorrentManagement.IncreaseTorrentPriority(endpoints.TorrentManagement.IncreaseTorrentPriority(), "all");
        }

        public async Task<HttpResponseMessage> DecreaseTorrentPriority(string hashes)
        {
            return await client.TorrentManagement.DecreaseTorrentPriority(endpoints.TorrentManagement.DecreaseTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> DecreaseTorrentPriority(IEnumerable<string> hashes)
        {
            return await client.TorrentManagement.DecreaseTorrentPriority(endpoints.TorrentManagement.DecreaseTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> DecreaseTorrentPriority()
        {
            return await client.TorrentManagement.DecreaseTorrentPriority(endpoints.TorrentManagement.DecreaseTorrentPriority(), "all");
        }

        public async Task<HttpResponseMessage> MaximalTorrentPriority(string hashes)
        {
            return await client.TorrentManagement.MaximalTorrentPriority(endpoints.TorrentManagement.MaximalTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> MaximalTorrentPriority(IEnumerable<string> hashes)
        {
            return await client.TorrentManagement.MaximalTorrentPriority(endpoints.TorrentManagement.MaximalTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> MaximalTorrentPriority()
        {
            return await client.TorrentManagement.MaximalTorrentPriority(endpoints.TorrentManagement.MaximalTorrentPriority(), "all");
        }   

        public async Task<HttpResponseMessage> MinimalTorrentPriority(string hashes)
        {
            return await client.TorrentManagement.MinimalTorrentPriority(endpoints.TorrentManagement.MinimalTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> MinimalTorrentPriority(IEnumerable<string> hashes)
        {
            return await client.TorrentManagement.MinimalTorrentPriority(endpoints.TorrentManagement.MinimalTorrentPriority(), hashes);
        }

        public async Task<HttpResponseMessage> MinimalTorrentPriority()
        {
            return await client.TorrentManagement.MinimalTorrentPriority(endpoints.TorrentManagement.MinimalTorrentPriority(), "all");
        }

        public async Task<HttpResponseMessage> SetFilePriority(string hash, int id, int priority)
        {
            return await client.TorrentManagement.SetFilePriority(endpoints.TorrentManagement.SetFilePriority(), hash, id, priority);
        }

        public async Task<HttpResponseMessage> SetFilePriority(string hash, IEnumerable<int> ids, int priority)
        {
            return await client.TorrentManagement.SetFilePriority(endpoints.TorrentManagement.SetFilePriority(), hash, ids, priority);
        }

        public async Task<HttpResponseMessage> SetFilePriority(string hash, IEnumerable<int> ids, string priority)
        {
            return await client.TorrentManagement.SetFilePriority(endpoints.TorrentManagement.SetFilePriority(), hash, ids, priority);
        }

        public async Task<HttpResponseMessage> SetFilePriority(string hash, int id, string priority)
        {
            return await client.TorrentManagement.SetFilePriority(endpoints.TorrentManagement.SetFilePriority(), hash, id, priority);
        }

        public async Task<string> GetTorrentDownloadLimit(string hash)
        {
            return await client.TorrentManagement.GetTorrentDownloadLimit(endpoints.TorrentManagement.GetTorrentDownloadLimit(), hash);
        }

        public async Task<string> GetTorrentDownloadLimit(IEnumerable<string> hashes)
        {
            return await client.TorrentManagement.GetTorrentDownloadLimit(endpoints.TorrentManagement.GetTorrentDownloadLimit(), hashes);
        }

        public async Task<string> GetTorrentDownloadLimit()
        {
            return await client.TorrentManagement.GetTorrentDownloadLimit(endpoints.TorrentManagement.GetTorrentDownloadLimit(), "all");
        }

        public async Task<HttpResponseMessage> SetTorrentDownloadLimit(string hash, int limit)
        {
            return await client.TorrentManagement.SetTorrentDownloadLimit(endpoints.TorrentManagement.SetTorrentDownloadLimit(), hash, limit);
        }

        public async Task<HttpResponseMessage> SetTorrentDownloadLimit(IEnumerable<string> hashes, int limit)
        {
            return await client.TorrentManagement.SetTorrentDownloadLimit(endpoints.TorrentManagement.SetTorrentDownloadLimit(), hashes, limit);
        }

        public async Task<HttpResponseMessage> SetTorrentDownloadLimit(int limit)
        {
            return await client.TorrentManagement.SetTorrentDownloadLimit(endpoints.TorrentManagement.SetTorrentDownloadLimit(), "all", limit);
        }

        public async Task<HttpResponseMessage> SetTorrentShareLimit(string hashes, TorrentShareLimitParameters parameters)
        {
            return await client.TorrentManagement.SetTorrentShareLimit(endpoints.TorrentManagement.SetTorrentShareLimit(), hashes, parameters);
        }

        //public async Task<HttpResponseMessage> SetTorrentShareLimit(IEnumerable<string> hashes, IEnumerable<KeyValuePair<string, object>> parameters)
        //{
        //    return await client.TorrentManagement.SetTorrentShareLimit(endpoints.TorrentManagement.SetTorrentShareLimit(), hashes, parameters);
        //}

        //public async Task<HttpResponseMessage> SetTorrentShareLimit(IEnumerable<KeyValuePair<string, object>> parameters)
        //{
        //    return await client.TorrentManagement.SetTorrentShareLimit(endpoints.TorrentManagement.SetTorrentShareLimit(), "all", parameters);
        //}

        public async Task<string> GetTorrentUploadLimit(string hash)
        {
            return await client.TorrentManagement.GetTorrentUploadLimit(endpoints.TorrentManagement.GetTorrentUploadLimit(), hash);
        }

        public async Task<string> GetTorrentUploadLimit(IEnumerable<string> hashes)
        {
            return await client.TorrentManagement.GetTorrentUploadLimit(endpoints.TorrentManagement.GetTorrentUploadLimit(), hashes);
        }

        public async Task<string> GetTorrentUploadLimit()
        {
            return await client.TorrentManagement.GetTorrentUploadLimit(endpoints.TorrentManagement.GetTorrentUploadLimit(), "all");
        }

        public async Task<HttpResponseMessage> SetTorrentUploadLimit(string hash, int limit)
        {
            return await client.TorrentManagement.SetTorrentUploadLimit(endpoints.TorrentManagement.SetTorrentUploadLimit(), hash, limit);
        }

        public async Task<HttpResponseMessage> SetTorrentUploadLimit(IEnumerable<string> hashes, int limit)
        {
            return await client.TorrentManagement.SetTorrentUploadLimit(endpoints.TorrentManagement.SetTorrentUploadLimit(), hashes, limit);
        }

        public async Task<HttpResponseMessage> SetTorrentUploadLimit(int limit)
        {
            return await client.TorrentManagement.SetTorrentUploadLimit(endpoints.TorrentManagement.SetTorrentUploadLimit(), "all", limit);
        }

        public async Task<HttpResponseMessage> SetTorrentLocation(string hash, string location)
        {
            return await client.TorrentManagement.SetTorrentLocation(endpoints.TorrentManagement.SetTorrentLocation(), hash, location);
        }

        public async Task<HttpResponseMessage> SetTorrentLocation(IEnumerable<string> hashes, string location)
        {
            return await client.TorrentManagement.SetTorrentLocation(endpoints.TorrentManagement.SetTorrentLocation(), hashes, location);
        }

        public async Task<HttpResponseMessage> SetTorrentLocation(string location)
        {
            return await client.TorrentManagement.SetTorrentLocation(endpoints.TorrentManagement.SetTorrentLocation(), "all", location);
        }

        public async Task<HttpResponseMessage> SetTorrentName(string hash, string name)
        {
            return await client.TorrentManagement.SetTorrentName(endpoints.TorrentManagement.SetTorrentName(), hash, name);
        }

        public async Task<HttpResponseMessage> SetTorrentCategory(string hashes, string category)
        {
            return await client.TorrentManagement.SetTorrentCategory(endpoints.TorrentManagement.SetTorrentCategory(), hashes, category);
        }

        public async Task<HttpResponseMessage> SetTorrentCategory(IEnumerable<string> hashes, string category)
        {
            return await client.TorrentManagement.SetTorrentCategory(endpoints.TorrentManagement.SetTorrentCategory(), hashes, category);
        }

        public async Task<HttpResponseMessage> SetTorrentCategory(string category)
        {
            return await client.TorrentManagement.SetTorrentCategory(endpoints.TorrentManagement.SetTorrentCategory(), "all", category);
        }

        public async Task<IEnumerable<KeyValuePair<string, TorrentCategory>>?> GetTorrentCategories()
        {
            return await client.TorrentManagement.GetTorrentCategories(endpoints.TorrentManagement.GetAllCategories());
        }

        public async Task<HttpResponseMessage> AddCategory(string category, string savePath = "")
        {
            return await client.TorrentManagement.AddNewCategory(endpoints.TorrentManagement.AddNewCategory(), category, savePath);
        }

        public async Task<HttpResponseMessage> EditCategory(string category, string savePath)
        {
            return await client.TorrentManagement.EditCategory(endpoints.TorrentManagement.EditCategory(), category, savePath);
        }
        
        public async Task<HttpResponseMessage> RemoveCategories(string category)
        {
            return await client.TorrentManagement.RemoveCategories(endpoints.TorrentManagement.RemoveCategories(), category);
        }

        public async Task<HttpResponseMessage> RemoveCategories(IEnumerable<string> categories)
        {
            return await client.TorrentManagement.RemoveCategories(endpoints.TorrentManagement.RemoveCategories(), categories);
        }

        public async Task<HttpResponseMessage> AddTorrentTags(string hash, string tag)
        {
            return await client.TorrentManagement.AddTorrentTags(endpoints.TorrentManagement.AddTorrentTags(), hash, tag);
        }

        public async Task<HttpResponseMessage> AddTorrentTags(IEnumerable<string> hashes, string tag)
        {
            return await client.TorrentManagement.AddTorrentTags(endpoints.TorrentManagement.AddTorrentTags(), hashes, tag);
        }

        public async Task<HttpResponseMessage> AddTorrentTags(string hash, IEnumerable<string> tags)
        {
            return await client.TorrentManagement.AddTorrentTags(endpoints.TorrentManagement.AddTorrentTags(), hash, tags);
        }

        public async Task<HttpResponseMessage> AddTorrentTags(IEnumerable<string> hashes, IEnumerable<string> tags)
        {
            return await client.TorrentManagement.AddTorrentTags(endpoints.TorrentManagement.AddTorrentTags(), hashes, tags);
        }

        public async Task<HttpResponseMessage> RemoveTorrentTags(string hash, string tag)
        {
            return await client.TorrentManagement.RemoveTorrentTags(endpoints.TorrentManagement.RemoveTorrentTags(), hash, tag);
        }

        public async Task<HttpResponseMessage> RemoveTorrentTags(IEnumerable<string> hashes, string tag)
        {
            return await client.TorrentManagement.RemoveTorrentTags(endpoints.TorrentManagement.RemoveTorrentTags(), hashes, tag);
        }

        public async Task<HttpResponseMessage> RemoveTorrentTags(string hash, IEnumerable<string> tags)
        {
            return await client.TorrentManagement.RemoveTorrentTags(endpoints.TorrentManagement.RemoveTorrentTags(), hash, tags);
        }

        public async Task<HttpResponseMessage> RemoveTorrentTags(IEnumerable<string> hashes, IEnumerable<string> tags)
        {
            return await client.TorrentManagement.RemoveTorrentTags(endpoints.TorrentManagement.RemoveTorrentTags(), hashes, tags);
        }

        public async Task<IEnumerable<string>?> GetAllTags()
        {
            return await client.TorrentManagement.GetAllTags(endpoints.TorrentManagement.GetAllTags());
        }

        public async Task CreateTags(string tag)
        {
            await client.TorrentManagement.CreateTags(endpoints.TorrentManagement.CreateTags(), tag);
        }

        public async Task CreateTags(IEnumerable<string> tags)
        {
            await client.TorrentManagement.CreateTags(endpoints.TorrentManagement.CreateTags(), tags);
        }

        public async Task DeleteTags(string tag)
        {
            await client.TorrentManagement.DeleteTags(endpoints.TorrentManagement.DeleteTags(), tag);
        }

        public async Task DeleteTags(IEnumerable<string> tags)
        {
            await client.TorrentManagement.DeleteTags(endpoints.TorrentManagement.DeleteTags(), tags);
        }

        public async Task SetAutomaticTorrentManagement(string hash, bool enable)
        {
            await client.TorrentManagement.SetAutomaticTorrentManagement(endpoints.TorrentManagement.SetAutomaticTorrentManagement(), hash, enable);
        }

        public async Task SetAutomaticTorrentManagement(IEnumerable<string> hashes, bool enable)
        {
            await client.TorrentManagement.SetAutomaticTorrentManagement(endpoints.TorrentManagement.SetAutomaticTorrentManagement(), hashes, enable);
        }

        public async Task SetAutomaticTorrentManagement(bool enable)
        {
            await client.TorrentManagement.SetAutomaticTorrentManagement(endpoints.TorrentManagement.SetAutomaticTorrentManagement(), "all", enable);
        }

        public async Task ToggleSequentialDownload(string hash)
        {
            await client.TorrentManagement.ToggleSequentialDownload(endpoints.TorrentManagement.ToggleSequentialDownload(), hash);
        }

        public async Task ToggleSequentialDownload(IEnumerable<string> hashes)
        {
            await client.TorrentManagement.ToggleSequentialDownload(endpoints.TorrentManagement.ToggleSequentialDownload(), hashes);
        }

        public async Task ToggleSequentialDownload()
        {
            await client.TorrentManagement.ToggleSequentialDownload(endpoints.TorrentManagement.ToggleSequentialDownload(), "all");
        }

        public async Task SetFirstLastPiecePriority(string hash)
        {
            await client.TorrentManagement.SetFirstLastPiecePriority(endpoints.TorrentManagement.SetFirstLastPiecePriority(), hash);
        }

        public async Task SetFirstLastPiecePriority(IEnumerable<string> hashes)
        {
            await client.TorrentManagement.SetFirstLastPiecePriority(endpoints.TorrentManagement.SetFirstLastPiecePriority(), hashes);
        }

        public async Task SetFirstLastPiecePriority()
        {
            await client.TorrentManagement.SetFirstLastPiecePriority(endpoints.TorrentManagement.SetFirstLastPiecePriority(), "all");
        }

        public async Task SetForceStart(string hash, bool forceStart)
        {
            await client.TorrentManagement.SetForceStart(endpoints.TorrentManagement.SetForceStart(), hash, forceStart);
        }

        public async Task SetForceStart(IEnumerable<string> hashes, bool forceStart)
        {
            await client.TorrentManagement.SetForceStart(endpoints.TorrentManagement.SetForceStart(), hashes, forceStart);
        }

        public async Task SetForceStart(bool forceStart)
        {
            await client.TorrentManagement.SetForceStart(endpoints.TorrentManagement.SetForceStart(), "all", forceStart);
        }

        public async Task SetSuperSeeding(string hash, bool superSeeding)
        {
            await client.TorrentManagement.SetSuperSeeding(endpoints.TorrentManagement.SetSuperSeeding(), hash, superSeeding);
        }

        public async Task SetSuperSeeding(IEnumerable<string> hashes, bool superSeeding)
        {
            await client.TorrentManagement.SetSuperSeeding(endpoints.TorrentManagement.SetSuperSeeding(), hashes, superSeeding);
        }

        public async Task SetSuperSeeding(bool superSeeding)
        {
            await client.TorrentManagement.SetSuperSeeding(endpoints.TorrentManagement.SetSuperSeeding(), "all", superSeeding);
        }

        // Rename for the qBittorrent client
        public async Task<HttpResponseMessage> RenameTorrent(string hash, string name)
        {
            return await client.TorrentManagement.RenameTorrent(endpoints.TorrentManagement.RenameTorrent(), hash, name);
        }

        // Rename for the local files
        public async Task<HttpResponseMessage> RenameFile(string hash, RenameParameters parameters)
        {
            return await client.TorrentManagement.RenameFile(endpoints.TorrentManagement.RenameFile(), hash, parameters);
        }

        // Rename for the folder
        public async Task<HttpResponseMessage> RenameFolder(string hash, RenameParameters parameters)
        {
            return await client.TorrentManagement.RenameFolder(endpoints.TorrentManagement.RenameFolder(), hash, parameters);
        }

        #endregion

        #region RSS

        public async Task<HttpResponseMessage> AddFolder(string path)
        {
            return await client.RssClient.AddFolder(endpoints.Rss.AddFolder(), path);
        }

        public async Task<HttpResponseMessage> AddFeed(string urlRssFeed, string? path = null)
        {
            return await client.RssClient.AddFeed(endpoints.Rss.AddFeed(), urlRssFeed, path);
        }

        public async Task<HttpResponseMessage> RemoveFeed(string path)
        {
            return await client.RssClient.RemoveFeed(endpoints.Rss.RemoveItem(), path);
        }

        public async Task<HttpResponseMessage> MoveFeed(string itemPath, string destPath)
        {
            return await client.RssClient.MoveFeed(endpoints.Rss.MoveItem(), itemPath, destPath);
        }

        public async Task<Dictionary<string, Dictionary<string, string>>?> GetAllItems()
        {
            return await client.RssClient.GetAllItems(endpoints.Rss.GetAllItems());
        }

        public async Task<Dictionary<string, RssFeed>?> GetAllItemsWithData()
        {
            return await client.RssClient.GetAllItems(endpoints.Rss.GetAllItems(), true);
        }

        // articleId is given from GetAllFeedsWithData()
        public async Task<HttpResponseMessage> MarkAsRead(string itemPath, string? articleId = null)
        {
            return await client.RssClient.MarkAsRead(endpoints.Rss.MarkAsRead(), itemPath, articleId);
        }

        public async Task<HttpResponseMessage> RefreshItem(string itemPath)
        {
            return await client.RssClient.RefreshItem(endpoints.Rss.RefreshItem(), itemPath);
        }

        public async Task<HttpResponseMessage> SetAutoDownloadingRule(string ruleName, RssRulesDefinition ruleDef)
        {
            return await client.RssClient.SetAutoDownloadingRule(endpoints.Rss.SetAutoDownloadingRule(), ruleName, ruleDef);
        }

        public async Task<HttpResponseMessage> RenameAutoDownloadingRule(string ruleName, string newRuleName)
        {
            return await client.RssClient.RenameAutoDownloadingRule(endpoints.Rss.RenameAutoDownloadingRule(), ruleName, newRuleName);
        }

        public async Task<HttpResponseMessage> RemoveAutoDownloadingRule(string ruleName)
        {
            return await client.RssClient.RemoveAutoDownloadingRule(endpoints.Rss.RemoveAutoDownloadingRule(), ruleName);
        }

        public async Task<Dictionary<string, RssRulesDefinition>> GetAllAutoDownloadingRules()
        {
            return await client.RssClient.GetAllAutoDownloadingRules(endpoints.Rss.GetAllAutoDownloadingRules());
        }

        public async Task<IEnumerable<KeyValuePair<string, IEnumerable<string>>>> GetArticlesByRule(string ruleName)
        {
            return await client.RssClient.GetArticlesByRule(endpoints.Rss.GetAllArticlesMatchingRule(), ruleName);
        }
        #endregion

        #region Search

        public async Task<int> StartSearch(string pattern, string plugins, string category)
        {
            return await client.SearchClient.StartSearch(endpoints.Search.StartSearch(), pattern, plugins, category);
        }

        public async Task<int> StartSearch(string pattern, IEnumerable<string> plugins, string category)
        {
            return await client.SearchClient.StartSearch(endpoints.Search.StartSearch(), pattern, plugins, category);
        }

        public async Task<HttpResponseMessage> StopSearch(int id)
        {
            return await client.SearchClient.StopSearch(endpoints.Search.StopSearch(), id);
        }

        public async Task<IEnumerable<SearchStatus>?> GetSearchStatus(int? id = null)
        {
            return await client.SearchClient.GetSearchStatus(endpoints.Search.GetSearchStatus(), id);
        }

        public async Task<SearchResult?> GetSearchResult(int id, int? limit = null, int? offset = null)
        {
            return await client.SearchClient.GetSearchResults(endpoints.Search.GetSearchResults(), id, limit, offset);
        }
        public async Task<HttpResponseMessage> DeleteSearch(int id)
        {
            return await client.SearchClient.DeleteSearch(endpoints.Search.DeleteSearch(), id);
        }

        public async Task<IEnumerable<SearchPlugin>?> GetSearchPlugins()
        {
            return await client.SearchClient.GetSearchPlugins(endpoints.Search.GetSearchPlugins());
        }

        public async Task<HttpResponseMessage> InstallSearchPlugin(string source)
        {
            return await client.SearchClient.InstallSearchPlugin(endpoints.Search.InstallSearchPlugin(), source);
        }

        public async Task<HttpResponseMessage> InstallSearchPlugin(IEnumerable<string> sources)
        {
            return await client.SearchClient.InstallSearchPlugin(endpoints.Search.InstallSearchPlugin(), sources);
        }

        public async Task<HttpResponseMessage> UninstallSearchPlugin(string name)
        {
            return await client.SearchClient.UninstallSearchPlugin(endpoints.Search.UninstallSearchPlugin(), name);
        }

        public async Task<HttpResponseMessage> UninstallSearchPlugin(IEnumerable<string> names)
        {
            return await client.SearchClient.UninstallSearchPlugin(endpoints.Search.UninstallSearchPlugin(), names);
        }

        public async Task<HttpResponseMessage> EnableSearchPlugin(string name,  bool enable)
        {
            return await client.SearchClient.EnableSearchPlugin(endpoints.Search.EnableSearchPlugin(), name, enable);
        }
        public async Task<HttpResponseMessage> EnableSearchPlugin(IEnumerable<string> names, bool enable)
        {
            return await client.SearchClient.EnableSearchPlugin(endpoints.Search.EnableSearchPlugin(), names, enable);
        }

        public async Task<HttpResponseMessage> UpdateSearchPlugins()
        {
            return await client.SearchClient.UpdateSearchPlugins(endpoints.Search.UpdateSearchPlugin());
        }

        #endregion
    }
}
