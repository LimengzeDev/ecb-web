using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace YunEdu.Common
{
	// Token: 0x0200003B RID: 59
	public class ImageWaterMark
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x00012180 File Offset: 0x00011180
		public void addWaterMark(string oldpath, string newpath, WaterMarkType wmtType, string sWaterMarkContent)
		{
			try
			{
				Image image = Image.FromFile(oldpath);
				Bitmap bitmap = new Bitmap(image.Width, image.Height, PixelFormat.Format24bppRgb);
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.Clear(Color.White);
				graphics.SmoothingMode = SmoothingMode.HighQuality;
				graphics.InterpolationMode = InterpolationMode.High;
				graphics.DrawImage(image, 0, 0, image.Width, image.Height);
				if (wmtType == WaterMarkType.TextMark)
				{
					this.addWatermarkText(graphics, sWaterMarkContent, "WM_BOTTOM_RIGHT", image.Width, image.Height);
				}
				bitmap.Save(newpath);
				bitmap.Dispose();
				image.Dispose();
			}
			catch
			{
				bool flag = File.Exists(oldpath);
				if (flag)
				{
					File.Delete(oldpath);
				}
			}
			finally
			{
				bool flag2 = File.Exists(oldpath);
				if (flag2)
				{
					File.Delete(oldpath);
				}
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00012278 File Offset: 0x00011278
		private void addWatermarkText(Graphics picture, string _watermarkText, string _watermarkPosition, int _width, int _height)
		{
			int[] array = new int[]
			{
				32,
				30,
				28,
				26,
				24,
				22,
				20,
				18,
				16,
				14,
				12,
				10,
				8,
				6,
				4
			};
			Font font = null;
			SizeF sizeF = default(SizeF);
			for (int i = 0; i < array.Length; i++)
			{
				font = new Font("Arial Black", (float)array[i], FontStyle.Bold);
				sizeF = picture.MeasureString(_watermarkText, font);
				bool flag = (ushort)sizeF.Width < (ushort)_width;
				if (flag)
				{
					break;
				}
			}
			Bitmap bitmap = new Bitmap((int)sizeF.Width + 3, (int)sizeF.Height + 3, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			PointF pointF = new PointF(0f, 0f);
			Brush brush = new SolidBrush(Color.FromArgb(255, Color.Black));
			Brush brush2 = new SolidBrush(Color.FromArgb(255, Color.Black));
			graphics.DrawString(_watermarkText, font, brush, pointF.X, pointF.Y + 1f);
			graphics.DrawString(_watermarkText, font, brush, pointF.X + 1f, pointF.Y);
			graphics.DrawString(_watermarkText, font, brush2, pointF.X + 1f, pointF.Y + 1f);
			graphics.DrawString(_watermarkText, font, brush2, pointF.X, pointF.Y + 2f);
			graphics.DrawString(_watermarkText, font, brush2, pointF.X + 2f, pointF.Y);
			brush.Dispose();
			brush2.Dispose();
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.DrawString(_watermarkText, font, new SolidBrush(Color.White), pointF.X, pointF.Y, StringFormat.GenericDefault);
			graphics.Save();
			graphics.Dispose();
			this.addWatermarkImage(picture, new Bitmap(bitmap), "WM_BOTTOM_RIGHT", _width, _height);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00012460 File Offset: 0x00011460
		private void addWatermarkImage(Graphics picture, Image iTheImage, string _watermarkPosition, int _width, int _height)
		{
			Image image = new Bitmap(iTheImage);
			ImageAttributes imageAttributes = new ImageAttributes();
			ColorMap[] map = new ColorMap[]
			{
				new ColorMap
				{
					OldColor = Color.FromArgb(255, 0, 255, 0),
					NewColor = Color.FromArgb(0, 0, 0, 0)
				}
			};
			imageAttributes.SetRemapTable(map, ColorAdjustType.Bitmap);
			float[][] array = new float[5][];
			int num = 0;
			float[] array2 = new float[5];
			array2[0] = 1f;
			array[num] = array2;
			int num2 = 1;
			float[] array3 = new float[5];
			array3[1] = 1f;
			array[num2] = array3;
			int num3 = 2;
			float[] array4 = new float[5];
			array4[2] = 1f;
			array[num3] = array4;
			int num4 = 3;
			float[] array5 = new float[5];
			array5[3] = 0.3f;
			array[num4] = array5;
			array[4] = new float[]
			{
				0f,
				0f,
				0f,
				0f,
				1f
			};
			float[][] newColorMatrix = array;
			ColorMatrix newColorMatrix2 = new ColorMatrix(newColorMatrix);
			imageAttributes.SetColorMatrix(newColorMatrix2, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
			int x = 0;
			int y = 0;
			bool flag = _width > image.Width * 4 && _height > image.Height * 4;
			double num5;
			if (flag)
			{
				num5 = 1.0;
			}
			else
			{
				bool flag2 = _width > image.Width * 4 && _height < image.Height * 4;
				if (flag2)
				{
					num5 = Convert.ToDouble(_height / 4) / Convert.ToDouble(image.Height);
				}
				else
				{
					bool flag3 = _width < image.Width * 4 && _height > image.Height * 4;
					if (flag3)
					{
						num5 = Convert.ToDouble(_width / 4) / Convert.ToDouble(image.Width);
					}
					else
					{
						bool flag4 = _width * image.Height > _height * image.Width;
						if (flag4)
						{
							num5 = Convert.ToDouble(_height / 4) / Convert.ToDouble(image.Height);
						}
						else
						{
							num5 = Convert.ToDouble(_width / 4) / Convert.ToDouble(image.Width);
						}
					}
				}
			}
			int num6 = Convert.ToInt32((double)image.Width * num5);
			int num7 = Convert.ToInt32((double)image.Height * num5);
			if (!(_watermarkPosition == "WM_TOP_LEFT"))
			{
				if (!(_watermarkPosition == "WM_TOP_RIGHT"))
				{
					if (!(_watermarkPosition == "WM_BOTTOM_RIGHT"))
					{
						if (_watermarkPosition == "WM_BOTTOM_LEFT")
						{
							x = 10;
							y = _height - num7 - 10;
						}
					}
					else
					{
						x = _width - num6 - 10;
						y = _height - num7 - 10;
					}
				}
				else
				{
					x = _width - num6 - 10;
					y = 10;
				}
			}
			else
			{
				x = 10;
				y = 10;
			}
			picture.DrawImage(image, new Rectangle(x, y, num6, num7), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
			image.Dispose();
			imageAttributes.Dispose();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001271C File Offset: 0x0001171C
		private void addWatermarkImage(Graphics picture, string WaterMarkPicPath, string _watermarkPosition, int _width, int _height)
		{
			Image iTheImage = new Bitmap(WaterMarkPicPath);
			this.addWatermarkImage(picture, iTheImage, _watermarkPosition, _width, _height);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00012740 File Offset: 0x00011740
		private void SaveImage(Image image, string savePath, ImageCodecInfo ici)
		{
			EncoderParameters encoderParameters = new EncoderParameters(1);
			encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 90L);
			image.Save(savePath, ici, encoderParameters);
			encoderParameters.Dispose();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001277C File Offset: 0x0001177C
		private ImageCodecInfo GetCodecInfo(string mimeType)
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

		// Token: 0x060001DD RID: 477 RVA: 0x000127C8 File Offset: 0x000117C8
		public void ToThumbnailImages(string SourceImagePath, string ThumbnailImagePath, int ThumbnailImageWidth)
		{
			Hashtable hashtable = new Hashtable();
			hashtable[".jpeg"] = "image/jpeg";
			hashtable[".jpg"] = "image/jpeg";
			hashtable[".png"] = "image/png";
			hashtable[".tif"] = "image/tiff";
			hashtable[".tiff"] = "image/tiff";
			hashtable[".bmp"] = "image/bmp";
			hashtable[".gif"] = "image/gif";
			string key = SourceImagePath.Substring(SourceImagePath.LastIndexOf(".")).ToLower();
			Image image = Image.FromFile(SourceImagePath);
			int num = ThumbnailImageWidth / 4 * 3;
			int width = image.Width;
			int height = image.Height;
			bool flag = (double)width / (double)height >= 1.3333333730697632;
			if (flag)
			{
				num = height * ThumbnailImageWidth / width;
			}
			else
			{
				ThumbnailImageWidth = width * num / height;
			}
			bool flag2 = ThumbnailImageWidth < 1 || num < 1;
			if (!flag2)
			{
				Bitmap image2 = new Bitmap(ThumbnailImageWidth, num, PixelFormat.Format32bppArgb);
				Graphics graphics = Graphics.FromImage(image2);
				graphics.Clear(Color.Transparent);
				graphics.SmoothingMode = SmoothingMode.HighQuality;
				graphics.InterpolationMode = InterpolationMode.High;
				graphics.DrawImage(image, new Rectangle(0, 0, ThumbnailImageWidth, num));
				image.Dispose();
				try
				{
					this.SaveImage(image2, ThumbnailImagePath, this.GetCodecInfo((string)hashtable[key]));
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}
	}
}
