using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200009D RID: 157
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_LayoutMode
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x0000D9AF File Offset: 0x0000BBAF
		public CT_LayoutMode()
		{
			this.valField = ST_LayoutMode.factor;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0000D9BE File Offset: 0x0000BBBE
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x0000D9C6 File Offset: 0x0000BBC6
		[DefaultValue(ST_LayoutMode.factor)]
		[XmlAttribute]
		public ST_LayoutMode val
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

		// Token: 0x060005EF RID: 1519 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		public static CT_LayoutMode Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LayoutMode ct_LayoutMode = new CT_LayoutMode();
			if (node.Attributes["val"] != null)
			{
				ct_LayoutMode.val = (ST_LayoutMode)Enum.Parse(typeof(ST_LayoutMode), node.Attributes["val"].Value);
			}
			return ct_LayoutMode;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000DA2C File Offset: 0x0000BC2C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			if (this.val != ST_LayoutMode.factor)
			{
				XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			}
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000373 RID: 883
		private ST_LayoutMode valField;
	}
}
