using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Drawing.Imaging;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace VibrantLib
{
    public class images
    {
        public Image compressImage(Bitmap image)
        {
            try
            {

                // Get a bitmap.
                Bitmap bmp1 = image;

                //Or you do can use buil-in method
                //ImageCodecInfo jgpEncoder GetEncoderInfo("image/gif");//"image/jpeg",...
                ImageCodecInfo jgpEncoder = GetEncoder(ImageFormat.Jpeg);
                // Create an Encoder object based on the GUID
                // for the Quality parameter category.
                System.Drawing.Imaging.Encoder myEncoder =
                System.Drawing.Imaging.Encoder.Quality;

                // Create an EncoderParameters object.
                // An EncoderParameters object has an array of EncoderParameter
                // objects. In this case, there is only one
                // EncoderParameter object in the array.
                EncoderParameters myEncoderParameters = new EncoderParameters(1);
                long val = 1;
                if (GWControl.IMAGE_COMPRESS_PERCENT < 1)
                {
                    val = 1;
                }
                else if (GWControl.IMAGE_COMPRESS_PERCENT > 100)
                {
                    val = 100;
                }
                else
                {
                    val = GWControl.IMAGE_COMPRESS_PERCENT;
                }
                EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, val);
                myEncoderParameters.Param[0] = myEncoderParameter;
                Stream stream = new MemoryStream();
                bmp1.Save(stream, jgpEncoder, myEncoderParameters);
                return Image.FromStream(stream);
                //myEncoderParameter = new EncoderParameter(myEncoder, 100L);
                //myEncoderParameters.Param[0] = myEncoderParameter;
                //bmp1.Save(@"c:\TestPhotoQualityHundred.jpg", jgpEncoder, myEncoderParameters);

                //// Save the bitmap as a JPG file with zero quality level compression.
                //myEncoderParameter = new EncoderParameter(myEncoder, 0L);
                //myEncoderParameters.Param[0] = myEncoderParameter;
                //bmp1.Save(@"c:\TestPhotoQualityZero.jpg", jgpEncoder, myEncoderParameters);

                //return validimage;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            try
            {
                ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

                foreach (ImageCodecInfo codec in codecs)
                {
                    if (codec.FormatID == format.Guid)
                    {
                        //Logs.Log_Error("comming in get encoder and format is correct", 65);
                        return codec;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

    }
}
