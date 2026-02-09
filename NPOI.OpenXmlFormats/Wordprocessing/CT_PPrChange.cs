using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200061A RID: 1562
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PPrChange : CT_TrackChange
	{
		// Token: 0x060040DA RID: 16602 RVA: 0x00099894 File Offset: 0x00097A94
		public new static CT_PPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PPrChange ct_PPrChange = new CT_PPrChange();
			ct_PPrChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_PPrChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_PPrChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pPr")
				{
					ct_PPrChange.pPr = CT_PPrBase.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PPrChange;
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x00099964 File Offset: 0x00097B64
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001887 RID: 6279
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x000999EA File Offset: 0x00097BEA
		// (set) Token: 0x060040DD RID: 16605 RVA: 0x000999F2 File Offset: 0x00097BF2
		[XmlElement(Order = 0)]
		public CT_PPrBase pPr
		{
			get
			{
				return this.pPrField;
			}
			set
			{
				this.pPrField = value;
			}
		}

		// Token: 0x0400293B RID: 10555
		private CT_PPrBase pPrField;
	}
}
