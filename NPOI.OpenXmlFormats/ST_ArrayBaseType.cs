using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x020003E1 RID: 993
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[Serializable]
	public enum ST_ArrayBaseType
	{
		// Token: 0x040018C6 RID: 6342
		variant,
		// Token: 0x040018C7 RID: 6343
		i1,
		// Token: 0x040018C8 RID: 6344
		i2,
		// Token: 0x040018C9 RID: 6345
		i4,
		// Token: 0x040018CA RID: 6346
		@int,
		// Token: 0x040018CB RID: 6347
		ui1,
		// Token: 0x040018CC RID: 6348
		ui2,
		// Token: 0x040018CD RID: 6349
		ui4,
		// Token: 0x040018CE RID: 6350
		@uint,
		// Token: 0x040018CF RID: 6351
		r4,
		// Token: 0x040018D0 RID: 6352
		r8,
		// Token: 0x040018D1 RID: 6353
		@decimal,
		// Token: 0x040018D2 RID: 6354
		bstr,
		// Token: 0x040018D3 RID: 6355
		date,
		// Token: 0x040018D4 RID: 6356
		@bool,
		// Token: 0x040018D5 RID: 6357
		cy,
		// Token: 0x040018D6 RID: 6358
		error
	}
}
