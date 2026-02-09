using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200003A RID: 58
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_LineChart
	{
		// Token: 0x0600029A RID: 666 RVA: 0x00009388 File Offset: 0x00007588
		public static CT_LineChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LineChart ct_LineChart = new CT_LineChart();
			ct_LineChart.ser = new List<CT_LineSer>();
			ct_LineChart.axId = new List<CT_UnsignedInt>();
			ct_LineChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "grouping")
				{
					ct_LineChart.grouping = CT_Grouping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "varyColors")
				{
					ct_LineChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_LineChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dropLines")
				{
					ct_LineChart.dropLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hiLowLines")
				{
					ct_LineChart.hiLowLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "upDownBars")
				{
					ct_LineChart.upDownBars = CT_UpDownBars.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "marker")
				{
					ct_LineChart.marker = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smooth")
				{
					ct_LineChart.smooth = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_LineChart.ser.Add(CT_LineSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_LineChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_LineChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_LineChart;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000095A8 File Offset: 0x000077A8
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
			if (this.ser != null)
			{
				foreach (CT_LineSer ct_LineSer in this.ser)
				{
					ct_LineSer.Write(sw, "ser");
				}
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.dropLines != null)
			{
				this.dropLines.Write(sw, "dropLines");
			}
			if (this.hiLowLines != null)
			{
				this.hiLowLines.Write(sw, "hiLowLines");
			}
			if (this.upDownBars != null)
			{
				this.upDownBars.Write(sw, "upDownBars");
			}
			if (this.marker != null)
			{
				this.marker.Write(sw, "marker");
			}
			if (this.smooth != null)
			{
				this.smooth.Write(sw, "smooth");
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

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000097A0 File Offset: 0x000079A0
		// (set) Token: 0x0600029D RID: 669 RVA: 0x000097A8 File Offset: 0x000079A8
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600029E RID: 670 RVA: 0x000097B1 File Offset: 0x000079B1
		// (set) Token: 0x0600029F RID: 671 RVA: 0x000097B9 File Offset: 0x000079B9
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

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000097C2 File Offset: 0x000079C2
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x000097CA File Offset: 0x000079CA
		[XmlElement("ser", Order = 2)]
		public List<CT_LineSer> ser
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

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000097D3 File Offset: 0x000079D3
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x000097DB File Offset: 0x000079DB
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

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000097E4 File Offset: 0x000079E4
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x000097EC File Offset: 0x000079EC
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x000097F5 File Offset: 0x000079F5
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x000097FD File Offset: 0x000079FD
		[XmlElement(Order = 5)]
		public CT_ChartLines hiLowLines
		{
			get
			{
				return this.hiLowLinesField;
			}
			set
			{
				this.hiLowLinesField = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00009806 File Offset: 0x00007A06
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000980E File Offset: 0x00007A0E
		[XmlElement(Order = 6)]
		public CT_UpDownBars upDownBars
		{
			get
			{
				return this.upDownBarsField;
			}
			set
			{
				this.upDownBarsField = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00009817 File Offset: 0x00007A17
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000981F File Offset: 0x00007A1F
		[XmlElement(Order = 7)]
		public CT_Boolean marker
		{
			get
			{
				return this.markerField;
			}
			set
			{
				this.markerField = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00009828 File Offset: 0x00007A28
		// (set) Token: 0x060002AD RID: 685 RVA: 0x00009830 File Offset: 0x00007A30
		[XmlElement(Order = 8)]
		public CT_Boolean smooth
		{
			get
			{
				return this.smoothField;
			}
			set
			{
				this.smoothField = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00009839 File Offset: 0x00007A39
		// (set) Token: 0x060002AF RID: 687 RVA: 0x00009841 File Offset: 0x00007A41
		[XmlElement("axId", Order = 9)]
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000984A File Offset: 0x00007A4A
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00009852 File Offset: 0x00007A52
		[XmlElement(Order = 10)]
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

		// Token: 0x060002B2 RID: 690 RVA: 0x0000985B File Offset: 0x00007A5B
		public CT_Grouping AddNewGrouping()
		{
			this.groupingField = new CT_Grouping();
			return this.groupingField;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00009870 File Offset: 0x00007A70
		public CT_LineSer AddNewSer()
		{
			CT_LineSer ct_LineSer = new CT_LineSer();
			if (this.serField == null)
			{
				this.serField = new List<CT_LineSer>();
			}
			this.serField.Add(ct_LineSer);
			return ct_LineSer;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000098A3 File Offset: 0x00007AA3
		public CT_Boolean AddNewVaryColors()
		{
			this.varyColorsField = new CT_Boolean();
			return this.varyColorsField;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000098B8 File Offset: 0x00007AB8
		public CT_UnsignedInt AddNewAxId()
		{
			CT_UnsignedInt ct_UnsignedInt = new CT_UnsignedInt();
			if (this.axIdField == null)
			{
				this.axIdField = new List<CT_UnsignedInt>();
			}
			this.axIdField.Add(ct_UnsignedInt);
			return ct_UnsignedInt;
		}

		// Token: 0x04000122 RID: 290
		private CT_Grouping groupingField;

		// Token: 0x04000123 RID: 291
		private CT_Boolean varyColorsField;

		// Token: 0x04000124 RID: 292
		private List<CT_LineSer> serField;

		// Token: 0x04000125 RID: 293
		private CT_DLbls dLblsField;

		// Token: 0x04000126 RID: 294
		private CT_ChartLines dropLinesField;

		// Token: 0x04000127 RID: 295
		private CT_ChartLines hiLowLinesField;

		// Token: 0x04000128 RID: 296
		private CT_UpDownBars upDownBarsField;

		// Token: 0x04000129 RID: 297
		private CT_Boolean markerField;

		// Token: 0x0400012A RID: 298
		private CT_Boolean smoothField;

		// Token: 0x0400012B RID: 299
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x0400012C RID: 300
		private List<CT_Extension> extLstField;
	}
}
