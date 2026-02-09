using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A3 RID: 163
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_LogBase
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x0000E7E0 File Offset: 0x0000C9E0
		public static CT_LogBase Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LogBase ct_LogBase = new CT_LogBase();
			if (node.Attributes["val"] != null)
			{
				ct_LogBase.val = XmlHelper.ReadDouble(node.Attributes["val"]);
			}
			return ct_LogBase;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0000E826 File Offset: 0x0000CA26
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000E866 File Offset: 0x0000CA66
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0000E86E File Offset: 0x0000CA6E
		[XmlAttribute]
		public double val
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

		// Token: 0x04000397 RID: 919
		private double valField;
	}
}
