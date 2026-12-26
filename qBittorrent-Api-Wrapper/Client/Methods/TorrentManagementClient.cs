using qBittorrent_Api_Wrapper.Client.Helpers;
using qBittorrent_Api_Wrapper.Models.Management;
using qBittorrent_Api_Wrapper.Models.TorrentManagement;
using qBittorrent_Api_Wrapper.Models.TorrentManagement.Parameters;
using System.Net.Http.Headers;
using System.Text.Json;

namespace qBittorrent_Api_Wrapper.ClientRequests.Methods
{
    internal class TorrentManagementClient
    {
        private ClientBase _client;

        public TorrentManagementClient(ClientBase client)
        {
            _client = client;
        }

        public async Task<IEnumerable<TorrentList>?> GetTorrentList(string url, IEnumerable<KeyValuePair<string, object>>? data)
        {
            string parameters = data == null ? "" : "?" + string.Join("&", data.Select(x => x.Key + "=" + x.Value));

            var response = await _client.Get(url + parameters);

            var content = JsonSerializer.Deserialize<List<TorrentList>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<TorrentGenericProperties?> GetTorrentGenericProperties(string url, string hash)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(hash), hash));
            var content = JsonSerializer.Deserialize<TorrentGenericProperties>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<IEnumerable<TorrentTrackers>?> GetTorrentTracker(string url, string hash)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(hash), hash));
            var content = JsonSerializer.Deserialize<List<TorrentTrackers>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<IEnumerable<TorrentWebSeeds>?> GetTorrentWebSeeds(string url, string hash)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(hash), hash));
            var content = JsonSerializer.Deserialize<List<TorrentWebSeeds>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        // if hash is invalid/not found returns empty
        public async Task<IEnumerable<TorrentContents>?> GetTorrentContents(string url, string hash)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(hash), hash));
            var content = new List<TorrentContents> { };

            if (!response.Equals("Not Found"))
            {
                content = JsonSerializer.Deserialize<List<TorrentContents>>(await response.Content.ReadAsStringAsync());
            }

            return content;
        }

        public async Task<IEnumerable<int>> GetTorrentPieceStates(string url, string hash)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(hash), hash));
            var content = JsonSerializer.Deserialize<List<int>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<IEnumerable<string>?> GetTorrentPieceHashes(string url, string hash)
        {
            var response = await _client.Get(url + ClientHelper.CreateUrlParameters(nameof(hash), hash));
            var content = JsonSerializer.Deserialize<List<string>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task PauseTorrents<T>(string url, T hashes)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task ResumeTorrents<T>(string url, T hashes)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task DeleteTorrents<T>(string url, T hashes, bool deleteFiles)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), deleteFiles.ToString(), nameof(deleteFiles)));
        }

        public async Task RecheckTorrents<T>(string url, T hashes)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task ReannounceTorrents<T>(string url, T hashes)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task<HttpResponseMessage> AddTorrent<T>(string url, T torrentsToAdd, IEnumerable<KeyValuePair<string, string>>? parameters)
        {
            IReadOnlyList<string> links = new List<string>
            {
                "http://",
                "https://",
                "magnet:",
                "bc://bt/"
            };

            MultipartFormDataContent multipartContent = new MultipartFormDataContent();

            // Adding torrent files either through a url or locally
            if (torrentsToAdd is IEnumerable<string> torrents)
            {
                foreach (var torrentLink in torrents)
                {
                    if (links.Any(torrentLink.StartsWith))
                    {
                        var torrent = new StringContent(torrentLink);
                        torrent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                        {
                            Name = "urls"
                        };
                    }
                    else
                    {
                        byte[] fileBytes = File.ReadAllBytes(torrentLink);
                        var fileContent = new ByteArrayContent(fileBytes);
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-bittorrent");
                        multipartContent.Add(fileContent, "torrents", Path.GetFileName(torrentLink));
                    }
                }
            }

            // adding parameters if any
            if (parameters != null)
            {
                StringContent? content = null;
                foreach (var param in parameters)
                {
                    content = new StringContent(param.Value);
                    content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = param.Key
                    };
                    multipartContent.Add(content);
                }
            }

            var response = await _client.Post(url, multipartContent);

            return response;
        }

        public async Task<HttpResponseMessage> AddTrackers<T>(string url, string hash, T urls)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hash, nameof(hash), urls, nameof(urls), "%0A"));
        }

        // 3 PARAMETERS | UNIQUE
        // ---------------------------------------------------------------------------
        public async Task<HttpResponseMessage> EditTrackers(string url, EditTrackers parameters)
        {
            //StringContent? content = new StringContent($"hash={Uri.EscapeDataString(hash)}&origUrl={Uri.EscapeDataString(oldUrl)}&newUrl={Uri.EscapeDataString(newUrl)}", _client.encoding, _client.contentType);

            return await _client.Post(url, ClientHelper.CreateStringContent(parameters, ""));
        }

        public async Task<HttpResponseMessage> RemoveTrackers<T>(string url, string hash, T urls)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hash, nameof(hash), urls, nameof(urls))); ;
        }

        public async Task<HttpResponseMessage> AddPeers<T1, T2>(string url, T1 hashes, T2 peers)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), peers, nameof(peers)));
        }

        // Requires knowing the torrent hash. You can get it from GetTorrentList()
        public async Task<HttpResponseMessage> IncreaseTorrentPriority<T>(string url, T hashes)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        // Requires knowing the torrent hash. You can get it from GetTorrentList()
        public async Task<HttpResponseMessage> DecreaseTorrentPriority<T>(string url, T hashes)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        // Requires knowing the torrent hash. You can get it from GetTorrentList()
        public async Task<HttpResponseMessage> MaximalTorrentPriority<T>(string url, T hashes)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        // Requires knowing the torrent hash. You can get it from GetTorrentList()
        public async Task<HttpResponseMessage> MinimalTorrentPriority<T>(string url, T hashes)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task<HttpResponseMessage> SetFilePriority<T1, T2>(string url, string hash, T1 ids, T2 priority)
        {
            StringContent? content = ClientHelper.CreatePriorityContent(hash, ids, priority);

            var response = await _client.Post(url, content);

            return response;
        }

        public async Task<string> GetTorrentDownloadLimit<T>(string url, T hashes)
        {
            string content = ClientHelper.CreateUrlParameters(nameof(hashes), hashes);
            var response = await _client.Get(url + content);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<HttpResponseMessage> SetTorrentDownloadLimit<T>(string url, T hashes, int limit)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), limit.ToString(), nameof(limit)));
        }

        /// <summary>
        /// All 3 parameters need to be given in order to be valid
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="hashes"></param>
        /// <param name="parameters">
        /// ratioLimit = float
        /// seedingTimeLimit = int
        /// inactiveSeedingTimeLimit = int
        /// </param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> SetTorrentShareLimit<T>(string url, T hashes, TorrentShareLimitParameters parameters)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), parameters, ""));
        }

        public async Task<string> GetTorrentUploadLimit<T>(string url, T hashes)
        {
            var response = await _client.Post(url, ClientHelper.CreateStringContent(hashes));

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<HttpResponseMessage> SetTorrentUploadLimit<T>(string url, T hashes, int limit)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), limit.ToString(), nameof(limit)));
        }

        public async Task<HttpResponseMessage> SetTorrentLocation<T>(string url, T hashes, string location)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), location, nameof(location)));
        }

        public async Task<HttpResponseMessage> SetTorrentName(string url, string hash, string name)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hash, nameof(hash), name, nameof(name)));
        }

        public async Task<HttpResponseMessage> SetTorrentCategory<T>(string url, T hashes, string category)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), category, nameof(category)));
        }

        public async Task<IEnumerable<KeyValuePair<string, TorrentCategory>>?> GetTorrentCategories(string url)
        {
            var response = await _client.Get(url);
            var content = JsonSerializer.Deserialize<Dictionary<string, TorrentCategory>>(await response.Content.ReadAsStringAsync());

            return content;
        }

        public async Task<HttpResponseMessage> AddNewCategory(string url, string category, string savePath)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(category, nameof(category), savePath, nameof(savePath)));
        }

        public async Task<HttpResponseMessage> EditCategory(string url, string category, string savePath)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(category, nameof(category), savePath, nameof(savePath)));
        }

        public async Task<HttpResponseMessage> RemoveCategories<T>(string url, T categories)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(categories, nameof(categories)));
        }

        public async Task<HttpResponseMessage> AddTorrentTags<T1, T2>(string url, T1 hashes, T2 tags)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), tags, nameof(tags), ","));
        }

        public async Task<HttpResponseMessage> RemoveTorrentTags<T1, T2>(string url, T1 hashes, T2 tags)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), tags, nameof(tags)));
        }

        public async Task<IEnumerable<string>?> GetAllTags(string url)
        {
            var response = await _client.Get(url);

            IEnumerable<string>? tags = JsonSerializer.Deserialize<List<string>>(await response.Content.ReadAsStringAsync());

            return tags;
        }

        public async Task CreateTags<T>(string url, T tags)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(tags, nameof(tags)));
        }

        public async Task DeleteTags<T>(string url, T tags)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(tags, nameof(tags)));
        }

        public async Task SetAutomaticTorrentManagement<T>(string url, T hashes, bool enable)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), enable.ToString(), nameof(enable)));
        }

        public async Task ToggleSequentialDownload<T>(string url, T hashes)
        {
            StringContent content = ClientHelper.CreateStringContent(hashes);

            await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task SetFirstLastPiecePriority<T>(string url, T hashes)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes));
        }

        public async Task SetForceStart<T>(string url, T hashes, bool value)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), value.ToString(), nameof(value)));
        }

        public async Task SetSuperSeeding<T>(string url, T hashes, bool value)
        {
            await _client.Post(url, ClientHelper.CreateStringContent(hashes, nameof(hashes), value.ToString(), nameof(value)));
        }

        public async Task<HttpResponseMessage> RenameTorrent(string url, string hash, string name)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hash, nameof(hash), name, nameof(name)));
        }

        public async Task<HttpResponseMessage> RenameFile(string url, string hash, RenameParameters parameters)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hash, nameof(hash), parameters, ""));
        }

        public async Task<HttpResponseMessage> RenameFolder(string url, string hash, RenameParameters parameters)
        {
            return await _client.Post(url, ClientHelper.CreateStringContent(hash, nameof(hash), parameters, ""));
        }
    }
}
