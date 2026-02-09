using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D7 RID: 215
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Period
	{
		// Token: 0x06000832 RID: 2098 RVA: 0x000134FC File Offset: 0x000116FC
		public CT_Period()
		{
			this.valField = 2;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001350C File Offset: 0x0001170C
		public static CT_Period Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Period ct_Period = new CT_Period();
			if (node.Attributes["val"] != null)
			{
				ct_Period.val = XmlHelper.ReadByte(node.Attributes["val"]);
			}
			return ct_Period;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00013552 File Offset: 0x00011752
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00013592 File Offset: 0x00011792
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x0001359A File Offset: 0x0001179A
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

		// Token: 0x04000492 RID: 1170
		private byte valField;
	}
}
