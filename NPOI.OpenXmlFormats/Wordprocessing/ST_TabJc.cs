using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000347 RID: 839
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TabJc
	{
		// Token: 0x0400139B RID: 5019
		clear,
		// Token: 0x0400139C RID: 5020
		left,
		// Token: 0x0400139D RID: 5021
		center,
		// Token: 0x0400139E RID: 5022
		right,
		// Token: 0x0400139F RID: 5023
		@decimal,
		// Token: 0x040013A0 RID: 5024
		bar,
		// Token: 0x040013A1 RID: 5025
		num
	}
}
