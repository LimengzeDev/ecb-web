using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000026 RID: 38
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PieChart
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00005EC0 File Offset: 0x000040C0
		public static CT_PieChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PieChart ct_PieChart = new CT_PieChart();
			ct_PieChart.ser = new List<CT_PieSer>();
			ct_PieChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "varyColors")
				{
					ct_PieChart.varyColors = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_PieChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "firstSliceAng")
				{
					ct_PieChart.firstSliceAng = CT_FirstSliceAng.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_PieChart.ser.Add(CT_PieSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PieChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PieChart;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00005FEC File Offset: 0x000041EC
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00006114 File Offset: 0x00004314
		// (set) Token: 0x0600018B RID: 395 RVA: 0x0000611C File Offset: 0x0000431C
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

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00006125 File Offset: 0x00004325
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000612D File Offset: 0x0000432D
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00006136 File Offset: 0x00004336
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000613E File Offset: 0x0000433E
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00006147 File Offset: 0x00004347
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000614F File Offset: 0x0000434F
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00006158 File Offset: 0x00004358
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00006160 File Offset: 0x00004360
		[XmlElement(Order = 4)]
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

		// Token: 0x040000B0 RID: 176
		private CT_Boolean varyColorsField;

		// Token: 0x040000B1 RID: 177
		private List<CT_PieSer> serField;

		// Token: 0x040000B2 RID: 178
		private CT_DLbls dLblsField;

		// Token: 0x040000B3 RID: 179
		private CT_FirstSliceAng firstSliceAngField;

		// Token: 0x040000B4 RID: 180
		private List<CT_Extension> extLstField;
	}
}
