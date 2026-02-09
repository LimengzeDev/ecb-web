using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200065D RID: 1629
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_TblPr))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblPrBase
	{
		// Token: 0x06004494 RID: 17556 RVA: 0x000A435C File Offset: 0x000A255C
		public static CT_TblPrBase Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPrBase ct_TblPrBase = new CT_TblPrBase();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblStyle")
				{
					ct_TblPrBase.tblStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblpPr")
				{
					ct_TblPrBase.tblpPr = CT_TblPPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblOverlap")
				{
					ct_TblPrBase.tblOverlap = CT_TblOverlap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bidiVisual")
				{
					ct_TblPrBase.bidiVisual = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblStyleRowBandSize")
				{
					ct_TblPrBase.tblStyleRowBandSize = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblStyleColBandSize")
				{
					ct_TblPrBase.tblStyleColBandSize = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblW")
				{
					ct_TblPrBase.tblW = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_TblPrBase.jc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellSpacing")
				{
					ct_TblPrBase.tblCellSpacing = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblInd")
				{
					ct_TblPrBase.tblInd = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblBorders")
				{
					ct_TblPrBase.tblBorders = CT_TblBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_TblPrBase.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLayout")
				{
					ct_TblPrBase.tblLayout = CT_TblLayoutType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellMar")
				{
					ct_TblPrBase.tblCellMar = CT_TblCellMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLook")
				{
					ct_TblPrBase.tblLook = CT_ShortHexNumber.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblPrBase;
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x000A45DC File Offset: 0x000A27DC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tblStyle != null)
			{
				this.tblStyle.Write(sw, "tblStyle");
			}
			if (this.tblpPr != null)
			{
				this.tblpPr.Write(sw, "tblpPr");
			}
			if (this.tblOverlap != null)
			{
				this.tblOverlap.Write(sw, "tblOverlap");
			}
			if (this.bidiVisual != null)
			{
				this.bidiVisual.Write(sw, "bidiVisual");
			}
			if (this.tblStyleRowBandSize != null)
			{
				this.tblStyleRowBandSize.Write(sw, "tblStyleRowBandSize");
			}
			if (this.tblStyleColBandSize != null)
			{
				this.tblStyleColBandSize.Write(sw, "tblStyleColBandSize");
			}
			if (this.tblW != null)
			{
				this.tblW.Write(sw, "tblW");
			}
			if (this.jc != null)
			{
				this.jc.Write(sw, "jc");
			}
			if (this.tblCellSpacing != null)
			{
				this.tblCellSpacing.Write(sw, "tblCellSpacing");
			}
			if (this.tblInd != null)
			{
				this.tblInd.Write(sw, "tblInd");
			}
			if (this.tblBorders != null)
			{
				this.tblBorders.Write(sw, "tblBorders");
			}
			if (this.shd != null)
			{
				this.shd.Write(sw, "shd");
			}
			if (this.tblLayout != null)
			{
				this.tblLayout.Write(sw, "tblLayout");
			}
			if (this.tblCellMar != null)
			{
				this.tblCellMar.Write(sw, "tblCellMar");
			}
			if (this.tblLook != null)
			{
				this.tblLook.Write(sw, "tblLook");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x06004496 RID: 17558 RVA: 0x000A478D File Offset: 0x000A298D
		// (set) Token: 0x06004497 RID: 17559 RVA: 0x000A4795 File Offset: 0x000A2995
		[XmlElement(Order = 0)]
		public CT_String tblStyle
		{
			get
			{
				return this.tblStyleField;
			}
			set
			{
				this.tblStyleField = value;
			}
		}

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x06004498 RID: 17560 RVA: 0x000A479E File Offset: 0x000A299E
		// (set) Token: 0x06004499 RID: 17561 RVA: 0x000A47A6 File Offset: 0x000A29A6
		[XmlElement(Order = 1)]
		public CT_TblPPr tblpPr
		{
			get
			{
				return this.tblpPrField;
			}
			set
			{
				this.tblpPrField = value;
			}
		}

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x0600449A RID: 17562 RVA: 0x000A47AF File Offset: 0x000A29AF
		// (set) Token: 0x0600449B RID: 17563 RVA: 0x000A47B7 File Offset: 0x000A29B7
		[XmlElement(Order = 2)]
		public CT_TblOverlap tblOverlap
		{
			get
			{
				return this.tblOverlapField;
			}
			set
			{
				this.tblOverlapField = value;
			}
		}

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x0600449C RID: 17564 RVA: 0x000A47C0 File Offset: 0x000A29C0
		// (set) Token: 0x0600449D RID: 17565 RVA: 0x000A47C8 File Offset: 0x000A29C8
		[XmlElement(Order = 3)]
		public CT_OnOff bidiVisual
		{
			get
			{
				return this.bidiVisualField;
			}
			set
			{
				this.bidiVisualField = value;
			}
		}

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x0600449E RID: 17566 RVA: 0x000A47D1 File Offset: 0x000A29D1
		// (set) Token: 0x0600449F RID: 17567 RVA: 0x000A47D9 File Offset: 0x000A29D9
		[XmlElement(Order = 4)]
		public CT_DecimalNumber tblStyleRowBandSize
		{
			get
			{
				return this.tblStyleRowBandSizeField;
			}
			set
			{
				this.tblStyleRowBandSizeField = value;
			}
		}

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x060044A0 RID: 17568 RVA: 0x000A47E2 File Offset: 0x000A29E2
		// (set) Token: 0x060044A1 RID: 17569 RVA: 0x000A47EA File Offset: 0x000A29EA
		[XmlElement(Order = 5)]
		public CT_DecimalNumber tblStyleColBandSize
		{
			get
			{
				return this.tblStyleColBandSizeField;
			}
			set
			{
				this.tblStyleColBandSizeField = value;
			}
		}

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x060044A2 RID: 17570 RVA: 0x000A47F3 File Offset: 0x000A29F3
		// (set) Token: 0x060044A3 RID: 17571 RVA: 0x000A47FB File Offset: 0x000A29FB
		[XmlElement(Order = 6)]
		public CT_TblWidth tblW
		{
			get
			{
				return this.tblWField;
			}
			set
			{
				this.tblWField = value;
			}
		}

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x060044A4 RID: 17572 RVA: 0x000A4804 File Offset: 0x000A2A04
		// (set) Token: 0x060044A5 RID: 17573 RVA: 0x000A480C File Offset: 0x000A2A0C
		[XmlElement(Order = 7)]
		public CT_Jc jc
		{
			get
			{
				return this.jcField;
			}
			set
			{
				this.jcField = value;
			}
		}

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x060044A6 RID: 17574 RVA: 0x000A4815 File Offset: 0x000A2A15
		// (set) Token: 0x060044A7 RID: 17575 RVA: 0x000A481D File Offset: 0x000A2A1D
		[XmlElement(Order = 8)]
		public CT_TblWidth tblCellSpacing
		{
			get
			{
				return this.tblCellSpacingField;
			}
			set
			{
				this.tblCellSpacingField = value;
			}
		}

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x060044A8 RID: 17576 RVA: 0x000A4826 File Offset: 0x000A2A26
		// (set) Token: 0x060044A9 RID: 17577 RVA: 0x000A482E File Offset: 0x000A2A2E
		[XmlElement(Order = 9)]
		public CT_TblWidth tblInd
		{
			get
			{
				return this.tblIndField;
			}
			set
			{
				this.tblIndField = value;
			}
		}

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x060044AA RID: 17578 RVA: 0x000A4837 File Offset: 0x000A2A37
		// (set) Token: 0x060044AB RID: 17579 RVA: 0x000A483F File Offset: 0x000A2A3F
		[XmlElement(Order = 10)]
		public CT_TblBorders tblBorders
		{
			get
			{
				return this.tblBordersField;
			}
			set
			{
				this.tblBordersField = value;
			}
		}

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x060044AC RID: 17580 RVA: 0x000A4848 File Offset: 0x000A2A48
		// (set) Token: 0x060044AD RID: 17581 RVA: 0x000A4850 File Offset: 0x000A2A50
		[XmlElement(Order = 11)]
		public CT_Shd shd
		{
			get
			{
				return this.shdField;
			}
			set
			{
				this.shdField = value;
			}
		}

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x060044AE RID: 17582 RVA: 0x000A4859 File Offset: 0x000A2A59
		// (set) Token: 0x060044AF RID: 17583 RVA: 0x000A4861 File Offset: 0x000A2A61
		[XmlElement(Order = 12)]
		public CT_TblLayoutType tblLayout
		{
			get
			{
				return this.tblLayoutField;
			}
			set
			{
				this.tblLayoutField = value;
			}
		}

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x060044B0 RID: 17584 RVA: 0x000A486A File Offset: 0x000A2A6A
		// (set) Token: 0x060044B1 RID: 17585 RVA: 0x000A4872 File Offset: 0x000A2A72
		[XmlElement(Order = 13)]
		public CT_TblCellMar tblCellMar
		{
			get
			{
				return this.tblCellMarField;
			}
			set
			{
				this.tblCellMarField = value;
			}
		}

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x060044B2 RID: 17586 RVA: 0x000A487B File Offset: 0x000A2A7B
		// (set) Token: 0x060044B3 RID: 17587 RVA: 0x000A4883 File Offset: 0x000A2A83
		[XmlElement(Order = 14)]
		public CT_ShortHexNumber tblLook
		{
			get
			{
				return this.tblLookField;
			}
			set
			{
				this.tblLookField = value;
			}
		}

		// Token: 0x060044B4 RID: 17588 RVA: 0x000A488C File Offset: 0x000A2A8C
		public bool IsSetTblW()
		{
			return this.tblW != null;
		}

		// Token: 0x060044B5 RID: 17589 RVA: 0x000A489A File Offset: 0x000A2A9A
		public CT_TblWidth AddNewTblW()
		{
			if (this.tblWField == null)
			{
				this.tblWField = new CT_TblWidth();
			}
			return this.tblWField;
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x000A48B5 File Offset: 0x000A2AB5
		public CT_TblBorders AddNewTblBorders()
		{
			if (this.tblBordersField == null)
			{
				this.tblBordersField = new CT_TblBorders();
			}
			return this.tblBordersField;
		}

		// Token: 0x060044B7 RID: 17591 RVA: 0x000A48D0 File Offset: 0x000A2AD0
		public CT_String AddNewTblStyle()
		{
			this.tblStyleField = new CT_String();
			return this.tblStyleField;
		}

		// Token: 0x060044B8 RID: 17592 RVA: 0x000A48E3 File Offset: 0x000A2AE3
		public bool IsSetTblBorders()
		{
			return this.tblBordersField != null;
		}

		// Token: 0x060044B9 RID: 17593 RVA: 0x000A48F1 File Offset: 0x000A2AF1
		public bool IsSetTblStyleRowBandSize()
		{
			return this.tblStyleRowBandSizeField != null;
		}

		// Token: 0x060044BA RID: 17594 RVA: 0x000A48FF File Offset: 0x000A2AFF
		public CT_DecimalNumber AddNewTblStyleRowBandSize()
		{
			this.tblStyleRowBandSizeField = new CT_DecimalNumber();
			return this.tblStyleRowBandSizeField;
		}

		// Token: 0x060044BB RID: 17595 RVA: 0x000A4912 File Offset: 0x000A2B12
		public bool IsSetTblStyleColBandSize()
		{
			return this.tblStyleColBandSizeField != null;
		}

		// Token: 0x060044BC RID: 17596 RVA: 0x000A4920 File Offset: 0x000A2B20
		public CT_DecimalNumber AddNewTblStyleColBandSize()
		{
			this.tblStyleColBandSizeField = new CT_DecimalNumber();
			return this.tblStyleColBandSizeField;
		}

		// Token: 0x060044BD RID: 17597 RVA: 0x000A4933 File Offset: 0x000A2B33
		public bool IsSetTblCellMar()
		{
			return this.tblCellMarField != null;
		}

		// Token: 0x060044BE RID: 17598 RVA: 0x000A4941 File Offset: 0x000A2B41
		public CT_TblCellMar AddNewTblCellMar()
		{
			this.tblCellMarField = new CT_TblCellMar();
			return this.tblCellMarField;
		}

		// Token: 0x04002B52 RID: 11090
		private CT_String tblStyleField;

		// Token: 0x04002B53 RID: 11091
		private CT_TblPPr tblpPrField;

		// Token: 0x04002B54 RID: 11092
		private CT_TblOverlap tblOverlapField;

		// Token: 0x04002B55 RID: 11093
		private CT_OnOff bidiVisualField;

		// Token: 0x04002B56 RID: 11094
		private CT_DecimalNumber tblStyleRowBandSizeField;

		// Token: 0x04002B57 RID: 11095
		private CT_DecimalNumber tblStyleColBandSizeField;

		// Token: 0x04002B58 RID: 11096
		private CT_TblWidth tblWField;

		// Token: 0x04002B59 RID: 11097
		private CT_Jc jcField;

		// Token: 0x04002B5A RID: 11098
		private CT_TblWidth tblCellSpacingField;

		// Token: 0x04002B5B RID: 11099
		private CT_TblWidth tblIndField;

		// Token: 0x04002B5C RID: 11100
		private CT_TblBorders tblBordersField;

		// Token: 0x04002B5D RID: 11101
		private CT_Shd shdField;

		// Token: 0x04002B5E RID: 11102
		private CT_TblLayoutType tblLayoutField;

		// Token: 0x04002B5F RID: 11103
		private CT_TblCellMar tblCellMarField;

		// Token: 0x04002B60 RID: 11104
		private CT_ShortHexNumber tblLookField;
	}
}
