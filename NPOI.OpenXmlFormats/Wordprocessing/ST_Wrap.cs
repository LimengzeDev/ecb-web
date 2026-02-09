using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000301 RID: 769
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Wrap
	{
		// Token: 0x040011E8 RID: 4584
		auto,
		// Token: 0x040011E9 RID: 4585
		notBeside,
		// Token: 0x040011EA RID: 4586
		around,
		// Token: 0x040011EB RID: 4587
		tight,
		// Token: 0x040011EC RID: 4588
		through,
		// Token: 0x040011ED RID: 4589
		none
	}
}
