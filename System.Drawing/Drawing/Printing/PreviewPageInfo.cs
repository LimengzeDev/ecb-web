using System;

namespace System.Drawing.Printing
{
	// Token: 0x0200005D RID: 93
	public sealed class PreviewPageInfo
	{
		// Token: 0x06000761 RID: 1889 RVA: 0x0001E043 File Offset: 0x0001C243
		public PreviewPageInfo(Image image, Size physicalSize)
		{
			this.image = image;
			this.physicalSize = physicalSize;
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0001E064 File Offset: 0x0001C264
		public Image Image
		{
			get
			{
				return this.image;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x0001E06C File Offset: 0x0001C26C
		public Size PhysicalSize
		{
			get
			{
				return this.physicalSize;
			}
		}

		// Token: 0x040006B4 RID: 1716
		private Image image;

		// Token: 0x040006B5 RID: 1717
		private Size physicalSize = Size.Empty;
	}
}
