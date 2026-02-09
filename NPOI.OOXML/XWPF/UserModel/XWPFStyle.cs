using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D4 RID: 212
	public class XWPFStyle
	{
		// Token: 0x06000B24 RID: 2852 RVA: 0x0002BAC0 File Offset: 0x00029CC0
		public XWPFStyle(CT_Style style) : this(style, null)
		{
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0002BACA File Offset: 0x00029CCA
		public XWPFStyle(CT_Style style, XWPFStyles styles)
		{
			this.ctStyle = style;
			this.styles = styles;
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x0002BAE0 File Offset: 0x00029CE0
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x0002BAED File Offset: 0x00029CED
		public string StyleId
		{
			get
			{
				return this.ctStyle.styleId;
			}
			set
			{
				this.ctStyle.styleId = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x0002BAFB File Offset: 0x00029CFB
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x0002BB08 File Offset: 0x00029D08
		public ST_StyleType StyleType
		{
			get
			{
				return this.ctStyle.type;
			}
			set
			{
				this.ctStyle.type = value;
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0002BB16 File Offset: 0x00029D16
		public void SetStyle(CT_Style style)
		{
			this.ctStyle = style;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0002BB1F File Offset: 0x00029D1F
		public CT_Style GetCTStyle()
		{
			return this.ctStyle;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0002BB27 File Offset: 0x00029D27
		public XWPFStyles GetStyles()
		{
			return this.styles;
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0002BB2F File Offset: 0x00029D2F
		public string BasisStyleID
		{
			get
			{
				if (this.ctStyle.basedOn != null)
				{
					return this.ctStyle.basedOn.val;
				}
				return null;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x0002BB50 File Offset: 0x00029D50
		public string LinkStyleID
		{
			get
			{
				if (this.ctStyle.link != null)
				{
					return this.ctStyle.link.val;
				}
				return null;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0002BB71 File Offset: 0x00029D71
		public string NextStyleID
		{
			get
			{
				if (this.ctStyle.next != null)
				{
					return this.ctStyle.next.val;
				}
				return null;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x0002BB92 File Offset: 0x00029D92
		public string Name
		{
			get
			{
				if (this.ctStyle.IsSetName())
				{
					return this.ctStyle.name.val;
				}
				return null;
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0002BBB4 File Offset: 0x00029DB4
		public bool HasSameName(XWPFStyle compStyle)
		{
			CT_Style ctstyle = compStyle.GetCTStyle();
			string val = ctstyle.name.val;
			return val.Equals(this.ctStyle.name.val);
		}

		// Token: 0x040003E2 RID: 994
		private CT_Style ctStyle;

		// Token: 0x040003E3 RID: 995
		protected XWPFStyles styles;
	}
}
