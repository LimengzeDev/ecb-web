using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C3 RID: 1475
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType2
	{
		// Token: 0x04002564 RID: 9572
		[XmlEnum("urn:schemas-microsoft-com:office:excel:ClientData")]
		ClientData,
		// Token: 0x04002565 RID: 9573
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:textdata")]
		textdata,
		// Token: 0x04002566 RID: 9574
		[XmlEnum("urn:schemas-microsoft-com:office:word:anchorlock")]
		anchorlock,
		// Token: 0x04002567 RID: 9575
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderbottom")]
		borderbottom,
		// Token: 0x04002568 RID: 9576
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderleft")]
		borderleft,
		// Token: 0x04002569 RID: 9577
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderright")]
		borderright,
		// Token: 0x0400256A RID: 9578
		[XmlEnum("urn:schemas-microsoft-com:office:word:bordertop")]
		bordertop,
		// Token: 0x0400256B RID: 9579
		[XmlEnum("urn:schemas-microsoft-com:office:word:wrap")]
		wrap,
		// Token: 0x0400256C RID: 9580
		fill,
		// Token: 0x0400256D RID: 9581
		formulas,
		// Token: 0x0400256E RID: 9582
		handles,
		// Token: 0x0400256F RID: 9583
		imagedata,
		// Token: 0x04002570 RID: 9584
		path,
		// Token: 0x04002571 RID: 9585
		shadow,
		// Token: 0x04002572 RID: 9586
		stroke,
		// Token: 0x04002573 RID: 9587
		textbox,
		// Token: 0x04002574 RID: 9588
		textpath
	}
}
