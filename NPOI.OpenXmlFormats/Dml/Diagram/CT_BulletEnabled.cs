using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000073 RID: 115
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_BulletEnabled
	{
		// Token: 0x06000496 RID: 1174 RVA: 0x0000B0B7 File Offset: 0x000092B7
		public CT_BulletEnabled()
		{
			this.valField = false;
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000B0C6 File Offset: 0x000092C6
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x0000B0CE File Offset: 0x000092CE
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x040002D4 RID: 724
		private bool valField;
	}
}
