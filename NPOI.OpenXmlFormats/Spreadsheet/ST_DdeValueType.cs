using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200057C RID: 1404
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_DdeValueType
	{
		// Token: 0x04002353 RID: 9043
		nil,
		// Token: 0x04002354 RID: 9044
		b,
		// Token: 0x04002355 RID: 9045
		n,
		// Token: 0x04002356 RID: 9046
		e,
		// Token: 0x04002357 RID: 9047
		str
	}
}
