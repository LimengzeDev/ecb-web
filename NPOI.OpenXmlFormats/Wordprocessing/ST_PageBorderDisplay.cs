using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000325 RID: 805
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_PageBorderDisplay
	{
		// Token: 0x040012C7 RID: 4807
		allPages,
		// Token: 0x040012C8 RID: 4808
		firstPage,
		// Token: 0x040012C9 RID: 4809
		notFirstPage
	}
}
