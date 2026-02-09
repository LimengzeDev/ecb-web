using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000374 RID: 884
	[XmlRoot("hdr", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	public class CT_Hdr : CT_HdrFtr
	{
		// Token: 0x060023E8 RID: 9192 RVA: 0x0005E204 File Offset: 0x0005C404
		public static CT_Hdr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_Hdr ctObj = new CT_Hdr();
			return (CT_Hdr)CT_HdrFtr.Parse(ctObj, node, namespaceManager);
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x0005E224 File Offset: 0x0005C424
		internal void Write(StreamWriter sw)
		{
			base.Write(sw, "hdr");
		}
	}
}
