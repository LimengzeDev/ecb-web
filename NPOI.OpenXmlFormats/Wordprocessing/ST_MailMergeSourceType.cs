using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000639 RID: 1593
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_MailMergeSourceType
	{
		// Token: 0x04002A53 RID: 10835
		database,
		// Token: 0x04002A54 RID: 10836
		addressBook,
		// Token: 0x04002A55 RID: 10837
		document1,
		// Token: 0x04002A56 RID: 10838
		document2,
		// Token: 0x04002A57 RID: 10839
		text,
		// Token: 0x04002A58 RID: 10840
		email,
		// Token: 0x04002A59 RID: 10841
		native,
		// Token: 0x04002A5A RID: 10842
		legacy,
		// Token: 0x04002A5B RID: 10843
		master
	}
}
