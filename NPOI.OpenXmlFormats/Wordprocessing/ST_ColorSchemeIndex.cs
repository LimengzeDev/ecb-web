using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000648 RID: 1608
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_ColorSchemeIndex
	{
		// Token: 0x04002AF2 RID: 10994
		dark1,
		// Token: 0x04002AF3 RID: 10995
		light1,
		// Token: 0x04002AF4 RID: 10996
		dark2,
		// Token: 0x04002AF5 RID: 10997
		light2,
		// Token: 0x04002AF6 RID: 10998
		accent1,
		// Token: 0x04002AF7 RID: 10999
		accent2,
		// Token: 0x04002AF8 RID: 11000
		accent3,
		// Token: 0x04002AF9 RID: 11001
		accent4,
		// Token: 0x04002AFA RID: 11002
		accent5,
		// Token: 0x04002AFB RID: 11003
		accent6,
		// Token: 0x04002AFC RID: 11004
		hyperlink,
		// Token: 0x04002AFD RID: 11005
		followedHyperlink
	}
}
