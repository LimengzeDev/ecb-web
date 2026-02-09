using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000AA RID: 170
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Tx
	{
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0000EDC6 File Offset: 0x0000CFC6
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0000EDCE File Offset: 0x0000CFCE
		public CT_StrRef strRef
		{
			get
			{
				return this.strRefField;
			}
			set
			{
				this.strRefField = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0000EDD7 File Offset: 0x0000CFD7
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0000EDDF File Offset: 0x0000CFDF
		public CT_TextBody rich
		{
			get
			{
				return this.richField;
			}
			set
			{
				this.richField = value;
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0000EDE8 File Offset: 0x0000CFE8
		public static CT_Tx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Tx ct_Tx = new CT_Tx();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "strRef")
				{
					ct_Tx.strRef = CT_StrRef.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rich")
				{
					ct_Tx.rich = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Tx;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0000EE88 File Offset: 0x0000D088
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.strRef != null)
			{
				this.strRef.Write(sw, "strRef");
			}
			if (this.rich != null)
			{
				this.rich.Write(sw, "rich");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x040003A9 RID: 937
		private CT_StrRef strRefField;

		// Token: 0x040003AA RID: 938
		private CT_TextBody richField;
	}
}
