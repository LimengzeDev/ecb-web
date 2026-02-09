using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200061C RID: 1564
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RPrOriginal
	{
		// Token: 0x17001889 RID: 6281
		// (get) Token: 0x060040E4 RID: 16612 RVA: 0x00099B73 File Offset: 0x00097D73
		// (set) Token: 0x060040E5 RID: 16613 RVA: 0x00099B7B File Offset: 0x00097D7B
		public List<CT_SignedTwipsMeasure> spacing
		{
			get
			{
				return this.spacingField;
			}
			set
			{
				this.spacingField = value;
			}
		}

		// Token: 0x1700188A RID: 6282
		// (get) Token: 0x060040E6 RID: 16614 RVA: 0x00099B84 File Offset: 0x00097D84
		// (set) Token: 0x060040E7 RID: 16615 RVA: 0x00099B8C File Offset: 0x00097D8C
		public List<CT_VerticalAlignRun> vertAlign
		{
			get
			{
				return this.vertAlignField;
			}
			set
			{
				this.vertAlignField = value;
			}
		}

		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x060040E8 RID: 16616 RVA: 0x00099B95 File Offset: 0x00097D95
		// (set) Token: 0x060040E9 RID: 16617 RVA: 0x00099B9D File Offset: 0x00097D9D
		public List<CT_TextScale> w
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

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x060040EA RID: 16618 RVA: 0x00099BA6 File Offset: 0x00097DA6
		// (set) Token: 0x060040EB RID: 16619 RVA: 0x00099BAE File Offset: 0x00097DAE
		public List<CT_OnOff> noProof
		{
			get
			{
				return this.noProofField;
			}
			set
			{
				this.noProofField = value;
			}
		}

		// Token: 0x1700188D RID: 6285
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x00099BB7 File Offset: 0x00097DB7
		// (set) Token: 0x060040ED RID: 16621 RVA: 0x00099BBF File Offset: 0x00097DBF
		public List<CT_OnOff> snapToGrid
		{
			get
			{
				return this.snapToGridField;
			}
			set
			{
				this.snapToGridField = value;
			}
		}

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x060040EE RID: 16622 RVA: 0x00099BC8 File Offset: 0x00097DC8
		// (set) Token: 0x060040EF RID: 16623 RVA: 0x00099BD0 File Offset: 0x00097DD0
		public List<CT_Language> lang
		{
			get
			{
				return this.langField;
			}
			set
			{
				this.langField = value;
			}
		}

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x060040F0 RID: 16624 RVA: 0x00099BD9 File Offset: 0x00097DD9
		// (set) Token: 0x060040F1 RID: 16625 RVA: 0x00099BE1 File Offset: 0x00097DE1
		public List<CT_HpsMeasure> kern
		{
			get
			{
				return this.kernField;
			}
			set
			{
				this.kernField = value;
			}
		}

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x060040F2 RID: 16626 RVA: 0x00099BEA File Offset: 0x00097DEA
		// (set) Token: 0x060040F3 RID: 16627 RVA: 0x00099BF2 File Offset: 0x00097DF2
		public List<CT_OnOff> outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x060040F4 RID: 16628 RVA: 0x00099BFB File Offset: 0x00097DFB
		// (set) Token: 0x060040F5 RID: 16629 RVA: 0x00099C03 File Offset: 0x00097E03
		public List<CT_SignedHpsMeasure> position
		{
			get
			{
				return this.positionField;
			}
			set
			{
				this.positionField = value;
			}
		}

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x00099C0C File Offset: 0x00097E0C
		// (set) Token: 0x060040F7 RID: 16631 RVA: 0x00099C14 File Offset: 0x00097E14
		public List<CT_Fonts> rFonts
		{
			get
			{
				return this.rFontsField;
			}
			set
			{
				this.rFontsField = value;
			}
		}

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x00099C1D File Offset: 0x00097E1D
		// (set) Token: 0x060040F9 RID: 16633 RVA: 0x00099C25 File Offset: 0x00097E25
		public List<CT_String> rStyle
		{
			get
			{
				return this.rStyleField;
			}
			set
			{
				this.rStyleField = value;
			}
		}

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x00099C2E File Offset: 0x00097E2E
		// (set) Token: 0x060040FB RID: 16635 RVA: 0x00099C36 File Offset: 0x00097E36
		public List<CT_OnOff> rtl
		{
			get
			{
				return this.rtlField;
			}
			set
			{
				this.rtlField = value;
			}
		}

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x060040FC RID: 16636 RVA: 0x00099C3F File Offset: 0x00097E3F
		// (set) Token: 0x060040FD RID: 16637 RVA: 0x00099C47 File Offset: 0x00097E47
		public List<CT_OnOff> shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x060040FE RID: 16638 RVA: 0x00099C50 File Offset: 0x00097E50
		// (set) Token: 0x060040FF RID: 16639 RVA: 0x00099C58 File Offset: 0x00097E58
		public List<CT_OnOff> strike
		{
			get
			{
				return this.strikeField;
			}
			set
			{
				this.strikeField = value;
			}
		}

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x06004100 RID: 16640 RVA: 0x00099C61 File Offset: 0x00097E61
		// (set) Token: 0x06004101 RID: 16641 RVA: 0x00099C69 File Offset: 0x00097E69
		public List<CT_Shd> shd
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

		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x06004102 RID: 16642 RVA: 0x00099C72 File Offset: 0x00097E72
		// (set) Token: 0x06004103 RID: 16643 RVA: 0x00099C7A File Offset: 0x00097E7A
		public List<CT_HpsMeasure> sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
			}
		}

		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x06004104 RID: 16644 RVA: 0x00099C83 File Offset: 0x00097E83
		// (set) Token: 0x06004105 RID: 16645 RVA: 0x00099C8B File Offset: 0x00097E8B
		public List<CT_HpsMeasure> szCs
		{
			get
			{
				return this.szCsField;
			}
			set
			{
				this.szCsField = value;
			}
		}

		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x06004106 RID: 16646 RVA: 0x00099C94 File Offset: 0x00097E94
		// (set) Token: 0x06004107 RID: 16647 RVA: 0x00099C9C File Offset: 0x00097E9C
		public List<CT_OnOff> smallCaps
		{
			get
			{
				return this.smallCapsField;
			}
			set
			{
				this.smallCapsField = value;
			}
		}

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x06004108 RID: 16648 RVA: 0x00099CA5 File Offset: 0x00097EA5
		// (set) Token: 0x06004109 RID: 16649 RVA: 0x00099CAD File Offset: 0x00097EAD
		public List<CT_Underline> u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
			}
		}

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x0600410A RID: 16650 RVA: 0x00099CB6 File Offset: 0x00097EB6
		// (set) Token: 0x0600410B RID: 16651 RVA: 0x00099CBE File Offset: 0x00097EBE
		public List<CT_OnOff> vanish
		{
			get
			{
				return this.vanishField;
			}
			set
			{
				this.vanishField = value;
			}
		}

		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x0600410C RID: 16652 RVA: 0x00099CC7 File Offset: 0x00097EC7
		// (set) Token: 0x0600410D RID: 16653 RVA: 0x00099CCF File Offset: 0x00097ECF
		public List<CT_OnOff> oMath
		{
			get
			{
				return this.oMathField;
			}
			set
			{
				this.oMathField = value;
			}
		}

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x0600410E RID: 16654 RVA: 0x00099CD8 File Offset: 0x00097ED8
		// (set) Token: 0x0600410F RID: 16655 RVA: 0x00099CE0 File Offset: 0x00097EE0
		public List<CT_OnOff> webHidden
		{
			get
			{
				return this.webHiddenField;
			}
			set
			{
				this.webHiddenField = value;
			}
		}

		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x06004110 RID: 16656 RVA: 0x00099CE9 File Offset: 0x00097EE9
		// (set) Token: 0x06004111 RID: 16657 RVA: 0x00099CF1 File Offset: 0x00097EF1
		public List<CT_OnOff> specVanish
		{
			get
			{
				return this.specVanishField;
			}
			set
			{
				this.specVanishField = value;
			}
		}

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x06004112 RID: 16658 RVA: 0x00099CFA File Offset: 0x00097EFA
		// (set) Token: 0x06004113 RID: 16659 RVA: 0x00099D02 File Offset: 0x00097F02
		public List<CT_OnOff> b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x06004114 RID: 16660 RVA: 0x00099D0B File Offset: 0x00097F0B
		// (set) Token: 0x06004115 RID: 16661 RVA: 0x00099D13 File Offset: 0x00097F13
		public List<CT_OnOff> bCs
		{
			get
			{
				return this.bCsField;
			}
			set
			{
				this.bCsField = value;
			}
		}

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x06004116 RID: 16662 RVA: 0x00099D1C File Offset: 0x00097F1C
		// (set) Token: 0x06004117 RID: 16663 RVA: 0x00099D24 File Offset: 0x00097F24
		public List<CT_Border> bdr
		{
			get
			{
				return this.bdrField;
			}
			set
			{
				this.bdrField = value;
			}
		}

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x06004118 RID: 16664 RVA: 0x00099D2D File Offset: 0x00097F2D
		// (set) Token: 0x06004119 RID: 16665 RVA: 0x00099D35 File Offset: 0x00097F35
		public List<CT_OnOff> caps
		{
			get
			{
				return this.capsField;
			}
			set
			{
				this.capsField = value;
			}
		}

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x0600411A RID: 16666 RVA: 0x00099D3E File Offset: 0x00097F3E
		// (set) Token: 0x0600411B RID: 16667 RVA: 0x00099D46 File Offset: 0x00097F46
		public List<CT_Color> color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x0600411C RID: 16668 RVA: 0x00099D4F File Offset: 0x00097F4F
		// (set) Token: 0x0600411D RID: 16669 RVA: 0x00099D57 File Offset: 0x00097F57
		public List<CT_OnOff> cs
		{
			get
			{
				return this.csField;
			}
			set
			{
				this.csField = value;
			}
		}

		// Token: 0x170018A6 RID: 6310
		// (get) Token: 0x0600411E RID: 16670 RVA: 0x00099D60 File Offset: 0x00097F60
		// (set) Token: 0x0600411F RID: 16671 RVA: 0x00099D68 File Offset: 0x00097F68
		public List<CT_OnOff> dstrike
		{
			get
			{
				return this.dstrikeField;
			}
			set
			{
				this.dstrikeField = value;
			}
		}

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x06004120 RID: 16672 RVA: 0x00099D71 File Offset: 0x00097F71
		// (set) Token: 0x06004121 RID: 16673 RVA: 0x00099D79 File Offset: 0x00097F79
		public List<CT_EastAsianLayout> eastAsianLayout
		{
			get
			{
				return this.eastAsianLayoutField;
			}
			set
			{
				this.eastAsianLayoutField = value;
			}
		}

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x06004122 RID: 16674 RVA: 0x00099D82 File Offset: 0x00097F82
		// (set) Token: 0x06004123 RID: 16675 RVA: 0x00099D8A File Offset: 0x00097F8A
		public List<CT_TextEffect> effect
		{
			get
			{
				return this.effectField;
			}
			set
			{
				this.effectField = value;
			}
		}

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x00099D93 File Offset: 0x00097F93
		// (set) Token: 0x06004125 RID: 16677 RVA: 0x00099D9B File Offset: 0x00097F9B
		public List<CT_Em> em
		{
			get
			{
				return this.emField;
			}
			set
			{
				this.emField = value;
			}
		}

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x00099DA4 File Offset: 0x00097FA4
		// (set) Token: 0x06004127 RID: 16679 RVA: 0x00099DAC File Offset: 0x00097FAC
		public List<CT_OnOff> emboss
		{
			get
			{
				return this.embossField;
			}
			set
			{
				this.embossField = value;
			}
		}

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x06004128 RID: 16680 RVA: 0x00099DB5 File Offset: 0x00097FB5
		// (set) Token: 0x06004129 RID: 16681 RVA: 0x00099DBD File Offset: 0x00097FBD
		public List<CT_FitText> fitText
		{
			get
			{
				return this.fitTextField;
			}
			set
			{
				this.fitTextField = value;
			}
		}

		// Token: 0x170018AC RID: 6316
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x00099DC6 File Offset: 0x00097FC6
		// (set) Token: 0x0600412B RID: 16683 RVA: 0x00099DCE File Offset: 0x00097FCE
		public List<CT_Highlight> highlight
		{
			get
			{
				return this.highlightField;
			}
			set
			{
				this.highlightField = value;
			}
		}

		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x00099DD7 File Offset: 0x00097FD7
		// (set) Token: 0x0600412D RID: 16685 RVA: 0x00099DDF File Offset: 0x00097FDF
		public List<CT_OnOff> i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x00099DE8 File Offset: 0x00097FE8
		// (set) Token: 0x0600412F RID: 16687 RVA: 0x00099DF0 File Offset: 0x00097FF0
		public List<CT_OnOff> iCs
		{
			get
			{
				return this.iCsField;
			}
			set
			{
				this.iCsField = value;
			}
		}

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x06004130 RID: 16688 RVA: 0x00099DF9 File Offset: 0x00097FF9
		// (set) Token: 0x06004131 RID: 16689 RVA: 0x00099E01 File Offset: 0x00098001
		public List<CT_OnOff> imprint
		{
			get
			{
				return this.imprintField;
			}
			set
			{
				this.imprintField = value;
			}
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x00099E0C File Offset: 0x0009800C
		public static CT_RPrOriginal Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RPrOriginal ct_RPrOriginal = new CT_RPrOriginal();
			ct_RPrOriginal.spacing = new List<CT_SignedTwipsMeasure>();
			ct_RPrOriginal.vertAlign = new List<CT_VerticalAlignRun>();
			ct_RPrOriginal.w = new List<CT_TextScale>();
			ct_RPrOriginal.noProof = new List<CT_OnOff>();
			ct_RPrOriginal.snapToGrid = new List<CT_OnOff>();
			ct_RPrOriginal.lang = new List<CT_Language>();
			ct_RPrOriginal.kern = new List<CT_HpsMeasure>();
			ct_RPrOriginal.outline = new List<CT_OnOff>();
			ct_RPrOriginal.position = new List<CT_SignedHpsMeasure>();
			ct_RPrOriginal.rFonts = new List<CT_Fonts>();
			ct_RPrOriginal.rStyle = new List<CT_String>();
			ct_RPrOriginal.rtl = new List<CT_OnOff>();
			ct_RPrOriginal.shadow = new List<CT_OnOff>();
			ct_RPrOriginal.strike = new List<CT_OnOff>();
			ct_RPrOriginal.shd = new List<CT_Shd>();
			ct_RPrOriginal.sz = new List<CT_HpsMeasure>();
			ct_RPrOriginal.szCs = new List<CT_HpsMeasure>();
			ct_RPrOriginal.smallCaps = new List<CT_OnOff>();
			ct_RPrOriginal.u = new List<CT_Underline>();
			ct_RPrOriginal.vanish = new List<CT_OnOff>();
			ct_RPrOriginal.oMath = new List<CT_OnOff>();
			ct_RPrOriginal.webHidden = new List<CT_OnOff>();
			ct_RPrOriginal.specVanish = new List<CT_OnOff>();
			ct_RPrOriginal.b = new List<CT_OnOff>();
			ct_RPrOriginal.bCs = new List<CT_OnOff>();
			ct_RPrOriginal.bdr = new List<CT_Border>();
			ct_RPrOriginal.caps = new List<CT_OnOff>();
			ct_RPrOriginal.color = new List<CT_Color>();
			ct_RPrOriginal.cs = new List<CT_OnOff>();
			ct_RPrOriginal.dstrike = new List<CT_OnOff>();
			ct_RPrOriginal.eastAsianLayout = new List<CT_EastAsianLayout>();
			ct_RPrOriginal.effect = new List<CT_TextEffect>();
			ct_RPrOriginal.em = new List<CT_Em>();
			ct_RPrOriginal.emboss = new List<CT_OnOff>();
			ct_RPrOriginal.fitText = new List<CT_FitText>();
			ct_RPrOriginal.highlight = new List<CT_Highlight>();
			ct_RPrOriginal.i = new List<CT_OnOff>();
			ct_RPrOriginal.iCs = new List<CT_OnOff>();
			ct_RPrOriginal.imprint = new List<CT_OnOff>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spacing")
				{
					ct_RPrOriginal.spacing.Add(CT_SignedTwipsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "vertAlign")
				{
					ct_RPrOriginal.vertAlign.Add(CT_VerticalAlignRun.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "w")
				{
					ct_RPrOriginal.w.Add(CT_TextScale.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "noProof")
				{
					ct_RPrOriginal.noProof.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "snapToGrid")
				{
					ct_RPrOriginal.snapToGrid.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "lang")
				{
					ct_RPrOriginal.lang.Add(CT_Language.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "kern")
				{
					ct_RPrOriginal.kern.Add(CT_HpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "outline")
				{
					ct_RPrOriginal.outline.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "position")
				{
					ct_RPrOriginal.position.Add(CT_SignedHpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rFonts")
				{
					ct_RPrOriginal.rFonts.Add(CT_Fonts.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rStyle")
				{
					ct_RPrOriginal.rStyle.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rtl")
				{
					ct_RPrOriginal.rtl.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_RPrOriginal.shadow.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "strike")
				{
					ct_RPrOriginal.strike.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_RPrOriginal.shd.Add(CT_Shd.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "sz")
				{
					ct_RPrOriginal.sz.Add(CT_HpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "szCs")
				{
					ct_RPrOriginal.szCs.Add(CT_HpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "smallCaps")
				{
					ct_RPrOriginal.smallCaps.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "u")
				{
					ct_RPrOriginal.u.Add(CT_Underline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "vanish")
				{
					ct_RPrOriginal.vanish.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_RPrOriginal.oMath.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "webHidden")
				{
					ct_RPrOriginal.webHidden.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "specVanish")
				{
					ct_RPrOriginal.specVanish.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_RPrOriginal.b.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bCs")
				{
					ct_RPrOriginal.bCs.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bdr")
				{
					ct_RPrOriginal.bdr.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "caps")
				{
					ct_RPrOriginal.caps.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_RPrOriginal.color.Add(CT_Color.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "cs")
				{
					ct_RPrOriginal.cs.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "dstrike")
				{
					ct_RPrOriginal.dstrike.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "eastAsianLayout")
				{
					ct_RPrOriginal.eastAsianLayout.Add(CT_EastAsianLayout.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "effect")
				{
					ct_RPrOriginal.effect.Add(CT_TextEffect.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "em")
				{
					ct_RPrOriginal.em.Add(CT_Em.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "emboss")
				{
					ct_RPrOriginal.emboss.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "fitText")
				{
					ct_RPrOriginal.fitText.Add(CT_FitText.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "highlight")
				{
					ct_RPrOriginal.highlight.Add(CT_Highlight.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "i")
				{
					ct_RPrOriginal.i.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "iCs")
				{
					ct_RPrOriginal.iCs.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "imprint")
				{
					ct_RPrOriginal.imprint.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RPrOriginal;
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x0009A65C File Offset: 0x0009885C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.spacing != null)
			{
				foreach (CT_SignedTwipsMeasure ct_SignedTwipsMeasure in this.spacing)
				{
					ct_SignedTwipsMeasure.Write(sw, "spacing");
				}
			}
			if (this.vertAlign != null)
			{
				foreach (CT_VerticalAlignRun ct_VerticalAlignRun in this.vertAlign)
				{
					ct_VerticalAlignRun.Write(sw, "vertAlign");
				}
			}
			if (this.w != null)
			{
				foreach (CT_TextScale ct_TextScale in this.w)
				{
					ct_TextScale.Write(sw, "w");
				}
			}
			if (this.noProof != null)
			{
				foreach (CT_OnOff ct_OnOff in this.noProof)
				{
					ct_OnOff.Write(sw, "noProof");
				}
			}
			if (this.snapToGrid != null)
			{
				foreach (CT_OnOff ct_OnOff2 in this.snapToGrid)
				{
					ct_OnOff2.Write(sw, "snapToGrid");
				}
			}
			if (this.lang != null)
			{
				foreach (CT_Language ct_Language in this.lang)
				{
					ct_Language.Write(sw, "lang");
				}
			}
			if (this.kern != null)
			{
				foreach (CT_HpsMeasure ct_HpsMeasure in this.kern)
				{
					ct_HpsMeasure.Write(sw, "kern");
				}
			}
			if (this.outline != null)
			{
				foreach (CT_OnOff ct_OnOff3 in this.outline)
				{
					ct_OnOff3.Write(sw, "outline");
				}
			}
			if (this.position != null)
			{
				foreach (CT_SignedHpsMeasure ct_SignedHpsMeasure in this.position)
				{
					ct_SignedHpsMeasure.Write(sw, "position");
				}
			}
			if (this.rFonts != null)
			{
				foreach (CT_Fonts ct_Fonts in this.rFonts)
				{
					ct_Fonts.Write(sw, "rFonts");
				}
			}
			if (this.rStyle != null)
			{
				foreach (CT_String ct_String in this.rStyle)
				{
					ct_String.Write(sw, "rStyle");
				}
			}
			if (this.rtl != null)
			{
				foreach (CT_OnOff ct_OnOff4 in this.rtl)
				{
					ct_OnOff4.Write(sw, "rtl");
				}
			}
			if (this.shadow != null)
			{
				foreach (CT_OnOff ct_OnOff5 in this.shadow)
				{
					ct_OnOff5.Write(sw, "shadow");
				}
			}
			if (this.strike != null)
			{
				foreach (CT_OnOff ct_OnOff6 in this.strike)
				{
					ct_OnOff6.Write(sw, "strike");
				}
			}
			if (this.shd != null)
			{
				foreach (CT_Shd ct_Shd in this.shd)
				{
					ct_Shd.Write(sw, "shd");
				}
			}
			if (this.sz != null)
			{
				foreach (CT_HpsMeasure ct_HpsMeasure2 in this.sz)
				{
					ct_HpsMeasure2.Write(sw, "sz");
				}
			}
			if (this.szCs != null)
			{
				foreach (CT_HpsMeasure ct_HpsMeasure3 in this.szCs)
				{
					ct_HpsMeasure3.Write(sw, "szCs");
				}
			}
			if (this.smallCaps != null)
			{
				foreach (CT_OnOff ct_OnOff7 in this.smallCaps)
				{
					ct_OnOff7.Write(sw, "smallCaps");
				}
			}
			if (this.u != null)
			{
				foreach (CT_Underline ct_Underline in this.u)
				{
					ct_Underline.Write(sw, "u");
				}
			}
			if (this.vanish != null)
			{
				foreach (CT_OnOff ct_OnOff8 in this.vanish)
				{
					ct_OnOff8.Write(sw, "vanish");
				}
			}
			if (this.oMath != null)
			{
				foreach (CT_OnOff ct_OnOff9 in this.oMath)
				{
					ct_OnOff9.Write(sw, "oMath");
				}
			}
			if (this.webHidden != null)
			{
				foreach (CT_OnOff ct_OnOff10 in this.webHidden)
				{
					ct_OnOff10.Write(sw, "webHidden");
				}
			}
			if (this.specVanish != null)
			{
				foreach (CT_OnOff ct_OnOff11 in this.specVanish)
				{
					ct_OnOff11.Write(sw, "specVanish");
				}
			}
			if (this.b != null)
			{
				foreach (CT_OnOff ct_OnOff12 in this.b)
				{
					ct_OnOff12.Write(sw, "b");
				}
			}
			if (this.bCs != null)
			{
				foreach (CT_OnOff ct_OnOff13 in this.bCs)
				{
					ct_OnOff13.Write(sw, "bCs");
				}
			}
			if (this.bdr != null)
			{
				foreach (CT_Border ct_Border in this.bdr)
				{
					ct_Border.Write(sw, "bdr");
				}
			}
			if (this.caps != null)
			{
				foreach (CT_OnOff ct_OnOff14 in this.caps)
				{
					ct_OnOff14.Write(sw, "caps");
				}
			}
			if (this.color != null)
			{
				foreach (CT_Color ct_Color in this.color)
				{
					ct_Color.Write(sw, "color");
				}
			}
			if (this.cs != null)
			{
				foreach (CT_OnOff ct_OnOff15 in this.cs)
				{
					ct_OnOff15.Write(sw, "cs");
				}
			}
			if (this.dstrike != null)
			{
				foreach (CT_OnOff ct_OnOff16 in this.dstrike)
				{
					ct_OnOff16.Write(sw, "dstrike");
				}
			}
			if (this.eastAsianLayout != null)
			{
				foreach (CT_EastAsianLayout ct_EastAsianLayout in this.eastAsianLayout)
				{
					ct_EastAsianLayout.Write(sw, "eastAsianLayout");
				}
			}
			if (this.effect != null)
			{
				foreach (CT_TextEffect ct_TextEffect in this.effect)
				{
					ct_TextEffect.Write(sw, "effect");
				}
			}
			if (this.em != null)
			{
				foreach (CT_Em ct_Em in this.em)
				{
					ct_Em.Write(sw, "em");
				}
			}
			if (this.emboss != null)
			{
				foreach (CT_OnOff ct_OnOff17 in this.emboss)
				{
					ct_OnOff17.Write(sw, "emboss");
				}
			}
			if (this.fitText != null)
			{
				foreach (CT_FitText ct_FitText in this.fitText)
				{
					ct_FitText.Write(sw, "fitText");
				}
			}
			if (this.highlight != null)
			{
				foreach (CT_Highlight ct_Highlight in this.highlight)
				{
					ct_Highlight.Write(sw, "highlight");
				}
			}
			if (this.i != null)
			{
				foreach (CT_OnOff ct_OnOff18 in this.i)
				{
					ct_OnOff18.Write(sw, "i");
				}
			}
			if (this.iCs != null)
			{
				foreach (CT_OnOff ct_OnOff19 in this.iCs)
				{
					ct_OnOff19.Write(sw, "iCs");
				}
			}
			if (this.imprint != null)
			{
				foreach (CT_OnOff ct_OnOff20 in this.imprint)
				{
					ct_OnOff20.Write(sw, "imprint");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x0400293D RID: 10557
		private List<CT_SignedTwipsMeasure> spacingField;

		// Token: 0x0400293E RID: 10558
		private List<CT_VerticalAlignRun> vertAlignField;

		// Token: 0x0400293F RID: 10559
		private List<CT_TextScale> wField;

		// Token: 0x04002940 RID: 10560
		private List<CT_OnOff> noProofField;

		// Token: 0x04002941 RID: 10561
		private List<CT_OnOff> snapToGridField;

		// Token: 0x04002942 RID: 10562
		private List<CT_Language> langField;

		// Token: 0x04002943 RID: 10563
		private List<CT_HpsMeasure> kernField;

		// Token: 0x04002944 RID: 10564
		private List<CT_OnOff> outlineField;

		// Token: 0x04002945 RID: 10565
		private List<CT_SignedHpsMeasure> positionField;

		// Token: 0x04002946 RID: 10566
		private List<CT_Fonts> rFontsField;

		// Token: 0x04002947 RID: 10567
		private List<CT_String> rStyleField;

		// Token: 0x04002948 RID: 10568
		private List<CT_OnOff> rtlField;

		// Token: 0x04002949 RID: 10569
		private List<CT_OnOff> shadowField;

		// Token: 0x0400294A RID: 10570
		private List<CT_OnOff> strikeField;

		// Token: 0x0400294B RID: 10571
		private List<CT_Shd> shdField;

		// Token: 0x0400294C RID: 10572
		private List<CT_HpsMeasure> szField;

		// Token: 0x0400294D RID: 10573
		private List<CT_HpsMeasure> szCsField;

		// Token: 0x0400294E RID: 10574
		private List<CT_OnOff> smallCapsField;

		// Token: 0x0400294F RID: 10575
		private List<CT_Underline> uField;

		// Token: 0x04002950 RID: 10576
		private List<CT_OnOff> vanishField;

		// Token: 0x04002951 RID: 10577
		private List<CT_OnOff> oMathField;

		// Token: 0x04002952 RID: 10578
		private List<CT_OnOff> webHiddenField;

		// Token: 0x04002953 RID: 10579
		private List<CT_OnOff> specVanishField;

		// Token: 0x04002954 RID: 10580
		private List<CT_OnOff> bField;

		// Token: 0x04002955 RID: 10581
		private List<CT_OnOff> bCsField;

		// Token: 0x04002956 RID: 10582
		private List<CT_Border> bdrField;

		// Token: 0x04002957 RID: 10583
		private List<CT_OnOff> capsField;

		// Token: 0x04002958 RID: 10584
		private List<CT_Color> colorField;

		// Token: 0x04002959 RID: 10585
		private List<CT_OnOff> csField;

		// Token: 0x0400295A RID: 10586
		private List<CT_OnOff> dstrikeField;

		// Token: 0x0400295B RID: 10587
		private List<CT_EastAsianLayout> eastAsianLayoutField;

		// Token: 0x0400295C RID: 10588
		private List<CT_TextEffect> effectField;

		// Token: 0x0400295D RID: 10589
		private List<CT_Em> emField;

		// Token: 0x0400295E RID: 10590
		private List<CT_OnOff> embossField;

		// Token: 0x0400295F RID: 10591
		private List<CT_FitText> fitTextField;

		// Token: 0x04002960 RID: 10592
		private List<CT_Highlight> highlightField;

		// Token: 0x04002961 RID: 10593
		private List<CT_OnOff> iField;

		// Token: 0x04002962 RID: 10594
		private List<CT_OnOff> iCsField;

		// Token: 0x04002963 RID: 10595
		private List<CT_OnOff> imprintField;
	}
}
