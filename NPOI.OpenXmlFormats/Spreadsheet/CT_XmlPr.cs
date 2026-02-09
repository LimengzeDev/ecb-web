using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000550 RID: 1360
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_XmlPr
	{
		// Token: 0x060035DD RID: 13789 RVA: 0x00085C5A File Offset: 0x00083E5A
		public CT_XmlPr()
		{
			this.extLstField = new CT_ExtensionList();
		}

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060035DE RID: 13790 RVA: 0x00085C6D File Offset: 0x00083E6D
		// (set) Token: 0x060035DF RID: 13791 RVA: 0x00085C75 File Offset: 0x00083E75
		[XmlElement]
		public CT_ExtensionList extLst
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

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060035E0 RID: 13792 RVA: 0x00085C7E File Offset: 0x00083E7E
		// (set) Token: 0x060035E1 RID: 13793 RVA: 0x00085C86 File Offset: 0x00083E86
		[XmlAttribute]
		public uint mapId
		{
			get
			{
				return this.mapIdField;
			}
			set
			{
				this.mapIdField = value;
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060035E2 RID: 13794 RVA: 0x00085C8F File Offset: 0x00083E8F
		// (set) Token: 0x060035E3 RID: 13795 RVA: 0x00085C97 File Offset: 0x00083E97
		[XmlAttribute]
		public string xpath
		{
			get
			{
				return this.xpathField;
			}
			set
			{
				this.xpathField = value;
			}
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060035E4 RID: 13796 RVA: 0x00085CA0 File Offset: 0x00083EA0
		// (set) Token: 0x060035E5 RID: 13797 RVA: 0x00085CA8 File Offset: 0x00083EA8
		[XmlAttribute]
		public ST_XmlDataType xmlDataType
		{
			get
			{
				return this.xmlDataTypeField;
			}
			set
			{
				this.xmlDataTypeField = value;
			}
		}

		// Token: 0x04002252 RID: 8786
		private CT_ExtensionList extLstField;

		// Token: 0x04002253 RID: 8787
		private uint mapIdField;

		// Token: 0x04002254 RID: 8788
		private string xpathField;

		// Token: 0x04002255 RID: 8789
		private ST_XmlDataType xmlDataTypeField;
	}
}
