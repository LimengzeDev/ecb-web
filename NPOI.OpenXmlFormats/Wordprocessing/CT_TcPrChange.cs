using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200066E RID: 1646
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TcPrChange : CT_TrackChange
	{
		// Token: 0x06004584 RID: 17796 RVA: 0x000A81C8 File Offset: 0x000A63C8
		public new static CT_TcPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TcPrChange ct_TcPrChange = new CT_TcPrChange();
			ct_TcPrChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_TcPrChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_TcPrChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tcPr")
				{
					ct_TcPrChange.tcPr = CT_TcPrInner.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TcPrChange;
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x000A8298 File Offset: 0x000A6498
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.tcPr != null)
			{
				this.tcPr.Write(sw, "tcPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x06004587 RID: 17799 RVA: 0x000A8326 File Offset: 0x000A6526
		// (set) Token: 0x06004588 RID: 17800 RVA: 0x000A832E File Offset: 0x000A652E
		[XmlElement(Order = 0)]
		public CT_TcPrInner tcPr
		{
			get
			{
				return this.tcPrField;
			}
			set
			{
				this.tcPrField = value;
			}
		}

		// Token: 0x04002BC6 RID: 11206
		private CT_TcPrInner tcPrField;
	}
}
