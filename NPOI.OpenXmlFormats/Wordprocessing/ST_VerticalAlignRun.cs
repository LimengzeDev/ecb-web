using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200039D RID: 925
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_VerticalAlignRun
	{
		// Token: 0x040015AC RID: 5548
		baseline,
		// Token: 0x040015AD RID: 5549
		superscript,
		// Token: 0x040015AE RID: 5550
		subscript
	}
}
