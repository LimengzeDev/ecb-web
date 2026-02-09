using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000300 RID: 768
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_DropCap
	{
		// Token: 0x040011E4 RID: 4580
		none,
		// Token: 0x040011E5 RID: 4581
		drop,
		// Token: 0x040011E6 RID: 4582
		margin
	}
}
