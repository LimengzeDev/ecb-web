using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C5 RID: 197
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_SerTx
	{
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x000116EC File Offset: 0x0000F8EC
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x000116F4 File Offset: 0x0000F8F4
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000116FD File Offset: 0x0000F8FD
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00011705 File Offset: 0x0000F905
		public string v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00011710 File Offset: 0x0000F910
		public static CT_SerTx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SerTx ct_SerTx = new CT_SerTx();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "strRef")
				{
					ct_SerTx.strRef = CT_StrRef.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "v")
				{
					ct_SerTx.v = xmlNode.InnerText;
				}
			}
			return ct_SerTx;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000117B0 File Offset: 0x0000F9B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.strRef != null)
			{
				this.strRef.Write(sw, "strRef");
			}
			if (this.v != null)
			{
				sw.Write(string.Format("<c:v>{0}</c:v>", XmlHelper.EncodeXml(this.v)));
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00011826 File Offset: 0x0000FA26
		public CT_StrRef AddNewStrRef()
		{
			this.strRefField = new CT_StrRef();
			return this.strRefField;
		}

		// Token: 0x0400042D RID: 1069
		private CT_StrRef strRefField;

		// Token: 0x0400042E RID: 1070
		private string vField;
	}
}
