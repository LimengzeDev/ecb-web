using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002DD RID: 733
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType11
	{
		// Token: 0x0400112C RID: 4396
		behaviors,
		// Token: 0x0400112D RID: 4397
		category,
		// Token: 0x0400112E RID: 4398
		description,
		// Token: 0x0400112F RID: 4399
		guid,
		// Token: 0x04001130 RID: 4400
		name,
		// Token: 0x04001131 RID: 4401
		style,
		// Token: 0x04001132 RID: 4402
		types
	}
}
