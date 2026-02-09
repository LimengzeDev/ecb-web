using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F9 RID: 1529
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_ConnectType
	{
		// Token: 0x0400273A RID: 10042
		none,
		// Token: 0x0400273B RID: 10043
		rect,
		// Token: 0x0400273C RID: 10044
		segments,
		// Token: 0x0400273D RID: 10045
		custom
	}
}
