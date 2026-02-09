using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002DF RID: 735
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_DocGrid
	{
		// Token: 0x04001138 RID: 4408
		@default,
		// Token: 0x04001139 RID: 4409
		lines,
		// Token: 0x0400113A RID: 4410
		linesAndChars,
		// Token: 0x0400113B RID: 4411
		snapToChars
	}
}
