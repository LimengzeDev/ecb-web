using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005EC RID: 1516
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_OLEDrawAspect
	{
		// Token: 0x040026D5 RID: 9941
		Content,
		// Token: 0x040026D6 RID: 9942
		Icon
	}
}
