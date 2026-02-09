using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002BD RID: 701
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_CustomXmlPr
	{
		// Token: 0x06001F28 RID: 7976 RVA: 0x0004B414 File Offset: 0x00049614
		public static CT_CustomXmlPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomXmlPr ct_CustomXmlPr = new CT_CustomXmlPr();
			ct_CustomXmlPr.attr = new List<CT_Attr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "placeholder")
				{
					ct_CustomXmlPr.placeholder = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "attr")
				{
					ct_CustomXmlPr.attr.Add(CT_Attr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CustomXmlPr;
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0004B4C4 File Offset: 0x000496C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.placeholder != null)
			{
				this.placeholder.Write(sw, "placeholder");
			}
			if (this.attr != null)
			{
				foreach (CT_Attr ct_Attr in this.attr)
				{
					ct_Attr.Write(sw, "attr");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x0004B56C File Offset: 0x0004976C
		// (set) Token: 0x06001F2B RID: 7979 RVA: 0x0004B574 File Offset: 0x00049774
		[XmlElement(Order = 0)]
		public CT_String placeholder
		{
			get
			{
				return this.placeholderField;
			}
			set
			{
				this.placeholderField = value;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x0004B57D File Offset: 0x0004977D
		// (set) Token: 0x06001F2D RID: 7981 RVA: 0x0004B585 File Offset: 0x00049785
		[XmlElement("attr", Order = 1)]
		public List<CT_Attr> attr
		{
			get
			{
				return this.attrField;
			}
			set
			{
				this.attrField = value;
			}
		}

		// Token: 0x04000FD4 RID: 4052
		private CT_String placeholderField;

		// Token: 0x04000FD5 RID: 4053
		private List<CT_Attr> attrField;
	}
}
