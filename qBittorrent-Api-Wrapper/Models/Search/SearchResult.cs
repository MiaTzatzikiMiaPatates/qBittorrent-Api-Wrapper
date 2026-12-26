using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Search
{
    public class SearchResult
    {
        public List<ResultsFields> results { get; set; }
        public string status { get; set; }
        public int total { get; set; }
    }

    public class ResultsFields
    {
        public string descrLink { get; set; }
        public string fileName { get; set; }
        public long fileSize { get; set; }
        public string fileUrl { get; set; }
        public int nbLeechers { get; set; }
        public int nbSeeders { get; set; }
        public string siteUrl { get; set; }
    }
}
