using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200056E RID: 1390
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_GrowShrinkType
	{
		// Token: 0x0400231A RID: 8986
		insertDelete,
		// Token: 0x0400231B RID: 8987
		insertClear,
		// Token: 0x0400231C RID: 8988
		overwriteClear
	}
}
