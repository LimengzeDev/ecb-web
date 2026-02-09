using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x0200019E RID: 414
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_BreakBinSub
	{
		// Token: 0x040008D6 RID: 2262
		[XmlEnum("--")]
		Item,
		// Token: 0x040008D7 RID: 2263
		[XmlEnum("-+")]
		Item1,
		// Token: 0x040008D8 RID: 2264
		[XmlEnum("+-")]
		Item2
	}
}
