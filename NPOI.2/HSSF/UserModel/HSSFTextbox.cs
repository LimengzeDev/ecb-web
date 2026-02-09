using System;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020000F3 RID: 243
	[Serializable]
	public class HSSFTextbox : HSSFSimpleShape, Textbox, Shape
	{
		// Token: 0x06000853 RID: 2131 RVA: 0x00013546 File Offset: 0x00011746
		public HSSFTextbox(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			base.ShapeType = (int)HSSFTextbox.OBJECT_TYPE_TEXT;
			this.halign = HSSFTextbox.HORIZONTAL_ALIGNMENT_LEFT;
			this.valign = HSSFTextbox.VERTICAL_ALIGNMENT_TOP;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00013581 File Offset: 0x00011781
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00013589 File Offset: 0x00011789
		public virtual RichTextString String
		{
			get
			{
				return this.str;
			}
			set
			{
				if (value.NumFormattingRuns == 0)
				{
					value.ApplyFont(0);
				}
				this.str = value;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x000135A1 File Offset: 0x000117A1
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x000135A9 File Offset: 0x000117A9
		public int MarginLeft
		{
			get
			{
				return this.marginLeft;
			}
			set
			{
				this.marginLeft = value;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x000135B2 File Offset: 0x000117B2
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x000135BA File Offset: 0x000117BA
		public int MarginRight
		{
			get
			{
				return this.marginRight;
			}
			set
			{
				this.marginRight = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x000135C3 File Offset: 0x000117C3
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x000135CB File Offset: 0x000117CB
		public int MarginTop
		{
			get
			{
				return this.marginTop;
			}
			set
			{
				this.marginTop = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x000135D4 File Offset: 0x000117D4
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x000135DC File Offset: 0x000117DC
		public int MarginBottom
		{
			get
			{
				return this.marginBottom;
			}
			set
			{
				this.marginBottom = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000135E5 File Offset: 0x000117E5
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x000135ED File Offset: 0x000117ED
		public short HorizontalAlignment
		{
			get
			{
				return this.halign;
			}
			set
			{
				this.halign = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x000135F6 File Offset: 0x000117F6
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x000135FE File Offset: 0x000117FE
		public short VerticalAlignment
		{
			get
			{
				return this.valign;
			}
			set
			{
				this.valign = value;
			}
		}

		// Token: 0x04000379 RID: 889
		public static short OBJECT_TYPE_TEXT = 6;

		// Token: 0x0400037A RID: 890
		public static short HORIZONTAL_ALIGNMENT_LEFT = 1;

		// Token: 0x0400037B RID: 891
		public static short HORIZONTAL_ALIGNMENT_CENTERED = 2;

		// Token: 0x0400037C RID: 892
		public static short HORIZONTAL_ALIGNMENT_RIGHT = 3;

		// Token: 0x0400037D RID: 893
		public static short HORIZONTAL_ALIGNMENT_JUSTIFIED = 4;

		// Token: 0x0400037E RID: 894
		public static short HORIZONTAL_ALIGNMENT_DISTRIBUTED = 7;

		// Token: 0x0400037F RID: 895
		public static short VERTICAL_ALIGNMENT_TOP = 1;

		// Token: 0x04000380 RID: 896
		public static short VERTICAL_ALIGNMENT_CENTER = 2;

		// Token: 0x04000381 RID: 897
		public static short VERTICAL_ALIGNMENT_BOTTOM = 3;

		// Token: 0x04000382 RID: 898
		public static short VERTICAL_ALIGNMENT_JUSTIFY = 4;

		// Token: 0x04000383 RID: 899
		public static short VERTICAL_ALIGNMENT_DISTRIBUTED = 7;

		// Token: 0x04000384 RID: 900
		private int marginLeft;

		// Token: 0x04000385 RID: 901
		private int marginRight;

		// Token: 0x04000386 RID: 902
		private int marginTop;

		// Token: 0x04000387 RID: 903
		private int marginBottom;

		// Token: 0x04000388 RID: 904
		private short halign;

		// Token: 0x04000389 RID: 905
		private short valign;

		// Token: 0x0400038A RID: 906
		private RichTextString str = new HSSFRichTextString("");
	}
}
