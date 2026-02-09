using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000370 RID: 880
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Placeholder
	{
		// Token: 0x060023C5 RID: 9157 RVA: 0x0005D124 File Offset: 0x0005B324
		public static CT_Placeholder Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Placeholder ct_Placeholder = new CT_Placeholder();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "docPart")
				{
					ct_Placeholder.docPart = CT_String.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Placeholder;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x0005D1A4 File Offset: 0x0005B3A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.docPart != null)
			{
				this.docPart.Write(sw, "docPart");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x0005D1FF File Offset: 0x0005B3FF
		// (set) Token: 0x060023C9 RID: 9161 RVA: 0x0005D207 File Offset: 0x0005B407
		[XmlElement(Order = 0)]
		public CT_String docPart
		{
			get
			{
				return this.docPartField;
			}
			set
			{
				this.docPartField = value;
			}
		}

		// Token: 0x040014B4 RID: 5300
		private CT_String docPartField;
	}
}
