using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D2 RID: 1490
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_ExtrusionType
	{
		// Token: 0x0400262C RID: 9772
		perspective,
		// Token: 0x0400262D RID: 9773
		parallel
	}
}
