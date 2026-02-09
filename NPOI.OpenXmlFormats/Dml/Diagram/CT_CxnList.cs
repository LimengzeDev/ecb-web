using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200004C RID: 76
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_CxnList
	{
		// Token: 0x06000333 RID: 819 RVA: 0x00009EDE File Offset: 0x000080DE
		public CT_CxnList()
		{
			this.cxnField = new List<CT_Cxn>();
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00009EF1 File Offset: 0x000080F1
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00009EF9 File Offset: 0x000080F9
		[XmlElement("cxn", Order = 0)]
		public List<CT_Cxn> cxn
		{
			get
			{
				return this.cxnField;
			}
			set
			{
				this.cxnField = value;
			}
		}

		// Token: 0x04000178 RID: 376
		private List<CT_Cxn> cxnField;
	}
}
