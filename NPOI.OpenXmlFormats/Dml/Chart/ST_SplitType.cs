using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000EB RID: 235
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_SplitType
	{
		// Token: 0x040004D3 RID: 1235
		auto,
		// Token: 0x040004D4 RID: 1236
		cust,
		// Token: 0x040004D5 RID: 1237
		percent,
		// Token: 0x040004D6 RID: 1238
		pos,
		// Token: 0x040004D7 RID: 1239
		val
	}
}
