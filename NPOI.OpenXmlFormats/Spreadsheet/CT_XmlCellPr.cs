using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200054F RID: 1359
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_XmlCellPr
	{
		// Token: 0x060035D4 RID: 13780 RVA: 0x00085BF8 File Offset: 0x00083DF8
		public CT_XmlCellPr()
		{
			this.extLstField = new CT_ExtensionList();
			this.xmlPrField = new CT_XmlPr();
		}

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x060035D5 RID: 13781 RVA: 0x00085C16 File Offset: 0x00083E16
		// (set) Token: 0x060035D6 RID: 13782 RVA: 0x00085C1E File Offset: 0x00083E1E
		[XmlElement]
		public CT_XmlPr xmlPr
		{
			get
			{
				return this.xmlPrField;
			}
			set
			{
				this.xmlPrField = value;
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x00085C27 File Offset: 0x00083E27
		// (set) Token: 0x060035D8 RID: 13784 RVA: 0x00085C2F File Offset: 0x00083E2F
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

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x00085C38 File Offset: 0x00083E38
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x00085C40 File Offset: 0x00083E40
		[XmlAttribute]
		public uint id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x00085C49 File Offset: 0x00083E49
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x00085C51 File Offset: 0x00083E51
		[XmlAttribute]
		public string uniqueName
		{
			get
			{
				return this.uniqueNameField;
			}
			set
			{
				this.uniqueNameField = value;
			}
		}

		// Token: 0x0400224E RID: 8782
		private CT_XmlPr xmlPrField;

		// Token: 0x0400224F RID: 8783
		private CT_ExtensionList extLstField;

		// Token: 0x04002250 RID: 8784
		private uint idField;

		// Token: 0x04002251 RID: 8785
		private string uniqueNameField;
	}
}
