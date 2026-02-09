using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Security;
using ImageManipulation;

namespace CKFinder.Connector
{
	// Token: 0x02000022 RID: 34
	public class ImageTools
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00006CC8 File Offset: 0x00005CC8
		private ImageTools()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00006CD4 File Offset: 0x00005CD4
		public static bool IsImageExtension(string extension)
		{
			string text = extension.ToLower();
			if (text != null)
			{
				if (text == "jpg" || text == "jpeg" || text == "gif" || text == "png" || text == "bmp")
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00006D38 File Offset: 0x00005D38
		public static bool ValidateImage(string filePath)
		{
			bool result;
			try
			{
				Image image = Image.FromFile(filePath);
				image.Dispose();
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00006D74 File Offset: 0x00005D74
		public static bool ResizeImage(string sourceFile, string targetFile, int maxWidth, int maxHeight, bool preserverAspectRatio, int quality)
		{
			Image image;
			try
			{
				image = Image.FromFile(sourceFile);
			}
			catch (OutOfMemoryException)
			{
				return false;
			}
			maxWidth = ((maxWidth == 0) ? image.Width : maxWidth);
			maxHeight = ((maxHeight == 0) ? image.Height : maxHeight);
			bool result;
			if (image.Width <= maxWidth && image.Height <= maxHeight)
			{
				image.Dispose();
				if (sourceFile != targetFile)
				{
					File.Copy(sourceFile, targetFile);
				}
				result = true;
			}
			else
			{
				Size aspectRatioSize;
				if (preserverAspectRatio)
				{
					aspectRatioSize = ImageTools.GetAspectRatioSize(maxWidth, maxHeight, image.Width, image.Height);
				}
				else
				{
					aspectRatioSize = new Size(maxWidth, maxHeight);
				}
				Image image2;
				if (image.PixelFormat == PixelFormat.Indexed || image.PixelFormat == PixelFormat.Format1bppIndexed || image.PixelFormat == PixelFormat.Format4bppIndexed || image.PixelFormat == PixelFormat.Format8bppIndexed)
				{
					image2 = new Bitmap(aspectRatioSize.Width, aspectRatioSize.Height, PixelFormat.Format24bppRgb);
				}
				else
				{
					image2 = new Bitmap(aspectRatioSize.Width, aspectRatioSize.Height, image.PixelFormat);
				}
				Graphics graphics = Graphics.FromImage(image2);
				Rectangle rect;
				if (quality > 80)
				{
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					rect = new Rectangle(-1, -1, aspectRatioSize.Width + 1, aspectRatioSize.Height + 1);
				}
				else
				{
					rect = new Rectangle(0, 0, aspectRatioSize.Width, aspectRatioSize.Height);
				}
				graphics.FillRectangle(new SolidBrush(Color.White), rect);
				graphics.DrawImage(image, rect);
				image.Dispose();
				string text = Path.GetExtension(targetFile).ToLower();
				if (text == ".jpg" || text == ".jpeg")
				{
					ImageCodecInfo jpgCodec = ImageTools.GetJpgCodec();
					if (jpgCodec != null)
					{
						EncoderParameters encoderParameters = new EncoderParameters(1);
						encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);
						image2.Save(targetFile, jpgCodec, encoderParameters);
					}
					else
					{
						image2.Save(targetFile);
					}
				}
				else
				{
					string text2 = text;
					if (text2 != null)
					{
						if (!(text2 == ".gif"))
						{
							if (!(text2 == ".png"))
							{
								if (text2 == ".bmp")
								{
									image2.Save(targetFile, ImageFormat.Bmp);
								}
							}
							else
							{
								image2.Save(targetFile, ImageFormat.Png);
							}
						}
						else
						{
							try
							{
								OctreeQuantizer octreeQuantizer = new OctreeQuantizer(255, 8);
								using (Bitmap bitmap = octreeQuantizer.Quantize(image2))
								{
									bitmap.Save(targetFile, ImageFormat.Gif);
								}
							}
							catch (SecurityException)
							{
								image2.Save(targetFile, ImageFormat.Png);
							}
						}
					}
				}
				graphics.Dispose();
				image2.Dispose();
				result = true;
			}
			return result;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00007084 File Offset: 0x00006084
		private static ImageCodecInfo GetJpgCodec()
		{
			ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
			ImageCodecInfo result = null;
			for (int i = 0; i < imageEncoders.Length; i++)
			{
				if (imageEncoders[i].MimeType.Equals("image/jpeg"))
				{
					result = imageEncoders[i];
					break;
				}
			}
			return result;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000070D8 File Offset: 0x000060D8
		private static Size GetAspectRatioSize(int maxWidth, int maxHeight, int actualWidth, int actualHeight)
		{
			Size result = new Size(maxWidth, maxHeight);
			float num = (float)maxWidth / (float)actualWidth;
			float num2 = (float)maxHeight / (float)actualHeight;
			if (num != 1f || num2 != 1f)
			{
				if (num < num2)
				{
					result.Height = (int)Math.Round((double)((float)actualHeight * num));
				}
				else if (num > num2)
				{
					result.Width = (int)Math.Round((double)((float)actualWidth * num2));
				}
			}
			if (result.Height <= 0)
			{
				result.Height = 1;
			}
			if (result.Width <= 0)
			{
				result.Width = 1;
			}
			return result;
		}
	}
}
