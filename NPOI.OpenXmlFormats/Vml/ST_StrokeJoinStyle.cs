using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B4 RID: 1460
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_StrokeJoinStyle
	{
		// Token: 0x040024AC RID: 9388
		round,
		// Token: 0x040024AD RID: 9389
		bevel,
		// Token: 0x040024AE RID: 9390
		miter
	}
}
