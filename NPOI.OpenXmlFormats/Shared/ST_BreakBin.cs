using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A0 RID: 416
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_BreakBin
	{
		// Token: 0x040008DC RID: 2268
		NONE,
		// Token: 0x040008DD RID: 2269
		before,
		// Token: 0x040008DE RID: 2270
		after,
		// Token: 0x040008DF RID: 2271
		repeat
	}
}
