using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001AD RID: 429
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_FType
	{
		// Token: 0x040008F5 RID: 2293
		bar,
		// Token: 0x040008F6 RID: 2294
		skw,
		// Token: 0x040008F7 RID: 2295
		lin,
		// Token: 0x040008F8 RID: 2296
		noBar
	}
}
