using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200005D RID: 93
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_BoolOperator
	{
		// Token: 0x0400023C RID: 572
		none,
		// Token: 0x0400023D RID: 573
		equ,
		// Token: 0x0400023E RID: 574
		gte,
		// Token: 0x0400023F RID: 575
		lte
	}
}
