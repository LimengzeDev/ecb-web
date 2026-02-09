using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace YunEdu.Common
{
	// Token: 0x02000023 RID: 35
	public class DiscuzWaterMark
	{
		// Token: 0x0600012F RID: 303 RVA: 0x0000DEAC File Offset: 0x0000CEAC
		public static void AddImageSignPic(Image img, string filename, string watermarkFilename, int watermarkStatus, int quality, int watermarkTransparency)
		{
			Graphics graphics = Graphics.FromImage(img);
			graphics.InterpolationMode = InterpolationMode.High;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			Image image = new Bitmap(watermarkFilename);
			bool flag = image.Height >= img.Height || image.Width >= img.Width;
			if (!flag)
			{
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
				float num = 0.5f;
				bool flag2 = watermarkTransparency >= 1 && watermarkTransparency <= 10;
				if (flag2)
				{
					num = (float)watermarkTransparency / 10f;
				}
				float[][] array = new float[5][];
				int num2 = 0;
				float[] array2 = new float[5];
				array2[0] = 1f;
				array[num2] = array2;
				int num3 = 1;
				float[] array3 = new float[5];
				array3[1] = 1f;
				array[num3] = array3;
				int num4 = 2;
				float[] array4 = new float[5];
				array4[2] = 1f;
				array[num4] = array4;
				int num5 = 3;
				float[] array5 = new float[5];
				array5[3] = num;
				array[num5] = array5;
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
				switch (watermarkStatus)
				{
				case 1:
					x = (int)((float)img.Width * 0.01f);
					y = (int)((float)img.Height * 0.01f);
					break;
				case 2:
					x = (int)((float)img.Width * 0.5f - (float)(image.Width / 2));
					y = (int)((float)img.Height * 0.01f);
					break;
				case 3:
					x = (int)((float)img.Width * 0.99f - (float)image.Width);
					y = (int)((float)img.Height * 0.01f);
					break;
				case 4:
					x = (int)((float)img.Width * 0.01f);
					y = (int)((float)img.Height * 0.5f - (float)(image.Height / 2));
					break;
				case 5:
					x = (int)((float)img.Width * 0.5f - (float)(image.Width / 2));
					y = (int)((float)img.Height * 0.5f - (float)(image.Height / 2));
					break;
				case 6:
					x = (int)((float)img.Width * 0.99f - (float)image.Width);
					y = (int)((float)img.Height * 0.5f - (float)(image.Height / 2));
					break;
				case 7:
					x = (int)((float)img.Width * 0.01f);
					y = (int)((float)img.Height * 0.99f - (float)image.Height);
					break;
				case 8:
					x = (int)((float)img.Width * 0.5f - (float)(image.Width / 2));
					y = (int)((float)img.Height * 0.99f - (float)image.Height);
					break;
				case 9:
					x = (int)((float)img.Width * 0.99f - (float)image.Width);
					y = (int)((float)img.Height * 0.99f - (float)image.Height);
					break;
				}
				graphics.DrawImage(image, new Rectangle(x, y, image.Width, image.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
				ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
				ImageCodecInfo imageCodecInfo = null;
				foreach (ImageCodecInfo imageCodecInfo2 in imageEncoders)
				{
					bool flag3 = imageCodecInfo2.MimeType.IndexOf("jpeg") > -1;
					if (flag3)
					{
						imageCodecInfo = imageCodecInfo2;
					}
				}
				EncoderParameters encoderParameters = new EncoderParameters();
				long[] array7 = new long[1];
				bool flag4 = quality < 0 || quality > 100;
				if (flag4)
				{
					quality = 80;
				}
				array7[0] = (long)quality;
				EncoderParameter encoderParameter = new EncoderParameter(Encoder.Quality, array7);
				encoderParameters.Param[0] = encoderParameter;
				bool flag5 = imageCodecInfo != null;
				if (flag5)
				{
					img.Save(filename, imageCodecInfo, encoderParameters);
				}
				else
				{
					img.Save(filename);
				}
				graphics.Dispose();
				img.Dispose();
				image.Dispose();
				imageAttributes.Dispose();
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000E2DC File Offset: 0x0000D2DC
		public static void AddImageSignText(Image img, string filename, string watermarkText, int watermarkStatus, int quality, string fontname, int fontsize)
		{
			Graphics graphics = Graphics.FromImage(img);
			Font font = new Font(fontname, (float)fontsize, FontStyle.Regular, GraphicsUnit.Pixel);
			SizeF sizeF = graphics.MeasureString(watermarkText, font);
			float num = 0f;
			float num2 = 0f;
			switch (watermarkStatus)
			{
			case 1:
				num = (float)img.Width * 0.01f;
				num2 = (float)img.Height * 0.01f;
				break;
			case 2:
				num = (float)img.Width * 0.5f - sizeF.Width / 2f;
				num2 = (float)img.Height * 0.01f;
				break;
			case 3:
				num = (float)img.Width * 0.99f - sizeF.Width;
				num2 = (float)img.Height * 0.01f;
				break;
			case 4:
				num = (float)img.Width * 0.01f;
				num2 = (float)img.Height * 0.5f - sizeF.Height / 2f;
				break;
			case 5:
				num = (float)img.Width * 0.5f - sizeF.Width / 2f;
				num2 = (float)img.Height * 0.5f - sizeF.Height / 2f;
				break;
			case 6:
				num = (float)img.Width * 0.99f - sizeF.Width;
				num2 = (float)img.Height * 0.5f - sizeF.Height / 2f;
				break;
			case 7:
				num = (float)img.Width * 0.01f;
				num2 = (float)img.Height * 0.99f - sizeF.Height;
				break;
			case 8:
				num = (float)img.Width * 0.5f - sizeF.Width / 2f;
				num2 = (float)img.Height * 0.99f - sizeF.Height;
				break;
			case 9:
				num = (float)img.Width * 0.99f - sizeF.Width;
				num2 = (float)img.Height * 0.99f - sizeF.Height;
				break;
			}
			graphics.DrawString(watermarkText, font, new SolidBrush(Color.White), num + 1f, num2 + 1f);
			graphics.DrawString(watermarkText, font, new SolidBrush(Color.Black), num, num2);
			ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
			ImageCodecInfo imageCodecInfo = null;
			foreach (ImageCodecInfo imageCodecInfo2 in imageEncoders)
			{
				bool flag = imageCodecInfo2.MimeType.IndexOf("jpeg") > -1;
				if (flag)
				{
					imageCodecInfo = imageCodecInfo2;
				}
			}
			EncoderParameters encoderParameters = new EncoderParameters();
			long[] array2 = new long[1];
			bool flag2 = quality < 0 || quality > 100;
			if (flag2)
			{
				quality = 80;
			}
			array2[0] = (long)quality;
			EncoderParameter encoderParameter = new EncoderParameter(Encoder.Quality, array2);
			encoderParameters.Param[0] = encoderParameter;
			bool flag3 = imageCodecInfo != null;
			if (flag3)
			{
				img.Save(filename, imageCodecInfo, encoderParameters);
			}
			else
			{
				img.Save(filename);
			}
			graphics.Dispose();
			img.Dispose();
		}
	}
}
