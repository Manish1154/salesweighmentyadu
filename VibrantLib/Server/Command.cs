using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace VibrantLib.Server
{
    public class Command
    {


        public bool CheckFtp(out string ExMessgae)
        {
            ExMessgae = "";
            try
            {
                System.Net.FtpWebRequest clsRequest = (System.Net.FtpWebRequest)System.Net.WebRequest.Create(@"ftp://" + GWControl.FTPIP);
                clsRequest.Credentials = new System.Net.NetworkCredential(GWControl.FTPUSER, GWControl.FTPPASSWORD);
                clsRequest.Method = System.Net.WebRequestMethods.Ftp.ListDirectory;
                clsRequest.Timeout = 15 * 1000;
                WebResponse response = clsRequest.GetResponse();
                clsRequest.Abort();
                response.Close();                
                return true;
            }
            catch (Exception ex)
            {
                ExMessgae = ex.Message;
                return false;
            }
        }
        public bool CopyImageToServer(string filename, out string Message)
        {
            //string command = @"net use /delete " + uploadserverpath;
            //Command.Exicute(command);
            // command = @"net use " + uploadserverpath + " /user:" + username + " " + password;
            //Command.Exicute(command);
            //string lpath = this.localpath == "" ? "" : localpath + @"\";
            //command = @"copy "+lpath+""+filename+@" "+uploadserverpath+@"\"+filename;
            //Command.Exicute(command);

            //command =  @"net use /delete " + uploadserverpath ;
            //Command.Exicute(command);
            Message = "";
            if (GWControl.CHECK_IMAGE_TRANSFER_BEFORE_SAVE_TRAN == 2)
            {
                return true;
            }

            #region new code
            try
            {
                Image image = Image.FromFile(GWControl.IMAGE_FOLDER_PATH + @"\" + filename);
                MemoryStream mStream = new MemoryStream();
                image.Save(mStream, image.RawFormat);
                byte[] byteimage = mStream.ToArray();

                System.Net.FtpWebRequest clsRequest = (System.Net.FtpWebRequest)System.Net.WebRequest.Create(@"ftp://" + GWControl.FTPIP + @"/" + filename);
                clsRequest.Credentials = new System.Net.NetworkCredential(GWControl.FTPUSER, GWControl.FTPPASSWORD);

                clsRequest.Method = System.Net.WebRequestMethods.Ftp.UploadFile;
                System.IO.Stream clsStream = clsRequest.GetRequestStream();
                clsStream.Write(byteimage, 0, byteimage.Length);
                clsStream.Close();
                clsStream.Dispose();

                //WebClient client = new WebClient();
                return true;
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                if (GWControl.CHECK_IMAGE_TRANSFER_BEFORE_SAVE_TRAN == 1)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }
            #endregion
        }

        public Stream CopyServerToLocal(string fileName)
        {
            //string command = @"net use /delete " + downloadserverpath;
            //Command.Exicute(command);
            //command = @"net use " + downloadserverpath + " /user:" + username + " " + password;
            //Command.Exicute(command);
            //string lpath = this.localpath == "" ? "" : localpath + @"\";
            //command = @"copy " + downloadserverpath + @"\" +fileName+@" "+lpath+""+fileName ;
            //Command.Exicute(command);

            //command = @"net use /delete " + downloadserverpath;
            //Command.Exicute(command);
            try
            {
                if (fileName.Contains("\\"))
                {

                }
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(@"ftp://" + fileName);
                //throw new Exception();
                request.Method = WebRequestMethods.Ftp.DownloadFile;

                request.Credentials = new NetworkCredential(GWControl.FTPUSER, GWControl.FTPPASSWORD);
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Stream responseStream = response.GetResponseStream();
                //byte[] buffer=new byte[responseStream.Length];
                MemoryStream mStream = new MemoryStream();
                responseStream.CopyTo(mStream);
                return mStream;
                //Image image = Image.FromStream(mStream);
                //image.Save(Path.Combine(localpath,fileName));
            }
            catch
            {
                return new MemoryStream();
            }
        }
        public Stream CopyServerToLocal(string path, string fileName)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(@"ftp://" + path + @"/" + fileName);
                request.Timeout = 5 * 1000;
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(GWControl.FTPUSER, GWControl.FTPPASSWORD);
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Stream responseStream = response.GetResponseStream();
                //byte[] buffer = new byte[responseStream.Length];
                MemoryStream mStream = new MemoryStream();
                responseStream.CopyTo(mStream);
                return mStream;
            }
            catch
            {
                return new MemoryStream();
            }
        }

        public static void Exicute(string command, int timeout = 5000)
        {
            var processInfo = new ProcessStartInfo("cmd.exe", "/C " + command)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                WorkingDirectory = "C:\\",
                RedirectStandardOutput = true,
            };

            var process = Process.Start(processInfo);

            process.WaitForExit(timeout);

            process.Close();

        }



        //public void SaveToPictures(AxAXVLC.AxVLCPlugin2 axVLCPlugin21, string ImageName)
        //{
        //    try
        //    {

        //        FileInfo lastcreatedfile = null;
        //        string lastfilename = "";
        //        while (true)
        //        {
        //            try
        //            {
        //                axVLCPlugin21.video.takeSnapshot();
        //                DirectoryInfo dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        //                lastcreatedfile = dir.GetFiles("*.bmp").OrderByDescending(o => o.CreationTime).First();
        //                lastfilename = lastcreatedfile.FullName;
        //                Image validimage = Image.FromFile(lastcreatedfile.FullName);
        //                validimage.Dispose();
        //                lastcreatedfile = null;
        //                break;
        //            }
        //            catch (Exception ex)
        //            {

        //                if (lastfilename!="")
        //                {
        //                    File.Delete(lastfilename);
        //                }
        //            }

        //        }

        //        string filepath = Path.Combine(this.localpath, ImageName);

        //        if(File.Exists(filepath))
        //        {
        //            File.Delete(filepath);
        //        }
        //        File.Copy(lastfilename, filepath);

        //        File.Delete(lastfilename);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}
        void WriteInImg(string Path, string Content)
        {
            try
            {
                Bitmap bitmap = (Bitmap)Image.FromFile(Path);
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    using (Font arialFont = new Font("Arial", 20, FontStyle.Bold))
                    {
                        PointF firstLocation = new PointF(10f, 10f);
                        graphics.DrawString(Content, arialFont, Brushes.White, firstLocation);
                        graphics.Dispose();
                    }
                }
                Bitmap bitmap_new = new Bitmap(bitmap);
                bitmap.Dispose();
                bitmap_new.Save(Path, System.Drawing.Imaging.ImageFormat.Bmp);
                bitmap_new.Dispose();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void SaveToPictures(AxAXVLC.AxVLCPlugin2 axVLCPlugin21, string ImageName, out string Message, string Content = "")
        {
            try
            {
                string newfilename = "newfilename.bmp";
                FileInfo lastcreatedfile = null;
                string lastfilename = "";
                int TryCounter = 0;
                Message = "";
                if (GWControl.CHECK_IMAGE_TRANSFER_BEFORE_SAVE_TRAN == 2)
                {
                    return;
                }
                while (true)
                {
                    Message = "";
                    try
                    {
                        TryCounter++;
                        if (TryCounter > 5)
                        {
                            return;
                        }
                        DirectoryInfo dir = new DirectoryInfo(Directory.GetCurrentDirectory());
                        foreach (FileInfo fi in dir.GetFiles("*.bmp"))
                        {
                            fi.Delete();
                        }
                        Thread.Sleep(1000);
                        axVLCPlugin21.video.takeSnapshot();
                        lastcreatedfile = dir.GetFiles("*.bmp").OrderByDescending(o => o.CreationTime).FirstOrDefault();
                        lastfilename = lastcreatedfile.FullName;
                        if (GWControl.WRITE_WEIGHT_ON_IMAGE_IMPLEMENT == 1 && Content.Length > 0)
                        {
                            try
                            {
                                WriteInImg(lastcreatedfile.FullName, Content);
                            }
                            catch (Exception exe)
                            {
                            }
                        }
                        Image validimage = Image.FromFile(lastcreatedfile.FullName);
                        new VibrantLib.images().compressImage(new Bitmap(validimage)).Save(newfilename);
                        validimage.Dispose();
                        lastcreatedfile = null;
                        break;
                    }
                    catch (Exception ex)
                    {
                        Message = ex.Message;
                        if (lastfilename != "")
                        {
                            File.Delete(newfilename);
                        }
                    }

                }
                string filepath = Path.Combine(GWControl.IMAGE_FOLDER_PATH, ImageName);
                if (File.Exists(filepath))
                {
                    File.Delete(filepath);
                }
                File.Copy(newfilename, filepath);
                File.Delete(lastfilename);
                File.Delete(newfilename);
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}
