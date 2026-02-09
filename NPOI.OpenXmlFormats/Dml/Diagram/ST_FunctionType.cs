using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000066 RID: 102
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_FunctionType
	{
		// Token: 0x04000274 RID: 628
		cnt,
		// Token: 0x04000275 RID: 629
		pos,
		// Token: 0x04000276 RID: 630
		revPos,
		// Token: 0x04000277 RID: 631
		posEven,
		// Token: 0x04000278 RID: 632
		posOdd,
		// Token: 0x04000279 RID: 633
		var,
		// Token: 0x0400027A RID: 634
		depth,
		// Token: 0x0400027B RID: 635
		maxDepth
	}
}
