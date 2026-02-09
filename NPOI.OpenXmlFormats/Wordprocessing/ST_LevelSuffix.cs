using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000316 RID: 790
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_LevelSuffix
	{
		// Token: 0x0400127B RID: 4731
		tab,
		// Token: 0x0400127C RID: 4732
		space,
		// Token: 0x0400127D RID: 4733
		nothing
	}
}
