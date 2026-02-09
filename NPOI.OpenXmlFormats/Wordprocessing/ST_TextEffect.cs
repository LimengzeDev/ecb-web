using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003B3 RID: 947
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TextEffect
	{
		// Token: 0x0400169C RID: 5788
		blinkBackground,
		// Token: 0x0400169D RID: 5789
		lights,
		// Token: 0x0400169E RID: 5790
		antsBlack,
		// Token: 0x0400169F RID: 5791
		antsRed,
		// Token: 0x040016A0 RID: 5792
		shimmer,
		// Token: 0x040016A1 RID: 5793
		sparkle,
		// Token: 0x040016A2 RID: 5794
		none
	}
}
