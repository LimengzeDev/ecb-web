using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E4 RID: 1508
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_RType
	{
		// Token: 0x0400269D RID: 9885
		NONE,
		// Token: 0x0400269E RID: 9886
		arc,
		// Token: 0x0400269F RID: 9887
		callout,
		// Token: 0x040026A0 RID: 9888
		connector,
		// Token: 0x040026A1 RID: 9889
		align
	}
}
