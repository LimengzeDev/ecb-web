using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000486 RID: 1158
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[Serializable]
	public enum ST_VectorBaseType
	{
		// Token: 0x04001D12 RID: 7442
		variant,
		// Token: 0x04001D13 RID: 7443
		i1,
		// Token: 0x04001D14 RID: 7444
		i2,
		// Token: 0x04001D15 RID: 7445
		i4,
		// Token: 0x04001D16 RID: 7446
		i8,
		// Token: 0x04001D17 RID: 7447
		ui1,
		// Token: 0x04001D18 RID: 7448
		ui2,
		// Token: 0x04001D19 RID: 7449
		ui4,
		// Token: 0x04001D1A RID: 7450
		ui8,
		// Token: 0x04001D1B RID: 7451
		r4,
		// Token: 0x04001D1C RID: 7452
		r8,
		// Token: 0x04001D1D RID: 7453
		lpstr,
		// Token: 0x04001D1E RID: 7454
		lpwstr,
		// Token: 0x04001D1F RID: 7455
		bstr,
		// Token: 0x04001D20 RID: 7456
		date,
		// Token: 0x04001D21 RID: 7457
		filetime,
		// Token: 0x04001D22 RID: 7458
		@bool,
		// Token: 0x04001D23 RID: 7459
		cy,
		// Token: 0x04001D24 RID: 7460
		error,
		// Token: 0x04001D25 RID: 7461
		clsid,
		// Token: 0x04001D26 RID: 7462
		cf
	}
}
