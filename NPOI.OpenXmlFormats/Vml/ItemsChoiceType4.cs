using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C7 RID: 1479
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType4
	{
		// Token: 0x0400258B RID: 9611
		[XmlEnum("urn:schemas-microsoft-com:office:excel:ClientData")]
		ClientData,
		// Token: 0x0400258C RID: 9612
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:textdata")]
		textdata,
		// Token: 0x0400258D RID: 9613
		[XmlEnum("urn:schemas-microsoft-com:office:word:anchorlock")]
		anchorlock,
		// Token: 0x0400258E RID: 9614
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderbottom")]
		borderbottom,
		// Token: 0x0400258F RID: 9615
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderleft")]
		borderleft,
		// Token: 0x04002590 RID: 9616
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderright")]
		borderright,
		// Token: 0x04002591 RID: 9617
		[XmlEnum("urn:schemas-microsoft-com:office:word:bordertop")]
		bordertop,
		// Token: 0x04002592 RID: 9618
		[XmlEnum("urn:schemas-microsoft-com:office:word:wrap")]
		wrap,
		// Token: 0x04002593 RID: 9619
		fill,
		// Token: 0x04002594 RID: 9620
		formulas,
		// Token: 0x04002595 RID: 9621
		handles,
		// Token: 0x04002596 RID: 9622
		imagedata,
		// Token: 0x04002597 RID: 9623
		path,
		// Token: 0x04002598 RID: 9624
		shadow,
		// Token: 0x04002599 RID: 9625
		stroke,
		// Token: 0x0400259A RID: 9626
		textbox,
		// Token: 0x0400259B RID: 9627
		textpath
	}
}
