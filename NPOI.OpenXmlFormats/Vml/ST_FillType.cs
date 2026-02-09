using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005A5 RID: 1445
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_FillType
	{
		// Token: 0x040023FC RID: 9212
		solid,
		// Token: 0x040023FD RID: 9213
		gradient,
		// Token: 0x040023FE RID: 9214
		gradientRadial,
		// Token: 0x040023FF RID: 9215
		tile,
		// Token: 0x04002400 RID: 9216
		pattern,
		// Token: 0x04002401 RID: 9217
		frame
	}
}
