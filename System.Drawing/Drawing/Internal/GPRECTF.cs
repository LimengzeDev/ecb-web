using System;

namespace System.Drawing.Internal
{
	// Token: 0x020000E8 RID: 232
	internal struct GPRECTF
	{
		// Token: 0x06000C3B RID: 3131 RVA: 0x0002B636 File Offset: 0x00029836
		internal GPRECTF(float x, float y, float width, float height)
		{
			this.X = x;
			this.Y = y;
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0002B655 File Offset: 0x00029855
		internal GPRECTF(RectangleF rect)
		{
			this.X = rect.X;
			this.Y = rect.Y;
			this.Width = rect.Width;
			this.Height = rect.Height;
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0002B68B File Offset: 0x0002988B
		internal SizeF SizeF
		{
			get
			{
				return new SizeF(this.Width, this.Height);
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0002B69E File Offset: 0x0002989E
		internal RectangleF ToRectangleF()
		{
			return new RectangleF(this.X, this.Y, this.Width, this.Height);
		}

		// Token: 0x04000AC4 RID: 2756
		internal float X;

		// Token: 0x04000AC5 RID: 2757
		internal float Y;

		// Token: 0x04000AC6 RID: 2758
		internal float Width;

		// Token: 0x04000AC7 RID: 2759
		internal float Height;
	}
}
