using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Token: 0x02000002 RID: 2
public class DrawImg
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000002 RID: 2 RVA: 0x00002088 File Offset: 0x00001088
	// (set) Token: 0x06000003 RID: 3 RVA: 0x000020A0 File Offset: 0x000010A0
	public string PublicWorkingDirectory
	{
		get
		{
			return this.WorkingDirectory;
		}
		set
		{
			this.WorkingDirectory = value;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000004 RID: 4 RVA: 0x000020AC File Offset: 0x000010AC
	// (set) Token: 0x06000005 RID: 5 RVA: 0x000020C4 File Offset: 0x000010C4
	public string PublicImageName
	{
		get
		{
			return this.ImageName;
		}
		set
		{
			this.ImageName = value;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000006 RID: 6 RVA: 0x000020D0 File Offset: 0x000010D0
	// (set) Token: 0x06000007 RID: 7 RVA: 0x000020E8 File Offset: 0x000010E8
	public string PublicImageWater
	{
		get
		{
			return this.ImageWater;
		}
		set
		{
			this.dealtype = DrawImg.DealType.WaterImage;
			this.ImageWater = value;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000008 RID: 8 RVA: 0x000020FC File Offset: 0x000010FC
	// (set) Token: 0x06000009 RID: 9 RVA: 0x00002114 File Offset: 0x00001114
	public string PublicFontString
	{
		get
		{
			return this.FontString;
		}
		set
		{
			this.dealtype = DrawImg.DealType.WaterFont;
			this.FontString = value;
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002128 File Offset: 0x00001128
	public void DealImage()
	{
		this.IsDouble();
		switch (this.dealtype)
		{
		case DrawImg.DealType.WaterImage:
			this.WriteImg();
			break;
		case DrawImg.DealType.WaterFont:
			this.WriteFont();
			break;
		case DrawImg.DealType.DoubleDo:
			this.WriteFontAndImg();
			break;
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002178 File Offset: 0x00001178
	private void IsDouble()
	{
		bool flag = (this.ImageWater ?? "") != "" && (this.FontString ?? "") != "";
		if (flag)
		{
			this.dealtype = DrawImg.DealType.DoubleDo;
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000021CC File Offset: 0x000011CC
	private void WriteFont()
	{
		Image image = Image.FromFile(this.WorkingDirectory + this.ImageName);
		int width = image.Width;
		int height = image.Height;
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
		bitmap.SetResolution(image.HorizontalResolution, image.VerticalResolution);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
		int[] array = new int[]
		{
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
		for (int i = 0; i < 7; i++)
		{
			font = new Font("arial", (float)array[i], FontStyle.Bold);
			sizeF = graphics.MeasureString(this.FontString, font);
			bool flag = (ushort)sizeF.Width < (ushort)width;
			if (flag)
			{
				break;
			}
		}
		int num = (int)((double)height * 0.05);
		float num2 = (float)(height - num) - sizeF.Height / 2f;
		float num3 = (float)(width / 2);
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Center;
		SolidBrush brush = new SolidBrush(Color.FromArgb(153, 0, 0, 0));
		graphics.DrawString(this.FontString, font, brush, new PointF(num3 + 1f, num2 + 1f), stringFormat);
		SolidBrush brush2 = new SolidBrush(Color.FromArgb(153, 255, 255, 255));
		graphics.DrawString(this.FontString, font, brush2, new PointF(num3, num2), stringFormat);
		image = bitmap;
		graphics.Dispose();
		image.Save(this.WorkingDirectory + this.ImageName + "_finally.jpg", ImageFormat.Jpeg);
		image.Dispose();
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000239C File Offset: 0x0000139C
	private void WriteImg()
	{
		Image image = Image.FromFile(this.WorkingDirectory + this.ImageName);
		int width = image.Width;
		int height = image.Height;
		bool flag = (width >= 400 && width >= 300) || (width >= 300 && width >= 400);
		if (flag)
		{
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			bitmap.SetResolution(image.HorizontalResolution, image.VerticalResolution);
			Graphics graphics = Graphics.FromImage(bitmap);
			Image image2 = new Bitmap(this.WorkingDirectory + this.ImageWater);
			int width2 = image2.Width;
			int height2 = image2.Height;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
			Bitmap bitmap2 = new Bitmap(bitmap);
			bitmap2.SetResolution(image.HorizontalResolution, image.VerticalResolution);
			Graphics graphics2 = Graphics.FromImage(bitmap2);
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
			array5[3] = 1f;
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
			int x = width - width2 - 10;
			int y = height - height2 - 10;
			graphics2.DrawImage(image2, new Rectangle(x, y, width2, height2), 0, 0, width2, height2, GraphicsUnit.Pixel, imageAttributes);
			image = bitmap2;
			graphics.Dispose();
			graphics2.Dispose();
			image.Save(this.WorkingDirectory + this.ImageName.Replace("tmp_", ""), ImageFormat.Jpeg);
			image.Dispose();
			image2.Dispose();
		}
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000025E0 File Offset: 0x000015E0
	private void WriteFontAndImg()
	{
		Image image = Image.FromFile(this.WorkingDirectory + this.ImageName);
		int width = image.Width;
		int height = image.Height;
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
		bitmap.SetResolution(image.HorizontalResolution, image.VerticalResolution);
		Graphics graphics = Graphics.FromImage(bitmap);
		Image image2 = new Bitmap(this.WorkingDirectory + this.ImageWater);
		int width2 = image2.Width;
		int height2 = image2.Height;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
		int[] array = new int[]
		{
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
		for (int i = 0; i < 7; i++)
		{
			font = new Font("arial", (float)array[i], FontStyle.Bold);
			sizeF = graphics.MeasureString(this.FontString, font);
			bool flag = (ushort)sizeF.Width < (ushort)width;
			if (flag)
			{
				break;
			}
		}
		int num = (int)((double)height * 0.05);
		float num2 = (float)(height - num) - sizeF.Height / 2f;
		float num3 = (float)(width / 2);
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Center;
		SolidBrush brush = new SolidBrush(Color.FromArgb(153, 0, 0, 0));
		graphics.DrawString(this.FontString, font, brush, new PointF(num3 + 1f, num2 + 1f), stringFormat);
		SolidBrush brush2 = new SolidBrush(Color.FromArgb(153, 255, 255, 255));
		graphics.DrawString(this.FontString, font, brush2, new PointF(num3, num2), stringFormat);
		Bitmap bitmap2 = new Bitmap(bitmap);
		bitmap2.SetResolution(image.HorizontalResolution, image.VerticalResolution);
		Graphics graphics2 = Graphics.FromImage(bitmap2);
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
		float[][] array2 = new float[5][];
		int num4 = 0;
		float[] array3 = new float[5];
		array3[0] = 1f;
		array2[num4] = array3;
		int num5 = 1;
		float[] array4 = new float[5];
		array4[1] = 1f;
		array2[num5] = array4;
		int num6 = 2;
		float[] array5 = new float[5];
		array5[2] = 1f;
		array2[num6] = array5;
		int num7 = 3;
		float[] array6 = new float[5];
		array6[3] = 0.3f;
		array2[num7] = array6;
		array2[4] = new float[]
		{
			0f,
			0f,
			0f,
			0f,
			1f
		};
		float[][] newColorMatrix = array2;
		ColorMatrix newColorMatrix2 = new ColorMatrix(newColorMatrix);
		imageAttributes.SetColorMatrix(newColorMatrix2, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
		int x = width - width2 - 10;
		int y = 10;
		graphics2.DrawImage(image2, new Rectangle(x, y, width2, height2), 0, 0, width2, height2, GraphicsUnit.Pixel, imageAttributes);
		image = bitmap2;
		graphics.Dispose();
		graphics2.Dispose();
		image.Save(this.WorkingDirectory + this.ImageName, ImageFormat.Jpeg);
		image.Dispose();
		image2.Dispose();
	}

	// Token: 0x04000001 RID: 1
	private string WorkingDirectory = string.Empty;

	// Token: 0x04000002 RID: 2
	private string ImageName = string.Empty;

	// Token: 0x04000003 RID: 3
	private string ImageWater = string.Empty;

	// Token: 0x04000004 RID: 4
	private string FontString = string.Empty;

	// Token: 0x04000005 RID: 5
	private DrawImg.DealType dealtype;

	// Token: 0x02000053 RID: 83
	private enum DealType
	{
		// Token: 0x040000B9 RID: 185
		NONE,
		// Token: 0x040000BA RID: 186
		WaterImage,
		// Token: 0x040000BB RID: 187
		WaterFont,
		// Token: 0x040000BC RID: 188
		DoubleDo
	}
}
