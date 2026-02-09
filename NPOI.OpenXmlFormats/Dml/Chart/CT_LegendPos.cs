using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000096 RID: 150
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_LegendPos
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x0000CD17 File Offset: 0x0000AF17
		public CT_LegendPos()
		{
			this.valField = ST_LegendPos.r;
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000CD26 File Offset: 0x0000AF26
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0000CD2E File Offset: 0x0000AF2E
		[XmlAttribute]
		[DefaultValue(ST_LegendPos.r)]
		public ST_LegendPos val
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

		// Token: 0x06000598 RID: 1432 RVA: 0x0000CD38 File Offset: 0x0000AF38
		public static CT_LegendPos Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LegendPos ct_LegendPos = new CT_LegendPos();
			if (node.Attributes["val"] != null)
			{
				ct_LegendPos.val = (ST_LegendPos)Enum.Parse(typeof(ST_LegendPos), node.Attributes["val"].Value);
			}
			return ct_LegendPos;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000CD94 File Offset: 0x0000AF94
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			if (this.val != ST_LegendPos.r)
			{
				XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			}
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000353 RID: 851
		private ST_LegendPos valField;
	}
}
