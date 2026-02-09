using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B1 RID: 433
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_Script
	{
		// Token: 0x040008FF RID: 2303
		roman,
		// Token: 0x04000900 RID: 2304
		script,
		// Token: 0x04000901 RID: 2305
		fraktur,
		// Token: 0x04000902 RID: 2306
		[XmlEnum("double-struck")]
		doublestruck,
		// Token: 0x04000903 RID: 2307
		[XmlEnum("sans-serif")]
		sansserif,
		// Token: 0x04000904 RID: 2308
		monospace
	}
}
