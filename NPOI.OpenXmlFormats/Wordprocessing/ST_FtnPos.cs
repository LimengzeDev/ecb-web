using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200037A RID: 890
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_FtnPos
	{
		// Token: 0x040014E4 RID: 5348
		pageBottom,
		// Token: 0x040014E5 RID: 5349
		beneathText,
		// Token: 0x040014E6 RID: 5350
		sectEnd,
		// Token: 0x040014E7 RID: 5351
		docEnd
	}
}
