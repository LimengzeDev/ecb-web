using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200017B RID: 379
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_LightRigDirection
	{
		// Token: 0x040007D9 RID: 2009
		tl,
		// Token: 0x040007DA RID: 2010
		t,
		// Token: 0x040007DB RID: 2011
		tr,
		// Token: 0x040007DC RID: 2012
		l,
		// Token: 0x040007DD RID: 2013
		r,
		// Token: 0x040007DE RID: 2014
		bl,
		// Token: 0x040007DF RID: 2015
		b,
		// Token: 0x040007E0 RID: 2016
		br
	}
}
