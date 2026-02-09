using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C9 RID: 1481
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType5
	{
		// Token: 0x0400259E RID: 9630
		[XmlEnum("urn:schemas-microsoft-com:office:excel:ClientData")]
		ClientData,
		// Token: 0x0400259F RID: 9631
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:textdata")]
		textdata,
		// Token: 0x040025A0 RID: 9632
		[XmlEnum("urn:schemas-microsoft-com:office:word:anchorlock")]
		anchorlock,
		// Token: 0x040025A1 RID: 9633
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderbottom")]
		borderbottom,
		// Token: 0x040025A2 RID: 9634
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderleft")]
		borderleft,
		// Token: 0x040025A3 RID: 9635
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderright")]
		borderright,
		// Token: 0x040025A4 RID: 9636
		[XmlEnum("urn:schemas-microsoft-com:office:word:bordertop")]
		bordertop,
		// Token: 0x040025A5 RID: 9637
		[XmlEnum("urn:schemas-microsoft-com:office:word:wrap")]
		wrap,
		// Token: 0x040025A6 RID: 9638
		fill,
		// Token: 0x040025A7 RID: 9639
		formulas,
		// Token: 0x040025A8 RID: 9640
		handles,
		// Token: 0x040025A9 RID: 9641
		imagedata,
		// Token: 0x040025AA RID: 9642
		path,
		// Token: 0x040025AB RID: 9643
		shadow,
		// Token: 0x040025AC RID: 9644
		stroke,
		// Token: 0x040025AD RID: 9645
		textbox,
		// Token: 0x040025AE RID: 9646
		textpath
	}
}
