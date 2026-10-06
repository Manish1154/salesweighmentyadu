using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
//using System.Net.Http;
//using System.Net.Http.Headers;
using System.Configuration;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace CaneDevelopment.Weighments
{
    public class HttpCam
    {
        static string GetHeaderValue(string header, string key)
        {
            int start = header.IndexOf(key + "=\"") + key.Length + 2;
            int end = header.IndexOf("\"", start);
            if (start < 0 || end < 0) return "";
            return header.Substring(start, end - start);
        }
        static string GetDigestField(string header, string field)
        {
            var match = Regex.Match(header, field + "=\"([^\"]+)\"");
            return match.Success ? match.Groups[1].Value : "";
        }

        static string MD5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.ASCII.GetBytes(input));
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
        //public async Task<string> CaptureScreenCP(string FileName)
        //{
        //    try
        //    {
        //        string IP = VibrantLib.Classes.GWControl.KANTA_CameraIII_IP;
        //        string username = VibrantLib.Classes.GWControl.KANTA_CameraIII_User;
        //        string password = VibrantLib.Classes.GWControl.KANTA_CameraIII_Pass;
        //        string url = "http://" + IP + "/cgi-bin/snapshot.cgi";
        //        //string username = "admin";
        //        //string password = "vibrant@2017";
        //        using (var client = new HttpClient(new HttpClientHandler { UseDefaultCredentials = false }))
        //        {
        //            // 1️⃣ First request — expect 401 and get Digest challenge
        //            var firstResponse = await client.GetAsync(url);
        //            if (firstResponse.StatusCode != HttpStatusCode.Unauthorized)
        //            {
        //                return "Third Cam: Unexpected response: " + firstResponse.StatusCode.ToString();
        //            }
        //            // Extract the WWW-Authenticate header
        //            var authHeader = firstResponse.Headers.WwwAuthenticate.ToString();
        //            //Console.WriteLine("Challenge: " + authHeader);
        //            // 2️⃣ Parse Digest fields from header
        //            string realm = GetDigestField(authHeader, "realm");
        //            string nonce = GetDigestField(authHeader, "nonce");
        //            string qop = GetDigestField(authHeader, "qop");
        //            string opaque = GetDigestField(authHeader, "opaque");
        //            string uri = new Uri(url).AbsolutePath;
        //            string nc = "00000001";
        //            string cnonce = Guid.NewGuid().ToString("N").Substring(0, 16);
        //            string method = "GET";
        //            // 3️⃣ Compute HA1, HA2, and response
        //            string ha1 = MD5Hash($"{username}:{realm}:{password}");
        //            string ha2 = MD5Hash($"{method}:{uri}");
        //            string response = MD5Hash($"{ha1}:{nonce}:{nc}:{cnonce}:{qop}:{ha2}");
        //            // 4️⃣ Build Authorization header
        //            string authHeaderValue =
        //                $"Digest username=\"{username}\", realm=\"{realm}\", nonce=\"{nonce}\", uri=\"{uri}\", " +
        //                $"algorithm=MD5, response=\"{response}\", qop={qop}, nc={nc}, cnonce=\"{cnonce}\"";
        //            if (!string.IsNullOrEmpty(opaque))
        //                authHeaderValue += $", opaque=\"{opaque}\"";
        //            client.DefaultRequestHeaders.Clear();
        //            client.DefaultRequestHeaders.Add("Authorization", authHeaderValue);
        //            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
        //            client.DefaultRequestHeaders.Add("Accept", "image/jpeg");
        //            // 5️⃣ Second request — with Authorization
        //            var finalResponse = await client.GetAsync(url);
        //            finalResponse.EnsureSuccessStatusCode();
        //            var bytes = await finalResponse.Content.ReadAsByteArrayAsync();
        //            string filepathNew = AppDomain.CurrentDomain.BaseDirectory + "ImgFileBackup\\" + FileName;
        //            if (File.Exists(filepathNew)) File.Delete(filepathNew);
        //            await Task.Run(() => File.WriteAllBytes(filepathNew, bytes));
        //            return "OK";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }


        //}

        public string CaptureScreenCPWebRequest(string FileName,string ip,string username,string password)
        {
            try
            {
             
                string url = "http://"+ip+"/cpapi/snapshot.cgi";                       
                HttpWebRequest request1 = (HttpWebRequest)WebRequest.Create(url);
                request1.Method = "GET";

                HttpWebResponse response1;
                try
                {
                    response1 = (HttpWebResponse)request1.GetResponse();
                }
                catch (WebException ex)
                {
                    response1 = (HttpWebResponse)ex.Response;
                }

                if (response1.StatusCode != HttpStatusCode.Unauthorized)
                    return "Unexpected response: " + response1.StatusCode;

                string authHeader = response1.Headers["WWW-Authenticate"];

                string realm = GetDigestField(authHeader, "realm");
                string nonce = GetDigestField(authHeader, "nonce");
                string qop = GetDigestField(authHeader, "qop");
                string opaque = GetDigestField(authHeader, "opaque");

                string method = "GET";
                string uri = "/cgi-bin/snapshot.cgi";
                string nc = "00000001";
                string cnonce = Guid.NewGuid().ToString("N").Substring(0, 16);

                // 2️⃣ Compute digest
                string ha1 = MD5Hash(username + ":" + realm + ":" + password);
                string ha2 = MD5Hash(method + ":" + uri);
                string response = MD5Hash(ha1 + ":" + nonce + ":" + nc + ":" + cnonce + ":" + qop + ":" + ha2);

                // 3️⃣ Build Authorization header
                string auth =
                    "Digest username=\"" + username + "\", " +
                    "realm=\"" + realm + "\", " +
                    "nonce=\"" + nonce + "\", " +
                    "uri=\"" + uri + "\", " +
                    "algorithm=MD5, " +
                    "response=\"" + response + "\", " +
                    "qop=" + qop + ", " +
                    "nc=" + nc + ", " +
                    "cnonce=\"" + cnonce + "\"";

                if (!string.IsNullOrEmpty(opaque))
                    auth += ", opaque=\"" + opaque + "\"";

                // 4️⃣ Second request with Authorization
                HttpWebRequest request2 = (HttpWebRequest)WebRequest.Create(url);
                request2.Method = "GET";
                request2.Headers.Add("Authorization", auth);

                HttpWebResponse response2 = (HttpWebResponse)request2.GetResponse();

                using (var stream = response2.GetResponseStream())
                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    string filepath = AppDomain.CurrentDomain.BaseDirectory + "ImgFileBackup\\" + FileName;

                    if (File.Exists(filepath)) File.Delete(filepath);

                    File.WriteAllBytes(filepath, ms.ToArray());
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return "Third Camera Issue:- "+ex.Message;
            }
        }


        public string CaptureScreenCPWebRequestBMP(string FileName,string _IP,string _username,string _password)
        {
            try
            {              
                string ip = _IP;
                string username = _username;
                string password = _password;

                string url = "http://" + ip + "/cgi-bin/snapshot.cgi";

                // 1️⃣ GET challenge (401)
                HttpWebRequest request1 = (HttpWebRequest)WebRequest.Create(url);
                request1.Method = "GET";

                HttpWebResponse response1;
                try
                {
                    response1 = (HttpWebResponse)request1.GetResponse();
                }
                catch (WebException ex)
                {
                    response1 = (HttpWebResponse)ex.Response;
                }

                if (response1.StatusCode != HttpStatusCode.Unauthorized)
                    return "Unexpected response: " + response1.StatusCode;

                string authHeader = response1.Headers["WWW-Authenticate"];

                string realm = GetDigestField(authHeader, "realm");
                string nonce = GetDigestField(authHeader, "nonce");
                string qop = GetDigestField(authHeader, "qop");
                string opaque = GetDigestField(authHeader, "opaque");

                string method = "GET";
                string uri = "/cgi-bin/snapshot.cgi";
                string nc = "00000001";
                string cnonce = Guid.NewGuid().ToString("N").Substring(0, 16);

                // 2️⃣ Compute digest
                string ha1 = MD5Hash(username + ":" + realm + ":" + password);
                string ha2 = MD5Hash(method + ":" + uri);
                string response = MD5Hash(ha1 + ":" + nonce + ":" + nc + ":" + cnonce + ":" + qop + ":" + ha2);

                // 3️⃣ Build Authorization header
                string auth =
                    "Digest username=\"" + username + "\", " +
                    "realm=\"" + realm + "\", " +
                    "nonce=\"" + nonce + "\", " +
                    "uri=\"" + uri + "\", " +
                    "algorithm=MD5, " +
                    "response=\"" + response + "\", " +
                    "qop=" + qop + ", " +
                    "nc=" + nc + ", " +
                    "cnonce=\"" + cnonce + "\"";

                if (!string.IsNullOrEmpty(opaque))
                    auth += ", opaque=\"" + opaque + "\"";

                // 4️⃣ Second request with Authorization
                HttpWebRequest request2 = (HttpWebRequest)WebRequest.Create(url);
                request2.Method = "GET";
                request2.Headers.Add("Authorization", auth);
                request2.Accept = "image/bmp";
                HttpWebResponse response2 = (HttpWebResponse)request2.GetResponse();
                using (var stream = response2.GetResponseStream())
                using (var bmp = new Bitmap(stream))
                {
                    string filepath = AppDomain.CurrentDomain.BaseDirectory +
                                      "ImgFileBackup\\" +
                                      Path.ChangeExtension(FileName, ".bmp");

                    if (File.Exists(filepath))
                        File.Delete(filepath);

                    bmp.Save(filepath, System.Drawing.Imaging.ImageFormat.Bmp);
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


    }
}
