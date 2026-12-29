using System;
using System.Configuration;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using MandiWeighment.Data;

namespace MandiWeighment.Forms
{
    internal sealed class CameraPreview : IDisposable
    {
        private readonly Label status;
        private readonly VideoView video;
        private readonly MediaPlayer player;
        private readonly Media media;
        private readonly string cameraName;
        private readonly bool isAnpr;

        internal CameraPreview(LibVLC vlc, Control parent, Point location, string name,
            string templateKey, CameraSettings settings)
        {
            cameraName = name.ToLowerInvariant();
            isAnpr = settings.IsAnpr;
            status = new Label
            {
                Location = location,
                Size = new Size(300, 22),
                Text = name + (settings.IsAnpr ? " - ANPR" : ""),
                ForeColor = Color.DarkGreen
            };
            video = new VideoView
            {
                Location = new Point(location.X, location.Y + 22),
                Size = new Size(300, 135),
                BackColor = Color.Black
            };
            parent.Controls.Add(status);
            parent.Controls.Add(video);

            try
            {
                string stream = BuildStreamUrl(templateKey, settings);
                player = new MediaPlayer(vlc);
                media = new Media(vlc, stream, FromType.FromLocation);
                player.EncounteredError += Player_EncounteredError;
                video.MediaPlayer = player;
                if (!player.Play(media))
                    throw new InvalidOperationException("The camera stream could not be started.");
            }

            catch (FormatException)
            {
                status.Text = name + ": invalid camera stream settings";
                status.ForeColor = Color.DarkRed;
            }
            catch (ArgumentException)
            {
                status.Text = name + ": invalid camera stream settings";
                status.ForeColor = Color.DarkRed;
            }
            catch (InvalidOperationException)
            {
                status.Text = name + ": camera stream unavailable";
                status.ForeColor = Color.DarkRed;
            }
            catch (VLCException)
            {
                status.Text = name + ": camera stream unavailable";
                status.ForeColor = Color.DarkRed;
            }
        }

        internal async Task<string> CaptureToQueue(int weighbridge, long slip, bool gross)
        {
            string filename = FtpTransfer.ImageFileName(weighbridge, slip, cameraName, gross, isAnpr, DateTime.UtcNow);
            try
            {
                if (player == null || !player.IsPlaying)
                    return cameraName + ": camera stream is not playing.";
                string staging = Path.Combine(FtpTransfer.QueuePath, "staging");
                string pending = FtpTransfer.DatabasePendingPath(FtpTransfer.QueuePath, Constr.constr);
                string temporary = Path.Combine(staging, Path.GetFileNameWithoutExtension(filename) + "_" +
                    Guid.NewGuid().ToString("N") + ".jpg");
                Directory.CreateDirectory(staging);
                Directory.CreateDirectory(pending);
                TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>();
                EventHandler<MediaPlayerSnapshotTakenEventArgs> handler = delegate(object sender, MediaPlayerSnapshotTakenEventArgs e)
                {
                    if (string.Equals(e.Filename, temporary, StringComparison.OrdinalIgnoreCase))
                        completion.TrySetResult(true);
                };
                player.SnapshotTaken += handler;
                try
                {
                    if (!player.TakeSnapshot(0, temporary, 0, 0))
                        return cameraName + ": snapshot request failed.";
                    if (await Task.WhenAny(completion.Task, Task.Delay(5000)) != completion.Task)
                        return cameraName + ": snapshot timed out. Check the staging folder for a late image.";
                }
                finally { player.SnapshotTaken -= handler; }
                if (!File.Exists(temporary))
                    return cameraName + ": snapshot file was not created.";
                File.Move(temporary, Path.Combine(pending, filename));
                return null;
            }
            catch (IOException ex) { return cameraName + ": " + ex.Message; }
            catch (UnauthorizedAccessException ex) { return cameraName + ": " + ex.Message; }
            catch (InvalidOperationException ex) { return cameraName + ": " + ex.Message; }
            catch (ArgumentException ex) { return cameraName + ": " + ex.Message; }
            catch (VLCException ex) { return cameraName + ": " + ex.Message; }
        }

        private static string BuildStreamUrl(string templateKey, CameraSettings settings)
        {
            string template = ConfigurationManager.AppSettings[templateKey];
            if (string.IsNullOrWhiteSpace(template) || string.IsNullOrWhiteSpace(settings.Address))
                throw new InvalidOperationException("Camera stream configuration is missing.");

            string address = settings.Address.Split('@')[0].Trim();
            Uri host;
            if (!Uri.TryCreate("rtsp://" + address, UriKind.Absolute, out host) ||
                host.UserInfo.Length != 0 || host.AbsolutePath != "/" || host.Query.Length != 0)
                throw new ArgumentException("Invalid camera address.");

            string url = string.Format(template, Uri.EscapeDataString(settings.User),
                Uri.EscapeDataString(settings.Password), address);
            Uri stream;
            if (!Uri.TryCreate(url, UriKind.Absolute, out stream) || stream.Scheme != "rtsp")
                throw new ArgumentException("Invalid camera stream template.");
            return stream.AbsoluteUri;
        }

        private void Player_EncounteredError(object sender, EventArgs e)
        {
            if (status.IsDisposed || !status.IsHandleCreated)
                return;
            try
            {
                status.BeginInvoke((MethodInvoker)delegate
                {
                    if (!status.IsDisposed)
                    {
                        status.ForeColor = Color.DarkRed;
                        status.Text = "Camera stream unavailable";
                    }
                });
            }
            catch (InvalidOperationException)
            {
                Trace.TraceWarning("Camera preview could not update its status.");
            }
        }

        public void Dispose()
        {
            if (player != null)
            {
                player.EncounteredError -= Player_EncounteredError;
                player.Stop();
                video.MediaPlayer = null;
                player.Dispose();
            }
            if (media != null)
                media.Dispose();
            video.Dispose();
            status.Dispose();
        }
    }
}
