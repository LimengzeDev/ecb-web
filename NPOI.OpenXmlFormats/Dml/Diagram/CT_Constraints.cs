using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000058 RID: 88
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Constraints
	{
		// Token: 0x06000383 RID: 899 RVA: 0x0000A312 File Offset: 0x00008512
		public CT_Constraints()
		{
			this.constrField = new List<CT_Constraint>();
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0000A325 File Offset: 0x00008525
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0000A32D File Offset: 0x0000852D
		[XmlElement("constr", Order = 0)]
		public List<CT_Constraint> constr
		{
			get
			{
				return this.constrField;
			}
			set
			{
				this.constrField = value;
			}
		}

		// Token: 0x040001DE RID: 478
		private List<CT_Constraint> constrField;
	}
}
