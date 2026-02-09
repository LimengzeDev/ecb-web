using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200061F RID: 1567
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_BrClear
	{
		// Token: 0x0400296D RID: 10605
		none,
		// Token: 0x0400296E RID: 10606
		left,
		// Token: 0x0400296F RID: 10607
		right,
		// Token: 0x04002970 RID: 10608
		all
	}
}
