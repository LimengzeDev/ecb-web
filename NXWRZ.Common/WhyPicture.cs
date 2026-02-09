using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace NXWRZ.Common
{
	// Token: 0x02000007 RID: 7
	public class WhyPicture
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002170 File Offset: 0x00000370
		public static void AddWatermark(string originalImagePath, string addText, string outPath)
		{
			Image image = Image.FromFile(originalImagePath);
			float x = 20f;
			float y = (float)(image.Height - 30);
			image.Dispose();
			WhyPicture.AddWatermark(originalImagePath, outPath, addText, x, y);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021A8 File Offset: 0x000003A8
		public static void AddWatermark(string originalImagePath, string outPath, string addText, float x, float y)
		{
			Image image = Image.FromFile(originalImagePath);
			Graphics graphics = Graphics.FromImage(image);
			graphics.DrawImage(image, 0, 0, image.Width, image.Height);
			Font font = new Font("宋体", 20f);
			Brush brush = new SolidBrush(Color.Black);
			graphics.DrawString(addText, font, brush, x, y);
			image.Save(outPath);
			image.Dispose();
			graphics.Dispose();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002214 File Offset: 0x00000414
		public static void MakeThumbnail(string originalImagePath, string thumbnailPath, int width, int height, string mode)
		{
			Image image = Image.FromFile(originalImagePath);
			int num = width;
			int num2 = height;
			int x = 0;
			int y = 0;
			int num3 = image.Width;
			int num4 = image.Height;
			if (mode != null && !(mode == "HW"))
			{
				if (!(mode == "W"))
				{
					if (!(mode == "H"))
					{
						if (mode == "Cut")
						{
							if ((double)image.Width / (double)image.Height > (double)num / (double)num2)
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
					num2 = image.Height * width / image.Width;
				}
			}
			Image image2 = new Bitmap(num, num2);
			Graphics graphics = Graphics.FromImage(image2);
			graphics.InterpolationMode = InterpolationMode.High;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.Clear(Color.White);
			graphics.DrawImage(image, new Rectangle(0, 0, num, num2), new Rectangle(x, y, num3, num4), GraphicsUnit.Pixel);
			try
			{
				image2.Save(thumbnailPath, ImageFormat.Jpeg);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				image.Dispose();
				image2.Dispose();
				graphics.Dispose();
			}
		}
	}
}
