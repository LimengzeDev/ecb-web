using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000621 RID: 1569
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TblStyleOverrideType
	{
		// Token: 0x04002978 RID: 10616
		wholeTable,
		// Token: 0x04002979 RID: 10617
		firstRow,
		// Token: 0x0400297A RID: 10618
		lastRow,
		// Token: 0x0400297B RID: 10619
		firstCol,
		// Token: 0x0400297C RID: 10620
		lastCol,
		// Token: 0x0400297D RID: 10621
		band1Vert,
		// Token: 0x0400297E RID: 10622
		band2Vert,
		// Token: 0x0400297F RID: 10623
		band1Horz,
		// Token: 0x04002980 RID: 10624
		band2Horz,
		// Token: 0x04002981 RID: 10625
		neCell,
		// Token: 0x04002982 RID: 10626
		nwCell,
		// Token: 0x04002983 RID: 10627
		seCell,
		// Token: 0x04002984 RID: 10628
		swCell
	}
}
