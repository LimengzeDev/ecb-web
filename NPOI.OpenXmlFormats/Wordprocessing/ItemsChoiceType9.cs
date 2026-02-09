using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000367 RID: 871
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType9
	{
		// Token: 0x0400144D RID: 5197
		[XmlEnum("urn:schemas-microsoft-com:office:office:")]
		office,
		// Token: 0x0400144E RID: 5198
		[XmlEnum("urn:schemas-microsoft-com:vml:")]
		vml
	}
}
