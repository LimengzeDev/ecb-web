using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace System.Windows.Forms
{
	// Token: 0x020003C5 RID: 965
	public class ToolStripItemImageRenderEventArgs : ToolStripItemRenderEventArgs
	{
		// Token: 0x06004067 RID: 16487 RVA: 0x001166B0 File Offset: 0x001148B0
		public ToolStripItemImageRenderEventArgs(Graphics g, ToolStripItem item, Rectangle imageRectangle) : base(g, item)
		{
			this.image = ((item.RightToLeftAutoMirrorImage && item.RightToLeft == RightToLeft.Yes) ? item.MirroredImage : item.Image);
			this.imageRectangle = imageRectangle;
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x001166FC File Offset: 0x001148FC
		public ToolStripItemImageRenderEventArgs(Graphics g, ToolStripItem item, Image image, Rectangle imageRectangle) : base(g, item)
		{
			this.image = image;
			this.imageRectangle = imageRectangle;
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06004069 RID: 16489 RVA: 0x00116720 File Offset: 0x00114920
		public Image Image
		{
			get
			{
				return this.image;
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x0600406A RID: 16490 RVA: 0x00116728 File Offset: 0x00114928
		public Rectangle ImageRectangle
		{
			get
			{
				return this.imageRectangle;
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x0600406B RID: 16491 RVA: 0x00116730 File Offset: 0x00114930
		// (set) Token: 0x0600406C RID: 16492 RVA: 0x00116738 File Offset: 0x00114938
		internal bool ShiftOnPress
		{
			get
			{
				return this.shiftOnPress;
			}
			set
			{
				this.shiftOnPress = value;
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x0600406D RID: 16493 RVA: 0x00116741 File Offset: 0x00114941
		// (set) Token: 0x0600406E RID: 16494 RVA: 0x00116749 File Offset: 0x00114949
		internal ImageAttributes ImageAttributes
		{
			get
			{
				return this.imageAttr;
			}
			set
			{
				this.imageAttr = value;
			}
		}

		// Token: 0x040024AE RID: 9390
		private Image image;

		// Token: 0x040024AF RID: 9391
		private Rectangle imageRectangle = Rectangle.Empty;

		// Token: 0x040024B0 RID: 9392
		private bool shiftOnPress;

		// Token: 0x040024B1 RID: 9393
		private ImageAttributes imageAttr;
	}
}
