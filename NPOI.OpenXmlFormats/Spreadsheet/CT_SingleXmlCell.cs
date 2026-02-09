using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200054E RID: 1358
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SingleXmlCell
	{
		// Token: 0x060035C9 RID: 13769 RVA: 0x00085B85 File Offset: 0x00083D85
		public CT_SingleXmlCell()
		{
			this.extLstField = new CT_ExtensionList();
			this.xmlCellPrField = new CT_XmlCellPr();
		}

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x00085BA3 File Offset: 0x00083DA3
		// (set) Token: 0x060035CB RID: 13771 RVA: 0x00085BAB File Offset: 0x00083DAB
		[XmlElement]
		public CT_XmlCellPr xmlCellPr
		{
			get
			{
				return this.xmlCellPrField;
			}
			set
			{
				this.xmlCellPrField = value;
			}
		}

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x00085BB4 File Offset: 0x00083DB4
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x00085BBC File Offset: 0x00083DBC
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

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x00085BC5 File Offset: 0x00083DC5
		// (set) Token: 0x060035CF RID: 13775 RVA: 0x00085BCD File Offset: 0x00083DCD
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

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x060035D0 RID: 13776 RVA: 0x00085BD6 File Offset: 0x00083DD6
		// (set) Token: 0x060035D1 RID: 13777 RVA: 0x00085BDE File Offset: 0x00083DDE
		[XmlAttribute]
		public string r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x00085BE7 File Offset: 0x00083DE7
		// (set) Token: 0x060035D3 RID: 13779 RVA: 0x00085BEF File Offset: 0x00083DEF
		[XmlAttribute]
		public uint connectionId
		{
			get
			{
				return this.connectionIdField;
			}
			set
			{
				this.connectionIdField = value;
			}
		}

		// Token: 0x04002249 RID: 8777
		private CT_XmlCellPr xmlCellPrField;

		// Token: 0x0400224A RID: 8778
		private CT_ExtensionList extLstField;

		// Token: 0x0400224B RID: 8779
		private uint idField;

		// Token: 0x0400224C RID: 8780
		private string rField;

		// Token: 0x0400224D RID: 8781
		private uint connectionIdField;
	}
}
