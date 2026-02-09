using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000329 RID: 809
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_SectionMark
	{
		// Token: 0x040012D6 RID: 4822
		nextPage,
		// Token: 0x040012D7 RID: 4823
		nextColumn,
		// Token: 0x040012D8 RID: 4824
		continuous,
		// Token: 0x040012D9 RID: 4825
		evenPage,
		// Token: 0x040012DA RID: 4826
		oddPage
	}
}
