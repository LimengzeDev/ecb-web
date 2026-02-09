using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F2 RID: 1522
	[XmlType(TypeName = "ST_FillType", Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot("ST_FillType", Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_FillType1
	{
		// Token: 0x0400270B RID: 9995
		gradientCenter,
		// Token: 0x0400270C RID: 9996
		solid,
		// Token: 0x0400270D RID: 9997
		pattern,
		// Token: 0x0400270E RID: 9998
		tile,
		// Token: 0x0400270F RID: 9999
		frame,
		// Token: 0x04002710 RID: 10000
		gradientUnscaled,
		// Token: 0x04002711 RID: 10001
		gradientRadial,
		// Token: 0x04002712 RID: 10002
		gradient,
		// Token: 0x04002713 RID: 10003
		background
	}
}
