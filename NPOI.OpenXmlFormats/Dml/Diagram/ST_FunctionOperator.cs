using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000067 RID: 103
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_FunctionOperator
	{
		// Token: 0x0400027D RID: 637
		equ,
		// Token: 0x0400027E RID: 638
		neq,
		// Token: 0x0400027F RID: 639
		gt,
		// Token: 0x04000280 RID: 640
		lt,
		// Token: 0x04000281 RID: 641
		gte,
		// Token: 0x04000282 RID: 642
		lte
	}
}
