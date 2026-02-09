using System;
using System.Drawing;

namespace System.Web.UI.Design
{
	// Token: 0x02000036 RID: 54
	public sealed class DesignerRegionMouseEventArgs : EventArgs
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x0000D0D3 File Offset: 0x0000B2D3
		public DesignerRegionMouseEventArgs(DesignerRegion region, Point location)
		{
			this._location = location;
			this._region = region;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000D0E9 File Offset: 0x0000B2E9
		public Point Location
		{
			get
			{
				return this._location;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000D0F1 File Offset: 0x0000B2F1
		public DesignerRegion Region
		{
			get
			{
				return this._region;
			}
		}

		// Token: 0x0400012D RID: 301
		private Point _location;

		// Token: 0x0400012E RID: 302
		private DesignerRegion _region;
	}
}
