using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002DC RID: 732
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_DocPartType
	{
		// Token: 0x04001124 RID: 4388
		none,
		// Token: 0x04001125 RID: 4389
		normal,
		// Token: 0x04001126 RID: 4390
		autoExp,
		// Token: 0x04001127 RID: 4391
		toolbar,
		// Token: 0x04001128 RID: 4392
		speller,
		// Token: 0x04001129 RID: 4393
		formFld,
		// Token: 0x0400112A RID: 4394
		bbPlcHdr
	}
}
