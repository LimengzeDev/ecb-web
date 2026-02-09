using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000304 RID: 772
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_XAlign
	{
		// Token: 0x040011F7 RID: 4599
		left,
		// Token: 0x040011F8 RID: 4600
		center,
		// Token: 0x040011F9 RID: 4601
		right,
		// Token: 0x040011FA RID: 4602
		inside,
		// Token: 0x040011FB RID: 4603
		outside
	}
}
