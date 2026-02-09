using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000074 RID: 116
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_Direction
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0000B0D7 File Offset: 0x000092D7
		public CT_Direction()
		{
			this.valField = ST_Direction.norm;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000B0E6 File Offset: 0x000092E6
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0000B0EE File Offset: 0x000092EE
		[DefaultValue(ST_Direction.norm)]
		[XmlAttribute]
		public ST_Direction val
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

		// Token: 0x040002D5 RID: 725
		private ST_Direction valField;
	}
}
