using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200009B RID: 155
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_LayoutTarget
	{
		// Token: 0x060005E7 RID: 1511 RVA: 0x0000D8D3 File Offset: 0x0000BAD3
		public CT_LayoutTarget()
		{
			this.valField = ST_LayoutTarget.outer;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
		public static CT_LayoutTarget Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LayoutTarget ct_LayoutTarget = new CT_LayoutTarget();
			if (node.Attributes["val"] != null)
			{
				ct_LayoutTarget.val = (ST_LayoutTarget)Enum.Parse(typeof(ST_LayoutTarget), node.Attributes["val"].Value);
			}
			return ct_LayoutTarget;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0000D940 File Offset: 0x0000BB40
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			if (this.val != ST_LayoutTarget.outer)
			{
				XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			}
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000D99E File Offset: 0x0000BB9E
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0000D9A6 File Offset: 0x0000BBA6
		[DefaultValue(ST_LayoutTarget.outer)]
		[XmlAttribute]
		public ST_LayoutTarget val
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

		// Token: 0x0400036F RID: 879
		private ST_LayoutTarget valField;
	}
}
