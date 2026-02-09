using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200007A RID: 122
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AnimLvl
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x0000B137 File Offset: 0x00009337
		public CT_AnimLvl()
		{
			this.valField = ST_AnimLvlStr.none;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000B146 File Offset: 0x00009346
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0000B14E File Offset: 0x0000934E
		[XmlAttribute]
		[DefaultValue(ST_AnimLvlStr.none)]
		public ST_AnimLvlStr val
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

		// Token: 0x040002E5 RID: 741
		private ST_AnimLvlStr valField;
	}
}
