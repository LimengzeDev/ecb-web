using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000303 RID: 771
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_VAnchor
	{
		// Token: 0x040011F3 RID: 4595
		text,
		// Token: 0x040011F4 RID: 4596
		margin,
		// Token: 0x040011F5 RID: 4597
		page
	}
}
