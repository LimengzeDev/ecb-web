using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200012C RID: 300
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TableStyleTextStyle
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x00019D3A File Offset: 0x00017F3A
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x00019D42 File Offset: 0x00017F42
		[XmlElement(Order = 0)]
		public CT_FontCollection font
		{
			get
			{
				return this.fontField;
			}
			set
			{
				this.fontField = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00019D4B File Offset: 0x00017F4B
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x00019D53 File Offset: 0x00017F53
		[XmlElement(Order = 1)]
		public CT_FontReference fontRef
		{
			get
			{
				return this.fontRefField;
			}
			set
			{
				this.fontRefField = value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00019D5C File Offset: 0x00017F5C
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x00019D64 File Offset: 0x00017F64
		[XmlElement(Order = 2)]
		public CT_ScRgbColor scrgbClr
		{
			get
			{
				return this.scrgbClrField;
			}
			set
			{
				this.scrgbClrField = value;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x00019D6D File Offset: 0x00017F6D
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x00019D75 File Offset: 0x00017F75
		[XmlElement(Order = 3)]
		public CT_SRgbColor srgbClr
		{
			get
			{
				return this.srgbClrField;
			}
			set
			{
				this.srgbClrField = value;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00019D7E File Offset: 0x00017F7E
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00019D86 File Offset: 0x00017F86
		[XmlElement(Order = 4)]
		public CT_HslColor hslClr
		{
			get
			{
				return this.hslClrField;
			}
			set
			{
				this.hslClrField = value;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00019D8F File Offset: 0x00017F8F
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x00019D97 File Offset: 0x00017F97
		[XmlElement(Order = 5)]
		public CT_SystemColor sysClr
		{
			get
			{
				return this.sysClrField;
			}
			set
			{
				this.sysClrField = value;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00019DA0 File Offset: 0x00017FA0
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x00019DA8 File Offset: 0x00017FA8
		[XmlElement(Order = 6)]
		public CT_SchemeColor schemeClr
		{
			get
			{
				return this.schemeClrField;
			}
			set
			{
				this.schemeClrField = value;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00019DB1 File Offset: 0x00017FB1
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00019DB9 File Offset: 0x00017FB9
		[XmlElement(Order = 7)]
		public CT_PresetColor prstClr
		{
			get
			{
				return this.prstClrField;
			}
			set
			{
				this.prstClrField = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00019DC2 File Offset: 0x00017FC2
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00019DCA File Offset: 0x00017FCA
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

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00019DD3 File Offset: 0x00017FD3
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x00019DDB File Offset: 0x00017FDB
		[DefaultValue(ST_OnOffStyleType.def)]
		[XmlAttribute]
		public ST_OnOffStyleType b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00019DE4 File Offset: 0x00017FE4
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x00019DEC File Offset: 0x00017FEC
		[XmlAttribute]
		[DefaultValue(ST_OnOffStyleType.def)]
		public ST_OnOffStyleType i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x040005D9 RID: 1497
		private CT_FontCollection fontField;

		// Token: 0x040005DA RID: 1498
		private CT_FontReference fontRefField;

		// Token: 0x040005DB RID: 1499
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x040005DC RID: 1500
		private CT_SRgbColor srgbClrField;

		// Token: 0x040005DD RID: 1501
		private CT_HslColor hslClrField;

		// Token: 0x040005DE RID: 1502
		private CT_SystemColor sysClrField;

		// Token: 0x040005DF RID: 1503
		private CT_SchemeColor schemeClrField;

		// Token: 0x040005E0 RID: 1504
		private CT_PresetColor prstClrField;

		// Token: 0x040005E1 RID: 1505
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005E2 RID: 1506
		private ST_OnOffStyleType bField;

		// Token: 0x040005E3 RID: 1507
		private ST_OnOffStyleType iField;
	}
}
