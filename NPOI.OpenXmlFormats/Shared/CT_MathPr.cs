using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x02000194 RID: 404
	[XmlRoot("mathPr", Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_MathPr
	{
		// Token: 0x06000FB1 RID: 4017 RVA: 0x000223D4 File Offset: 0x000205D4
		public CT_MathPr()
		{
			this.naryLimField = new CT_LimLoc();
			this.intLimField = new CT_LimLoc();
			this.defJcField = new CT_OMathJc();
			this.rMarginField = new CT_TwipsMeasure();
			this.lMarginField = new CT_TwipsMeasure();
			this.smallFracField = new CT_OnOff();
			this.brkBinSubField = new CT_BreakBinSub();
			this.brkBinField = new CT_BreakBin();
			this.mathFontField = new CT_String();
			this.mathFont.val = "Cambria Math";
			this.brkBin.val = ST_BreakBin.before;
			this.brkBinSub.val = ST_BreakBinSub.Item;
			this.smallFrac.val = ST_OnOff.off;
			this.lMargin.val = 0U;
			this.rMargin.val = 0U;
			this.defJc.val = ST_Jc.centerGroup;
			this.itemField = new CT_TwipsMeasure();
			(this.Item as CT_TwipsMeasure).val = 1440U;
			this.itemElementName = "wrapIndent";
			this.intLim.val = ST_LimLoc.subSup;
			this.naryLim.val = ST_LimLoc.undOvr;
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x000224E8 File Offset: 0x000206E8
		public static CT_MathPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MathPr ct_MathPr = new CT_MathPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mathFont")
				{
					ct_MathPr.mathFont = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "brkBin")
				{
					ct_MathPr.brkBin = CT_BreakBin.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "brkBinSub")
				{
					ct_MathPr.brkBinSub = CT_BreakBinSub.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smallFrac")
				{
					ct_MathPr.smallFrac = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dispDef")
				{
					ct_MathPr.dispDef = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lMargin")
				{
					ct_MathPr.lMargin = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rMargin")
				{
					ct_MathPr.rMargin = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "defJc")
				{
					ct_MathPr.defJc = CT_OMathJc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "preSp")
				{
					ct_MathPr.preSp = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "postSp")
				{
					ct_MathPr.postSp = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "interSp")
				{
					ct_MathPr.interSp = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "intraSp")
				{
					ct_MathPr.intraSp = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wrapIndent")
				{
					ct_MathPr.Item = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
					ct_MathPr.itemElementName = "wrapIndent";
				}
				else if (xmlNode.LocalName == "wrapRight")
				{
					ct_MathPr.Item = CT_OnOff.Parse(xmlNode, namespaceManager);
					ct_MathPr.itemElementName = "wrapRight";
				}
				else if (xmlNode.LocalName == "intLim")
				{
					ct_MathPr.intLim = CT_LimLoc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "naryLim")
				{
					ct_MathPr.naryLim = CT_LimLoc.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_MathPr;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000227A0 File Offset: 0x000209A0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.mathFont != null)
			{
				this.mathFont.Write(sw, "mathFont");
			}
			if (this.brkBin != null)
			{
				this.brkBin.Write(sw, "brkBin");
			}
			if (this.brkBinSub != null)
			{
				this.brkBinSub.Write(sw, "brkBinSub");
			}
			if (this.smallFrac != null)
			{
				this.smallFrac.Write(sw, "smallFrac");
			}
			if (this.dispDef != null)
			{
				this.dispDef.Write(sw, "dispDef");
			}
			if (this.lMargin != null)
			{
				this.lMargin.Write(sw, "lMargin");
			}
			if (this.rMargin != null)
			{
				this.rMargin.Write(sw, "rMargin");
			}
			if (this.defJc != null)
			{
				this.defJc.Write(sw, "defJc");
			}
			if (this.preSp != null)
			{
				this.preSp.Write(sw, "preSp");
			}
			if (this.postSp != null)
			{
				this.postSp.Write(sw, "postSp");
			}
			if (this.interSp != null)
			{
				this.interSp.Write(sw, "interSp");
			}
			if (this.intraSp != null)
			{
				this.intraSp.Write(sw, "intraSp");
			}
			if (this.Item != null)
			{
				if (this.itemElementName == "wrapIndent")
				{
					((CT_TwipsMeasure)this.itemField).Write(sw, this.itemElementName);
				}
				else
				{
					((CT_OnOff)this.itemField).Write(sw, this.itemElementName);
				}
			}
			if (this.intLim != null)
			{
				this.intLim.Write(sw, "intLim");
			}
			if (this.naryLim != null)
			{
				this.naryLim.Write(sw, "naryLim");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x00022982 File Offset: 0x00020B82
		// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x0002298A File Offset: 0x00020B8A
		[XmlElement(Order = 0)]
		public CT_String mathFont
		{
			get
			{
				return this.mathFontField;
			}
			set
			{
				this.mathFontField = value;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x00022993 File Offset: 0x00020B93
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0002299B File Offset: 0x00020B9B
		[XmlElement(Order = 1)]
		public CT_BreakBin brkBin
		{
			get
			{
				return this.brkBinField;
			}
			set
			{
				this.brkBinField = value;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x000229A4 File Offset: 0x00020BA4
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x000229AC File Offset: 0x00020BAC
		[XmlElement(Order = 2)]
		public CT_BreakBinSub brkBinSub
		{
			get
			{
				return this.brkBinSubField;
			}
			set
			{
				this.brkBinSubField = value;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x000229B5 File Offset: 0x00020BB5
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x000229BD File Offset: 0x00020BBD
		[XmlElement(Order = 3)]
		public CT_OnOff smallFrac
		{
			get
			{
				return this.smallFracField;
			}
			set
			{
				this.smallFracField = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x000229C6 File Offset: 0x00020BC6
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x000229CE File Offset: 0x00020BCE
		[XmlElement(Order = 4)]
		public CT_OnOff dispDef
		{
			get
			{
				return this.dispDefField;
			}
			set
			{
				this.dispDefField = value;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x000229D7 File Offset: 0x00020BD7
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x000229DF File Offset: 0x00020BDF
		[XmlElement(Order = 5)]
		public CT_TwipsMeasure lMargin
		{
			get
			{
				return this.lMarginField;
			}
			set
			{
				this.lMarginField = value;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x000229E8 File Offset: 0x00020BE8
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x000229F0 File Offset: 0x00020BF0
		[XmlElement(Order = 6)]
		public CT_TwipsMeasure rMargin
		{
			get
			{
				return this.rMarginField;
			}
			set
			{
				this.rMarginField = value;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x000229F9 File Offset: 0x00020BF9
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x00022A01 File Offset: 0x00020C01
		[XmlElement(Order = 7)]
		public CT_OMathJc defJc
		{
			get
			{
				return this.defJcField;
			}
			set
			{
				this.defJcField = value;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00022A0A File Offset: 0x00020C0A
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x00022A12 File Offset: 0x00020C12
		[XmlElement(Order = 8)]
		public CT_TwipsMeasure preSp
		{
			get
			{
				return this.preSpField;
			}
			set
			{
				this.preSpField = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00022A1B File Offset: 0x00020C1B
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x00022A23 File Offset: 0x00020C23
		[XmlElement(Order = 9)]
		public CT_TwipsMeasure postSp
		{
			get
			{
				return this.postSpField;
			}
			set
			{
				this.postSpField = value;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00022A2C File Offset: 0x00020C2C
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x00022A34 File Offset: 0x00020C34
		[XmlElement(Order = 10)]
		public CT_TwipsMeasure interSp
		{
			get
			{
				return this.interSpField;
			}
			set
			{
				this.interSpField = value;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00022A3D File Offset: 0x00020C3D
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x00022A45 File Offset: 0x00020C45
		[XmlElement(Order = 11)]
		public CT_TwipsMeasure intraSp
		{
			get
			{
				return this.intraSpField;
			}
			set
			{
				this.intraSpField = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00022A4E File Offset: 0x00020C4E
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x00022A56 File Offset: 0x00020C56
		[XmlElement("wrapIndent", typeof(CT_TwipsMeasure), Order = 12)]
		[XmlElement("wrapRight", typeof(CT_OnOff), Order = 12)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00022A5F File Offset: 0x00020C5F
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x00022A67 File Offset: 0x00020C67
		[XmlElement(Order = 13)]
		public CT_LimLoc intLim
		{
			get
			{
				return this.intLimField;
			}
			set
			{
				this.intLimField = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00022A70 File Offset: 0x00020C70
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x00022A78 File Offset: 0x00020C78
		[XmlElement(Order = 14)]
		public CT_LimLoc naryLim
		{
			get
			{
				return this.naryLimField;
			}
			set
			{
				this.naryLimField = value;
			}
		}

		// Token: 0x040008AF RID: 2223
		private CT_String mathFontField;

		// Token: 0x040008B0 RID: 2224
		private CT_BreakBin brkBinField;

		// Token: 0x040008B1 RID: 2225
		private CT_BreakBinSub brkBinSubField;

		// Token: 0x040008B2 RID: 2226
		private CT_OnOff smallFracField;

		// Token: 0x040008B3 RID: 2227
		private CT_OnOff dispDefField;

		// Token: 0x040008B4 RID: 2228
		private CT_TwipsMeasure lMarginField;

		// Token: 0x040008B5 RID: 2229
		private CT_TwipsMeasure rMarginField;

		// Token: 0x040008B6 RID: 2230
		private CT_OMathJc defJcField;

		// Token: 0x040008B7 RID: 2231
		private CT_TwipsMeasure preSpField;

		// Token: 0x040008B8 RID: 2232
		private CT_TwipsMeasure postSpField;

		// Token: 0x040008B9 RID: 2233
		private CT_TwipsMeasure interSpField;

		// Token: 0x040008BA RID: 2234
		private CT_TwipsMeasure intraSpField;

		// Token: 0x040008BB RID: 2235
		private object itemField;

		// Token: 0x040008BC RID: 2236
		private string itemElementName;

		// Token: 0x040008BD RID: 2237
		private CT_LimLoc intLimField;

		// Token: 0x040008BE RID: 2238
		private CT_LimLoc naryLimField;
	}
}
