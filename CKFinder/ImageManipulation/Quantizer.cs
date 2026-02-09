using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ImageManipulation
{
	// Token: 0x0200000C RID: 12
	public abstract class Quantizer
	{
		// Token: 0x06000052 RID: 82 RVA: 0x0000388C File Offset: 0x0000288C
		public Quantizer(bool singlePass)
		{
			this._singlePass = singlePass;
			this._pixelSize = Marshal.SizeOf(typeof(Quantizer.Color32));
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000038B4 File Offset: 0x000028B4
		public Bitmap Quantize(Image source)
		{
			int height = source.Height;
			int width = source.Width;
			Rectangle rectangle = new Rectangle(0, 0, width, height);
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
			Bitmap bitmap2 = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.PageUnit = GraphicsUnit.Pixel;
				graphics.DrawImage(source, rectangle);
			}
			BitmapData bitmapData = null;
			try
			{
				bitmapData = bitmap.LockBits(rectangle, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
				if (!this._singlePass)
				{
					this.FirstPass(bitmapData, width, height);
				}
				bitmap2.Palette = this.GetPalette(bitmap2.Palette);
				this.SecondPass(bitmapData, bitmap2, width, height, rectangle);
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap2;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000039AC File Offset: 0x000029AC
		protected virtual void FirstPass(BitmapData sourceData, int width, int height)
		{
			IntPtr intPtr = sourceData.Scan0;
			for (int i = 0; i < height; i++)
			{
				IntPtr pSourcePixel = intPtr;
				for (int j = 0; j < width; j++)
				{
					this.InitialQuantizePixel(new Quantizer.Color32(pSourcePixel));
					pSourcePixel = (IntPtr)(pSourcePixel.ToInt64() + (long)this._pixelSize);
				}
				intPtr = (IntPtr)(intPtr.ToInt64() + (long)sourceData.Stride);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003A24 File Offset: 0x00002A24
		protected virtual void SecondPass(BitmapData sourceData, Bitmap output, int width, int height, Rectangle bounds)
		{
			BitmapData bitmapData = null;
			try
			{
				bitmapData = output.LockBits(bounds, ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
				IntPtr intPtr = sourceData.Scan0;
				IntPtr intPtr2 = intPtr;
				IntPtr ptr = intPtr2;
				IntPtr intPtr3 = bitmapData.Scan0;
				IntPtr ptr2 = intPtr3;
				byte val = this.QuantizePixel(new Quantizer.Color32(intPtr2));
				Marshal.WriteByte(ptr2, val);
				for (int i = 0; i < height; i++)
				{
					intPtr2 = intPtr;
					ptr2 = intPtr3;
					for (int j = 0; j < width; j++)
					{
						if (Marshal.ReadInt32(ptr) != Marshal.ReadInt32(intPtr2))
						{
							val = this.QuantizePixel(new Quantizer.Color32(intPtr2));
							ptr = intPtr2;
						}
						Marshal.WriteByte(ptr2, val);
						intPtr2 = (IntPtr)(intPtr2.ToInt64() + (long)this._pixelSize);
						ptr2 = (IntPtr)(ptr2.ToInt64() + 1L);
					}
					intPtr = (IntPtr)(intPtr.ToInt64() + (long)sourceData.Stride);
					intPtr3 = (IntPtr)(intPtr3.ToInt64() + (long)bitmapData.Stride);
				}
			}
			finally
			{
				output.UnlockBits(bitmapData);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003B5C File Offset: 0x00002B5C
		protected virtual void InitialQuantizePixel(Quantizer.Color32 pixel)
		{
		}

		// Token: 0x06000057 RID: 87
		protected abstract byte QuantizePixel(Quantizer.Color32 pixel);

		// Token: 0x06000058 RID: 88
		protected abstract ColorPalette GetPalette(ColorPalette original);

		// Token: 0x04000049 RID: 73
		private bool _singlePass;

		// Token: 0x0400004A RID: 74
		private int _pixelSize;

		// Token: 0x0200000D RID: 13
		[StructLayout(LayoutKind.Explicit)]
		public struct Color32
		{
			// Token: 0x06000059 RID: 89 RVA: 0x00003B5F File Offset: 0x00002B5F
			public Color32(IntPtr pSourcePixel)
			{
				this = (Quantizer.Color32)Marshal.PtrToStructure(pSourcePixel, typeof(Quantizer.Color32));
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600005A RID: 90 RVA: 0x00003B80 File Offset: 0x00002B80
			public Color Color
			{
				get
				{
					return Color.FromArgb((int)this.Alpha, (int)this.Red, (int)this.Green, (int)this.Blue);
				}
			}

			// Token: 0x0400004B RID: 75
			[FieldOffset(0)]
			public byte Blue;

			// Token: 0x0400004C RID: 76
			[FieldOffset(1)]
			public byte Green;

			// Token: 0x0400004D RID: 77
			[FieldOffset(2)]
			public byte Red;

			// Token: 0x0400004E RID: 78
			[FieldOffset(3)]
			public byte Alpha;

			// Token: 0x0400004F RID: 79
			[FieldOffset(0)]
			public int ARGB;
		}
	}
}
