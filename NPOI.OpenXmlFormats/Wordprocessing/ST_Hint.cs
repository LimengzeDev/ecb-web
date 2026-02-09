using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E9 RID: 745
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Hint
	{
		// Token: 0x0400116C RID: 4460
		@default,
		// Token: 0x0400116D RID: 4461
		eastAsia,
		// Token: 0x0400116E RID: 4462
		cs
	}
}
