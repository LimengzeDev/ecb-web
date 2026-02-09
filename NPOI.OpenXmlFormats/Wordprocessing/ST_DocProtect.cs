using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200063F RID: 1599
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_DocProtect
	{
		// Token: 0x04002A86 RID: 10886
		none,
		// Token: 0x04002A87 RID: 10887
		readOnly,
		// Token: 0x04002A88 RID: 10888
		comments,
		// Token: 0x04002A89 RID: 10889
		trackedChanges,
		// Token: 0x04002A8A RID: 10890
		forms
	}
}
