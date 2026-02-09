using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000151 RID: 337
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TextUnderlineType
	{
		// Token: 0x040006D7 RID: 1751
		none,
		// Token: 0x040006D8 RID: 1752
		words,
		// Token: 0x040006D9 RID: 1753
		sng,
		// Token: 0x040006DA RID: 1754
		dbl,
		// Token: 0x040006DB RID: 1755
		heavy,
		// Token: 0x040006DC RID: 1756
		dotted,
		// Token: 0x040006DD RID: 1757
		dottedHeavy,
		// Token: 0x040006DE RID: 1758
		dash,
		// Token: 0x040006DF RID: 1759
		dashHeavy,
		// Token: 0x040006E0 RID: 1760
		dashLong,
		// Token: 0x040006E1 RID: 1761
		dashLongHeavy,
		// Token: 0x040006E2 RID: 1762
		dotDash,
		// Token: 0x040006E3 RID: 1763
		dotDashHeavy,
		// Token: 0x040006E4 RID: 1764
		dotDotDash,
		// Token: 0x040006E5 RID: 1765
		dotDotDashHeavy,
		// Token: 0x040006E6 RID: 1766
		wavy,
		// Token: 0x040006E7 RID: 1767
		wavyHeavy,
		// Token: 0x040006E8 RID: 1768
		wavyDbl
	}
}
