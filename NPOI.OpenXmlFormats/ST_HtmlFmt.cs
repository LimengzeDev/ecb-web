using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200055D RID: 1373
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_HtmlFmt
	{
		// Token: 0x0400229E RID: 8862
		none,
		// Token: 0x0400229F RID: 8863
		rtf,
		// Token: 0x040022A0 RID: 8864
		all
	}
}
