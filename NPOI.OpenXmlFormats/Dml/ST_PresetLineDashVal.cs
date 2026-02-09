using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200016B RID: 363
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_PresetLineDashVal
	{
		// Token: 0x04000755 RID: 1877
		solid,
		// Token: 0x04000756 RID: 1878
		dot,
		// Token: 0x04000757 RID: 1879
		dash,
		// Token: 0x04000758 RID: 1880
		lgDash,
		// Token: 0x04000759 RID: 1881
		dashDot,
		// Token: 0x0400075A RID: 1882
		lgDashDot,
		// Token: 0x0400075B RID: 1883
		lgDashDotDot,
		// Token: 0x0400075C RID: 1884
		sysDash,
		// Token: 0x0400075D RID: 1885
		sysDot,
		// Token: 0x0400075E RID: 1886
		sysDashDot,
		// Token: 0x0400075F RID: 1887
		sysDashDotDot
	}
}
