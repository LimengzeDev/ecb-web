using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200009A RID: 154
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_ManualLayout
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x0000D37C File Offset: 0x0000B57C
		public static CT_ManualLayout Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ManualLayout ct_ManualLayout = new CT_ManualLayout();
			ct_ManualLayout.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "layoutTarget")
				{
					ct_ManualLayout.layoutTarget = CT_LayoutTarget.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "xMode")
				{
					ct_ManualLayout.xMode = CT_LayoutMode.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "yMode")
				{
					ct_ManualLayout.yMode = CT_LayoutMode.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wMode")
				{
					ct_ManualLayout.wMode = CT_LayoutMode.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hMode")
				{
					ct_ManualLayout.hMode = CT_LayoutMode.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_ManualLayout.x = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "y")
				{
					ct_ManualLayout.y = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "w")
				{
					ct_ManualLayout.w = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "h")
				{
					ct_ManualLayout.h = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ManualLayout.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ManualLayout;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0000D558 File Offset: 0x0000B758
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.layoutTarget != null)
			{
				this.layoutTarget.Write(sw, "layoutTarget");
			}
			if (this.xMode != null)
			{
				this.xMode.Write(sw, "xMode");
			}
			if (this.yMode != null)
			{
				this.yMode.Write(sw, "yMode");
			}
			if (this.wMode != null)
			{
				this.wMode.Write(sw, "wMode");
			}
			if (this.hMode != null)
			{
				this.hMode.Write(sw, "hMode");
			}
			if (this.x != null)
			{
				this.x.Write(sw, "x");
			}
			if (this.y != null)
			{
				this.y.Write(sw, "y");
			}
			if (this.w != null)
			{
				this.w.Write(sw, "w");
			}
			if (this.h != null)
			{
				this.h.Write(sw, "h");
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

		// Token: 0x060005C1 RID: 1473 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
		public bool IsSetLayoutTarget()
		{
			return this.layoutTargetField != null;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0000D6DE File Offset: 0x0000B8DE
		public CT_LayoutTarget AddNewLayoutTarget()
		{
			this.layoutTargetField = new CT_LayoutTarget();
			return this.layoutTargetField;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0000D6F1 File Offset: 0x0000B8F1
		public bool IsSetY()
		{
			return this.yField != null;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0000D6FF File Offset: 0x0000B8FF
		public bool IsSetX()
		{
			return this.xField != null;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0000D70D File Offset: 0x0000B90D
		public bool IsSetW()
		{
			return this.wField != null;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0000D71B File Offset: 0x0000B91B
		public bool IsSetH()
		{
			return this.hField != null;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0000D729 File Offset: 0x0000B929
		public bool IsSetXMode()
		{
			return this.xModeField != null;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0000D737 File Offset: 0x0000B937
		public CT_LayoutMode AddNewXMode()
		{
			this.xModeField = new CT_LayoutMode();
			return this.xModeField;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0000D74A File Offset: 0x0000B94A
		public bool IsSetYMode()
		{
			return this.yModeField != null;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0000D758 File Offset: 0x0000B958
		public CT_LayoutMode AddNewYMode()
		{
			this.yModeField = new CT_LayoutMode();
			return this.yModeField;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0000D76B File Offset: 0x0000B96B
		public bool IsSetWMode()
		{
			return this.wModeField != null;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0000D779 File Offset: 0x0000B979
		public bool IsSetHMode()
		{
			return this.hModeField != null;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0000D787 File Offset: 0x0000B987
		public CT_LayoutMode AddNewHMode()
		{
			if (this.hModeField == null)
			{
				this.hModeField = new CT_LayoutMode();
			}
			return this.hModeField;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0000D7A2 File Offset: 0x0000B9A2
		public CT_LayoutMode AddNewWMode()
		{
			if (this.wModeField == null)
			{
				this.wModeField = new CT_LayoutMode();
			}
			return this.wModeField;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0000D7BD File Offset: 0x0000B9BD
		public CT_Double AddNewW()
		{
			if (this.wField == null)
			{
				this.wField = new CT_Double();
			}
			return this.wField;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
		public CT_Double AddNewH()
		{
			if (this.hField == null)
			{
				this.hField = new CT_Double();
			}
			return this.hField;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0000D7F3 File Offset: 0x0000B9F3
		public CT_Double AddNewY()
		{
			if (this.yField == null)
			{
				this.yField = new CT_Double();
			}
			return this.yField;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0000D80E File Offset: 0x0000BA0E
		public CT_Double AddNewX()
		{
			if (this.xField == null)
			{
				this.xField = new CT_Double();
			}
			return this.xField;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000D829 File Offset: 0x0000BA29
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0000D831 File Offset: 0x0000BA31
		[XmlElement(Order = 0)]
		public CT_LayoutTarget layoutTarget
		{
			get
			{
				return this.layoutTargetField;
			}
			set
			{
				this.layoutTargetField = value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0000D83A File Offset: 0x0000BA3A
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0000D842 File Offset: 0x0000BA42
		[XmlElement(Order = 1)]
		public CT_LayoutMode xMode
		{
			get
			{
				return this.xModeField;
			}
			set
			{
				this.xModeField = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0000D84B File Offset: 0x0000BA4B
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0000D853 File Offset: 0x0000BA53
		[XmlElement(Order = 2)]
		public CT_LayoutMode yMode
		{
			get
			{
				return this.yModeField;
			}
			set
			{
				this.yModeField = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0000D85C File Offset: 0x0000BA5C
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0000D864 File Offset: 0x0000BA64
		[XmlElement(Order = 3)]
		public CT_LayoutMode wMode
		{
			get
			{
				return this.wModeField;
			}
			set
			{
				this.wModeField = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0000D86D File Offset: 0x0000BA6D
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x0000D875 File Offset: 0x0000BA75
		[XmlElement(Order = 4)]
		public CT_LayoutMode hMode
		{
			get
			{
				return this.hModeField;
			}
			set
			{
				this.hModeField = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0000D87E File Offset: 0x0000BA7E
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x0000D886 File Offset: 0x0000BA86
		[XmlElement(Order = 5)]
		public CT_Double x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0000D88F File Offset: 0x0000BA8F
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0000D897 File Offset: 0x0000BA97
		[XmlElement(Order = 6)]
		public CT_Double y
		{
			get
			{
				return this.yField;
			}
			set
			{
				this.yField = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
		[XmlElement(Order = 7)]
		public CT_Double w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0000D8B1 File Offset: 0x0000BAB1
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0000D8B9 File Offset: 0x0000BAB9
		[XmlElement(Order = 8)]
		public CT_Double h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0000D8C2 File Offset: 0x0000BAC2
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x0000D8CA File Offset: 0x0000BACA
		[XmlElement(Order = 9)]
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

		// Token: 0x04000365 RID: 869
		private CT_LayoutTarget layoutTargetField;

		// Token: 0x04000366 RID: 870
		private CT_LayoutMode xModeField;

		// Token: 0x04000367 RID: 871
		private CT_LayoutMode yModeField;

		// Token: 0x04000368 RID: 872
		private CT_LayoutMode wModeField;

		// Token: 0x04000369 RID: 873
		private CT_LayoutMode hModeField;

		// Token: 0x0400036A RID: 874
		private CT_Double xField;

		// Token: 0x0400036B RID: 875
		private CT_Double yField;

		// Token: 0x0400036C RID: 876
		private CT_Double wField;

		// Token: 0x0400036D RID: 877
		private CT_Double hField;

		// Token: 0x0400036E RID: 878
		private List<CT_Extension> extLstField;
	}
}
