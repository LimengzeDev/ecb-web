using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000399 RID: 921
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TextAlignment
	{
		// Token: 0x0400159E RID: 5534
		top,
		// Token: 0x0400159F RID: 5535
		center,
		// Token: 0x040015A0 RID: 5536
		baseline,
		// Token: 0x040015A1 RID: 5537
		bottom,
		// Token: 0x040015A2 RID: 5538
		auto
	}
}
