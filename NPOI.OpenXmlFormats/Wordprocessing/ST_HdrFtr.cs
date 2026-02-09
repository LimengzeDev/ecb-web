using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000377 RID: 887
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_HdrFtr
	{
		// Token: 0x040014DB RID: 5339
		[XmlEnum("even")]
		even,
		// Token: 0x040014DC RID: 5340
		[XmlEnum("default")]
		@default,
		// Token: 0x040014DD RID: 5341
		[XmlEnum("first")]
		first
	}
}
