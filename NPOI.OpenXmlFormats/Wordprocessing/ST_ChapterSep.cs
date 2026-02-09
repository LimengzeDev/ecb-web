using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200035F RID: 863
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_ChapterSep
	{
		// Token: 0x04001429 RID: 5161
		hyphen,
		// Token: 0x0400142A RID: 5162
		period,
		// Token: 0x0400142B RID: 5163
		colon,
		// Token: 0x0400142C RID: 5164
		emDash,
		// Token: 0x0400142D RID: 5165
		enDash
	}
}
