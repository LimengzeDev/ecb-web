using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D3 RID: 211
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Trendline
	{
		// Token: 0x0600080E RID: 2062 RVA: 0x00012EDC File Offset: 0x000110DC
		public static CT_Trendline Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Trendline ct_Trendline = new CT_Trendline();
			ct_Trendline.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "name")
				{
					ct_Trendline.name = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Trendline.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trendlineType")
				{
					ct_Trendline.trendlineType = CT_TrendlineType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_Trendline.order = CT_Order.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "period")
				{
					ct_Trendline.period = CT_Period.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "forward")
				{
					ct_Trendline.forward = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "backward")
				{
					ct_Trendline.backward = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "intercept")
				{
					ct_Trendline.intercept = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dispRSqr")
				{
					ct_Trendline.dispRSqr = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dispEq")
				{
					ct_Trendline.dispEq = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trendlineLbl")
				{
					ct_Trendline.trendlineLbl = CT_TrendlineLbl.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Trendline.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Trendline;
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00013100 File Offset: 0x00011300
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.name != null)
			{
				sw.Write(string.Format("<name>{0}</name>", this.name));
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.trendlineType != null)
			{
				this.trendlineType.Write(sw, "trendlineType");
			}
			if (this.order != null)
			{
				this.order.Write(sw, "order");
			}
			if (this.period != null)
			{
				this.period.Write(sw, "period");
			}
			if (this.forward != null)
			{
				this.forward.Write(sw, "forward");
			}
			if (this.backward != null)
			{
				this.backward.Write(sw, "backward");
			}
			if (this.intercept != null)
			{
				this.intercept.Write(sw, "intercept");
			}
			if (this.dispRSqr != null)
			{
				this.dispRSqr.Write(sw, "dispRSqr");
			}
			if (this.dispEq != null)
			{
				this.dispEq.Write(sw, "dispEq");
			}
			if (this.trendlineLbl != null)
			{
				this.trendlineLbl.Write(sw, "trendlineLbl");
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000132A8 File Offset: 0x000114A8
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x000132B0 File Offset: 0x000114B0
		[XmlElement(Order = 0)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000132B9 File Offset: 0x000114B9
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x000132C1 File Offset: 0x000114C1
		[XmlElement(Order = 1)]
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

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x000132CA File Offset: 0x000114CA
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x000132D2 File Offset: 0x000114D2
		[XmlElement(Order = 2)]
		public CT_TrendlineType trendlineType
		{
			get
			{
				return this.trendlineTypeField;
			}
			set
			{
				this.trendlineTypeField = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x000132DB File Offset: 0x000114DB
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x000132E3 File Offset: 0x000114E3
		[XmlElement(Order = 3)]
		public CT_Order order
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x000132EC File Offset: 0x000114EC
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x000132F4 File Offset: 0x000114F4
		[XmlElement(Order = 4)]
		public CT_Period period
		{
			get
			{
				return this.periodField;
			}
			set
			{
				this.periodField = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x000132FD File Offset: 0x000114FD
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x00013305 File Offset: 0x00011505
		[XmlElement(Order = 5)]
		public CT_Double forward
		{
			get
			{
				return this.forwardField;
			}
			set
			{
				this.forwardField = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0001330E File Offset: 0x0001150E
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x00013316 File Offset: 0x00011516
		[XmlElement(Order = 6)]
		public CT_Double backward
		{
			get
			{
				return this.backwardField;
			}
			set
			{
				this.backwardField = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0001331F File Offset: 0x0001151F
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00013327 File Offset: 0x00011527
		[XmlElement(Order = 7)]
		public CT_Double intercept
		{
			get
			{
				return this.interceptField;
			}
			set
			{
				this.interceptField = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00013330 File Offset: 0x00011530
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00013338 File Offset: 0x00011538
		[XmlElement(Order = 8)]
		public CT_Boolean dispRSqr
		{
			get
			{
				return this.dispRSqrField;
			}
			set
			{
				this.dispRSqrField = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00013341 File Offset: 0x00011541
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00013349 File Offset: 0x00011549
		[XmlElement(Order = 9)]
		public CT_Boolean dispEq
		{
			get
			{
				return this.dispEqField;
			}
			set
			{
				this.dispEqField = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00013352 File Offset: 0x00011552
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0001335A File Offset: 0x0001155A
		[XmlElement(Order = 10)]
		public CT_TrendlineLbl trendlineLbl
		{
			get
			{
				return this.trendlineLblField;
			}
			set
			{
				this.trendlineLblField = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00013363 File Offset: 0x00011563
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x0001336B File Offset: 0x0001156B
		[XmlElement(Order = 11)]
		public List<CT_Extension> extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x0400047D RID: 1149
		private string nameField;

		// Token: 0x0400047E RID: 1150
		private CT_ShapeProperties spPrField;

		// Token: 0x0400047F RID: 1151
		private CT_TrendlineType trendlineTypeField;

		// Token: 0x04000480 RID: 1152
		private CT_Order orderField;

		// Token: 0x04000481 RID: 1153
		private CT_Period periodField;

		// Token: 0x04000482 RID: 1154
		private CT_Double forwardField;

		// Token: 0x04000483 RID: 1155
		private CT_Double backwardField;

		// Token: 0x04000484 RID: 1156
		private CT_Double interceptField;

		// Token: 0x04000485 RID: 1157
		private CT_Boolean dispRSqrField;

		// Token: 0x04000486 RID: 1158
		private CT_Boolean dispEqField;

		// Token: 0x04000487 RID: 1159
		private CT_TrendlineLbl trendlineLblField;

		// Token: 0x04000488 RID: 1160
		private List<CT_Extension> extLstField;
	}
}
