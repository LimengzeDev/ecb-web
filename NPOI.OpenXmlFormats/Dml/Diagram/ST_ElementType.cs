using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200005C RID: 92
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public enum ST_ElementType
	{
		// Token: 0x04000231 RID: 561
		all,
		// Token: 0x04000232 RID: 562
		doc,
		// Token: 0x04000233 RID: 563
		node,
		// Token: 0x04000234 RID: 564
		norm,
		// Token: 0x04000235 RID: 565
		nonNorm,
		// Token: 0x04000236 RID: 566
		asst,
		// Token: 0x04000237 RID: 567
		nonAsst,
		// Token: 0x04000238 RID: 568
		parTrans,
		// Token: 0x04000239 RID: 569
		pres,
		// Token: 0x0400023A RID: 570
		sibTrans
	}
}
