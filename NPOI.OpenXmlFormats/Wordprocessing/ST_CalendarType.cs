using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000340 RID: 832
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_CalendarType
	{
		// Token: 0x0400137D RID: 4989
		gregorian,
		// Token: 0x0400137E RID: 4990
		hijri,
		// Token: 0x0400137F RID: 4991
		hebrew,
		// Token: 0x04001380 RID: 4992
		taiwan,
		// Token: 0x04001381 RID: 4993
		japan,
		// Token: 0x04001382 RID: 4994
		thai,
		// Token: 0x04001383 RID: 4995
		korea,
		// Token: 0x04001384 RID: 4996
		saka,
		// Token: 0x04001385 RID: 4997
		gregorianXlitEnglish,
		// Token: 0x04001386 RID: 4998
		gregorianXlitFrench
	}
}
