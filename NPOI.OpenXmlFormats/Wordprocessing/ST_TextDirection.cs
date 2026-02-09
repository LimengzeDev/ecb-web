using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000397 RID: 919
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TextDirection
	{
		// Token: 0x04001596 RID: 5526
		lrTb,
		// Token: 0x04001597 RID: 5527
		tbRl,
		// Token: 0x04001598 RID: 5528
		btLr,
		// Token: 0x04001599 RID: 5529
		lrTbV,
		// Token: 0x0400159A RID: 5530
		tbRlV,
		// Token: 0x0400159B RID: 5531
		tbLrV
	}
}
