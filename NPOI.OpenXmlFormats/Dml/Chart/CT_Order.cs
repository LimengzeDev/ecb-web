using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D6 RID: 214
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Order
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00013448 File Offset: 0x00011648
		public static CT_Order Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Order ct_Order = new CT_Order();
			if (node.Attributes["val"] != null)
			{
				ct_Order.val = XmlHelper.ReadByte(node.Attributes["val"]);
			}
			return ct_Order;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00013490 File Offset: 0x00011690
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val, true);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x000134DC File Offset: 0x000116DC
		public CT_Order()
		{
			this.valField = 2;
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x000134EB File Offset: 0x000116EB
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x000134F3 File Offset: 0x000116F3
		[XmlAttribute]
		[DefaultValue(typeof(byte), "2")]
		public byte val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04000491 RID: 1169
		private byte valField;
	}
}
