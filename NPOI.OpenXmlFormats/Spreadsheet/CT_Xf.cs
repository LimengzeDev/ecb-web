using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000286 RID: 646
	[XmlRoot(ElementName = "xf", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Xf
	{
		// Token: 0x06001D00 RID: 7424 RVA: 0x0004533C File Offset: 0x0004353C
		public CT_Xf Copy()
		{
			CT_Xf ct_Xf = new CT_Xf();
			if (this.alignment != null)
			{
				ct_Xf.alignment = this.alignment.Copy();
			}
			ct_Xf.protection = this.protection;
			ct_Xf.extLstField = ((this.extLstField == null) ? null : this.extLstField.Copy());
			ct_Xf.applyAlignment = this.applyAlignment;
			ct_Xf.applyBorder = this.applyBorder;
			ct_Xf.applyFill = this.applyFill;
			ct_Xf.applyFont = this.applyFont;
			ct_Xf.applyNumberFormat = this.applyNumberFormat;
			ct_Xf.applyProtection = this.applyProtection;
			ct_Xf.borderId = this.borderId;
			ct_Xf.fillId = this.fillId;
			ct_Xf.fontId = this.fontId;
			ct_Xf.numFmtId = this.numFmtId;
			ct_Xf.pivotButtonField = this.pivotButtonField;
			ct_Xf.quotePrefixField = this.quotePrefixField;
			ct_Xf.xfIdField = this.xfIdField;
			return ct_Xf;
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00045430 File Offset: 0x00043630
		public static CT_Xf Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Xf ct_Xf = new CT_Xf();
			ct_Xf.numFmtId = XmlHelper.ReadUInt(node.Attributes["numFmtId"]);
			ct_Xf.fontId = XmlHelper.ReadUInt(node.Attributes["fontId"]);
			ct_Xf.fillId = XmlHelper.ReadUInt(node.Attributes["fillId"]);
			ct_Xf.borderId = XmlHelper.ReadUInt(node.Attributes["borderId"]);
			ct_Xf.xfId = XmlHelper.ReadUInt(node.Attributes["xfId"]);
			ct_Xf.quotePrefix = XmlHelper.ReadBool(node.Attributes["quotePrefix"]);
			ct_Xf.pivotButton = XmlHelper.ReadBool(node.Attributes["pivotButton"]);
			ct_Xf.applyNumberFormat = XmlHelper.ReadBool(node.Attributes["applyNumberFormat"]);
			ct_Xf.applyFont = XmlHelper.ReadBool(node.Attributes["applyFont"]);
			ct_Xf.applyFill = XmlHelper.ReadBool(node.Attributes["applyFill"]);
			ct_Xf.applyBorder = XmlHelper.ReadBool(node.Attributes["applyBorder"]);
			ct_Xf.applyAlignment = XmlHelper.ReadBool(node.Attributes["applyAlignment"]);
			ct_Xf.applyProtection = XmlHelper.ReadBool(node.Attributes["applyProtection"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alignment")
				{
					ct_Xf.alignment = CT_CellAlignment.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "protection")
				{
					ct_Xf.protection = CT_CellProtection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Xf.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Xf;
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x00045650 File Offset: 0x00043850
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "numFmtId", this.numFmtId, true);
			XmlHelper.WriteAttribute(sw, "fontId", this.fontId, true);
			XmlHelper.WriteAttribute(sw, "fillId", this.fillId, true);
			XmlHelper.WriteAttribute(sw, "borderId", this.borderId, true);
			XmlHelper.WriteAttribute(sw, "xfId", this.xfId, true);
			XmlHelper.WriteAttribute(sw, "quotePrefix", this.quotePrefix, false);
			XmlHelper.WriteAttribute(sw, "pivotButton", this.pivotButton, false);
			if (this.applyNumberFormat)
			{
				XmlHelper.WriteAttribute(sw, "applyNumberFormat", this.applyNumberFormat);
			}
			XmlHelper.WriteAttribute(sw, "applyFont", this.applyFont, false);
			if (this.applyBorder)
			{
				XmlHelper.WriteAttribute(sw, "applyBorder", this.applyBorder, true);
			}
			if (this.applyFill)
			{
				XmlHelper.WriteAttribute(sw, "applyFill", this.applyFill);
			}
			XmlHelper.WriteAttribute(sw, "applyAlignment", this.applyAlignment, true);
			if (this.applyProtection)
			{
				XmlHelper.WriteAttribute(sw, "applyProtection", this.applyProtection, true);
			}
			if (this.alignment == null && this.protection == null && this.extLst == null)
			{
				sw.Write("/>");
				return;
			}
			sw.Write(">");
			if (this.alignment != null)
			{
				this.alignment.Write(sw, "alignment");
			}
			if (this.protection != null)
			{
				this.protection.Write(sw, "protection");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x0004580B File Offset: 0x00043A0B
		public bool IsSetFontId()
		{
			return this.fontIdSpecifiedField;
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00045813 File Offset: 0x00043A13
		public bool IsSetAlignment()
		{
			return this.alignmentField != null;
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x00045821 File Offset: 0x00043A21
		public void UnsetAlignment()
		{
			this.alignmentField = null;
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x0004582A File Offset: 0x00043A2A
		public bool IsSetExtLst()
		{
			return this.extLst == null;
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x00045835 File Offset: 0x00043A35
		public void UnsetExtLst()
		{
			this.extLst = null;
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x0004583E File Offset: 0x00043A3E
		public bool IsSetProtection()
		{
			return this.protection != null;
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x0004584C File Offset: 0x00043A4C
		public void UnsetProtection()
		{
			this.protection = null;
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x00045855 File Offset: 0x00043A55
		public bool IsSetLocked()
		{
			return this.IsSetProtection() && this.protectionField.locked;
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x0004586C File Offset: 0x00043A6C
		public CT_CellProtection AddNewProtection()
		{
			this.protectionField = new CT_CellProtection();
			return this.protectionField;
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x0004587F File Offset: 0x00043A7F
		// (set) Token: 0x06001D0D RID: 7437 RVA: 0x00045887 File Offset: 0x00043A87
		[XmlElement]
		public CT_CellAlignment alignment
		{
			get
			{
				return this.alignmentField;
			}
			set
			{
				this.alignmentField = value;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x00045890 File Offset: 0x00043A90
		// (set) Token: 0x06001D0F RID: 7439 RVA: 0x00045898 File Offset: 0x00043A98
		[XmlElement]
		public CT_CellProtection protection
		{
			get
			{
				return this.protectionField;
			}
			set
			{
				this.protectionField = value;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x000458A1 File Offset: 0x00043AA1
		// (set) Token: 0x06001D11 RID: 7441 RVA: 0x000458A9 File Offset: 0x00043AA9
		[XmlElement]
		public CT_ExtensionList extLst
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

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x000458B2 File Offset: 0x00043AB2
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x000458BA File Offset: 0x00043ABA
		[XmlAttribute]
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
				this.numFmtIdSpecifiedField = true;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x000458CA File Offset: 0x00043ACA
		// (set) Token: 0x06001D15 RID: 7445 RVA: 0x000458D2 File Offset: 0x00043AD2
		[XmlIgnore]
		public bool numFmtIdSpecified
		{
			get
			{
				return this.numFmtIdSpecifiedField;
			}
			set
			{
				this.numFmtIdSpecifiedField = value;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x000458DB File Offset: 0x00043ADB
		// (set) Token: 0x06001D17 RID: 7447 RVA: 0x000458E3 File Offset: 0x00043AE3
		[XmlAttribute]
		public uint fontId
		{
			get
			{
				return this.fontIdField;
			}
			set
			{
				this.fontIdField = value;
				this.fontIdSpecifiedField = true;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x000458F3 File Offset: 0x00043AF3
		// (set) Token: 0x06001D19 RID: 7449 RVA: 0x000458FB File Offset: 0x00043AFB
		[XmlIgnore]
		public bool fontIdSpecified
		{
			get
			{
				return this.fontIdSpecifiedField;
			}
			set
			{
				this.fontIdSpecifiedField = value;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x00045904 File Offset: 0x00043B04
		// (set) Token: 0x06001D1B RID: 7451 RVA: 0x0004590C File Offset: 0x00043B0C
		[XmlAttribute]
		public uint fillId
		{
			get
			{
				return this.fillIdField;
			}
			set
			{
				this.fillIdField = value;
				this.fillIdSpecifiedField = true;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x0004591C File Offset: 0x00043B1C
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x00045924 File Offset: 0x00043B24
		[XmlIgnore]
		public bool fillIdSpecified
		{
			get
			{
				return this.fillIdSpecifiedField;
			}
			set
			{
				this.fillIdSpecifiedField = value;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x0004592D File Offset: 0x00043B2D
		// (set) Token: 0x06001D1F RID: 7455 RVA: 0x00045935 File Offset: 0x00043B35
		[XmlAttribute]
		public uint borderId
		{
			get
			{
				return this.borderIdField;
			}
			set
			{
				this.borderIdField = value;
				this.borderIdSpecifiedField = true;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x00045945 File Offset: 0x00043B45
		// (set) Token: 0x06001D21 RID: 7457 RVA: 0x0004594D File Offset: 0x00043B4D
		[XmlIgnore]
		public bool borderIdSpecified
		{
			get
			{
				return this.borderIdSpecifiedField;
			}
			set
			{
				this.borderIdSpecifiedField = value;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x00045956 File Offset: 0x00043B56
		// (set) Token: 0x06001D23 RID: 7459 RVA: 0x0004595E File Offset: 0x00043B5E
		[XmlAttribute]
		public uint xfId
		{
			get
			{
				return this.xfIdField;
			}
			set
			{
				this.xfIdField = value;
				this.xfIdSpecifiedField = true;
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x0004596E File Offset: 0x00043B6E
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x00045976 File Offset: 0x00043B76
		[XmlIgnore]
		public bool xfIdSpecified
		{
			get
			{
				return this.xfIdSpecifiedField;
			}
			set
			{
				this.xfIdSpecifiedField = value;
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0004597F File Offset: 0x00043B7F
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x00045987 File Offset: 0x00043B87
		[XmlAttribute]
		[DefaultValue(false)]
		public bool quotePrefix
		{
			get
			{
				return this.quotePrefixField;
			}
			set
			{
				this.quotePrefixField = value;
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x00045990 File Offset: 0x00043B90
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x00045998 File Offset: 0x00043B98
		[XmlAttribute]
		[DefaultValue(false)]
		public bool pivotButton
		{
			get
			{
				return this.pivotButtonField;
			}
			set
			{
				this.pivotButtonField = value;
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x000459A1 File Offset: 0x00043BA1
		// (set) Token: 0x06001D2B RID: 7467 RVA: 0x000459A9 File Offset: 0x00043BA9
		[DefaultValue(false)]
		[XmlAttribute]
		public bool applyNumberFormat
		{
			get
			{
				return this.applyNumberFormatField;
			}
			set
			{
				this.applyNumberFormatField = value;
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x000459B2 File Offset: 0x00043BB2
		// (set) Token: 0x06001D2D RID: 7469 RVA: 0x000459BA File Offset: 0x00043BBA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool applyFont
		{
			get
			{
				return this.applyFontField;
			}
			set
			{
				this.applyFontField = value;
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x000459C3 File Offset: 0x00043BC3
		// (set) Token: 0x06001D2F RID: 7471 RVA: 0x000459CB File Offset: 0x00043BCB
		[DefaultValue(false)]
		[XmlAttribute]
		public bool applyFill
		{
			get
			{
				return this.applyFillField;
			}
			set
			{
				this.applyFillField = value;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x000459D4 File Offset: 0x00043BD4
		// (set) Token: 0x06001D31 RID: 7473 RVA: 0x000459DC File Offset: 0x00043BDC
		[DefaultValue(false)]
		[XmlAttribute]
		public bool applyBorder
		{
			get
			{
				return this.applyBorderField;
			}
			set
			{
				this.applyBorderField = value;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x000459E5 File Offset: 0x00043BE5
		// (set) Token: 0x06001D33 RID: 7475 RVA: 0x000459ED File Offset: 0x00043BED
		[DefaultValue(false)]
		[XmlAttribute]
		public bool applyAlignment
		{
			get
			{
				return this.applyAlignmentField;
			}
			set
			{
				this.applyAlignmentField = value;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000459F6 File Offset: 0x00043BF6
		// (set) Token: 0x06001D35 RID: 7477 RVA: 0x000459FE File Offset: 0x00043BFE
		[XmlAttribute]
		[DefaultValue(false)]
		public bool applyProtection
		{
			get
			{
				return this.applyProtectionField;
			}
			set
			{
				this.applyProtectionField = value;
			}
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x00045A07 File Offset: 0x00043C07
		public bool IsSetApplyFill()
		{
			return this.applyFillField;
		}

		// Token: 0x04000EEE RID: 3822
		private CT_CellAlignment alignmentField;

		// Token: 0x04000EEF RID: 3823
		private CT_CellProtection protectionField;

		// Token: 0x04000EF0 RID: 3824
		private CT_ExtensionList extLstField;

		// Token: 0x04000EF1 RID: 3825
		private uint numFmtIdField;

		// Token: 0x04000EF2 RID: 3826
		private uint fontIdField;

		// Token: 0x04000EF3 RID: 3827
		private uint fillIdField;

		// Token: 0x04000EF4 RID: 3828
		private uint borderIdField;

		// Token: 0x04000EF5 RID: 3829
		private uint xfIdField;

		// Token: 0x04000EF6 RID: 3830
		private bool quotePrefixField;

		// Token: 0x04000EF7 RID: 3831
		private bool pivotButtonField;

		// Token: 0x04000EF8 RID: 3832
		private bool applyNumberFormatField;

		// Token: 0x04000EF9 RID: 3833
		private bool applyFontField;

		// Token: 0x04000EFA RID: 3834
		private bool applyFillField;

		// Token: 0x04000EFB RID: 3835
		private bool applyBorderField;

		// Token: 0x04000EFC RID: 3836
		private bool applyAlignmentField;

		// Token: 0x04000EFD RID: 3837
		private bool applyProtectionField;

		// Token: 0x04000EFE RID: 3838
		private bool numFmtIdSpecifiedField;

		// Token: 0x04000EFF RID: 3839
		private bool fontIdSpecifiedField;

		// Token: 0x04000F00 RID: 3840
		private bool fillIdSpecifiedField;

		// Token: 0x04000F01 RID: 3841
		private bool borderIdSpecifiedField;

		// Token: 0x04000F02 RID: 3842
		private bool xfIdSpecifiedField;
	}
}
