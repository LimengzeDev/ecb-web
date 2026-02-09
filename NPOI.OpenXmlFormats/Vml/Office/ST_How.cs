using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E5 RID: 1509
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_How
	{
		// Token: 0x040026A3 RID: 9891
		NONE,
		// Token: 0x040026A4 RID: 9892
		top,
		// Token: 0x040026A5 RID: 9893
		middle,
		// Token: 0x040026A6 RID: 9894
		bottom,
		// Token: 0x040026A7 RID: 9895
		left,
		// Token: 0x040026A8 RID: 9896
		center,
		// Token: 0x040026A9 RID: 9897
		right
	}
}
