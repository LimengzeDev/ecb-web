using System;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public abstract class HSSFShape : Shape
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x000079B8 File Offset: 0x00005BB8
		protected HSSFShape(Shape parent, HSSFAnchor anchor)
		{
			this.parent = parent;
			this.Anchor = anchor;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00007A05 File Offset: 0x00005C05
		public Shape Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00007A0D File Offset: 0x00005C0D
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00007A15 File Offset: 0x00005C15
		public HSSFAnchor Anchor
		{
			get
			{
				return this.anchor;
			}
			set
			{
				if (this.parent == null)
				{
					if (value is HSSFChildAnchor)
					{
						throw new ArgumentException("Must use client anchors for shapes directly attached to sheet.");
					}
				}
				else if (value is HSSFClientAnchor)
				{
					throw new ArgumentException("Must use child anchors for shapes attached to Groups.");
				}
				this.anchor = value;
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00007A4C File Offset: 0x00005C4C
		public void SetLineStyleColor(int lineStyleColor)
		{
			this.lineStyleColor = lineStyleColor;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00007A55 File Offset: 0x00005C55
		public int LineStyleColor
		{
			get
			{
				return this.lineStyleColor;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00007A5D File Offset: 0x00005C5D
		public void SetLineStyleColor(int red, int green, int blue)
		{
			this.lineStyleColor = (blue << 16 | green << 8 | red);
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00007A6F File Offset: 0x00005C6F
		// (set) Token: 0x060002ED RID: 749 RVA: 0x00007A77 File Offset: 0x00005C77
		public int FillColor
		{
			get
			{
				return this.fillColor;
			}
			set
			{
				this.fillColor = value;
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00007A80 File Offset: 0x00005C80
		public void SetFillColor(int red, int green, int blue)
		{
			this.FillColor = (blue << 16 | green << 8 | red);
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00007A92 File Offset: 0x00005C92
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00007A9A File Offset: 0x00005C9A
		public int LineWidth
		{
			get
			{
				return this.lineWidth;
			}
			set
			{
				this.lineWidth = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00007AA3 File Offset: 0x00005CA3
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00007AAB File Offset: 0x00005CAB
		public int LineStyle
		{
			get
			{
				return this.lineStyle;
			}
			set
			{
				this.lineStyle = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00007AB4 File Offset: 0x00005CB4
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00007ABC File Offset: 0x00005CBC
		public bool IsNoFill
		{
			get
			{
				return this.noFill;
			}
			set
			{
				this.noFill = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00007AC5 File Offset: 0x00005CC5
		public virtual int CountOfAllChildren
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0400015E RID: 350
		public static int LINEWIDTH_ONE_PT = 12700;

		// Token: 0x0400015F RID: 351
		public static int LINEWIDTH_DEFAULT = 9525;

		// Token: 0x04000160 RID: 352
		public static int LINESTYLE_SOLID = 0;

		// Token: 0x04000161 RID: 353
		public static int LINESTYLE_DASHSYS = 1;

		// Token: 0x04000162 RID: 354
		public static int LINESTYLE_DOTSYS = 2;

		// Token: 0x04000163 RID: 355
		public static int LINESTYLE_DASHDOTSYS = 3;

		// Token: 0x04000164 RID: 356
		public static int LINESTYLE_DASHDOTDOTSYS = 4;

		// Token: 0x04000165 RID: 357
		public static int LINESTYLE_DOTGEL = 5;

		// Token: 0x04000166 RID: 358
		public static int LINESTYLE_DASHGEL = 6;

		// Token: 0x04000167 RID: 359
		public static int LINESTYLE_LONGDASHGEL = 7;

		// Token: 0x04000168 RID: 360
		public static int LINESTYLE_DASHDOTGEL = 8;

		// Token: 0x04000169 RID: 361
		public static int LINESTYLE_LONGDASHDOTGEL = 9;

		// Token: 0x0400016A RID: 362
		public static int LINESTYLE_LONGDASHDOTDOTGEL = 10;

		// Token: 0x0400016B RID: 363
		public static int LINESTYLE_NONE = -1;

		// Token: 0x0400016C RID: 364
		private Shape parent;

		// Token: 0x0400016D RID: 365
		private HSSFAnchor anchor;

		// Token: 0x0400016E RID: 366
		private int lineStyleColor = 134217792;

		// Token: 0x0400016F RID: 367
		private int fillColor = 134217737;

		// Token: 0x04000170 RID: 368
		private int lineWidth = HSSFShape.LINEWIDTH_DEFAULT;

		// Token: 0x04000171 RID: 369
		private int lineStyle = HSSFShape.LINESTYLE_SOLID;

		// Token: 0x04000172 RID: 370
		private bool noFill;
	}
}
