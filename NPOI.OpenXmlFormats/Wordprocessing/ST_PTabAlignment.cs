using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200034B RID: 843
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_PTabAlignment
	{
		// Token: 0x040013B1 RID: 5041
		left,
		// Token: 0x040013B2 RID: 5042
		center,
		// Token: 0x040013B3 RID: 5043
		right
	}
}
