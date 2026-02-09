using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200037E RID: 894
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_FtnEdn
	{
		// Token: 0x0400150E RID: 5390
		normal,
		// Token: 0x0400150F RID: 5391
		separator,
		// Token: 0x04001510 RID: 5392
		continuationSeparator,
		// Token: 0x04001511 RID: 5393
		continuationNotice
	}
}
