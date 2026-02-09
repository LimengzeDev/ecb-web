using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B1 RID: 1457
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_ShadowType
	{
		// Token: 0x0400247B RID: 9339
		single,
		// Token: 0x0400247C RID: 9340
		@double,
		// Token: 0x0400247D RID: 9341
		emboss,
		// Token: 0x0400247E RID: 9342
		perspective
	}
}
