using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.TorrentManagement
{
    public class TorrentGenericProperties
    {
        public string save_path { get; set; }
        public int creation_date { get; set; }
        public int piece_size { get; set; }
        public string comment { get; set; }
        public int total_wasted { get; set; }
        public float total_uploaded { get; set; }
        public int total_uploaded_session { get; set; }
        public int total_downloaded { get; set; }
        public int total_downloaded_session { get; set; }
        public int up_limit { get; set; }
        public int dl_limit { get; set; }
        public int time_elapsed { get; set; }
        public int seeding_time { get; set; }
        public int nb_connections { get; set; }
        public int nb_connections_limit { get; set; }
        public float share_ratio { get; set; }
        public int addition_date { get; set; }
        public int completion_date { get; set; }
        public string created_by { get; set; }
        public int dl_speed_avg { get; set; }
        public int dl_speed { get; set; }
        public int eta { get; set; }
        public int last_seen { get; set; }
        public int peers { get; set; }
        public int peers_total { get; set; }
        public int pierces_have { get; set; }
        public int pierces_num { get; set; }
        public int reannounce { get; set; }
        public int seeds { get; set; }
        public int seeds_total { get; set; }
        public int total_size { get; set; }
        public int up_speed_avg { get; set; }
        public int up_speed { get; set; }
    }
}
