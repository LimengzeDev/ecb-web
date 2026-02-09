using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000669 RID: 1641
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TrPrChange : CT_TrackChange
	{
		// Token: 0x06004544 RID: 17732 RVA: 0x000A6178 File Offset: 0x000A4378
		public new static CT_TrPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TrPrChange ct_TrPrChange = new CT_TrPrChange();
			ct_TrPrChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_TrPrChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_TrPrChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "trPr")
				{
					ct_TrPrChange.trPr = CT_TrPrBase.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TrPrChange;
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x000A6248 File Offset: 0x000A4448
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.trPr != null)
			{
				this.trPr.Write(sw, "trPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A53 RID: 6739
		// (get) Token: 0x06004546 RID: 17734 RVA: 0x000A62CE File Offset: 0x000A44CE
		// (set) Token: 0x06004547 RID: 17735 RVA: 0x000A62D6 File Offset: 0x000A44D6
		[XmlElement(Order = 0)]
		public CT_TrPrBase trPr
		{
			get
			{
				return this.trPrField;
			}
			set
			{
				this.trPrField = value;
			}
		}

		// Token: 0x04002B9D RID: 11165
		private CT_TrPrBase trPrField;
	}
}
