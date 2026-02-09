using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000122 RID: 290
	[XmlRoot("tbl", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Table
	{
		// Token: 0x06000AE0 RID: 2784 RVA: 0x00019808 File Offset: 0x00017A08
		public CT_Table()
		{
			this.trField = new List<CT_TableRow>();
			this.tblGridField = new List<CT_TableCol>();
			this.tblPrField = new CT_TableProperties();
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00019831 File Offset: 0x00017A31
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x00019839 File Offset: 0x00017A39
		[XmlElement(Order = 0)]
		public CT_TableProperties tblPr
		{
			get
			{
				return this.tblPrField;
			}
			set
			{
				this.tblPrField = value;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00019842 File Offset: 0x00017A42
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0001984A File Offset: 0x00017A4A
		[XmlArrayItem("gridCol", IsNullable = false)]
		[XmlArray(Order = 1)]
		public List<CT_TableCol> tblGrid
		{
			get
			{
				return this.tblGridField;
			}
			set
			{
				this.tblGridField = value;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00019853 File Offset: 0x00017A53
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x0001985B File Offset: 0x00017A5B
		[XmlElement("tr", Order = 2)]
		public List<CT_TableRow> tr
		{
			get
			{
				return this.trField;
			}
			set
			{
				this.trField = value;
			}
		}

		// Token: 0x04000599 RID: 1433
		private CT_TableProperties tblPrField;

		// Token: 0x0400059A RID: 1434
		private List<CT_TableCol> tblGridField;

		// Token: 0x0400059B RID: 1435
		private List<CT_TableRow> trField;
	}
}
