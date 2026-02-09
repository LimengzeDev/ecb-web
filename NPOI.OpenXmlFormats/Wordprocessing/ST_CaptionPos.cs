using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200064B RID: 1611
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_CaptionPos
	{
		// Token: 0x04002B0D RID: 11021
		above,
		// Token: 0x04002B0E RID: 11022
		below,
		// Token: 0x04002B0F RID: 11023
		left,
		// Token: 0x04002B10 RID: 11024
		right
	}
}
