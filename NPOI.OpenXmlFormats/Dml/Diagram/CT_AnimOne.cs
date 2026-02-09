using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000078 RID: 120
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AnimOne
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x0000B117 File Offset: 0x00009317
		public CT_AnimOne()
		{
			this.valField = ST_AnimOneStr.one;
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0000B126 File Offset: 0x00009326
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0000B12E File Offset: 0x0000932E
		[XmlAttribute]
		[DefaultValue(ST_AnimOneStr.one)]
		public ST_AnimOneStr val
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

		// Token: 0x040002E0 RID: 736
		private ST_AnimOneStr valField;
	}
}
