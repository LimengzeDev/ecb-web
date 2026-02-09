using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000305 RID: 773
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_YAlign
	{
		// Token: 0x040011FD RID: 4605
		inline,
		// Token: 0x040011FE RID: 4606
		top,
		// Token: 0x040011FF RID: 4607
		center,
		// Token: 0x04001200 RID: 4608
		bottom,
		// Token: 0x04001201 RID: 4609
		inside,
		// Token: 0x04001202 RID: 4610
		outside
	}
}
