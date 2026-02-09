using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000566 RID: 1382
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_ParameterType
	{
		// Token: 0x040022D9 RID: 8921
		prompt,
		// Token: 0x040022DA RID: 8922
		value,
		// Token: 0x040022DB RID: 8923
		cell
	}
}
