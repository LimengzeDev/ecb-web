using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000064 RID: 100
	public class ImageUtility
	{
		// Token: 0x06000280 RID: 640 RVA: 0x0002F790 File Offset: 0x0002D990
		public Bitmap MergeQrImg(Bitmap qrImg, Bitmap headerImg, double n = 0.23)
		{
			int num = 10;
			float horizontalResolution = qrImg.HorizontalResolution;
			float verticalResolution = qrImg.VerticalResolution;
			float num2 = (float)(10 * qrImg.Width - 36 * num) * 1f / 36f;
			Image image = this.ZoomPic(headerImg, (double)(num2 / (float)headerImg.Width));
			int num3 = image.Width + num;
			Bitmap bitmap = new Bitmap(num3, num3);
			bitmap.MakeTransparent();
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.Clear(Color.Transparent);
			Pen pen = new Pen(new SolidBrush(Color.White));
			Rectangle rect = new Rectangle(0, 0, num3 - 1, num3 - 1);
			using (GraphicsPath graphicsPath = this.CreateRoundedRectanglePath(rect, 1))
			{
				graphics.DrawPath(pen, graphicsPath);
				graphics.FillPath(new SolidBrush(Color.White), graphicsPath);
			}
			Bitmap image2 = new Bitmap(image.Width, image.Width);
			Graphics graphics2 = Graphics.FromImage(image2);
			graphics2.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics2.SmoothingMode = SmoothingMode.HighQuality;
			graphics2.Clear(Color.Transparent);
			Pen pen2 = new Pen(new SolidBrush(Color.Gray));
			Rectangle rect2 = new Rectangle(0, 0, image.Width - 1, image.Width - 1);
			using (GraphicsPath graphicsPath2 = this.CreateRoundedRectanglePath(rect2, 1))
			{
				graphics2.DrawPath(pen2, graphicsPath2);
				TextureBrush brush = new TextureBrush(image);
				graphics2.FillPath(brush, graphicsPath2);
			}
			graphics2.Dispose();
			PointF pointF = new PointF((float)((num3 - image.Width) / 2), (float)((num3 - image.Height) / 2));
			graphics.DrawImage(image2, pointF.X, pointF.Y, (float)image.Width, (float)image.Height);
			graphics.Dispose();
			Bitmap bitmap2 = new Bitmap(qrImg.Width, qrImg.Height);
			bitmap2.MakeTransparent();
			bitmap2.SetResolution(horizontalResolution, verticalResolution);
			bitmap.SetResolution(horizontalResolution, verticalResolution);
			Graphics graphics3 = Graphics.FromImage(bitmap2);
			graphics3.Clear(Color.Transparent);
			graphics3.DrawImage(qrImg, 0, 0);
			PointF point = new PointF((float)((qrImg.Width - bitmap.Width) / 2), (float)((qrImg.Height - bitmap.Height) / 2));
			graphics3.DrawImage(bitmap, point);
			graphics3.Dispose();
			return bitmap2;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0002FA34 File Offset: 0x0002DC34
		private GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int cornerRadius)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rect.X, rect.Y, cornerRadius * 2, cornerRadius * 2, 180f, 90f);
			graphicsPath.AddLine(rect.X + cornerRadius, rect.Y, rect.Right - cornerRadius * 2, rect.Y);
			graphicsPath.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y, cornerRadius * 2, cornerRadius * 2, 270f, 90f);
			graphicsPath.AddLine(rect.Right, rect.Y + cornerRadius * 2, rect.Right, rect.Y + rect.Height - cornerRadius * 2);
			graphicsPath.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y + rect.Height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0f, 90f);
			graphicsPath.AddLine(rect.Right - cornerRadius * 2, rect.Bottom, rect.X + cornerRadius * 2, rect.Bottom);
			graphicsPath.AddArc(rect.X, rect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90f, 90f);
			graphicsPath.AddLine(rect.X, rect.Bottom - cornerRadius * 2, rect.X, rect.Y + cornerRadius * 2);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0002FBC4 File Offset: 0x0002DDC4
		private Image ZoomPic(Image initImage, double n)
		{
			double num = (double)initImage.Width;
			double num2 = (double)initImage.Height;
			num = n * (double)initImage.Width;
			num2 = n * (double)initImage.Height;
			Image image = new Bitmap((int)num, (int)num2);
			Graphics graphics = Graphics.FromImage(image);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.Clear(Color.Transparent);
			graphics.DrawImage(initImage, new Rectangle(0, 0, image.Width, image.Height), new Rectangle(0, 0, initImage.Width, initImage.Height), GraphicsUnit.Pixel);
			graphics.Dispose();
			return image;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0002FC60 File Offset: 0x0002DE60
		public static Bitmap GetThumbnail(Bitmap b, int destHeight, int destWidth)
		{
			ImageFormat rawFormat = b.RawFormat;
			int width = b.Width;
			int height = b.Height;
			bool flag = height > destHeight || width > destWidth;
			int num;
			int num2;
			if (flag)
			{
				bool flag2 = width * destHeight > height * destWidth;
				if (flag2)
				{
					num = destWidth;
					num2 = destWidth * height / width;
				}
				else
				{
					num2 = destHeight;
					num = width * destHeight / height;
				}
			}
			else
			{
				num = width;
				num2 = height;
			}
			Bitmap bitmap = new Bitmap(destWidth, destHeight);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.Transparent);
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(b, new Rectangle((destWidth - num) / 2, (destHeight - num2) / 2, num, num2), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel);
			graphics.Dispose();
			EncoderParameters encoderParameters = new EncoderParameters();
			long[] value = new long[]
			{
				100L
			};
			EncoderParameter encoderParameter = new EncoderParameter(Encoder.Quality, value);
			encoderParameters.Param[0] = encoderParameter;
			b.Dispose();
			return bitmap;
		}
	}
}
