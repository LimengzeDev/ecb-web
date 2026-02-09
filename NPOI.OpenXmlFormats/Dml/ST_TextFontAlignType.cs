using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200013F RID: 319
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TextFontAlignType
	{
		// Token: 0x04000658 RID: 1624
		auto,
		// Token: 0x04000659 RID: 1625
		t,
		// Token: 0x0400065A RID: 1626
		ctr,
		// Token: 0x0400065B RID: 1627
		@base,
		// Token: 0x0400065C RID: 1628
		b
	}
}
