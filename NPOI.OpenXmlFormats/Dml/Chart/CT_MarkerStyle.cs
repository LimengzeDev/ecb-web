using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C8 RID: 200
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_MarkerStyle
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00011DD3 File Offset: 0x0000FFD3
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00011DDB File Offset: 0x0000FFDB
		[XmlAttribute]
		public ST_MarkerStyle val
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

		// Token: 0x060007A7 RID: 1959 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		public static CT_MarkerStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MarkerStyle ct_MarkerStyle = new CT_MarkerStyle();
			if (node.Attributes["val"] != null)
			{
				ct_MarkerStyle.val = (ST_MarkerStyle)Enum.Parse(typeof(ST_MarkerStyle), node.Attributes["val"].Value);
			}
			return ct_MarkerStyle;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00011E40 File Offset: 0x00010040
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x0400043B RID: 1083
		private ST_MarkerStyle valField;
	}
}
