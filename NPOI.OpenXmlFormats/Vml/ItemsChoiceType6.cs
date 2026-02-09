using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005CA RID: 1482
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType6
	{
		// Token: 0x040025B0 RID: 9648
		[XmlEnum("urn:schemas-microsoft-com:office:excel:ClientData")]
		ClientData,
		// Token: 0x040025B1 RID: 9649
		[XmlEnum("urn:schemas-microsoft-com:office:powerpoint:textdata")]
		textdata,
		// Token: 0x040025B2 RID: 9650
		[XmlEnum("urn:schemas-microsoft-com:office:word:anchorlock")]
		anchorlock,
		// Token: 0x040025B3 RID: 9651
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderbottom")]
		borderbottom,
		// Token: 0x040025B4 RID: 9652
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderleft")]
		borderleft,
		// Token: 0x040025B5 RID: 9653
		[XmlEnum("urn:schemas-microsoft-com:office:word:borderright")]
		borderright,
		// Token: 0x040025B6 RID: 9654
		[XmlEnum("urn:schemas-microsoft-com:office:word:bordertop")]
		bordertop,
		// Token: 0x040025B7 RID: 9655
		[XmlEnum("urn:schemas-microsoft-com:office:word:wrap")]
		wrap,
		// Token: 0x040025B8 RID: 9656
		arc,
		// Token: 0x040025B9 RID: 9657
		curve,
		// Token: 0x040025BA RID: 9658
		fill,
		// Token: 0x040025BB RID: 9659
		formulas,
		// Token: 0x040025BC RID: 9660
		group,
		// Token: 0x040025BD RID: 9661
		handles,
		// Token: 0x040025BE RID: 9662
		image,
		// Token: 0x040025BF RID: 9663
		imagedata,
		// Token: 0x040025C0 RID: 9664
		line,
		// Token: 0x040025C1 RID: 9665
		oval,
		// Token: 0x040025C2 RID: 9666
		path,
		// Token: 0x040025C3 RID: 9667
		polyline,
		// Token: 0x040025C4 RID: 9668
		rect,
		// Token: 0x040025C5 RID: 9669
		roundrect,
		// Token: 0x040025C6 RID: 9670
		shadow,
		// Token: 0x040025C7 RID: 9671
		shape,
		// Token: 0x040025C8 RID: 9672
		shapetype,
		// Token: 0x040025C9 RID: 9673
		stroke,
		// Token: 0x040025CA RID: 9674
		textbox,
		// Token: 0x040025CB RID: 9675
		textpath
	}
}
