using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000661 RID: 1633
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblPrExChange : CT_TrackChange
	{
		// Token: 0x060044EE RID: 17646 RVA: 0x000A4E8C File Offset: 0x000A308C
		public new static CT_TblPrExChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPrExChange ct_TblPrExChange = new CT_TblPrExChange();
			ct_TblPrExChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_TblPrExChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_TblPrExChange.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblPrEx")
				{
					ct_TblPrExChange.tblPrEx = CT_TblPrExBase.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblPrExChange;
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x000A4F5C File Offset: 0x000A315C
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "w:id", base.id);
			sw.Write(">");
			if (this.tblPrEx != null)
			{
				this.tblPrEx.Write(sw, "tblPrEx");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A3B RID: 6715
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x000A4FE2 File Offset: 0x000A31E2
		// (set) Token: 0x060044F1 RID: 17649 RVA: 0x000A4FEA File Offset: 0x000A31EA
		[XmlElement(Order = 0)]
		public CT_TblPrExBase tblPrEx
		{
			get
			{
				return this.tblPrExField;
			}
			set
			{
				this.tblPrExField = value;
			}
		}

		// Token: 0x04002B82 RID: 11138
		private CT_TblPrExBase tblPrExField;
	}
}
