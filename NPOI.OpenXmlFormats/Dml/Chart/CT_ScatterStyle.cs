using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200002F RID: 47
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_ScatterStyle
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00007604 File Offset: 0x00005804
		public static CT_ScatterStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ScatterStyle ct_ScatterStyle = new CT_ScatterStyle();
			if (node.Attributes["val"] != null)
			{
				ct_ScatterStyle.val = (ST_ScatterStyle)Enum.Parse(typeof(ST_ScatterStyle), node.Attributes["val"].Value);
			}
			return ct_ScatterStyle;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00007660 File Offset: 0x00005860
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000076B5 File Offset: 0x000058B5
		public CT_ScatterStyle()
		{
			this.valField = ST_ScatterStyle.marker;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000206 RID: 518 RVA: 0x000076C4 File Offset: 0x000058C4
		// (set) Token: 0x06000207 RID: 519 RVA: 0x000076CC File Offset: 0x000058CC
		[XmlAttribute]
		[DefaultValue(ST_ScatterStyle.marker)]
		public ST_ScatterStyle val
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

		// Token: 0x040000E3 RID: 227
		private ST_ScatterStyle valField;
	}
}
