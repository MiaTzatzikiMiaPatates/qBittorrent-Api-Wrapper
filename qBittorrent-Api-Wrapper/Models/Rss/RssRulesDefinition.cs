using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qBittorrent_Api_Wrapper.Models.Rss
{
    public class RssRulesDefinition
    {
        public bool enabled { get; set; }
        public string mustContain { get; set; }
        public string mustNotContain { get; set; }
        public bool useRegex { get; set; }
        public string episodeFilter { get; set; }
        public bool smartFilter { get; set; }
        public List<string> previouslyMatchedEpisodes { get; set; }
        public List<string> affectedFeeds { get; set; }
        public int ignoreDays { get; set; }
        public string lastMatch { get; set; }
        public bool? addPaused { get; set; }
        public string assignedCategory { get; set; }
        public string savePath { get; set; }
    }
}
