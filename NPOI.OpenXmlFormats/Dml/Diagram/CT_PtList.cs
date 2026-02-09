using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200004B RID: 75
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_PtList
	{
		// Token: 0x06000330 RID: 816 RVA: 0x00009EBA File Offset: 0x000080BA
		public CT_PtList()
		{
			this.ptField = new List<CT_Pt>();
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00009ECD File Offset: 0x000080CD
		// (set) Token: 0x06000332 RID: 818 RVA: 0x00009ED5 File Offset: 0x000080D5
		[XmlElement("pt", Order = 0)]
		public List<CT_Pt> pt
		{
			get
			{
				return this.ptField;
			}
			set
			{
				this.ptField = value;
			}
		}

		// Token: 0x04000177 RID: 375
		private List<CT_Pt> ptField;
	}
}
