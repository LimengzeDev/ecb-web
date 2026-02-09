using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200010E RID: 270
	public sealed class AmbientProperties
	{
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001020F File Offset: 0x0000E40F
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00010217 File Offset: 0x0000E417
		public Color BackColor
		{
			get
			{
				return this.backColor;
			}
			set
			{
				this.backColor = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00010220 File Offset: 0x0000E420
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00010228 File Offset: 0x0000E428
		public Cursor Cursor
		{
			get
			{
				return this.cursor;
			}
			set
			{
				this.cursor = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00010231 File Offset: 0x0000E431
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00010239 File Offset: 0x0000E439
		public Font Font
		{
			get
			{
				return this.font;
			}
			set
			{
				this.font = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00010242 File Offset: 0x0000E442
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0001024A File Offset: 0x0000E44A
		public Color ForeColor
		{
			get
			{
				return this.foreColor;
			}
			set
			{
				this.foreColor = value;
			}
		}

		// Token: 0x04000512 RID: 1298
		private Color backColor;

		// Token: 0x04000513 RID: 1299
		private Color foreColor;

		// Token: 0x04000514 RID: 1300
		private Cursor cursor;

		// Token: 0x04000515 RID: 1301
		private Font font;
	}
}
