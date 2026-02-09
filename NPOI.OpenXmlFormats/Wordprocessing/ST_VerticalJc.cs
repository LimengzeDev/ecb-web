using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A9 RID: 937
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_VerticalJc
	{
		// Token: 0x0400163D RID: 5693
		top,
		// Token: 0x0400163E RID: 5694
		center,
		// Token: 0x0400163F RID: 5695
		both,
		// Token: 0x04001640 RID: 5696
		bottom
	}
}
