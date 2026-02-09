using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F6 RID: 758
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum FFDataItemsType
	{
		// Token: 0x040011A0 RID: 4512
		calcOnExit,
		// Token: 0x040011A1 RID: 4513
		checkBox,
		// Token: 0x040011A2 RID: 4514
		ddList,
		// Token: 0x040011A3 RID: 4515
		enabled,
		// Token: 0x040011A4 RID: 4516
		entryMacro,
		// Token: 0x040011A5 RID: 4517
		exitMacro,
		// Token: 0x040011A6 RID: 4518
		helpText,
		// Token: 0x040011A7 RID: 4519
		name,
		// Token: 0x040011A8 RID: 4520
		statusText,
		// Token: 0x040011A9 RID: 4521
		textInput
	}
}
