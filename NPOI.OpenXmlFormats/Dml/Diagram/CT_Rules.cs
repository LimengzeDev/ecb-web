using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000061 RID: 97
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Rules
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x0000A790 File Offset: 0x00008990
		public CT_Rules()
		{
			this.ruleField = new List<CT_NumericRule>();
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000A7A3 File Offset: 0x000089A3
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000A7AB File Offset: 0x000089AB
		[XmlElement("rule", Order = 0)]
		public List<CT_NumericRule> rule
		{
			get
			{
				return this.ruleField;
			}
			set
			{
				this.ruleField = value;
			}
		}

		// Token: 0x0400025E RID: 606
		private List<CT_NumericRule> ruleField;
	}
}
