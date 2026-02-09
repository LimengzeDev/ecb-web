using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000098 RID: 152
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Legend
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x0000CDFC File Offset: 0x0000AFFC
		public static CT_Legend Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Legend ct_Legend = new CT_Legend();
			ct_Legend.legendEntry = new List<CT_LegendEntry>();
			ct_Legend.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "legendPos")
				{
					ct_Legend.legendPos = CT_LegendPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "layout")
				{
					ct_Legend.layout = CT_Layout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "overlay")
				{
					ct_Legend.overlay = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Legend.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_Legend.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legendEntry")
				{
					ct_Legend.legendEntry.Add(CT_LegendEntry.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Legend.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Legend;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0000CF7C File Offset: 0x0000B17C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.legendPos != null)
			{
				this.legendPos.Write(sw, "legendPos");
			}
			if (this.layout != null)
			{
				this.layout.Write(sw, "layout");
			}
			if (this.overlay != null)
			{
				this.overlay.Write(sw, "overlay");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.legendEntry != null)
			{
				foreach (CT_LegendEntry ct_LegendEntry in this.legendEntry)
				{
					ct_LegendEntry.Write(sw, "legendEntry");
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

		// Token: 0x0600059D RID: 1437 RVA: 0x0000D0D8 File Offset: 0x0000B2D8
		public CT_Layout AddNewLayout()
		{
			this.layoutField = new CT_Layout();
			return this.layoutField;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0000D0EB File Offset: 0x0000B2EB
		public bool IsSetLegendPos()
		{
			return this.legendPosSpecifiedField;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0000D0F3 File Offset: 0x0000B2F3
		public CT_LegendPos AddNewLegendPos()
		{
			if (this.legendPosField == null)
			{
				this.legendPosField = new CT_LegendPos();
			}
			return this.legendPosField;
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0000D10E File Offset: 0x0000B30E
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0000D116 File Offset: 0x0000B316
		[XmlIgnore]
		public bool legendPosSpecified
		{
			get
			{
				return this.legendPosSpecifiedField;
			}
			set
			{
				this.legendPosSpecifiedField = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000D11F File Offset: 0x0000B31F
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0000D127 File Offset: 0x0000B327
		[XmlElement(Order = 0)]
		public CT_LegendPos legendPos
		{
			get
			{
				return this.legendPosField;
			}
			set
			{
				this.legendPosField = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000D130 File Offset: 0x0000B330
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0000D138 File Offset: 0x0000B338
		[XmlElement("legendEntry", Order = 1)]
		public List<CT_LegendEntry> legendEntry
		{
			get
			{
				return this.legendEntryField;
			}
			set
			{
				this.legendEntryField = value;
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0000D141 File Offset: 0x0000B341
		public bool IsSetLayout()
		{
			return this.layoutSpecifiedField;
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0000D149 File Offset: 0x0000B349
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0000D151 File Offset: 0x0000B351
		[XmlIgnore]
		public bool layoutSpecified
		{
			get
			{
				return this.layoutSpecifiedField;
			}
			set
			{
				this.layoutSpecifiedField = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0000D15A File Offset: 0x0000B35A
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0000D162 File Offset: 0x0000B362
		[XmlElement(Order = 2)]
		public CT_Layout layout
		{
			get
			{
				return this.layoutField;
			}
			set
			{
				this.layoutField = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0000D16B File Offset: 0x0000B36B
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0000D173 File Offset: 0x0000B373
		[XmlElement(Order = 3)]
		public CT_Boolean overlay
		{
			get
			{
				return this.overlayField;
			}
			set
			{
				this.overlayField = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0000D17C File Offset: 0x0000B37C
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0000D184 File Offset: 0x0000B384
		[XmlElement(Order = 4)]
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

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0000D18D File Offset: 0x0000B38D
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0000D195 File Offset: 0x0000B395
		[XmlElement(Order = 5)]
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

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0000D19E File Offset: 0x0000B39E
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0000D1A6 File Offset: 0x0000B3A6
		[XmlArrayItem("ext", IsNullable = false)]
		[XmlArray(Order = 6)]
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

		// Token: 0x060005B3 RID: 1459 RVA: 0x0000D1AF File Offset: 0x0000B3AF
		public bool IsSetOverlay()
		{
			return this.overlayField != null && this.overlayField.val > 0;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0000D1C9 File Offset: 0x0000B3C9
		public void AddNewOverlay()
		{
			this.overlayField = new CT_Boolean();
		}

		// Token: 0x0400035A RID: 858
		private CT_LegendPos legendPosField;

		// Token: 0x0400035B RID: 859
		private List<CT_LegendEntry> legendEntryField;

		// Token: 0x0400035C RID: 860
		private CT_Layout layoutField;

		// Token: 0x0400035D RID: 861
		private CT_Boolean overlayField;

		// Token: 0x0400035E RID: 862
		private CT_ShapeProperties spPrField;

		// Token: 0x0400035F RID: 863
		private CT_TextBody txPrField;

		// Token: 0x04000360 RID: 864
		private List<CT_Extension> extLstField;

		// Token: 0x04000361 RID: 865
		private bool legendPosSpecifiedField;

		// Token: 0x04000362 RID: 866
		private bool layoutSpecifiedField;
	}
}
