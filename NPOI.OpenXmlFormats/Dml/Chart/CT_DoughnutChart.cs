using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200002A RID: 42
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_DoughnutChart
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x00006708 File Offset: 0x00004908
		public static CT_DoughnutChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DoughnutChart ct_DoughnutChart = new CT_DoughnutChart();
			ct_DoughnutChart.ser = new List<CT_PieSer>();
			ct_DoughnutChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "varyColors")
				{
					ct_DoughnutChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_DoughnutChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "firstSliceAng")
				{
					ct_DoughnutChart.firstSliceAng = CT_FirstSliceAng.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "holeSize")
				{
					ct_DoughnutChart.holeSize = CT_HoleSize.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_DoughnutChart.ser.Add(CT_PieSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DoughnutChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DoughnutChart;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00006858 File Offset: 0x00004A58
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
			if (this.firstSliceAng != null)
			{
				this.firstSliceAng.Write(sw, "firstSliceAng");
			}
			if (this.holeSize != null)
			{
				this.holeSize.Write(sw, "holeSize");
			}
			if (this.ser != null)
			{
				foreach (CT_PieSer ct_PieSer in this.ser)
				{
					ct_PieSer.Write(sw, "ser");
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

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00006998 File Offset: 0x00004B98
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x000069A0 File Offset: 0x00004BA0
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

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000069A9 File Offset: 0x00004BA9
		// (set) Token: 0x060001BB RID: 443 RVA: 0x000069B1 File Offset: 0x00004BB1
		[XmlElement("ser", Order = 1)]
		public List<CT_PieSer> ser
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001BC RID: 444 RVA: 0x000069BA File Offset: 0x00004BBA
		// (set) Token: 0x060001BD RID: 445 RVA: 0x000069C2 File Offset: 0x00004BC2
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001BE RID: 446 RVA: 0x000069CB File Offset: 0x00004BCB
		// (set) Token: 0x060001BF RID: 447 RVA: 0x000069D3 File Offset: 0x00004BD3
		[XmlElement(Order = 3)]
		public CT_FirstSliceAng firstSliceAng
		{
			get
			{
				return this.firstSliceAngField;
			}
			set
			{
				this.firstSliceAngField = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x000069DC File Offset: 0x00004BDC
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x000069E4 File Offset: 0x00004BE4
		[XmlElement(Order = 4)]
		public CT_HoleSize holeSize
		{
			get
			{
				return this.holeSizeField;
			}
			set
			{
				this.holeSizeField = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000069ED File Offset: 0x00004BED
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x000069F5 File Offset: 0x00004BF5
		[XmlArray(Order = 5)]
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

		// Token: 0x040000C1 RID: 193
		private CT_Boolean varyColorsField;

		// Token: 0x040000C2 RID: 194
		private List<CT_PieSer> serField;

		// Token: 0x040000C3 RID: 195
		private CT_DLbls dLblsField;

		// Token: 0x040000C4 RID: 196
		private CT_FirstSliceAng firstSliceAngField;

		// Token: 0x040000C5 RID: 197
		private CT_HoleSize holeSizeField;

		// Token: 0x040000C6 RID: 198
		private List<CT_Extension> extLstField;
	}
}
