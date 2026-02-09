using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005BB RID: 1467
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType1
	{
		// Token: 0x040024D4 RID: 9428
		[XmlEnum("urn:schemas-microsoft-com:office:excel:ClientData")]
		ClientData,
		// Token: 0x040024D5 RID: 9429
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:iscomment")]
		iscomment,
		// Token: 0x040024D6 RID: 9430
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:textdata")]
		textdata,
		// Token: 0x040024D7 RID: 9431
		[XmlEnum("urn:schemas-microsoft-com:office:word:anchorlock")]
		anchorlock,
		// Token: 0x040024D8 RID: 9432
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderbottom")]
		borderbottom,
		// Token: 0x040024D9 RID: 9433
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderleft")]
		borderleft,
		// Token: 0x040024DA RID: 9434
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderright")]
		borderright,
		// Token: 0x040024DB RID: 9435
		[XmlEnum("urn:schemas-microsoft-com:office:word:bordertop")]
		bordertop,
		// Token: 0x040024DC RID: 9436
		[XmlEnum("urn:schemas-microsoft-com:office:word:wrap")]
		wrap,
		// Token: 0x040024DD RID: 9437
		fill,
		// Token: 0x040024DE RID: 9438
		formulas,
		// Token: 0x040024DF RID: 9439
		handles,
		// Token: 0x040024E0 RID: 9440
		imagedata,
		// Token: 0x040024E1 RID: 9441
		path,
		// Token: 0x040024E2 RID: 9442
		shadow,
		// Token: 0x040024E3 RID: 9443
		stroke,
		// Token: 0x040024E4 RID: 9444
		textbox,
		// Token: 0x040024E5 RID: 9445
		textpath
	}
}
