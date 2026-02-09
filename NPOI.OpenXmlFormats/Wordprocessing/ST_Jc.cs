using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000395 RID: 917
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Jc
	{
		// Token: 0x0400158A RID: 5514
		left,
		// Token: 0x0400158B RID: 5515
		center,
		// Token: 0x0400158C RID: 5516
		right,
		// Token: 0x0400158D RID: 5517
		both,
		// Token: 0x0400158E RID: 5518
		mediumKashida,
		// Token: 0x0400158F RID: 5519
		distribute,
		// Token: 0x04001590 RID: 5520
		numTab,
		// Token: 0x04001591 RID: 5521
		highKashida,
		// Token: 0x04001592 RID: 5522
		lowKashida,
		// Token: 0x04001593 RID: 5523
		thaiDistribute
	}
}
