using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200038F RID: 911
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_RubyAlign
	{
		// Token: 0x0400155C RID: 5468
		center,
		// Token: 0x0400155D RID: 5469
		distributeLetter,
		// Token: 0x0400155E RID: 5470
		distributeSpace,
		// Token: 0x0400155F RID: 5471
		left,
		// Token: 0x04001560 RID: 5472
		right,
		// Token: 0x04001561 RID: 5473
		rightVertical
	}
}
