using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000605 RID: 1541
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = false)]
	[Serializable]
	public enum ST_WrapType
	{
		// Token: 0x040027DE RID: 10206
		topAndBottom,
		// Token: 0x040027DF RID: 10207
		square,
		// Token: 0x040027E0 RID: 10208
		none,
		// Token: 0x040027E1 RID: 10209
		tight,
		// Token: 0x040027E2 RID: 10210
		through
	}
}
