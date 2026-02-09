using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200022C RID: 556
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public enum ST_ItemType
	{
		// Token: 0x04000C5B RID: 3163
		data,
		// Token: 0x04000C5C RID: 3164
		@default,
		// Token: 0x04000C5D RID: 3165
		sum,
		// Token: 0x04000C5E RID: 3166
		countA,
		// Token: 0x04000C5F RID: 3167
		avg,
		// Token: 0x04000C60 RID: 3168
		max,
		// Token: 0x04000C61 RID: 3169
		min,
		// Token: 0x04000C62 RID: 3170
		product,
		// Token: 0x04000C63 RID: 3171
		count,
		// Token: 0x04000C64 RID: 3172
		stdDev,
		// Token: 0x04000C65 RID: 3173
		stdDevP,
		// Token: 0x04000C66 RID: 3174
		var,
		// Token: 0x04000C67 RID: 3175
		varP,
		// Token: 0x04000C68 RID: 3176
		grand,
		// Token: 0x04000C69 RID: 3177
		blank
	}
}
