using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000373 RID: 883
	[XmlRoot("ftr", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	public class CT_Ftr : CT_HdrFtr
	{
		// Token: 0x060023E5 RID: 9189 RVA: 0x0005E1CC File Offset: 0x0005C3CC
		public static CT_Ftr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_Ftr ctObj = new CT_Ftr();
			return (CT_Ftr)CT_HdrFtr.Parse(ctObj, node, namespaceManager);
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x0005E1EC File Offset: 0x0005C3EC
		internal void Write(StreamWriter sw)
		{
			base.Write(sw, "ftr");
		}
	}
}
