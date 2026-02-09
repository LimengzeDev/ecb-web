using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E4 RID: 740
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_FontFamily
	{
		// Token: 0x0400114C RID: 4428
		decorative,
		// Token: 0x0400114D RID: 4429
		modern,
		// Token: 0x0400114E RID: 4430
		roman,
		// Token: 0x0400114F RID: 4431
		script,
		// Token: 0x04001150 RID: 4432
		swiss,
		// Token: 0x04001151 RID: 4433
		auto
	}
}
