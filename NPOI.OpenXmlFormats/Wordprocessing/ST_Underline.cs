using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003B1 RID: 945
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Underline
	{
		// Token: 0x04001688 RID: 5768
		single,
		// Token: 0x04001689 RID: 5769
		words,
		// Token: 0x0400168A RID: 5770
		@double,
		// Token: 0x0400168B RID: 5771
		thick,
		// Token: 0x0400168C RID: 5772
		dotted,
		// Token: 0x0400168D RID: 5773
		dottedHeavy,
		// Token: 0x0400168E RID: 5774
		dash,
		// Token: 0x0400168F RID: 5775
		dashedHeavy,
		// Token: 0x04001690 RID: 5776
		dashLong,
		// Token: 0x04001691 RID: 5777
		dashLongHeavy,
		// Token: 0x04001692 RID: 5778
		dotDash,
		// Token: 0x04001693 RID: 5779
		dashDotHeavy,
		// Token: 0x04001694 RID: 5780
		dotDotDash,
		// Token: 0x04001695 RID: 5781
		dashDotDotHeavy,
		// Token: 0x04001696 RID: 5782
		wave,
		// Token: 0x04001697 RID: 5783
		wavyHeavy,
		// Token: 0x04001698 RID: 5784
		wavyDouble,
		// Token: 0x04001699 RID: 5785
		none
	}
}
