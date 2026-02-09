using System;

namespace System.Drawing.Imaging
{
	// Token: 0x0200008F RID: 143
	public sealed class ColorMap
	{
		// Token: 0x060008E5 RID: 2277 RVA: 0x0002265B File Offset: 0x0002085B
		public ColorMap()
		{
			this.oldColor = default(Color);
			this.newColor = default(Color);
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0002267B File Offset: 0x0002087B
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x00022683 File Offset: 0x00020883
		public Color OldColor
		{
			get
			{
				return this.oldColor;
			}
			set
			{
				this.oldColor = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0002268C File Offset: 0x0002088C
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00022694 File Offset: 0x00020894
		public Color NewColor
		{
			get
			{
				return this.newColor;
			}
			set
			{
				this.newColor = value;
			}
		}

		// Token: 0x04000748 RID: 1864
		private Color oldColor;

		// Token: 0x04000749 RID: 1865
		private Color newColor;
	}
}
