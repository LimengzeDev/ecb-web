using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B6 RID: 1462
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_StrokeArrowType
	{
		// Token: 0x040024B4 RID: 9396
		none,
		// Token: 0x040024B5 RID: 9397
		block,
		// Token: 0x040024B6 RID: 9398
		classic,
		// Token: 0x040024B7 RID: 9399
		oval,
		// Token: 0x040024B8 RID: 9400
		diamond,
		// Token: 0x040024B9 RID: 9401
		open
	}
}
