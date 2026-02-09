using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000606 RID: 1542
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[Serializable]
	public enum ST_WrapSide
	{
		// Token: 0x040027E4 RID: 10212
		both,
		// Token: 0x040027E5 RID: 10213
		left,
		// Token: 0x040027E6 RID: 10214
		right,
		// Token: 0x040027E7 RID: 10215
		largest
	}
}
