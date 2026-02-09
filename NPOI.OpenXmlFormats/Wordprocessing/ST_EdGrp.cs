using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200031E RID: 798
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_EdGrp
	{
		// Token: 0x0400129F RID: 4767
		none,
		// Token: 0x040012A0 RID: 4768
		everyone,
		// Token: 0x040012A1 RID: 4769
		administrators,
		// Token: 0x040012A2 RID: 4770
		contributors,
		// Token: 0x040012A3 RID: 4771
		editors,
		// Token: 0x040012A4 RID: 4772
		owners,
		// Token: 0x040012A5 RID: 4773
		current
	}
}
