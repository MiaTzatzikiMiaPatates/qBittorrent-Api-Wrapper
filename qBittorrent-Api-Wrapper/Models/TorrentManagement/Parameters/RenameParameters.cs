namespace qBittorrent_Api_Wrapper.Models.TorrentManagement.Parameters
{
    public class RenameParameters
    {
        public required string oldPath { get; set; }
        public required string newPath { get; set; }
    }
}
