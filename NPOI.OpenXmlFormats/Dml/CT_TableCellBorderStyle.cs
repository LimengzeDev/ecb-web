using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200012D RID: 301
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TableCellBorderStyle
	{
		// Token: 0x06000B78 RID: 2936 RVA: 0x00019DF8 File Offset: 0x00017FF8
		public CT_TableCellBorderStyle()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.tr2blField = new CT_ThemeableLineStyle();
			this.tl2brField = new CT_ThemeableLineStyle();
			this.insideVField = new CT_ThemeableLineStyle();
			this.insideHField = new CT_ThemeableLineStyle();
			this.bottomField = new CT_ThemeableLineStyle();
			this.topField = new CT_ThemeableLineStyle();
			this.rightField = new CT_ThemeableLineStyle();
			this.leftField = new CT_ThemeableLineStyle();
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x00019E6E File Offset: 0x0001806E
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00019E76 File Offset: 0x00018076
		[XmlElement(Order = 0)]
		public CT_ThemeableLineStyle left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00019E7F File Offset: 0x0001807F
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x00019E87 File Offset: 0x00018087
		[XmlElement(Order = 1)]
		public CT_ThemeableLineStyle right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00019E90 File Offset: 0x00018090
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x00019E98 File Offset: 0x00018098
		[XmlElement(Order = 2)]
		public CT_ThemeableLineStyle top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00019EA1 File Offset: 0x000180A1
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x00019EA9 File Offset: 0x000180A9
		[XmlElement(Order = 3)]
		public CT_ThemeableLineStyle bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00019EB2 File Offset: 0x000180B2
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00019EBA File Offset: 0x000180BA
		[XmlElement(Order = 4)]
		public CT_ThemeableLineStyle insideH
		{
			get
			{
				return this.insideHField;
			}
			set
			{
				this.insideHField = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00019EC3 File Offset: 0x000180C3
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00019ECB File Offset: 0x000180CB
		[XmlElement(Order = 5)]
		public CT_ThemeableLineStyle insideV
		{
			get
			{
				return this.insideVField;
			}
			set
			{
				this.insideVField = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00019ED4 File Offset: 0x000180D4
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00019EDC File Offset: 0x000180DC
		[XmlElement(Order = 6)]
		public CT_ThemeableLineStyle tl2br
		{
			get
			{
				return this.tl2brField;
			}
			set
			{
				this.tl2brField = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00019EE5 File Offset: 0x000180E5
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00019EED File Offset: 0x000180ED
		[XmlElement(Order = 7)]
		public CT_ThemeableLineStyle tr2bl
		{
			get
			{
				return this.tr2blField;
			}
			set
			{
				this.tr2blField = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00019EF6 File Offset: 0x000180F6
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00019EFE File Offset: 0x000180FE
		[XmlElement(Order = 8)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x040005E4 RID: 1508
		private CT_ThemeableLineStyle leftField;

		// Token: 0x040005E5 RID: 1509
		private CT_ThemeableLineStyle rightField;

		// Token: 0x040005E6 RID: 1510
		private CT_ThemeableLineStyle topField;

		// Token: 0x040005E7 RID: 1511
		private CT_ThemeableLineStyle bottomField;

		// Token: 0x040005E8 RID: 1512
		private CT_ThemeableLineStyle insideHField;

		// Token: 0x040005E9 RID: 1513
		private CT_ThemeableLineStyle insideVField;

		// Token: 0x040005EA RID: 1514
		private CT_ThemeableLineStyle tl2brField;

		// Token: 0x040005EB RID: 1515
		private CT_ThemeableLineStyle tr2blField;

		// Token: 0x040005EC RID: 1516
		private CT_OfficeArtExtensionList extLstField;
	}
}
