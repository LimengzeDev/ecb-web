using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200013E RID: 318
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TextAlignType
	{
		// Token: 0x04000650 RID: 1616
		l,
		// Token: 0x04000651 RID: 1617
		ctr,
		// Token: 0x04000652 RID: 1618
		r,
		// Token: 0x04000653 RID: 1619
		just,
		// Token: 0x04000654 RID: 1620
		justLow,
		// Token: 0x04000655 RID: 1621
		dist,
		// Token: 0x04000656 RID: 1622
		thaiDist
	}
}
