using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using static System.Net.WebRequestMethods;

namespace qBittorrent_Api_Wrapper.Models.Application
{
    public class ApplicationPreferences
    {
        public string add_trackers { get; set; }
        public bool add_trackers_enabled { get; set; }
        public int alt_dl_limit { get; set; }
        public int alt_up_limit { get; set; }
        public bool alternative_webui_enabled { get; set; }
        public string alternative_webui_path { get; set; }
        public string announce_ip { get; set; }
        public bool announce_to_all_tiers { get; set; }
        public bool announce_to_all_trackers { get; set; }
        public bool anonymous_mode { get; set; }
        public int async_io_threads { get; set; }
        public int auto_delete_mode { get; set; }
        public bool auto_tmm_enabled { get; set; }
        public bool autorun_enabled { get; set; }
        public string autorun_program { get; set; }
        public string banned_IPs { get; set; }
        /// bittorrent_protocol:
        /// Value 	Description
        /// 0 	    TCP and μTP
        /// 1 	    TCP
        /// 2 	    μTP
        public int bittorrent_protocol { get; set; }
        public string bypass_auth_subnet_whitelist { get; set; }
        public bool bypass_auth_subnet_whitelist_enabled { get; set; }
        public bool bypass_local_auth { get; set; }
        public bool category_changed_tmm_enabled { get; set; }
        public int checking_memory_use { get; set; }
        public bool create_subfolder_enabled { get; set; }
        public string current_interface_address { get; set; }
        public string current_network_interface { get; set; }
        public bool dht { get; set; }
        public int disk_cache { get; set; }
        public int disk_cache_ttl { get; set; }
        public int dl_limit { get; set; }
        public bool dont_count_slow_torrents { get; set; }
        public string dyndns_domain { get; set; }
        public bool dyndns_enabled { get; set; }
        public string dyndns_password { get; set; }
        /// dyndns_service:
        /// Value 	Description
        /// 0 	    Use DyDNS
        /// 1 	    Use NOIP
        public int dyndns_service { get; set; }
        public string dyndns_username { get; set; }
        public int embedded_tracker_port { get; set; }
        public bool enable_coalesce_read_write { get; set; }
        public bool enable_embedded_tracker { get; set; }
        public bool enable_multi_connections_from_same_ip { get; set; }
        public bool enable_os_cache { get; set; }
        public bool enable_piece_extent_affinity { get; set; }
        public bool enable_upload_suggestions { get; set; }
        /// encryption:
        /// 0 	Prefer encryption
        /// 1 	Force encryption on
        /// 2 	Force encryption off
        public int encryption { get; set; }
        public string export_dir { get; set; }
        public string export_dir_fin { get; set; }
        public int file_pool_size { get; set; }
        public bool incomplete_files_ext { get; set; }
        public bool ip_filter_enabled { get; set; }
        public string ip_filter_path { get; set; }
        public bool ip_filter_trackers { get; set; }
        public bool limit_lan_peers { get; set; }
        public bool limit_tcp_overhead { get; set; }
        public bool limit_utp_rate { get; set; }
        public int listen_port { get; set; }
        public string locale { get; set; }
        public bool lsd { get; set; }
        public bool mail_notification_auth_enabled { get; set; }
        public string mail_notification_email { get; set; }
        public bool mail_notification_enabled { get; set; }
        public string mail_notification_password { get; set; }
        public string mail_notification_sender { get; set; }
        public string mail_notification_smtp { get; set; }
        public bool mail_notification_ssl_enabled { get; set; }
        public string mail_notification_username { get; set; }
        public int max_active_downloads { get; set; }
        public int max_active_torrents { get; set; }
        public int max_active_uploads { get; set; }
        public int max_connec { get; set; }
        public int max_connec_per_torrent { get; set; }
        public int max_ratio { get; set; }
        /// max_ratio_act:
        /// Value 	Description
        /// 0 	    Pause torrent
        /// 1 	    Remove torrent
        public int max_ratio_act { get; set; }
        public bool max_ratio_enabled { get; set; }
        public int max_seeding_time { get; set; }
        public bool max_seeding_time_enabled { get; set; }
        public int max_uploads { get; set; }
        public int max_uploads_per_torrent { get; set; }
        public int outgoing_ports_max { get; set; }
        public int outgoing_ports_min { get; set; }
        public bool pex { get; set; }
        public bool preallocate_all { get; set; }
        public bool proxy_auth_enabled { get; set; }
        public string proxy_ip { get; set; }
        public string proxy_password { get; set; }
        public bool proxy_peer_connections { get; set; }
        public int proxy_port { get; set; }
        public bool proxy_torrents_only { get; set; }
        /// proxy_type:
        ///  Value 	    Description
        ///  -1         Proxy is disabled
        ///   1 	    HTTP proxy without authentication
        ///   2 	    SOCKS5 proxy without authentication
        ///   3 	    HTTP proxy with authentication
        ///   4 	    SOCKS5 proxy with authentication
        ///   5 	    SOCKS4 proxy without authentication
        public string proxy_type { get; set; }
        public string proxy_username { get; set; }
        public bool queueing_enabled { get; set; }
        public bool random_port { get; set; }
        public bool recheck_completed_torrents { get; set; }
        public bool resolve_peer_countries { get; set; }
        public bool rss_auto_downloading_enabled { get; set; }
        public bool rss_download_repack_proper_episodes { get; set; }
        public int rss_max_articles_per_feed { get; set; }
        public bool rss_processing_enabled { get; set; }
        public int rss_refresh_interval { get; set; }
        public string rss_smart_episode_filters { get; set; }
        public string save_path { get; set; }
        public bool save_path_changed_tmm_enabled { get; set; }
        public int save_resume_data_interval { get; set; }
        /// scan_dirs:
        /// Value                   Description
        /// 0 	                    Download to the monitored folder
        /// 1 	                    Download to the default save path
        /// "/path/to/download/to" 	Download to this path
        public object scan_dirs { get; set; }
        public int schedule_from_hour { get; set; }
        public int schedule_from_min { get; set; }
        public int schedule_to_hour { get; set; }
        public int schedule_to_min { get; set; }
        /// scheduler_days:
        /// Value 	Description
        /// 0 	    Every day
        /// 1 	    Every weekday
        /// 2 	    Every weekend
        /// 3 	    Every Monday
        /// 4 	    Every Tuesday
        /// 5 	    Every Wednesday
        /// 6 	    Every Thursday
        /// 7 	    Every Friday
        /// 8 	    Every Saturday
        /// 9 	    Every Sunday
        public int scheduler_days { get; set; }
        public bool scheduler_enabled { get; set; }
        public int send_buffer_low_watermark { get; set; }
        public int send_buffer_watermark { get; set; }
        public int send_buffer_watermark_factor { get; set; }
        public int slow_torrent_dl_rate_threshold { get; set; }
        public int slow_torrent_inactive_timer { get; set; }
        public int slow_torrent_ul_rate_threshold { get; set; }
        public int socket_backlog_size { get; set; }
        public bool start_paused_enabled { get; set; }
        public int stop_tracker_timeout { get; set; }
        public string temp_path { get; set; }
        public bool temp_path_enabled { get; set; }
        public bool torrent_changed_tmm_enabled { get; set; }
        public int up_limit { get; set; }
        /// upload_choking_algorithm:
        /// Value 	Description
        /// 0 	    Round-robin
        /// 1 	    Fastest upload
        /// 2 	    Anti-leech
        public int upload_choking_algorithm { get; set; }
        /// upload_slots_behavior:
        /// Value 	Description
        /// 0 	    Fixed slots
        /// 1 	    Upload rate based
        public int upload_slots_behavior { get; set; }
        public bool upnp { get; set; }
        public bool use_https { get; set; }
        /// utp_tcp_mixed_mode:
        /// Value 	Description
        /// 0 	    Prefer TCP
        /// 1 	    Peer proportional
        public int utp_tcp_mixed_mode { get; set; }
        public string web_ui_address { get; set; }
        public int web_ui_ban_duration { get; set; }
        public bool web_ui_clickjacking_protection_enabled { get; set; }
        public bool web_ui_csrf_protection_enabled { get; set; }
        public string web_ui_custom_http_headers { get; set; }
        public string web_ui_domain_list { get; set; }
        public bool web_ui_host_header_validation_enabled { get; set; }
        public string web_ui_https_cert_path { get; set; }
        public string web_ui_https_key_path { get; set; }
        public int web_ui_max_auth_fail_count { get; set; }
        public int web_ui_port { get; set; }
        public bool web_ui_secure_cookie_enabled { get; set; }
        public int web_ui_session_timeout { get; set; }
        public bool web_ui_upnp { get; set; }
        public bool web_ui_use_custom_http_headers_enabled { get; set; }
        public string web_ui_username { get; set; }
    }

}