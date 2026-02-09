using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A1 RID: 161
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_SerAx
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x0000DE38 File Offset: 0x0000C038
		public static CT_SerAx Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SerAx ct_SerAx = new CT_SerAx();
			ct_SerAx.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "axId")
				{
					ct_SerAx.axId = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scaling")
				{
					ct_SerAx.scaling = CT_Scaling.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "delete")
				{
					ct_SerAx.delete = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "axPos")
				{
					ct_SerAx.axPos = CT_AxPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorGridlines")
				{
					ct_SerAx.majorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorGridlines")
				{
					ct_SerAx.minorGridlines = CT_ChartLines.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "title")
				{
					ct_SerAx.title = CT_Title.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_SerAx.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "majorTickMark")
				{
					ct_SerAx.majorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minorTickMark")
				{
					ct_SerAx.minorTickMark = CT_TickMark.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickLblPos")
				{
					ct_SerAx.tickLblPos = CT_TickLblPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_SerAx.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_SerAx.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossAx")
				{
					ct_SerAx.crossAx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crosses")
				{
					ct_SerAx.crosses = CT_Crosses.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "crossesAt")
				{
					ct_SerAx.crossesAt = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickLblSkip")
				{
					ct_SerAx.tickLblSkip = CT_Skip.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tickMarkSkip")
				{
					ct_SerAx.tickMarkSkip = CT_Skip.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_SerAx.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SerAx;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000E158 File Offset: 0x0000C358
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.axId != null)
			{
				this.axId.Write(sw, "axId");
			}
			if (this.scaling != null)
			{
				this.scaling.Write(sw, "scaling");
			}
			if (this.delete != null)
			{
				this.delete.Write(sw, "delete");
			}
			if (this.axPos != null)
			{
				this.axPos.Write(sw, "axPos");
			}
			if (this.majorGridlines != null)
			{
				this.majorGridlines.Write(sw, "majorGridlines");
			}
			if (this.minorGridlines != null)
			{
				this.minorGridlines.Write(sw, "minorGridlines");
			}
			if (this.title != null)
			{
				this.title.Write(sw, "title");
			}
			if (this.numFmt != null)
			{
				this.numFmt.Write(sw, "numFmt");
			}
			if (this.majorTickMark != null)
			{
				this.majorTickMark.Write(sw, "majorTickMark");
			}
			if (this.minorTickMark != null)
			{
				this.minorTickMark.Write(sw, "minorTickMark");
			}
			if (this.tickLblPos != null)
			{
				this.tickLblPos.Write(sw, "tickLblPos");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.crossAx != null)
			{
				this.crossAx.Write(sw, "crossAx");
			}
			if (this.crosses != null)
			{
				this.crosses.Write(sw, "crosses");
			}
			if (this.crossesAt != null)
			{
				this.crossesAt.Write(sw, "crossesAt");
			}
			if (this.tickLblSkip != null)
			{
				this.tickLblSkip.Write(sw, "tickLblSkip");
			}
			if (this.tickMarkSkip != null)
			{
				this.tickMarkSkip.Write(sw, "tickMarkSkip");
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
		[XmlElement(Order = 0)]
		public CT_UnsignedInt axId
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0000E3B9 File Offset: 0x0000C5B9
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0000E3C1 File Offset: 0x0000C5C1
		[XmlElement(Order = 1)]
		public CT_Scaling scaling
		{
			get
			{
				return this.scalingField;
			}
			set
			{
				this.scalingField = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000E3CA File Offset: 0x0000C5CA
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0000E3D2 File Offset: 0x0000C5D2
		[XmlElement(Order = 2)]
		public CT_Boolean delete
		{
			get
			{
				return this.deleteField;
			}
			set
			{
				this.deleteField = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000E3DB File Offset: 0x0000C5DB
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0000E3E3 File Offset: 0x0000C5E3
		[XmlElement(Order = 3)]
		public CT_AxPos axPos
		{
			get
			{
				return this.axPosField;
			}
			set
			{
				this.axPosField = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0000E3EC File Offset: 0x0000C5EC
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x0000E3F4 File Offset: 0x0000C5F4
		[XmlElement(Order = 4)]
		public CT_ChartLines majorGridlines
		{
			get
			{
				return this.majorGridlinesField;
			}
			set
			{
				this.majorGridlinesField = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0000E3FD File Offset: 0x0000C5FD
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0000E405 File Offset: 0x0000C605
		[XmlElement(Order = 5)]
		public CT_ChartLines minorGridlines
		{
			get
			{
				return this.minorGridlinesField;
			}
			set
			{
				this.minorGridlinesField = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0000E40E File Offset: 0x0000C60E
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0000E416 File Offset: 0x0000C616
		[XmlElement(Order = 6)]
		public CT_Title title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0000E41F File Offset: 0x0000C61F
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0000E427 File Offset: 0x0000C627
		[XmlElement(Order = 7)]
		public CT_NumFmt numFmt
		{
			get
			{
				return this.numFmtField;
			}
			set
			{
				this.numFmtField = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0000E430 File Offset: 0x0000C630
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0000E438 File Offset: 0x0000C638
		[XmlElement(Order = 8)]
		public CT_TickMark majorTickMark
		{
			get
			{
				return this.majorTickMarkField;
			}
			set
			{
				this.majorTickMarkField = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0000E441 File Offset: 0x0000C641
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0000E449 File Offset: 0x0000C649
		[XmlElement(Order = 9)]
		public CT_TickMark minorTickMark
		{
			get
			{
				return this.minorTickMarkField;
			}
			set
			{
				this.minorTickMarkField = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0000E452 File Offset: 0x0000C652
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0000E45A File Offset: 0x0000C65A
		[XmlElement(Order = 10)]
		public CT_TickLblPos tickLblPos
		{
			get
			{
				return this.tickLblPosField;
			}
			set
			{
				this.tickLblPosField = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0000E463 File Offset: 0x0000C663
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0000E46B File Offset: 0x0000C66B
		[XmlElement(Order = 11)]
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

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0000E474 File Offset: 0x0000C674
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0000E47C File Offset: 0x0000C67C
		[XmlElement(Order = 12)]
		public CT_TextBody txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0000E485 File Offset: 0x0000C685
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0000E48D File Offset: 0x0000C68D
		[XmlElement(Order = 13)]
		public CT_UnsignedInt crossAx
		{
			get
			{
				return this.crossAxField;
			}
			set
			{
				this.crossAxField = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0000E496 File Offset: 0x0000C696
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0000E49E File Offset: 0x0000C69E
		[XmlElement(Order = 14)]
		public CT_Crosses crosses
		{
			get
			{
				return this.crossesField;
			}
			set
			{
				this.crossesField = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0000E4A7 File Offset: 0x0000C6A7
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0000E4AF File Offset: 0x0000C6AF
		[XmlElement(Order = 15)]
		public CT_Double crossesAt
		{
			get
			{
				return this.crossesAtField;
			}
			set
			{
				this.crossesAtField = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0000E4B8 File Offset: 0x0000C6B8
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
		[XmlElement(Order = 16)]
		public CT_Skip tickLblSkip
		{
			get
			{
				return this.tickLblSkipField;
			}
			set
			{
				this.tickLblSkipField = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0000E4C9 File Offset: 0x0000C6C9
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0000E4D1 File Offset: 0x0000C6D1
		[XmlElement(Order = 17)]
		public CT_Skip tickMarkSkip
		{
			get
			{
				return this.tickMarkSkipField;
			}
			set
			{
				this.tickMarkSkipField = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0000E4DA File Offset: 0x0000C6DA
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0000E4E2 File Offset: 0x0000C6E2
		[XmlElement(Order = 18)]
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

		// Token: 0x0400037F RID: 895
		private CT_UnsignedInt axIdField;

		// Token: 0x04000380 RID: 896
		private CT_Scaling scalingField;

		// Token: 0x04000381 RID: 897
		private CT_Boolean deleteField;

		// Token: 0x04000382 RID: 898
		private CT_AxPos axPosField;

		// Token: 0x04000383 RID: 899
		private CT_ChartLines majorGridlinesField;

		// Token: 0x04000384 RID: 900
		private CT_ChartLines minorGridlinesField;

		// Token: 0x04000385 RID: 901
		private CT_Title titleField;

		// Token: 0x04000386 RID: 902
		private CT_NumFmt numFmtField;

		// Token: 0x04000387 RID: 903
		private CT_TickMark majorTickMarkField;

		// Token: 0x04000388 RID: 904
		private CT_TickMark minorTickMarkField;

		// Token: 0x04000389 RID: 905
		private CT_TickLblPos tickLblPosField;

		// Token: 0x0400038A RID: 906
		private CT_ShapeProperties spPrField;

		// Token: 0x0400038B RID: 907
		private CT_TextBody txPrField;

		// Token: 0x0400038C RID: 908
		private CT_UnsignedInt crossAxField;

		// Token: 0x0400038D RID: 909
		private CT_Skip tickLblSkipField;

		// Token: 0x0400038E RID: 910
		private CT_Skip tickMarkSkipField;

		// Token: 0x0400038F RID: 911
		private List<CT_Extension> extLstField;

		// Token: 0x04000390 RID: 912
		private CT_Crosses crossesField;

		// Token: 0x04000391 RID: 913
		private CT_Double crossesAtField;
	}
}
