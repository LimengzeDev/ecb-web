using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000628 RID: 1576
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_View
	{
		// Token: 0x04002A02 RID: 10754
		none,
		// Token: 0x04002A03 RID: 10755
		print,
		// Token: 0x04002A04 RID: 10756
		outline,
		// Token: 0x04002A05 RID: 10757
		masterPages,
		// Token: 0x04002A06 RID: 10758
		normal,
		// Token: 0x04002A07 RID: 10759
		web
	}
}
