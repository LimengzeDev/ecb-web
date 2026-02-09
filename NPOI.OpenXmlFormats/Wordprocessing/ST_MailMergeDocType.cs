using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000632 RID: 1586
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_MailMergeDocType
	{
		// Token: 0x04002A35 RID: 10805
		catalog,
		// Token: 0x04002A36 RID: 10806
		envelopes,
		// Token: 0x04002A37 RID: 10807
		mailingLabels,
		// Token: 0x04002A38 RID: 10808
		formLetters,
		// Token: 0x04002A39 RID: 10809
		email,
		// Token: 0x04002A3A RID: 10810
		fax
	}
}
