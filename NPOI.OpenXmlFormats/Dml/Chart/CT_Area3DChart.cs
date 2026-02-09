using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000012 RID: 18
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Area3DChart
	{
		// Token: 0x0600007E RID: 126 RVA: 0x000029EC File Offset: 0x00000BEC
		public static CT_Area3DChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Area3DChart ct_Area3DChart = new CT_Area3DChart();
			ct_Area3DChart.ser = new List<CT_AreaSer>();
			ct_Area3DChart.axId = new List<CT_UnsignedInt>();
			ct_Area3DChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "grouping")
				{
					ct_Area3DChart.grouping = CT_Grouping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_Area3DChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_Area3DChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dropLines")
				{
					ct_Area3DChart.dropLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gapDepth")
				{
					ct_Area3DChart.gapDepth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_Area3DChart.ser.Add(CT_AreaSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_Area3DChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Area3DChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Area3DChart;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002BA0 File Offset: 0x00000DA0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.grouping != null)
			{
				this.grouping.Write(sw, "grouping");
			}
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.dropLines != null)
			{
				this.dropLines.Write(sw, "dropLines");
			}
			if (this.gapDepth != null)
			{
				this.gapDepth.Write(sw, "gapDepth");
			}
			if (this.ser != null)
			{
				foreach (CT_AreaSer ct_AreaSer in this.ser)
				{
					ct_AreaSer.Write(sw, "ser");
				}
			}
			if (this.axId != null)
			{
				foreach (CT_UnsignedInt ct_UnsignedInt in this.axId)
				{
					ct_UnsignedInt.Write(sw, "axId");
				}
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002D4C File Offset: 0x00000F4C
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002D54 File Offset: 0x00000F54
		[XmlElement(Order = 0)]
		public CT_Grouping grouping
		{
			get
			{
				return this.groupingField;
			}
			set
			{
				this.groupingField = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002D5D File Offset: 0x00000F5D
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002D65 File Offset: 0x00000F65
		[XmlElement(Order = 1)]
		public CT_Boolean varyColors
		{
			get
			{
				return this.varyColorsField;
			}
			set
			{
				this.varyColorsField = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002D6E File Offset: 0x00000F6E
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002D76 File Offset: 0x00000F76
		[XmlElement("ser", Order = 2)]
		public List<CT_AreaSer> ser
		{
			get
			{
				return this.serField;
			}
			set
			{
				this.serField = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002D7F File Offset: 0x00000F7F
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002D87 File Offset: 0x00000F87
		[XmlElement(Order = 3)]
		public CT_DLbls dLbls
		{
			get
			{
				return this.dLblsField;
			}
			set
			{
				this.dLblsField = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002D90 File Offset: 0x00000F90
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002D98 File Offset: 0x00000F98
		[XmlElement(Order = 4)]
		public CT_ChartLines dropLines
		{
			get
			{
				return this.dropLinesField;
			}
			set
			{
				this.dropLinesField = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002DA1 File Offset: 0x00000FA1
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002DA9 File Offset: 0x00000FA9
		[XmlElement(Order = 5)]
		public CT_GapAmount gapDepth
		{
			get
			{
				return this.gapDepthField;
			}
			set
			{
				this.gapDepthField = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002DB2 File Offset: 0x00000FB2
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002DBA File Offset: 0x00000FBA
		[XmlElement("axId", Order = 6)]
		public List<CT_UnsignedInt> axId
		{
			get
			{
				return this.axIdField;
			}
			set
			{
				this.axIdField = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002DC3 File Offset: 0x00000FC3
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002DCB File Offset: 0x00000FCB
		[XmlElement(Order = 7)]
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

		// Token: 0x04000034 RID: 52
		private CT_Grouping groupingField;

		// Token: 0x04000035 RID: 53
		private CT_Boolean varyColorsField;

		// Token: 0x04000036 RID: 54
		private List<CT_AreaSer> serField;

		// Token: 0x04000037 RID: 55
		private CT_DLbls dLblsField;

		// Token: 0x04000038 RID: 56
		private CT_ChartLines dropLinesField;

		// Token: 0x04000039 RID: 57
		private CT_GapAmount gapDepthField;

		// Token: 0x0400003A RID: 58
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x0400003B RID: 59
		private List<CT_Extension> extLstField;
	}
}
