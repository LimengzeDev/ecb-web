using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000064 RID: 100
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_AdjLst
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0000A8D6 File Offset: 0x00008AD6
		public CT_AdjLst()
		{
			this.adjField = new List<CT_Adj>();
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000A8E9 File Offset: 0x00008AE9
		// (set) Token: 0x060003DC RID: 988 RVA: 0x0000A8F1 File Offset: 0x00008AF1
		[XmlElement("adj", Order = 0)]
		public List<CT_Adj> adj
		{
			get
			{
				return this.adjField;
			}
			set
			{
				this.adjField = value;
			}
		}

		// Token: 0x04000269 RID: 617
		private List<CT_Adj> adjField;
	}
}
