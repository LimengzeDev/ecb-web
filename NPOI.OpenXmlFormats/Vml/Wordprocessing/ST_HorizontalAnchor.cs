using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000607 RID: 1543
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[Serializable]
	public enum ST_HorizontalAnchor
	{
		// Token: 0x040027E9 RID: 10217
		margin,
		// Token: 0x040027EA RID: 10218
		page,
		// Token: 0x040027EB RID: 10219
		text,
		// Token: 0x040027EC RID: 10220
		@char
	}
}
