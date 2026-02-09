using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000070 RID: 112
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_OrgChart
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x0000B057 File Offset: 0x00009257
		public CT_OrgChart()
		{
			this.valField = false;
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0000B066 File Offset: 0x00009266
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0000B06E File Offset: 0x0000926E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x040002D1 RID: 721
		private bool valField;
	}
}
