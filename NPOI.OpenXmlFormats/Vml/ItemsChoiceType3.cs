using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C5 RID: 1477
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType3
	{
		// Token: 0x04002579 RID: 9593
		[XmlEnum("urn:schemas-microsoft-com:office:excel:ClientData")]
		ClientData,
		// Token: 0x0400257A RID: 9594
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:textdata")]
		textdata,
		// Token: 0x0400257B RID: 9595
		[XmlEnum("urn:schemas-microsoft-com:office:word:anchorlock")]
		anchorlock,
		// Token: 0x0400257C RID: 9596
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderbottom")]
		borderbottom,
		// Token: 0x0400257D RID: 9597
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderleft")]
		borderleft,
		// Token: 0x0400257E RID: 9598
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderright")]
		borderright,
		// Token: 0x0400257F RID: 9599
		[XmlEnum("urn:schemas-microsoft-com:office:word:bordertop")]
		bordertop,
		// Token: 0x04002580 RID: 9600
		[XmlEnum("urn:schemas-microsoft-com:office:word:wrap")]
		wrap,
		// Token: 0x04002581 RID: 9601
		fill,
		// Token: 0x04002582 RID: 9602
		formulas,
		// Token: 0x04002583 RID: 9603
		handles,
		// Token: 0x04002584 RID: 9604
		imagedata,
		// Token: 0x04002585 RID: 9605
		path,
		// Token: 0x04002586 RID: 9606
		shadow,
		// Token: 0x04002587 RID: 9607
		stroke,
		// Token: 0x04002588 RID: 9608
		textbox,
		// Token: 0x04002589 RID: 9609
		textpath
	}
}
