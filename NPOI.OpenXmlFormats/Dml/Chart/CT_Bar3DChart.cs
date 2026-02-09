using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000020 RID: 32
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Bar3DChart
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00004EF0 File Offset: 0x000030F0
		public CT_Bar3DChart()
		{
			this.extLstField = new List<CT_Extension>();
			this.axIdField = new List<CT_UnsignedInt>();
			this.shapeField = new CT_Shape();
			this.gapDepthField = new CT_GapAmount();
			this.gapWidthField = new CT_GapAmount();
			this.dLblsField = new CT_DLbls();
			this.serField = new List<CT_BarSer>();
			this.varyColorsField = new CT_Boolean();
			this.groupingField = new CT_BarGrouping();
			this.barDirField = new CT_BarDir();
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004F71 File Offset: 0x00003171
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00004F79 File Offset: 0x00003179
		[XmlElement(Order = 0)]
		public CT_BarDir barDir
		{
			get
			{
				return this.barDirField;
			}
			set
			{
				this.barDirField = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004F82 File Offset: 0x00003182
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00004F8A File Offset: 0x0000318A
		[XmlElement(Order = 1)]
		public CT_BarGrouping grouping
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004F93 File Offset: 0x00003193
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00004F9B File Offset: 0x0000319B
		[XmlElement(Order = 2)]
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

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00004FA4 File Offset: 0x000031A4
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00004FAC File Offset: 0x000031AC
		[XmlElement("ser", Order = 3)]
		public List<CT_BarSer> ser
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00004FB5 File Offset: 0x000031B5
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00004FBD File Offset: 0x000031BD
		[XmlElement(Order = 4)]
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00004FC6 File Offset: 0x000031C6
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00004FCE File Offset: 0x000031CE
		[XmlElement(Order = 5)]
		public CT_GapAmount gapWidth
		{
			get
			{
				return this.gapWidthField;
			}
			set
			{
				this.gapWidthField = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00004FD7 File Offset: 0x000031D7
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00004FDF File Offset: 0x000031DF
		[XmlElement(Order = 6)]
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

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00004FE8 File Offset: 0x000031E8
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00004FF0 File Offset: 0x000031F0
		[XmlElement(Order = 7)]
		public CT_Shape shape
		{
			get
			{
				return this.shapeField;
			}
			set
			{
				this.shapeField = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00004FF9 File Offset: 0x000031F9
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00005001 File Offset: 0x00003201
		[XmlElement("axId", Order = 8)]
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000500A File Offset: 0x0000320A
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00005012 File Offset: 0x00003212
		[XmlArray(Order = 9)]
		[XmlArrayItem("ext", IsNullable = false)]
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

		// Token: 0x0600014F RID: 335 RVA: 0x0000501C File Offset: 0x0000321C
		public static CT_Bar3DChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Bar3DChart ct_Bar3DChart = new CT_Bar3DChart();
			ct_Bar3DChart.ser = new List<CT_BarSer>();
			ct_Bar3DChart.axId = new List<CT_UnsignedInt>();
			ct_Bar3DChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "barDir")
				{
					ct_Bar3DChart.barDir = CT_BarDir.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grouping")
				{
					ct_Bar3DChart.grouping = CT_BarGrouping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_Bar3DChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_Bar3DChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gapWidth")
				{
					ct_Bar3DChart.gapWidth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gapDepth")
				{
					ct_Bar3DChart.gapDepth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shape")
				{
					ct_Bar3DChart.shape = CT_Shape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_Bar3DChart.ser.Add(CT_BarSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_Bar3DChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Bar3DChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Bar3DChart;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005218 File Offset: 0x00003418
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.barDir != null)
			{
				this.barDir.Write(sw, "barDir");
			}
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
			if (this.gapWidth != null)
			{
				this.gapWidth.Write(sw, "gapWidth");
			}
			if (this.gapDepth != null)
			{
				this.gapDepth.Write(sw, "gapDepth");
			}
			if (this.shape != null)
			{
				this.shape.Write(sw, "shape");
			}
			if (this.ser != null)
			{
				foreach (CT_BarSer ct_BarSer in this.ser)
				{
					ct_BarSer.Write(sw, "ser");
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

		// Token: 0x0400008D RID: 141
		private CT_BarDir barDirField;

		// Token: 0x0400008E RID: 142
		private CT_BarGrouping groupingField;

		// Token: 0x0400008F RID: 143
		private CT_Boolean varyColorsField;

		// Token: 0x04000090 RID: 144
		private List<CT_BarSer> serField;

		// Token: 0x04000091 RID: 145
		private CT_DLbls dLblsField;

		// Token: 0x04000092 RID: 146
		private CT_GapAmount gapWidthField;

		// Token: 0x04000093 RID: 147
		private CT_GapAmount gapDepthField;

		// Token: 0x04000094 RID: 148
		private CT_Shape shapeField;

		// Token: 0x04000095 RID: 149
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x04000096 RID: 150
		private List<CT_Extension> extLstField;
	}
}
