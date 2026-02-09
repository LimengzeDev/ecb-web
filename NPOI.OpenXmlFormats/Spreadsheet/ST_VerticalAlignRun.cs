using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000592 RID: 1426
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_VerticalAlignRun
	{
		// Token: 0x04002391 RID: 9105
		baseline,
		// Token: 0x04002392 RID: 9106
		superscript,
		// Token: 0x04002393 RID: 9107
		subscript
	}
}
