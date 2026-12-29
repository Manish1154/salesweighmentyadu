using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments.Other
{
    internal sealed class SalesAiResult
    {
        public bool IsSafe { get; set; }
        public string Remark { get; set; }
    }

    internal static class SalesWeighmentAi
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };

        private static string RequiredSetting(string name)
        {
            string value = ConfigurationManager.AppSettings[name];
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("AI setting " + name + " is not configured.");
            return value.Trim();
        }

        private static void WaitForImage(string path)
        {
            Stopwatch timer = Stopwatch.StartNew();
            while (timer.Elapsed < TimeSpan.FromSeconds(5))
            {
                try
                {
                    using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (Image image = Image.FromStream(stream, false, true))
                    {
                        if (image.Width > 0 && image.Height > 0)
                            return;
                    }
                }
                catch (IOException)
                {
                    // The snapshot may still be writing.
                }
                catch (ArgumentException)
                {
                    // An incomplete snapshot is not yet a valid image.
                }
                Thread.Sleep(100);
            }
            throw new IOException("AI camera image is not ready: " + Path.GetFileName(path));
        }

        private static void AddImage(MultipartFormDataContent content, string field, string path)
        {
            if (string.IsNullOrEmpty(path))
                return;
            WaitForImage(path);
            content.Add(new StreamContent(File.OpenRead(path)), field, Path.GetFileName(path));
        }

        public static async Task<SalesAiResult> CheckAsync(string weighmentType, string frontImage, string backImage)
        {
            if (GWControl.FACTORY_CODE <= 0)
                throw new InvalidOperationException("Factory code is not configured.");
            string unitId = GWControl.FACTORY_CODE.ToString(CultureInfo.InvariantCulture);
            if (GWControl.KANTA_COUNTERNO <= 0)
                throw new InvalidOperationException("KANTA counter number is not configured.");
            string weighbridgeId = GWControl.KANTA_COUNTERNO.ToString(CultureInfo.InvariantCulture);
            string apiKey = RequiredSetting("AI_APIKEY");
            Uri apiUri;
            if (!Uri.TryCreate(GWControl.KANTA_AI_API_URL, UriKind.Absolute, out apiUri) ||
                (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
                throw new InvalidOperationException("KANTA AI API URL is not a valid HTTP or HTTPS URL.");
            if (string.IsNullOrEmpty(frontImage) && string.IsNullOrEmpty(backImage))
                throw new InvalidOperationException("No AI camera image is available.");

            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, apiUri))
            using (MultipartFormDataContent content = new MultipartFormDataContent())
            {
                request.Headers.Add("x-api-key", apiKey);
                content.Add(new StringContent(unitId), "unit_id");
                content.Add(new StringContent(weighbridgeId), "weighbridge_id");
                content.Add(new StringContent(weighmentType), "weighment_type");
                AddImage(content, "front_image", frontImage);
                AddImage(content, "back_image", backImage);
                request.Content = content;

                using (HttpResponseMessage response = await Client.SendAsync(request).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    JObject payload = JObject.Parse(json);
                    JToken status = payload["status"];
                    JToken data = payload["data"];
                    if (status == null || status.Type != JTokenType.String || data == null || data.Type != JTokenType.Object)
                        throw new JsonException("Invalid AI response: status or data is missing.");
                    if (string.Equals((string)status, "error", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("AI service reported an error: " + ((string)data["error"] ?? "Unknown error"));
                    JToken safe = data["overall_safe"];
                    if (safe == null || safe.Type != JTokenType.Boolean)
                        throw new JsonException("Invalid AI response: overall_safe is missing or is not a boolean.");
                    return new SalesAiResult
                    {
                        IsSafe = (bool)safe,
                        Remark = (string)data["overall_reason"]
                    };
                }
            }
        }
    }
}
