using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200061B RID: 1563
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_RPrChange : CT_TrackChange
	{
		// Token: 0x060040DF RID: 16607 RVA: 0x00099A04 File Offset: 0x00097C04
		public new static CT_RPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RPrChange ct_RPrChange = new CT_RPrChange();
			ct_RPrChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_RPrChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_RPrChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_RPrChange.rPr = CT_RPrOriginal.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RPrChange;
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x00099AD4 File Offset: 0x00097CD4
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "w:rPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001888 RID: 6280
		// (get) Token: 0x060040E1 RID: 16609 RVA: 0x00099B5A File Offset: 0x00097D5A
		// (set) Token: 0x060040E2 RID: 16610 RVA: 0x00099B62 File Offset: 0x00097D62
		[XmlElement(Order = 0)]
		public CT_RPrOriginal rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x0400293C RID: 10556
		private CT_RPrOriginal rPrField;
	}
}
