using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Endpoints.Methods
{
    internal class TorrentManagement : EndpointBase
    {
        public TorrentManagement(string host) : base(host) { }


        public string GetTorrentList() => Format(ApiNames.torrentManagement, "info");
        public string GetTorrentGenericProperties() => Format(ApiNames.torrentManagement, "properties");
        public string GetTorrentTrackers() => Format(ApiNames.torrentManagement, "trackers");
        public string GetTorrentWebSeeds() => Format(ApiNames.torrentManagement, "webseeds");
        public string GetTorrentContents() => Format(ApiNames.torrentManagement, "files");
        public string GetTorrentPiecesStates() => Format(ApiNames.torrentManagement, "pieceStates");
        public string GetTorrentPiecesHashes() => Format(ApiNames.torrentManagement, "pieceHashes");
        public string PauseTorrents() => Format(ApiNames.torrentManagement, "pause");
        public string ResumeTorrents() => Format(ApiNames.torrentManagement, "resume");
        public string DeleteTorrents() => Format(ApiNames.torrentManagement, "delete");
        public string RecheckTorrents() => Format(ApiNames.torrentManagement, "recheck");
        public string ReannounceTorrents() => Format(ApiNames.torrentManagement, "reannounce");
        public string AddNewTorrent() => Format(ApiNames.torrentManagement, "add");
        public string AddTrackersToTorrent() => Format(ApiNames.torrentManagement, "addTrackers");
        public string EditTrackers() => Format(ApiNames.torrentManagement, "editTracker");
        public string RemoveTrackers() => Format(ApiNames.torrentManagement, "removeTrackers");
        public string AddPeers() => Format(ApiNames.torrentManagement, "addPeers");
        public string IncreaseTorrentPriority() => Format(ApiNames.torrentManagement, "increasePrio");
        public string DecreaseTorrentPriority() => Format(ApiNames.torrentManagement, "decreasePrio");
        public string MaximalTorrentPriority() => Format(ApiNames.torrentManagement, "topPrio");
        public string MinimalTorrentPriority() => Format(ApiNames.torrentManagement, "bottomPrio");
        public string SetFilePriority() => Format(ApiNames.torrentManagement, "filePrio");
        public string GetTorrentDownloadLimit() => Format(ApiNames.torrentManagement, "downloadLimit");
        public string SetTorrentDownloadLimit() => Format(ApiNames.torrentManagement, "setDownloadLimit");
        public string SetTorrentShareLimit() => Format(ApiNames.torrentManagement, "setShareLimits");
        public string GetTorrentUploadLimit() => Format(ApiNames.torrentManagement, "uploadLimit");
        public string SetTorrentUploadLimit() => Format(ApiNames.torrentManagement, "setUploadLimit");
        public string SetTorrentLocation() => Format(ApiNames.torrentManagement, "setLocation");
        public string SetTorrentName() => Format(ApiNames.torrentManagement, "rename");
        public string SetTorrentCategory() => Format(ApiNames.torrentManagement, "setCategory");
        public string GetAllCategories() => Format(ApiNames.torrentManagement, "categories");
        public string AddNewCategory() => Format(ApiNames.torrentManagement, "createCategory");
        public string EditCategory() => Format(ApiNames.torrentManagement, "editCategory");
        public string RemoveCategories() => Format(ApiNames.torrentManagement, "removeCategories");
        public string AddTorrentTags() => Format(ApiNames.torrentManagement, "addTags");
        public string RemoveTorrentTags() => Format(ApiNames.torrentManagement, "removeTags");
        public string GetAllTags() => Format(ApiNames.torrentManagement, "tags");
        public string CreateTags() => Format(ApiNames.torrentManagement, "createTags");
        public string DeleteTags() => Format(ApiNames.torrentManagement, "deleteTags");
        public string SetAutomaticTorrentManagement() => Format(ApiNames.torrentManagement, "setAutoManagement");
        public string ToggleSequentialDownload() => Format(ApiNames.torrentManagement, "toggleSequentialDownload");
        public string SetFirstLastPiecePriority() => Format(ApiNames.torrentManagement, "toggleFirstLastPiecePrio");
        public string SetForceStart() => Format(ApiNames.torrentManagement, "setForceStart");
        public string SetSuperSeeding() => Format(ApiNames.torrentManagement, "setSuperSeeding");
        public string RenameTorrent() => Format(ApiNames.torrentManagement, "rename");
        public string RenameFile() => Format(ApiNames.torrentManagement, "renameFile");
        public string RenameFolder() => Format(ApiNames.torrentManagement, "renameFolder");
    }
}
