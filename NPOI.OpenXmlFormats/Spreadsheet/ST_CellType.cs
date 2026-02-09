using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004ED RID: 1261
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_CellType
	{
		// Token: 0x04001FD3 RID: 8147
		b,
		// Token: 0x04001FD4 RID: 8148
		n,
		// Token: 0x04001FD5 RID: 8149
		e,
		// Token: 0x04001FD6 RID: 8150
		s,
		// Token: 0x04001FD7 RID: 8151
		str,
		// Token: 0x04001FD8 RID: 8152
		inlineStr
	}
}
