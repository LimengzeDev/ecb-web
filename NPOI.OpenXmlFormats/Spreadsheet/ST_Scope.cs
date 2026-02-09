using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000240 RID: 576
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public enum ST_Scope
	{
		// Token: 0x04000CB6 RID: 3254
		selection,
		// Token: 0x04000CB7 RID: 3255
		data,
		// Token: 0x04000CB8 RID: 3256
		field
	}
}
