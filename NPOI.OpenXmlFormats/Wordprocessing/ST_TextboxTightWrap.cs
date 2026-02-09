using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200039B RID: 923
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TextboxTightWrap
	{
		// Token: 0x040015A5 RID: 5541
		none,
		// Token: 0x040015A6 RID: 5542
		allLines,
		// Token: 0x040015A7 RID: 5543
		firstAndLastLine,
		// Token: 0x040015A8 RID: 5544
		firstLineOnly,
		// Token: 0x040015A9 RID: 5545
		lastLineOnly
	}
}
