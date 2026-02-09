using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200062A RID: 1578
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Zoom
	{
		// Token: 0x04002A0C RID: 10764
		none,
		// Token: 0x04002A0D RID: 10765
		fullPage,
		// Token: 0x04002A0E RID: 10766
		bestFit,
		// Token: 0x04002A0F RID: 10767
		textFit
	}
}
