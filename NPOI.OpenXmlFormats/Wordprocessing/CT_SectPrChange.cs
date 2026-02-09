using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200060F RID: 1551
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SectPrChange : CT_TrackChange
	{
		// Token: 0x06003F34 RID: 16180 RVA: 0x00094E74 File Offset: 0x00093074
		public new static CT_SectPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SectPrChange ct_SectPrChange = new CT_SectPrChange();
			ct_SectPrChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_SectPrChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_SectPrChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sectPr")
				{
					ct_SectPrChange.sectPr = CT_SectPrBase.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SectPrChange;
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00094F44 File Offset: 0x00093144
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.sectPr != null)
			{
				this.sectPr.Write(sw, "sectPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x06003F36 RID: 16182 RVA: 0x00094FCA File Offset: 0x000931CA
		// (set) Token: 0x06003F37 RID: 16183 RVA: 0x00094FD2 File Offset: 0x000931D2
		[XmlElement(Order = 0)]
		public CT_SectPrBase sectPr
		{
			get
			{
				return this.sectPrField;
			}
			set
			{
				this.sectPrField = value;
			}
		}

		// Token: 0x0400286B RID: 10347
		private CT_SectPrBase sectPrField;
	}
}
