using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000039 RID: 57
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_StockChart
	{
		// Token: 0x06000289 RID: 649 RVA: 0x00008FE4 File Offset: 0x000071E4
		public static CT_StockChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StockChart ct_StockChart = new CT_StockChart();
			ct_StockChart.ser = new List<CT_LineSer>();
			ct_StockChart.axId = new List<CT_UnsignedInt>();
			ct_StockChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dLbls")
				{
					ct_StockChart.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dropLines")
				{
					ct_StockChart.dropLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hiLowLines")
				{
					ct_StockChart.hiLowLines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "upDownBars")
				{
					ct_StockChart.upDownBars = CT_UpDownBars.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_StockChart.ser.Add(CT_LineSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_StockChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_StockChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_StockChart;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00009174 File Offset: 0x00007374
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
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
			if (this.ser != null)
			{
				foreach (CT_LineSer ct_LineSer in this.ser)
				{
					ct_LineSer.Write(sw, "ser");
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00009308 File Offset: 0x00007508
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00009310 File Offset: 0x00007510
		[XmlElement("ser", Order = 0)]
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00009319 File Offset: 0x00007519
		// (set) Token: 0x0600028E RID: 654 RVA: 0x00009321 File Offset: 0x00007521
		[XmlElement(Order = 1)]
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000932A File Offset: 0x0000752A
		// (set) Token: 0x06000290 RID: 656 RVA: 0x00009332 File Offset: 0x00007532
		[XmlElement(Order = 2)]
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

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000933B File Offset: 0x0000753B
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00009343 File Offset: 0x00007543
		[XmlElement(Order = 3)]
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000934C File Offset: 0x0000754C
		// (set) Token: 0x06000294 RID: 660 RVA: 0x00009354 File Offset: 0x00007554
		[XmlElement(Order = 4)]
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000935D File Offset: 0x0000755D
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00009365 File Offset: 0x00007565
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000936E File Offset: 0x0000756E
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00009376 File Offset: 0x00007576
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

		// Token: 0x0400011B RID: 283
		private List<CT_LineSer> serField;

		// Token: 0x0400011C RID: 284
		private CT_DLbls dLblsField;

		// Token: 0x0400011D RID: 285
		private CT_ChartLines dropLinesField;

		// Token: 0x0400011E RID: 286
		private CT_ChartLines hiLowLinesField;

		// Token: 0x0400011F RID: 287
		private CT_UpDownBars upDownBarsField;

		// Token: 0x04000120 RID: 288
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x04000121 RID: 289
		private List<CT_Extension> extLstField;
	}
}
