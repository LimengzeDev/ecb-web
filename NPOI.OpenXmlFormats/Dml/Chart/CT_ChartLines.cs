using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A8 RID: 168
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ChartLines
	{
		// Token: 0x06000654 RID: 1620 RVA: 0x0000EA20 File Offset: 0x0000CC20
		public static CT_ChartLines Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartLines ct_ChartLines = new CT_ChartLines();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spPr")
				{
					ct_ChartLines.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ChartLines;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0000EAF3 File Offset: 0x0000CCF3
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0000EAFB File Offset: 0x0000CCFB
		[XmlElement(Order = 0)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x040003A2 RID: 930
		private CT_ShapeProperties spPrField;
	}
}
