using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000218 RID: 536
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Query
	{
		// Token: 0x06001516 RID: 5398 RVA: 0x0003269C File Offset: 0x0003089C
		public static CT_Query Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Query ct_Query = new CT_Query();
			ct_Query.mdx = XmlHelper.ReadString(node.Attributes["mdx"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tpls")
				{
					ct_Query.tpls = CT_Tuples.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Query;
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x00032734 File Offset: 0x00030934
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "mdx", this.mdx);
			sw.Write(">");
			if (this.tpls != null)
			{
				this.tpls.Write(sw, "tpls");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x00032798 File Offset: 0x00030998
		public CT_Query()
		{
			this.tplsField = new CT_Tuples();
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x000327AB File Offset: 0x000309AB
		// (set) Token: 0x0600151A RID: 5402 RVA: 0x000327B3 File Offset: 0x000309B3
		[XmlElement(Order = 0)]
		public CT_Tuples tpls
		{
			get
			{
				return this.tplsField;
			}
			set
			{
				this.tplsField = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x000327BC File Offset: 0x000309BC
		// (set) Token: 0x0600151C RID: 5404 RVA: 0x000327C4 File Offset: 0x000309C4
		[XmlAttribute]
		public string mdx
		{
			get
			{
				return this.mdxField;
			}
			set
			{
				this.mdxField = value;
			}
		}

		// Token: 0x04000B80 RID: 2944
		private CT_Tuples tplsField;

		// Token: 0x04000B81 RID: 2945
		private string mdxField;
	}
}
