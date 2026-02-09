using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000014 RID: 20
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_AreaChart
	{
		// Token: 0x060000AC RID: 172 RVA: 0x0000334C File Offset: 0x0000154C
		public static CT_AreaChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AreaChart ct_AreaChart = new CT_AreaChart();
			ct_AreaChart.ser = new List<CT_AreaSer>();
			ct_AreaChart.axId = new List<CT_UnsignedInt>();
			ct_AreaChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "grouping")
				{
					ct_AreaChart.grouping = CT_Grouping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_AreaChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_AreaChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dropLines")
				{
					ct_AreaChart.dropLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_AreaChart.ser.Add(CT_AreaSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_AreaChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_AreaChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_AreaChart;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000034DC File Offset: 0x000016DC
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
			if (this.dropLines != null)
			{
				this.dropLines.Write(sw, "dropLines");
			}
			if (this.ser != null)
			{
				foreach (CT_AreaSer ct_AreaSer in this.ser)
				{
					ct_AreaSer.Write(sw, "ser");
				}
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00003670 File Offset: 0x00001870
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00003678 File Offset: 0x00001878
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00003681 File Offset: 0x00001881
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00003689 File Offset: 0x00001889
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003692 File Offset: 0x00001892
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x0000369A File Offset: 0x0000189A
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000036A3 File Offset: 0x000018A3
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x000036AB File Offset: 0x000018AB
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000036B4 File Offset: 0x000018B4
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000036BC File Offset: 0x000018BC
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000036C5 File Offset: 0x000018C5
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000036CD File Offset: 0x000018CD
		[XmlElement("axId", Order = 5)]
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000036D6 File Offset: 0x000018D6
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000036DE File Offset: 0x000018DE
		[XmlElement(Order = 6)]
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

		// Token: 0x04000048 RID: 72
		private CT_Grouping groupingField;

		// Token: 0x04000049 RID: 73
		private CT_Boolean varyColorsField;

		// Token: 0x0400004A RID: 74
		private List<CT_AreaSer> serField;

		// Token: 0x0400004B RID: 75
		private CT_DLbls dLblsField;

		// Token: 0x0400004C RID: 76
		private CT_ChartLines dropLinesField;

		// Token: 0x0400004D RID: 77
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x0400004E RID: 78
		private List<CT_Extension> extLstField;
	}
}
