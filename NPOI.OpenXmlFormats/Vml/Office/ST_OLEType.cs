using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005EB RID: 1515
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_OLEType
	{
		// Token: 0x040026D2 RID: 9938
		Embed,
		// Token: 0x040026D3 RID: 9939
		Link
	}
}
