using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002FB RID: 763
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_FrameLayout
	{
		// Token: 0x040011B8 RID: 4536
		rows,
		// Token: 0x040011B9 RID: 4537
		cols,
		// Token: 0x040011BA RID: 4538
		none
	}
}
