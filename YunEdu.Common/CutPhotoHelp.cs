using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace YunEdu.Common
{
	// Token: 0x0200001B RID: 27
	public class CutPhotoHelp
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x0000A02C File Offset: 0x0000902C
		public static string SaveCutPic(string pPath, string pSavedPath, int pPartStartPointX, int pPartStartPointY, int pPartWidth, int pPartHeight, int pOrigStartPointX, int pOrigStartPointY, int imageWidth, int imageHeight, string _filename)
		{
			string result;
			using (Image image = Image.FromFile(pPath))
			{
				bool flag = image.Width == imageWidth && image.Height == imageHeight;
				if (flag)
				{
					result = CutPhotoHelp.SaveCutPic(pPath, pSavedPath, pPartStartPointX, pPartStartPointY, pPartWidth, pPartHeight, pOrigStartPointX, pOrigStartPointY);
				}
				else
				{
					string text = pSavedPath + "\\" + _filename;
					Bitmap bitmap = CutPhotoHelp.MakeThumbnail(image, imageWidth, imageHeight);
					Bitmap bitmap2 = new Bitmap(pPartWidth, pPartHeight);
					Graphics graphics = Graphics.FromImage(bitmap2);
					Rectangle destRect = new Rectangle(new Point(pPartStartPointX, pPartStartPointY), new Size(pPartWidth, pPartHeight));
					Rectangle srcRect = new Rectangle(new Point(pOrigStartPointX, pOrigStartPointY), new Size(pPartWidth, pPartHeight));
					Graphics graphics2 = Graphics.FromImage(bitmap2);
					graphics2.Clear(Color.White);
					graphics2.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics2.SmoothingMode = SmoothingMode.HighQuality;
					graphics.DrawImage(bitmap, destRect, srcRect, GraphicsUnit.Pixel);
					graphics2.Dispose();
					image.Dispose();
					bool flag2 = File.Exists(text);
					if (flag2)
					{
						File.SetAttributes(text, FileAttributes.Normal);
						File.Delete(text);
					}
					bitmap2.Save(text, ImageFormat.Jpeg);
					bitmap2.Dispose();
					bitmap.Dispose();
					result = _filename;
				}
			}
			return result;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000A188 File Offset: 0x00009188
		public static Bitmap MakeThumbnail(Image fromImg, int width, int height)
		{
			Bitmap bitmap = new Bitmap(width, height);
			int width2 = fromImg.Width;
			int height2 = fromImg.Height;
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.High;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.Clear(Color.Transparent);
			graphics.DrawImage(fromImg, new Rectangle(0, 0, width, height), new Rectangle(0, 0, width2, height2), GraphicsUnit.Pixel);
			return bitmap;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000A1F4 File Offset: 0x000091F4
		public static string SaveCutPic(string pPath, string pSavedPath, int pPartStartPointX, int pPartStartPointY, int pPartWidth, int pPartHeight, int pOrigStartPointX, int pOrigStartPointY)
		{
			string text = DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
			string text2 = pSavedPath + "\\" + text;
			using (Image image = Image.FromFile(pPath))
			{
				Bitmap bitmap = new Bitmap(pPartWidth, pPartHeight);
				Graphics graphics = Graphics.FromImage(bitmap);
				Rectangle destRect = new Rectangle(new Point(pPartStartPointX, pPartStartPointY), new Size(pPartWidth, pPartHeight));
				Rectangle srcRect = new Rectangle(new Point(pOrigStartPointX, pOrigStartPointY), new Size(pPartWidth, pPartHeight));
				Graphics graphics2 = Graphics.FromImage(bitmap);
				graphics2.Clear(Color.White);
				graphics2.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics2.SmoothingMode = SmoothingMode.HighQuality;
				graphics.DrawImage(image, destRect, srcRect, GraphicsUnit.Pixel);
				graphics2.Dispose();
				image.Dispose();
				bool flag = File.Exists(text2);
				if (flag)
				{
					File.SetAttributes(text2, FileAttributes.Normal);
					File.Delete(text2);
				}
				bitmap.Save(text2, ImageFormat.Jpeg);
				bitmap.Dispose();
			}
			return text;
		}
	}
}
