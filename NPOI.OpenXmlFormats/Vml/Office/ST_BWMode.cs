using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F3 RID: 1523
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_BWMode
	{
		// Token: 0x04002715 RID: 10005
		color,
		// Token: 0x04002716 RID: 10006
		auto,
		// Token: 0x04002717 RID: 10007
		grayScale,
		// Token: 0x04002718 RID: 10008
		lightGrayscale,
		// Token: 0x04002719 RID: 10009
		inverseGray,
		// Token: 0x0400271A RID: 10010
		grayOutline,
		// Token: 0x0400271B RID: 10011
		highContrast,
		// Token: 0x0400271C RID: 10012
		black,
		// Token: 0x0400271D RID: 10013
		white,
		// Token: 0x0400271E RID: 10014
		hide,
		// Token: 0x0400271F RID: 10015
		undrawn,
		// Token: 0x04002720 RID: 10016
		blackTextAndLines
	}
}
