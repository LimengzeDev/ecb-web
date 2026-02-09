using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000614 RID: 1556
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_LineSpacingRule
	{
		// Token: 0x040028B1 RID: 10417
		nil,
		// Token: 0x040028B2 RID: 10418
		auto,
		// Token: 0x040028B3 RID: 10419
		exact,
		// Token: 0x040028B4 RID: 10420
		atLeast
	}
}
