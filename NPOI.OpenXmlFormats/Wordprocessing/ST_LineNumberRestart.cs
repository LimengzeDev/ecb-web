using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200032B RID: 811
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_LineNumberRestart
	{
		// Token: 0x040012E2 RID: 4834
		newPage,
		// Token: 0x040012E3 RID: 4835
		newSection,
		// Token: 0x040012E4 RID: 4836
		continuous
	}
}
