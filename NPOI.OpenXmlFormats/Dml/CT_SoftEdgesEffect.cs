using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200043D RID: 1085
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SoftEdgesEffect
	{
		// Token: 0x06002AF7 RID: 10999 RVA: 0x000727CC File Offset: 0x000709CC
		public static CT_SoftEdgesEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SoftEdgesEffect
			{
				rad = XmlHelper.ReadLong(node.Attributes["rad"])
			};
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x00072800 File Offset: 0x00070A00
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rad", (double)this.rad);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x0007284C File Offset: 0x00070A4C
		// (set) Token: 0x06002AFA RID: 11002 RVA: 0x00072854 File Offset: 0x00070A54
		[XmlAttribute]
		public long rad
		{
			get
			{
				return this.radField;
			}
			set
			{
				this.radField = value;
			}
		}

		// Token: 0x04001B85 RID: 7045
		private long radField;
	}
}
