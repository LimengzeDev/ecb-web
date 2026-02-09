using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200065B RID: 1627
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TblWidth
	{
		// Token: 0x04002B4D RID: 11085
		nil,
		// Token: 0x04002B4E RID: 11086
		pct,
		// Token: 0x04002B4F RID: 11087
		dxa,
		// Token: 0x04002B50 RID: 11088
		auto
	}
}
