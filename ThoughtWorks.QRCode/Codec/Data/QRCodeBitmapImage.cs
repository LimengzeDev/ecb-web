using System;
using System.Drawing;

namespace ThoughtWorks.QRCode.Codec.Data
{
	// Token: 0x0200000B RID: 11
	public class QRCodeBitmapImage : QRCodeImage
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00005F99 File Offset: 0x00004F99
		public QRCodeBitmapImage(Bitmap image)
		{
			this.image = image;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00005FAC File Offset: 0x00004FAC
		public virtual int Width
		{
			get
			{
				return this.image.Width;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00005FCC File Offset: 0x00004FCC
		public virtual int Height
		{
			get
			{
				return this.image.Height;
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005FEC File Offset: 0x00004FEC
		public virtual int getPixel(int x, int y)
		{
			return this.image.GetPixel(x, y).ToArgb();
		}

		// Token: 0x04000024 RID: 36
		private Bitmap image;
	}
}
