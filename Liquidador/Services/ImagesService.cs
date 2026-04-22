using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MicPersonas20.Services
{
    public static class ImagesService
    {
        public static string ObtenerImgSrc(byte[] bytes)
        {
            var imgSrc = "https://static.thenounproject.com/png/340719-200.png";

            if (bytes != null)
            {
                var base64 = Convert.ToBase64String(bytes);
                imgSrc = $"data:image/gif;base64,{base64}";
            }

            return imgSrc;
        }



    }
}
