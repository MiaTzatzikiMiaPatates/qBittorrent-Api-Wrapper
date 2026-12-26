using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Search
{
    public class SearchPlugin
    {
        public bool enabled { get; set; }
        public string fullName { get; set; }
        public string name { get; set; }
        public List<Categories> supportedCategories { get; set; }
        public string url { get; set; }
        public string version { get; set; }
    }

    public class Categories
    {
        public string id { get; set; }
        public string name { get; set; }
    }
}
