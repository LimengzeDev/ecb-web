using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F6 RID: 1526
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_CalloutPlacement
	{
		// Token: 0x0400272C RID: 10028
		top,
		// Token: 0x0400272D RID: 10029
		center,
		// Token: 0x0400272E RID: 10030
		bottom,
		// Token: 0x0400272F RID: 10031
		user
	}
}
