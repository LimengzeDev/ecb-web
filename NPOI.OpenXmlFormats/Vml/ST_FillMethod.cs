using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005A8 RID: 1448
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_FillMethod
	{
		// Token: 0x0400240C RID: 9228
		none,
		// Token: 0x0400240D RID: 9229
		linear,
		// Token: 0x0400240E RID: 9230
		sigma,
		// Token: 0x0400240F RID: 9231
		any,
		// Token: 0x04002410 RID: 9232
		[XmlEnum("linear sigma")]
		linearsigma
	}
}
