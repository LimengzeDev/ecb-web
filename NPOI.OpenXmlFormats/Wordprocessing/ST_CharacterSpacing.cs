using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000641 RID: 1601
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_CharacterSpacing
	{
		// Token: 0x04002A8D RID: 10893
		doNotCompress,
		// Token: 0x04002A8E RID: 10894
		compressPunctuation,
		// Token: 0x04002A8F RID: 10895
		compressPunctuationAndJapaneseKana
	}
}
