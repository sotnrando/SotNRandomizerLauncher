using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal sealed class RaceApi : IDisposable
    {
        private readonly HttpClient http;
        private DateTime renewAt;
        private string racerId;
        public string UserId { get; private set; }
        public bool Local { get; private set; }
        public bool HasStandings { get; private set; }
        public bool HasFirstDracula { get; private set; }

        public RaceApi(string server)
        {
            Uri uri;
            if (!Uri.TryCreate(server.TrimEnd('/') + "/", UriKind.Absolute, out uri)
                || (uri.Scheme != "https" && uri.Scheme != "http")
                || uri.UserInfo != "" || uri.Query != "" || uri.Fragment != "")
                throw new ArgumentException("Enter the server address without /play, credentials or query parameters.");
            http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            {
                BaseAddress = uri,
                Timeout = TimeSpan.FromSeconds(10)
            };
        }

        public async Task<JObject> SignIn(string value, bool create)
        {
            await Connect(CancellationToken.None);
            return await Authenticate(value, create, CancellationToken.None);
        }

        public async Task Connect(CancellationToken token)
        {
            // Sleeping hosts can return HTML, time out, or give a temporary
            // gateway error. Only retry the read-only handshake, never creation.
            var clock = Stopwatch.StartNew();
            JToken season;
            while (true)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    season = await Send(HttpMethod.Get, "new/racing/season", null, token);
                    break;
                }
                catch (Exception ex) when ((ex is TaskCanceledException || ex is HttpRequestException || ex is JsonException)
                    && http.BaseAddress.Scheme == "https" && clock.Elapsed.TotalSeconds < 90 && !token.IsCancellationRequested)
                {
                    await Task.Delay(2500, token);
                }
            }
            if (!(season is JObject) || season["local"]?.Type != JTokenType.Boolean)
                throw new InvalidOperationException("This address did not return a matchmaking season.");
            if ((int?)season["launcher_protocol"] != 2)
                throw new InvalidOperationException("Update the matchmaking server and launcher for multiplayer lobbies.");
            Local = (bool)season["local"];
            HasStandings = (bool?)season["season_standings"] == true;
            HasFirstDracula = season["presets"]?.Any(p => (string)p["category"] == "PROLOGUE"
                && (string)p["code"] == "first-dracula") == true;
            if (http.BaseAddress.Scheme != "https" && !http.BaseAddress.IsLoopback && !Local)
                throw new InvalidOperationException("Use HTTPS for hosted accounts.");
        }

        private async Task<JObject> Authenticate(string value, bool create, CancellationToken token)
        {
            var account = await Send(HttpMethod.Post, create ? "new/users/user" : "new/users/login",
                create ? (object)new { visual_name = value } : new { racer_id = value }, token);
            var user = (JObject)account["user_info"];
            UserId = (string)user["user_id"];
            racerId = (string)user["racer_id"];
            renewAt = ((DateTime)account["token_expiration"]).ToUniversalTime().AddMinutes(-2);
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", (string)account["token"]);
            return user;
        }

        public async Task<JObject> Race(HttpMethod method, string path, object body, CancellationToken token)
        {
            if (DateTime.UtcNow >= renewAt) await Authenticate(racerId, false, token);
            return (JObject)await Send(method, "new/racing/" + path, body, token);
        }

        public async Task<JArray> Waiting(CancellationToken token)
        {
            var result = UserId == null
                ? await Send(HttpMethod.Get, "new/racing/queue", null, token)
                : await Race(HttpMethod.Get, "queue", null, token);
            return (JArray)result["queues"];
        }

        public async Task<JArray> LegacyLeaders(RaceFormat format)
        {
            return (JArray)await Send(HttpMethod.Get, "new/racing/leaderboard?limit=7&category=" + format.Category,
                null, CancellationToken.None);
        }

        public Task<JObject> Standings(RaceFormat format, bool points, int offset)
        {
            return Race(HttpMethod.Get, "standings?category=" + format.Category
                + "&order=" + (points ? "points" : "elo") + "&offset=" + offset + "&limit=7", null, CancellationToken.None);
        }

        private async Task<JToken> Send(HttpMethod method, string path, object body, CancellationToken token)
        {
            using (var req = new HttpRequestMessage(method, path))
            {
                if (body != null)
                    req.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                using (var response = await http.SendAsync(req, token))
                {
                    if ((int)response.StatusCode >= 500 || (int)response.StatusCode == 429)
                        throw new HttpRequestException("Server temporarily unavailable.");
                    var json = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                    {
                        string detail = null;
                        try
                        {
                            var error = JObject.Parse(json);
                            detail = (error["detail"] ?? error["message"])?.Value<string>();
                        }
                        catch (JsonException) { }
                        catch (InvalidCastException) { }
                        throw new InvalidOperationException(detail ?? $"Request failed ({(int)response.StatusCode}). Check server and login.");
                    }
                    if (string.IsNullOrWhiteSpace(json) || json.Trim() == "null") return null;
                    using (var reader = new JsonTextReader(new StringReader(json)) { DateTimeZoneHandling = DateTimeZoneHandling.Utc })
                        return JToken.Load(reader);
                }
            }
        }

        public void Dispose() => http.Dispose();
    }
}
