using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000019 RID: 25
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_BubbleChart
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x00003E78 File Offset: 0x00002078
		public static CT_BubbleChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BubbleChart ct_BubbleChart = new CT_BubbleChart();
			ct_BubbleChart.ser = new List<CT_BubbleSer>();
			ct_BubbleChart.axId = new List<CT_UnsignedInt>();
			ct_BubbleChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "varyColors")
				{
					ct_BubbleChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_BubbleChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bubble3D")
				{
					ct_BubbleChart.bubble3D = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bubbleScale")
				{
					ct_BubbleChart.bubbleScale = CT_BubbleScale.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showNegBubbles")
				{
					ct_BubbleChart.showNegBubbles = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sizeRepresents")
				{
					ct_BubbleChart.sizeRepresents = CT_SizeRepresents.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_BubbleChart.ser.Add(CT_BubbleSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_BubbleChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_BubbleChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_BubbleChart;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004050 File Offset: 0x00002250
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.varyColors != null)
			{
				this.varyColors.Write(sw, "varyColors");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.bubble3D != null)
			{
				this.bubble3D.Write(sw, "bubble3D");
			}
			if (this.bubbleScale != null)
			{
				this.bubbleScale.Write(sw, "bubbleScale");
			}
			if (this.showNegBubbles != null)
			{
				this.showNegBubbles.Write(sw, "showNegBubbles");
			}
			if (this.sizeRepresents != null)
			{
				this.sizeRepresents.Write(sw, "sizeRepresents");
			}
			if (this.ser != null)
			{
				foreach (CT_BubbleSer ct_BubbleSer in this.ser)
				{
					ct_BubbleSer.Write(sw, "ser");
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004214 File Offset: 0x00002414
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000421C File Offset: 0x0000241C
		[XmlElement(Order = 0)]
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004225 File Offset: 0x00002425
		// (set) Token: 0x060000EB RID: 235 RVA: 0x0000422D File Offset: 0x0000242D
		[XmlElement("ser", Order = 1)]
		public List<CT_BubbleSer> ser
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00004236 File Offset: 0x00002436
		// (set) Token: 0x060000ED RID: 237 RVA: 0x0000423E File Offset: 0x0000243E
		[XmlElement(Order = 2)]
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004247 File Offset: 0x00002447
		// (set) Token: 0x060000EF RID: 239 RVA: 0x0000424F File Offset: 0x0000244F
		[XmlElement(Order = 3)]
		public CT_Boolean bubble3D
		{
			get
			{
				return this.bubble3DField;
			}
			set
			{
				this.bubble3DField = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00004258 File Offset: 0x00002458
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00004260 File Offset: 0x00002460
		[XmlElement(Order = 4)]
		public CT_BubbleScale bubbleScale
		{
			get
			{
				return this.bubbleScaleField;
			}
			set
			{
				this.bubbleScaleField = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00004269 File Offset: 0x00002469
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00004271 File Offset: 0x00002471
		[XmlElement(Order = 5)]
		public CT_Boolean showNegBubbles
		{
			get
			{
				return this.showNegBubblesField;
			}
			set
			{
				this.showNegBubblesField = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000427A File Offset: 0x0000247A
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00004282 File Offset: 0x00002482
		[XmlElement(Order = 6)]
		public CT_SizeRepresents sizeRepresents
		{
			get
			{
				return this.sizeRepresentsField;
			}
			set
			{
				this.sizeRepresentsField = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000428B File Offset: 0x0000248B
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00004293 File Offset: 0x00002493
		[XmlElement("axId", Order = 7)]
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000429C File Offset: 0x0000249C
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x000042A4 File Offset: 0x000024A4
		[XmlElement(Order = 8)]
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

		// Token: 0x04000062 RID: 98
		private CT_Boolean varyColorsField;

		// Token: 0x04000063 RID: 99
		private List<CT_BubbleSer> serField;

		// Token: 0x04000064 RID: 100
		private CT_DLbls dLblsField;

		// Token: 0x04000065 RID: 101
		private CT_Boolean bubble3DField;

		// Token: 0x04000066 RID: 102
		private CT_BubbleScale bubbleScaleField;

		// Token: 0x04000067 RID: 103
		private CT_Boolean showNegBubblesField;

		// Token: 0x04000068 RID: 104
		private CT_SizeRepresents sizeRepresentsField;

		// Token: 0x04000069 RID: 105
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x0400006A RID: 106
		private List<CT_Extension> extLstField;
	}
}
