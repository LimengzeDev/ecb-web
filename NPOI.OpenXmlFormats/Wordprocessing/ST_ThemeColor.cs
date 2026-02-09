using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000355 RID: 853
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_ThemeColor
	{
		// Token: 0x040013E9 RID: 5097
		none,
		// Token: 0x040013EA RID: 5098
		dark1,
		// Token: 0x040013EB RID: 5099
		light1,
		// Token: 0x040013EC RID: 5100
		dark2,
		// Token: 0x040013ED RID: 5101
		light2,
		// Token: 0x040013EE RID: 5102
		accent1,
		// Token: 0x040013EF RID: 5103
		accent2,
		// Token: 0x040013F0 RID: 5104
		accent3,
		// Token: 0x040013F1 RID: 5105
		accent4,
		// Token: 0x040013F2 RID: 5106
		accent5,
		// Token: 0x040013F3 RID: 5107
		accent6,
		// Token: 0x040013F4 RID: 5108
		hyperlink,
		// Token: 0x040013F5 RID: 5109
		followedHyperlink,
		// Token: 0x040013F6 RID: 5110
		background1,
		// Token: 0x040013F7 RID: 5111
		text1,
		// Token: 0x040013F8 RID: 5112
		background2,
		// Token: 0x040013F9 RID: 5113
		text2
	}
}
