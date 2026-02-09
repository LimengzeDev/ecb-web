using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000185 RID: 389
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot("anchor", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = false)]
	[Serializable]
	public class CT_Anchor
	{
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000216D6 File Offset: 0x0001F8D6
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x000216DE File Offset: 0x0001F8DE
		[XmlElement(Order = 0)]
		public CT_Point2D simplePos
		{
			get
			{
				return this.simplePosField;
			}
			set
			{
				this.simplePosField = value;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x000216E7 File Offset: 0x0001F8E7
		// (set) Token: 0x06000F17 RID: 3863 RVA: 0x000216EF File Offset: 0x0001F8EF
		[XmlElement(Order = 1)]
		public CT_PosH positionH
		{
			get
			{
				return this.positionHField;
			}
			set
			{
				this.positionHField = value;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x000216F8 File Offset: 0x0001F8F8
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x00021700 File Offset: 0x0001F900
		[XmlElement(Order = 2)]
		public CT_PosV positionV
		{
			get
			{
				return this.positionVField;
			}
			set
			{
				this.positionVField = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x00021709 File Offset: 0x0001F909
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x00021711 File Offset: 0x0001F911
		[XmlElement(Order = 3)]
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

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0002171A File Offset: 0x0001F91A
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x00021722 File Offset: 0x0001F922
		[XmlElement(Order = 4)]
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

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0002172B File Offset: 0x0001F92B
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x00021733 File Offset: 0x0001F933
		public CT_WrapNone wrapNone
		{
			get
			{
				return this.wrapNoneField;
			}
			set
			{
				this.wrapNoneField = value;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x0002173C File Offset: 0x0001F93C
		// (set) Token: 0x06000F21 RID: 3873 RVA: 0x00021744 File Offset: 0x0001F944
		public CT_WrapTight wrapTight
		{
			get
			{
				return this.wrapTightField;
			}
			set
			{
				this.wrapTightField = value;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0002174D File Offset: 0x0001F94D
		// (set) Token: 0x06000F23 RID: 3875 RVA: 0x00021755 File Offset: 0x0001F955
		public CT_WrapTopBottom wrapTopAndBottom
		{
			get
			{
				return this.wrapTopAndBottomField;
			}
			set
			{
				this.wrapTopAndBottomField = value;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x0002175E File Offset: 0x0001F95E
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x00021766 File Offset: 0x0001F966
		public CT_WrapSquare wrapSquare
		{
			get
			{
				return this.wrapSquareField;
			}
			set
			{
				this.wrapSquareField = value;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x0002176F File Offset: 0x0001F96F
		// (set) Token: 0x06000F27 RID: 3879 RVA: 0x00021777 File Offset: 0x0001F977
		public CT_WrapThrough wrapThrough
		{
			get
			{
				return this.wrapThroughField;
			}
			set
			{
				this.wrapThroughField = value;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x00021780 File Offset: 0x0001F980
		// (set) Token: 0x06000F29 RID: 3881 RVA: 0x00021788 File Offset: 0x0001F988
		[XmlElement(Order = 6)]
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

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x00021791 File Offset: 0x0001F991
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x00021799 File Offset: 0x0001F999
		[XmlElement(Order = 7)]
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

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x000217A2 File Offset: 0x0001F9A2
		// (set) Token: 0x06000F2D RID: 3885 RVA: 0x000217AA File Offset: 0x0001F9AA
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 8)]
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

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x000217B3 File Offset: 0x0001F9B3
		// (set) Token: 0x06000F2F RID: 3887 RVA: 0x000217BB File Offset: 0x0001F9BB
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

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000217C4 File Offset: 0x0001F9C4
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x000217CC File Offset: 0x0001F9CC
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

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000217D5 File Offset: 0x0001F9D5
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x000217DD File Offset: 0x0001F9DD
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

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x000217E6 File Offset: 0x0001F9E6
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x000217EE File Offset: 0x0001F9EE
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

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x000217F7 File Offset: 0x0001F9F7
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x000217FF File Offset: 0x0001F9FF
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

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00021808 File Offset: 0x0001FA08
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x00021810 File Offset: 0x0001FA10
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

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00021819 File Offset: 0x0001FA19
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x00021821 File Offset: 0x0001FA21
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

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x0002182A File Offset: 0x0001FA2A
		// (set) Token: 0x06000F3D RID: 3901 RVA: 0x00021832 File Offset: 0x0001FA32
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

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x0002183B File Offset: 0x0001FA3B
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x00021843 File Offset: 0x0001FA43
		[XmlAttribute("simplePos")]
		public bool simplePos1
		{
			get
			{
				return this.simplePos1Field;
			}
			set
			{
				this.simplePos1Field = value;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x0002184C File Offset: 0x0001FA4C
		// (set) Token: 0x06000F41 RID: 3905 RVA: 0x00021854 File Offset: 0x0001FA54
		[XmlIgnore]
		public bool simplePos1Specified
		{
			get
			{
				return this.simplePos1FieldSpecified;
			}
			set
			{
				this.simplePos1FieldSpecified = value;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x0002185D File Offset: 0x0001FA5D
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x00021865 File Offset: 0x0001FA65
		[XmlAttribute]
		public uint relativeHeight
		{
			get
			{
				return this.relativeHeightField;
			}
			set
			{
				this.relativeHeightField = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x0002186E File Offset: 0x0001FA6E
		// (set) Token: 0x06000F45 RID: 3909 RVA: 0x00021876 File Offset: 0x0001FA76
		[XmlAttribute]
		public bool behindDoc
		{
			get
			{
				return this.behindDocField;
			}
			set
			{
				this.behindDocField = value;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0002187F File Offset: 0x0001FA7F
		// (set) Token: 0x06000F47 RID: 3911 RVA: 0x00021887 File Offset: 0x0001FA87
		[XmlAttribute]
		public bool locked
		{
			get
			{
				return this.lockedField;
			}
			set
			{
				this.lockedField = value;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00021890 File Offset: 0x0001FA90
		// (set) Token: 0x06000F49 RID: 3913 RVA: 0x00021898 File Offset: 0x0001FA98
		[XmlAttribute]
		public bool layoutInCell
		{
			get
			{
				return this.layoutInCellField;
			}
			set
			{
				this.layoutInCellField = value;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x000218A1 File Offset: 0x0001FAA1
		// (set) Token: 0x06000F4B RID: 3915 RVA: 0x000218A9 File Offset: 0x0001FAA9
		[XmlAttribute]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x000218B2 File Offset: 0x0001FAB2
		// (set) Token: 0x06000F4D RID: 3917 RVA: 0x000218BA File Offset: 0x0001FABA
		[XmlIgnore]
		public bool hiddenSpecified
		{
			get
			{
				return this.hiddenFieldSpecified;
			}
			set
			{
				this.hiddenFieldSpecified = value;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x000218C3 File Offset: 0x0001FAC3
		// (set) Token: 0x06000F4F RID: 3919 RVA: 0x000218CB File Offset: 0x0001FACB
		[XmlAttribute]
		public bool allowOverlap
		{
			get
			{
				return this.allowOverlapField;
			}
			set
			{
				this.allowOverlapField = value;
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x000218D4 File Offset: 0x0001FAD4
		public static CT_Anchor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Anchor ct_Anchor = new CT_Anchor();
			ct_Anchor.distT = XmlHelper.ReadUInt(node.Attributes["wp:distT"]);
			ct_Anchor.distB = XmlHelper.ReadUInt(node.Attributes["wp:distB"]);
			ct_Anchor.distL = XmlHelper.ReadUInt(node.Attributes["wp:distL"]);
			ct_Anchor.distR = XmlHelper.ReadUInt(node.Attributes["wp:distR"]);
			ct_Anchor.simplePos1 = XmlHelper.ReadBool(node.Attributes["wp:simplePos1"]);
			ct_Anchor.relativeHeight = XmlHelper.ReadUInt(node.Attributes["wp:relativeHeight"]);
			ct_Anchor.behindDoc = XmlHelper.ReadBool(node.Attributes["wp:behindDoc"]);
			ct_Anchor.locked = XmlHelper.ReadBool(node.Attributes["wp:locked"]);
			ct_Anchor.layoutInCell = XmlHelper.ReadBool(node.Attributes["wp:layoutInCell"]);
			ct_Anchor.hidden = XmlHelper.ReadBool(node.Attributes["wp:hidden"]);
			ct_Anchor.allowOverlap = XmlHelper.ReadBool(node.Attributes["wp:allowOverlap"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "simplePos")
				{
					ct_Anchor.simplePos = CT_Point2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "positionH")
				{
					ct_Anchor.positionH = CT_PosH.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "positionV")
				{
					ct_Anchor.positionV = CT_PosV.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extent")
				{
					ct_Anchor.extent = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectExtent")
				{
					ct_Anchor.effectExtent = CT_EffectExtent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "docPr")
				{
					ct_Anchor.docPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvGraphicFramePr")
				{
					ct_Anchor.cNvGraphicFramePr = CT_NonVisualGraphicFrameProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "graphic")
				{
					ct_Anchor.graphic = CT_GraphicalObject.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Anchor;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00021B80 File Offset: 0x0001FD80
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "wp:distT", this.distT);
			XmlHelper.WriteAttribute(sw, "wp:distB", this.distB);
			XmlHelper.WriteAttribute(sw, "wp:distL", this.distL);
			XmlHelper.WriteAttribute(sw, "wp:distR", this.distR);
			XmlHelper.WriteAttribute(sw, "wp:simplePos1", this.simplePos1);
			XmlHelper.WriteAttribute(sw, "wp:relativeHeight", this.relativeHeight);
			XmlHelper.WriteAttribute(sw, "wp:behindDoc", this.behindDoc);
			XmlHelper.WriteAttribute(sw, "wp:locked", this.locked);
			XmlHelper.WriteAttribute(sw, "wp:layoutInCell", this.layoutInCell);
			XmlHelper.WriteAttribute(sw, "wp:hidden", this.hidden);
			XmlHelper.WriteAttribute(sw, "wp:allowOverlap", this.allowOverlap);
			sw.Write(">");
			if (this.simplePos != null)
			{
				this.simplePos.Write(sw, "simplePos");
			}
			if (this.positionH != null)
			{
				this.positionH.Write(sw, "positionH");
			}
			if (this.positionV != null)
			{
				this.positionV.Write(sw, "positionV");
			}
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

		// Token: 0x04000846 RID: 2118
		private CT_Point2D simplePosField;

		// Token: 0x04000847 RID: 2119
		private CT_PosH positionHField;

		// Token: 0x04000848 RID: 2120
		private CT_PosV positionVField;

		// Token: 0x04000849 RID: 2121
		private CT_PositiveSize2D extentField;

		// Token: 0x0400084A RID: 2122
		private CT_EffectExtent effectExtentField;

		// Token: 0x0400084B RID: 2123
		private CT_NonVisualDrawingProps docPrField;

		// Token: 0x0400084C RID: 2124
		private CT_NonVisualGraphicFrameProperties cNvGraphicFramePrField;

		// Token: 0x0400084D RID: 2125
		private CT_GraphicalObject graphicField;

		// Token: 0x0400084E RID: 2126
		private uint distTField;

		// Token: 0x0400084F RID: 2127
		private bool distTFieldSpecified;

		// Token: 0x04000850 RID: 2128
		private uint distBField;

		// Token: 0x04000851 RID: 2129
		private bool distBFieldSpecified;

		// Token: 0x04000852 RID: 2130
		private uint distLField;

		// Token: 0x04000853 RID: 2131
		private bool distLFieldSpecified;

		// Token: 0x04000854 RID: 2132
		private uint distRField;

		// Token: 0x04000855 RID: 2133
		private bool distRFieldSpecified;

		// Token: 0x04000856 RID: 2134
		private bool simplePos1Field;

		// Token: 0x04000857 RID: 2135
		private bool simplePos1FieldSpecified;

		// Token: 0x04000858 RID: 2136
		private uint relativeHeightField;

		// Token: 0x04000859 RID: 2137
		private bool behindDocField;

		// Token: 0x0400085A RID: 2138
		private bool lockedField;

		// Token: 0x0400085B RID: 2139
		private bool layoutInCellField;

		// Token: 0x0400085C RID: 2140
		private bool hiddenField;

		// Token: 0x0400085D RID: 2141
		private bool hiddenFieldSpecified;

		// Token: 0x0400085E RID: 2142
		private bool allowOverlapField;

		// Token: 0x0400085F RID: 2143
		private CT_WrapNone wrapNoneField;

		// Token: 0x04000860 RID: 2144
		private CT_WrapTight wrapTightField;

		// Token: 0x04000861 RID: 2145
		private CT_WrapTopBottom wrapTopAndBottomField;

		// Token: 0x04000862 RID: 2146
		private CT_WrapSquare wrapSquareField;

		// Token: 0x04000863 RID: 2147
		private CT_WrapThrough wrapThroughField;
	}
}
