using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;

namespace YunEdu.Common
{
	// Token: 0x02000033 RID: 51
	public class Thumbnail
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00010C88 File Offset: 0x0000FC88
		public bool ThumbnailCallback()
		{
			return false;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00010C9C File Offset: 0x0000FC9C
		public Image GetImage(int Width, int Height)
		{
			Image.GetThumbnailImageAbort callback = new Image.GetThumbnailImageAbort(this.ThumbnailCallback);
			return this.srcImage.GetThumbnailImage(Width, Height, callback, IntPtr.Zero);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00010CD0 File Offset: 0x0000FCD0
		public void SaveThumbnailImage(int Width, int Height)
		{
			string text = Path.GetExtension(this.srcFileName).ToLower();
			string a = text;
			if (!(a == ".png"))
			{
				if (!(a == ".gif"))
				{
					this.SaveImage(Width, Height, ImageFormat.Jpeg);
				}
				else
				{
					this.SaveImage(Width, Height, ImageFormat.Gif);
				}
			}
			else
			{
				this.SaveImage(Width, Height, ImageFormat.Png);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00010D40 File Offset: 0x0000FD40
		public void SaveImage(int Width, int Height, ImageFormat imgformat)
		{
			bool flag = (imgformat != ImageFormat.Gif && this.srcImage.Width > Width) || this.srcImage.Height > Height;
			if (flag)
			{
				Image.GetThumbnailImageAbort callback = new Image.GetThumbnailImageAbort(this.ThumbnailCallback);
				Image thumbnailImage = this.srcImage.GetThumbnailImage(Width, Height, callback, IntPtr.Zero);
				this.srcImage.Dispose();
				thumbnailImage.Save(this.srcFileName, imgformat);
				thumbnailImage.Dispose();
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00010DC0 File Offset: 0x0000FDC0
		private static void SaveImage(Image image, string savePath, ImageCodecInfo ici)
		{
			EncoderParameters encoderParameters = new EncoderParameters(1);
			encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 100L);
			image.Save(savePath, ici, encoderParameters);
			encoderParameters.Dispose();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00010DFC File Offset: 0x0000FDFC
		private static ImageCodecInfo GetCodecInfo(string mimeType)
		{
			ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
			foreach (ImageCodecInfo imageCodecInfo in imageEncoders)
			{
				bool flag = imageCodecInfo.MimeType == mimeType;
				if (flag)
				{
					return imageCodecInfo;
				}
			}
			return null;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00010E48 File Offset: 0x0000FE48
		private static Size ResizeImage(int Width, int height, int maxWidth, int maxHeight)
		{
			bool flag = maxWidth <= 0;
			if (flag)
			{
				maxWidth = Width;
			}
			bool flag2 = maxHeight <= 0;
			if (flag2)
			{
				maxHeight = height;
			}
			decimal num = maxWidth;
			decimal d = maxHeight;
			decimal d2 = num / d;
			decimal d3 = Width;
			decimal num2 = height;
			bool flag3 = d3 > num || num2 > d;
			int width;
			int height2;
			if (flag3)
			{
				bool flag4 = d3 / num2 > d2;
				if (flag4)
				{
					decimal d4 = d3 / num;
					width = Convert.ToInt32(d3 / d4);
					height2 = Convert.ToInt32(num2 / d4);
				}
				else
				{
					decimal d4 = num2 / d;
					width = Convert.ToInt32(d3 / d4);
					height2 = Convert.ToInt32(num2 / d4);
				}
			}
			else
			{
				width = Width;
				height2 = height;
			}
			return new Size(width, height2);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00010F40 File Offset: 0x0000FF40
		public static ImageFormat GetFormat(string name)
		{
			string text = name.Substring(name.LastIndexOf(".") + 1);
			string text2 = text.ToLower();
			string a = text2;
			ImageFormat result;
			if (!(a == "jpg") && !(a == "jpeg"))
			{
				if (!(a == "bmp"))
				{
					if (!(a == "png"))
					{
						if (!(a == "gif"))
						{
							result = ImageFormat.Jpeg;
						}
						else
						{
							result = ImageFormat.Gif;
						}
					}
					else
					{
						result = ImageFormat.Png;
					}
				}
				else
				{
					result = ImageFormat.Bmp;
				}
			}
			else
			{
				result = ImageFormat.Jpeg;
			}
			return result;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00010FD8 File Offset: 0x0000FFD8
		public static void MakeSquareImage(Image image, string newFileName, int newSize)
		{
			int width = image.Width;
			int height = image.Height;
			bool flag = width > height;
			if (flag)
			{
			}
			Bitmap bitmap = new Bitmap(newSize, newSize);
			try
			{
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.Clear(Color.Transparent);
				bool flag2 = width < height;
				if (flag2)
				{
					graphics.DrawImage(image, new Rectangle(0, 0, newSize, newSize), new Rectangle(0, (height - width) / 2, width, width), GraphicsUnit.Pixel);
				}
				else
				{
					graphics.DrawImage(image, new Rectangle(0, 0, newSize, newSize), new Rectangle((width - height) / 2, 0, height, height), GraphicsUnit.Pixel);
				}
				Thumbnail.SaveImage(bitmap, newFileName, Thumbnail.GetCodecInfo("image/" + Thumbnail.GetFormat(newFileName).ToString().ToLower()));
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000110D8 File Offset: 0x000100D8
		public static void MakeSquareImage(string fileName, string newFileName, int newSize)
		{
			Thumbnail.MakeSquareImage(Image.FromFile(fileName), newFileName, newSize);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000110EC File Offset: 0x000100EC
		public static void MakeRemoteSquareImage(string url, string newFileName, int newSize)
		{
			Stream remoteImage = Thumbnail.GetRemoteImage(url);
			bool flag = remoteImage == null;
			if (!flag)
			{
				Image image = Image.FromStream(remoteImage);
				remoteImage.Close();
				Thumbnail.MakeSquareImage(image, newFileName, newSize);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00011124 File Offset: 0x00010124
		public static void MakeThumbnailImage(Image original, string newFileName, int maxWidth, int maxHeight)
		{
			Size newSize = Thumbnail.ResizeImage(original.Width, original.Height, maxWidth, maxHeight);
			using (Image image = new Bitmap(original, newSize))
			{
				try
				{
					image.Save(newFileName, original.RawFormat);
				}
				finally
				{
					original.Dispose();
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00011198 File Offset: 0x00010198
		public static void MakeThumbnailImage(string fileName, string newFileName, int maxWidth, int maxHeight)
		{
			byte[] buffer = File.ReadAllBytes(fileName);
			Image original = Image.FromStream(new MemoryStream(buffer));
			Thumbnail.MakeThumbnailImage(original, newFileName, maxWidth, maxHeight);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000111C4 File Offset: 0x000101C4
		public static void MakeThumbnailImage(string fileName, string newFileName, int Width, int height, string mode)
		{
			Image image = Image.FromFile(fileName);
			int num = Width;
			int num2 = height;
			int x = 0;
			int y = 0;
			int num3 = image.Width;
			int num4 = image.Height;
			if (!(mode == "HW"))
			{
				if (!(mode == "W"))
				{
					if (!(mode == "H"))
					{
						if (mode == "Cut")
						{
							bool flag = (double)image.Width / (double)image.Height > (double)num / (double)num2;
							if (flag)
							{
								num4 = image.Height;
								num3 = image.Height * num / num2;
								y = 0;
								x = (image.Width - num3) / 2;
							}
							else
							{
								num3 = image.Width;
								num4 = image.Width * height / num;
								x = 0;
								y = (image.Height - num4) / 2;
							}
						}
					}
					else
					{
						num = image.Width * height / image.Height;
					}
				}
				else
				{
					num2 = image.Height * Width / image.Width;
				}
			}
			else
			{
				bool flag2 = (double)image.Width / (double)image.Height > (double)num / (double)num2;
				if (flag2)
				{
					num3 = image.Width;
					num4 = image.Width * height / num;
					x = 0;
					y = (image.Height - num4) / 2;
				}
				else
				{
					num4 = image.Height;
					num3 = image.Height * num / num2;
					y = 0;
					x = (image.Width - num3) / 2;
				}
			}
			Bitmap bitmap = new Bitmap(num, num2);
			try
			{
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.Clear(Color.White);
				graphics.DrawImage(image, new Rectangle(0, 0, num, num2), new Rectangle(x, y, num3, num4), GraphicsUnit.Pixel);
				Thumbnail.SaveImage(bitmap, newFileName, Thumbnail.GetCodecInfo("image/" + Thumbnail.GetFormat(newFileName).ToString().ToLower()));
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000113F8 File Offset: 0x000103F8
		public static bool MakeThumbnailImage(string fileName, string newFileName, int maxWidth, int maxHeight, int cropWidth, int cropHeight, int X, int Y)
		{
			byte[] buffer = File.ReadAllBytes(fileName);
			Image image = Image.FromStream(new MemoryStream(buffer));
			Bitmap bitmap = new Bitmap(cropWidth, cropHeight);
			bool result;
			try
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					graphics.Clear(Color.Transparent);
					graphics.DrawImage(image, new Rectangle(0, 0, cropWidth, cropHeight), X, Y, cropWidth, cropHeight, GraphicsUnit.Pixel);
					Image image2 = new Bitmap(bitmap, maxWidth, maxHeight);
					Thumbnail.SaveImage(image2, newFileName, Thumbnail.GetCodecInfo("image/" + Thumbnail.GetFormat(newFileName).ToString().ToLower()));
					result = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
			return result;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000114F0 File Offset: 0x000104F0
		public static void MakeRemoteThumbnailImage(string url, string newFileName, int maxWidth, int maxHeight)
		{
			Stream remoteImage = Thumbnail.GetRemoteImage(url);
			bool flag = remoteImage == null;
			if (!flag)
			{
				Image original = Image.FromStream(remoteImage);
				remoteImage.Close();
				Thumbnail.MakeThumbnailImage(original, newFileName, maxWidth, maxHeight);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00011528 File Offset: 0x00010528
		private static Stream GetRemoteImage(string url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.Method = "GET";
			httpWebRequest.ContentLength = 0L;
			httpWebRequest.Timeout = 20000;
			Stream result;
			try
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				result = httpWebResponse.GetResponseStream();
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0400008D RID: 141
		private Image srcImage;

		// Token: 0x0400008E RID: 142
		private string srcFileName;
	}
}
