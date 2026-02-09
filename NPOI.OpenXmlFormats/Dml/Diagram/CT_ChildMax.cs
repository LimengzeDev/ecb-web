using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000071 RID: 113
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_ChildMax
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x0000B077 File Offset: 0x00009277
		public CT_ChildMax()
		{
			this.valField = -1;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000B086 File Offset: 0x00009286
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0000B08E File Offset: 0x0000928E
		[DefaultValue(-1)]
		[XmlAttribute]
		public int val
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

		// Token: 0x040002D2 RID: 722
		private int valField;
	}
}
