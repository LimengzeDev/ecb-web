using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B5 RID: 1461
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_StrokeEndCap
	{
		// Token: 0x040024B0 RID: 9392
		flat,
		// Token: 0x040024B1 RID: 9393
		square,
		// Token: 0x040024B2 RID: 9394
		round
	}
}
