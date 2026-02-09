using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200065C RID: 1628
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblPrChange : CT_TrackChange
	{
		// Token: 0x0600448E RID: 17550 RVA: 0x000A41E4 File Offset: 0x000A23E4
		public new static CT_TblPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPrChange ct_TblPrChange = new CT_TblPrChange();
			ct_TblPrChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_TblPrChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_TblPrChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblPr")
				{
					ct_TblPrChange.tblPr = CT_TblPrBase.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblPrChange;
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x000A42B4 File Offset: 0x000A24B4
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.tblPr != null)
			{
				this.tblPr.Write(sw, "tblPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A17 RID: 6679
		// (get) Token: 0x06004491 RID: 17553 RVA: 0x000A4342 File Offset: 0x000A2542
		// (set) Token: 0x06004492 RID: 17554 RVA: 0x000A434A File Offset: 0x000A254A
		[XmlElement(Order = 0)]
		public CT_TblPrBase tblPr
		{
			get
			{
				return this.tblPrField;
			}
			set
			{
				this.tblPrField = value;
			}
		}

		// Token: 0x04002B51 RID: 11089
		private CT_TblPrBase tblPrField;
	}
}
