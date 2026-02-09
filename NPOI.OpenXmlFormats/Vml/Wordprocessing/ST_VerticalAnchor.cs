using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000608 RID: 1544
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[Serializable]
	public enum ST_VerticalAnchor
	{
		// Token: 0x040027EE RID: 10222
		margin,
		// Token: 0x040027EF RID: 10223
		page,
		// Token: 0x040027F0 RID: 10224
		text,
		// Token: 0x040027F1 RID: 10225
		line
	}
}
