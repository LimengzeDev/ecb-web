using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B5 RID: 181
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Skip
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x0000F768 File Offset: 0x0000D968
		public static CT_Skip Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Skip ct_Skip = new CT_Skip();
			if (node.Attributes["val"] != null)
			{
				ct_Skip.val = XmlHelper.ReadUShort(node.Attributes["val"]);
			}
			return ct_Skip;
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0000F7AE File Offset: 0x0000D9AE
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0000F7EE File Offset: 0x0000D9EE
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0000F7F6 File Offset: 0x0000D9F6
		[XmlAttribute]
		public ushort val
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

		// Token: 0x040003C6 RID: 966
		private ushort valField;
	}
}
