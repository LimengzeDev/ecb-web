using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000183 RID: 387
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot("inline", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = false)]
	[Serializable]
	public class CT_Inline
	{
		// Token: 0x06000EE9 RID: 3817 RVA: 0x000211D8 File Offset: 0x0001F3D8
		public static CT_Inline Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Inline ct_Inline = new CT_Inline();
			ct_Inline.distT = XmlHelper.ReadUInt(node.Attributes["wp:distT"]);
			ct_Inline.distB = XmlHelper.ReadUInt(node.Attributes["wp:distB"]);
			ct_Inline.distL = XmlHelper.ReadUInt(node.Attributes["wp:distL"]);
			ct_Inline.distR = XmlHelper.ReadUInt(node.Attributes["wp:distR"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extent")
				{
					ct_Inline.extent = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectExtent")
				{
					ct_Inline.effectExtent = CT_EffectExtent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "docPr")
				{
					ct_Inline.docPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvGraphicFramePr")
				{
					ct_Inline.cNvGraphicFramePr = CT_NonVisualGraphicFrameProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "graphic")
				{
					ct_Inline.graphic = CT_GraphicalObject.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Inline;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00021350 File Offset: 0x0001F550
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "distT", this.distT, true);
			XmlHelper.WriteAttribute(sw, "distB", this.distB, true);
			XmlHelper.WriteAttribute(sw, "distL", this.distL, true);
			XmlHelper.WriteAttribute(sw, "distR", this.distR, true);
			sw.Write(">");
			if (this.extent != null)
			{
				this.extent.Write(sw, "extent");
			}
			if (this.effectExtent != null)
			{
				this.effectExtent.Write(sw, "effectExtent");
			}
			if (this.docPr != null)
			{
				this.docPr.Write(sw, "docPr");
			}
			if (this.cNvGraphicFramePr != null)
			{
				this.cNvGraphicFramePr.Write(sw, "cNvGraphicFramePr");
			}
			if (this.graphic != null)
			{
				this.graphic.Write(sw, "graphic");
			}
			sw.Write(string.Format("</wp:{0}>", nodeName));
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0002145F File Offset: 0x0001F65F
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x00021467 File Offset: 0x0001F667
		[XmlElement(Order = 0)]
		public CT_PositiveSize2D extent
		{
			get
			{
				return this.extentField;
			}
			set
			{
				this.extentField = value;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00021470 File Offset: 0x0001F670
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00021478 File Offset: 0x0001F678
		[XmlElement(Order = 1)]
		public CT_EffectExtent effectExtent
		{
			get
			{
				return this.effectExtentField;
			}
			set
			{
				this.effectExtentField = value;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00021481 File Offset: 0x0001F681
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x00021489 File Offset: 0x0001F689
		[XmlElement(Order = 2)]
		public CT_NonVisualDrawingProps docPr
		{
			get
			{
				return this.docPrField;
			}
			set
			{
				this.docPrField = value;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00021492 File Offset: 0x0001F692
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x0002149A File Offset: 0x0001F69A
		[XmlElement(Order = 3)]
		public CT_NonVisualGraphicFrameProperties cNvGraphicFramePr
		{
			get
			{
				return this.cNvGraphicFramePrField;
			}
			set
			{
				this.cNvGraphicFramePrField = value;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x000214A3 File Offset: 0x0001F6A3
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x000214AB File Offset: 0x0001F6AB
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 4)]
		public CT_GraphicalObject graphic
		{
			get
			{
				return this.graphicField;
			}
			set
			{
				this.graphicField = value;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x000214B4 File Offset: 0x0001F6B4
		// (set) Token: 0x06000EF7 RID: 3831 RVA: 0x000214BC File Offset: 0x0001F6BC
		[XmlAttribute]
		public uint distT
		{
			get
			{
				return this.distTField;
			}
			set
			{
				this.distTField = value;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x000214C5 File Offset: 0x0001F6C5
		// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x000214CD File Offset: 0x0001F6CD
		[XmlIgnore]
		public bool distTSpecified
		{
			get
			{
				return this.distTFieldSpecified;
			}
			set
			{
				this.distTFieldSpecified = value;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x000214D6 File Offset: 0x0001F6D6
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x000214DE File Offset: 0x0001F6DE
		[XmlAttribute]
		public uint distB
		{
			get
			{
				return this.distBField;
			}
			set
			{
				this.distBField = value;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x000214E7 File Offset: 0x0001F6E7
		// (set) Token: 0x06000EFD RID: 3837 RVA: 0x000214EF File Offset: 0x0001F6EF
		[XmlIgnore]
		public bool distBSpecified
		{
			get
			{
				return this.distBFieldSpecified;
			}
			set
			{
				this.distBFieldSpecified = value;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x000214F8 File Offset: 0x0001F6F8
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x00021500 File Offset: 0x0001F700
		[XmlAttribute]
		public uint distL
		{
			get
			{
				return this.distLField;
			}
			set
			{
				this.distLField = value;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00021509 File Offset: 0x0001F709
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x00021511 File Offset: 0x0001F711
		[XmlIgnore]
		public bool distLSpecified
		{
			get
			{
				return this.distLFieldSpecified;
			}
			set
			{
				this.distLFieldSpecified = value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0002151A File Offset: 0x0001F71A
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00021522 File Offset: 0x0001F722
		[XmlAttribute]
		public uint distR
		{
			get
			{
				return this.distRField;
			}
			set
			{
				this.distRField = value;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0002152B File Offset: 0x0001F72B
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x00021533 File Offset: 0x0001F733
		[XmlIgnore]
		public bool distRSpecified
		{
			get
			{
				return this.distRFieldSpecified;
			}
			set
			{
				this.distRFieldSpecified = value;
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0002153C File Offset: 0x0001F73C
		public CT_PositiveSize2D AddNewExtent()
		{
			if (this.extentField == null)
			{
				this.extentField = new CT_PositiveSize2D();
			}
			return this.extentField;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00021557 File Offset: 0x0001F757
		public CT_NonVisualDrawingProps AddNewDocPr()
		{
			if (this.docPrField == null)
			{
				this.docPrField = new CT_NonVisualDrawingProps();
			}
			return this.docPrField;
		}

		// Token: 0x04000835 RID: 2101
		private CT_PositiveSize2D extentField;

		// Token: 0x04000836 RID: 2102
		private CT_EffectExtent effectExtentField;

		// Token: 0x04000837 RID: 2103
		private CT_NonVisualDrawingProps docPrField;

		// Token: 0x04000838 RID: 2104
		private CT_NonVisualGraphicFrameProperties cNvGraphicFramePrField;

		// Token: 0x04000839 RID: 2105
		private CT_GraphicalObject graphicField;

		// Token: 0x0400083A RID: 2106
		private uint distTField;

		// Token: 0x0400083B RID: 2107
		private bool distTFieldSpecified;

		// Token: 0x0400083C RID: 2108
		private uint distBField;

		// Token: 0x0400083D RID: 2109
		private bool distBFieldSpecified;

		// Token: 0x0400083E RID: 2110
		private uint distLField;

		// Token: 0x0400083F RID: 2111
		private bool distLFieldSpecified;

		// Token: 0x04000840 RID: 2112
		private uint distRField;

		// Token: 0x04000841 RID: 2113
		private bool distRFieldSpecified;
	}
}
