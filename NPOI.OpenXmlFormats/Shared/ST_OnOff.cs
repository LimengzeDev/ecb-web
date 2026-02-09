using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x0200019C RID: 412
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_OnOff
	{
		// Token: 0x040008CF RID: 2255
		[XmlEnum("0")]
		Value0,
		// Token: 0x040008D0 RID: 2256
		[XmlEnum("1")]
		Value1,
		// Token: 0x040008D1 RID: 2257
		on,
		// Token: 0x040008D2 RID: 2258
		off
	}
}
