using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace qBittorrent_Api_Wrapper.Models.Rss
{
    public class RssFeed
    {
        public List<Article> articles { get; set; } = new List<Article>();
        public bool hasError { get; set; }
        public bool isLoading { get; set; }
        public string lastBuildDate { get; set; }
        public string title { get; set; }
        public string uid { get; set; }
        public string url { get; set; }
    }

    public class Article
    {
        public string author { get; set; }
        public string date { get; set; }
        public string description { get; set; }
        public string id { get; set; }
        public string link { get; set; }
        public string title { get; set; }
        public string torrentURL { get; set; }
    }
}
