using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000616 RID: 1558
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RPr
	{
		// Token: 0x06004002 RID: 16386 RVA: 0x00096C34 File Offset: 0x00094E34
		public static CT_RPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RPr ct_RPr = new CT_RPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rStyle")
				{
					ct_RPr.rStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rFonts")
				{
					ct_RPr.rFonts = CT_Fonts.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_RPr.b = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bCs")
				{
					ct_RPr.bCs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "i")
				{
					ct_RPr.i = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "iCs")
				{
					ct_RPr.iCs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "caps")
				{
					ct_RPr.caps = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smallCaps")
				{
					ct_RPr.smallCaps = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strike")
				{
					ct_RPr.strike = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dstrike")
				{
					ct_RPr.dstrike = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outline")
				{
					ct_RPr.outline = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_RPr.shadow = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "emboss")
				{
					ct_RPr.emboss = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "imprint")
				{
					ct_RPr.imprint = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noProof")
				{
					ct_RPr.noProof = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "snapToGrid")
				{
					ct_RPr.snapToGrid = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vanish")
				{
					ct_RPr.vanish = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webHidden")
				{
					ct_RPr.webHidden = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_RPr.color = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spacing")
				{
					ct_RPr.spacing = CT_SignedTwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "w")
				{
					ct_RPr.w = CT_TextScale.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "kern")
				{
					ct_RPr.kern = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "position")
				{
					ct_RPr.position = CT_SignedHpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sz")
				{
					ct_RPr.sz = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "szCs")
				{
					ct_RPr.szCs = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "highlight")
				{
					ct_RPr.highlight = CT_Highlight.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "u")
				{
					ct_RPr.u = CT_Underline.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effect")
				{
					ct_RPr.effect = CT_TextEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bdr")
				{
					ct_RPr.bdr = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_RPr.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fitText")
				{
					ct_RPr.fitText = CT_FitText.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vertAlign")
				{
					ct_RPr.vertAlign = CT_VerticalAlignRun.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rtl")
				{
					ct_RPr.rtl = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cs")
				{
					ct_RPr.cs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "em")
				{
					ct_RPr.em = CT_Em.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lang")
				{
					ct_RPr.lang = CT_Language.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "eastAsianLayout")
				{
					ct_RPr.eastAsianLayout = CT_EastAsianLayout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "specVanish")
				{
					ct_RPr.specVanish = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_RPr.oMath = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rPrChange")
				{
					ct_RPr.rPrChange = CT_RPrChange.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RPr;
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x00097238 File Offset: 0x00095438
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.rStyle != null)
			{
				this.rStyle.Write(sw, "rStyle");
			}
			if (this.rFonts != null)
			{
				this.rFonts.Write(sw, "rFonts");
			}
			if (this.b != null)
			{
				this.b.Write(sw, "b");
			}
			if (this.bCs != null)
			{
				this.bCs.Write(sw, "bCs");
			}
			if (this.i != null)
			{
				this.i.Write(sw, "i");
			}
			if (this.iCs != null)
			{
				this.iCs.Write(sw, "iCs");
			}
			if (this.caps != null)
			{
				this.caps.Write(sw, "caps");
			}
			if (this.smallCaps != null)
			{
				this.smallCaps.Write(sw, "smallCaps");
			}
			if (this.strike != null)
			{
				this.strike.Write(sw, "strike");
			}
			if (this.dstrike != null)
			{
				this.dstrike.Write(sw, "dstrike");
			}
			if (this.outline != null)
			{
				this.outline.Write(sw, "outline");
			}
			if (this.shadow != null)
			{
				this.shadow.Write(sw, "shadow");
			}
			if (this.emboss != null)
			{
				this.emboss.Write(sw, "emboss");
			}
			if (this.imprint != null)
			{
				this.imprint.Write(sw, "imprint");
			}
			if (this.noProof != null)
			{
				this.noProof.Write(sw, "noProof");
			}
			if (this.snapToGrid != null)
			{
				this.snapToGrid.Write(sw, "snapToGrid");
			}
			if (this.vanish != null)
			{
				this.vanish.Write(sw, "vanish");
			}
			if (this.webHidden != null)
			{
				this.webHidden.Write(sw, "webHidden");
			}
			if (this.color != null)
			{
				this.color.Write(sw, "color");
			}
			if (this.spacing != null)
			{
				this.spacing.Write(sw, "spacing");
			}
			if (this.w != null)
			{
				this.w.Write(sw, "w");
			}
			if (this.kern != null)
			{
				this.kern.Write(sw, "kern");
			}
			if (this.position != null)
			{
				this.position.Write(sw, "position");
			}
			if (this.sz != null)
			{
				this.sz.Write(sw, "sz");
			}
			if (this.szCs != null)
			{
				this.szCs.Write(sw, "szCs");
			}
			if (this.highlight != null)
			{
				this.highlight.Write(sw, "highlight");
			}
			if (this.u != null)
			{
				this.u.Write(sw, "u");
			}
			if (this.effect != null)
			{
				this.effect.Write(sw, "effect");
			}
			if (this.bdr != null)
			{
				this.bdr.Write(sw, "bdr");
			}
			if (this.shd != null)
			{
				this.shd.Write(sw, "shd");
			}
			if (this.fitText != null)
			{
				this.fitText.Write(sw, "fitText");
			}
			if (this.vertAlign != null)
			{
				this.vertAlign.Write(sw, "vertAlign");
			}
			if (this.rtl != null)
			{
				this.rtl.Write(sw, "rtl");
			}
			if (this.cs != null)
			{
				this.cs.Write(sw, "cs");
			}
			if (this.em != null)
			{
				this.em.Write(sw, "em");
			}
			if (this.lang != null)
			{
				this.lang.Write(sw, "lang");
			}
			if (this.eastAsianLayout != null)
			{
				this.eastAsianLayout.Write(sw, "eastAsianLayout");
			}
			if (this.specVanish != null)
			{
				this.specVanish.Write(sw, "specVanish");
			}
			if (this.oMath != null)
			{
				this.oMath.Write(sw, "oMath");
			}
			if (this.rPrChange != null)
			{
				this.rPrChange.Write(sw, "rPrChange");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x06004004 RID: 16388 RVA: 0x0009765A File Offset: 0x0009585A
		// (set) Token: 0x06004005 RID: 16389 RVA: 0x00097662 File Offset: 0x00095862
		[XmlElement(Order = 0)]
		public CT_String rStyle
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

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x06004006 RID: 16390 RVA: 0x0009766B File Offset: 0x0009586B
		// (set) Token: 0x06004007 RID: 16391 RVA: 0x00097673 File Offset: 0x00095873
		[XmlElement(Order = 1)]
		public CT_Fonts rFonts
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

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x06004008 RID: 16392 RVA: 0x0009767C File Offset: 0x0009587C
		// (set) Token: 0x06004009 RID: 16393 RVA: 0x00097684 File Offset: 0x00095884
		[XmlElement(Order = 2)]
		public CT_OnOff b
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

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x0600400A RID: 16394 RVA: 0x0009768D File Offset: 0x0009588D
		// (set) Token: 0x0600400B RID: 16395 RVA: 0x00097695 File Offset: 0x00095895
		[XmlElement(Order = 3)]
		public CT_OnOff bCs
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

		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x0600400C RID: 16396 RVA: 0x0009769E File Offset: 0x0009589E
		// (set) Token: 0x0600400D RID: 16397 RVA: 0x000976A6 File Offset: 0x000958A6
		[XmlElement(Order = 4)]
		public CT_OnOff i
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

		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x0600400E RID: 16398 RVA: 0x000976AF File Offset: 0x000958AF
		// (set) Token: 0x0600400F RID: 16399 RVA: 0x000976B7 File Offset: 0x000958B7
		[XmlElement(Order = 5)]
		public CT_OnOff iCs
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

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x000976C0 File Offset: 0x000958C0
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x000976C8 File Offset: 0x000958C8
		[XmlElement(Order = 6)]
		public CT_OnOff caps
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

		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x000976D1 File Offset: 0x000958D1
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x000976D9 File Offset: 0x000958D9
		[XmlElement(Order = 7)]
		public CT_OnOff smallCaps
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

		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x06004014 RID: 16404 RVA: 0x000976E2 File Offset: 0x000958E2
		// (set) Token: 0x06004015 RID: 16405 RVA: 0x000976EA File Offset: 0x000958EA
		[XmlElement(Order = 8)]
		public CT_OnOff strike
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

		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x06004016 RID: 16406 RVA: 0x000976F3 File Offset: 0x000958F3
		// (set) Token: 0x06004017 RID: 16407 RVA: 0x000976FB File Offset: 0x000958FB
		[XmlElement(Order = 9)]
		public CT_OnOff dstrike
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

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x06004018 RID: 16408 RVA: 0x00097704 File Offset: 0x00095904
		// (set) Token: 0x06004019 RID: 16409 RVA: 0x0009770C File Offset: 0x0009590C
		[XmlElement(Order = 10)]
		public CT_OnOff outline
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

		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x0600401A RID: 16410 RVA: 0x00097715 File Offset: 0x00095915
		// (set) Token: 0x0600401B RID: 16411 RVA: 0x0009771D File Offset: 0x0009591D
		[XmlElement(Order = 11)]
		public CT_OnOff shadow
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

		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x00097726 File Offset: 0x00095926
		// (set) Token: 0x0600401D RID: 16413 RVA: 0x0009772E File Offset: 0x0009592E
		[XmlElement(Order = 12)]
		public CT_OnOff emboss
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

		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x0600401E RID: 16414 RVA: 0x00097737 File Offset: 0x00095937
		// (set) Token: 0x0600401F RID: 16415 RVA: 0x0009773F File Offset: 0x0009593F
		[XmlElement(Order = 13)]
		public CT_OnOff imprint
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

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x00097748 File Offset: 0x00095948
		// (set) Token: 0x06004021 RID: 16417 RVA: 0x00097750 File Offset: 0x00095950
		[XmlElement(Order = 14)]
		public CT_OnOff noProof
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

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x00097759 File Offset: 0x00095959
		// (set) Token: 0x06004023 RID: 16419 RVA: 0x00097761 File Offset: 0x00095961
		[XmlElement(Order = 15)]
		public CT_OnOff snapToGrid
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

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x06004024 RID: 16420 RVA: 0x0009776A File Offset: 0x0009596A
		// (set) Token: 0x06004025 RID: 16421 RVA: 0x00097772 File Offset: 0x00095972
		[XmlElement(Order = 16)]
		public CT_OnOff vanish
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

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x0009777B File Offset: 0x0009597B
		// (set) Token: 0x06004027 RID: 16423 RVA: 0x00097783 File Offset: 0x00095983
		[XmlElement(Order = 17)]
		public CT_OnOff webHidden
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

		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x06004028 RID: 16424 RVA: 0x0009778C File Offset: 0x0009598C
		// (set) Token: 0x06004029 RID: 16425 RVA: 0x00097794 File Offset: 0x00095994
		[XmlElement(Order = 18)]
		public CT_Color color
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

		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x0600402A RID: 16426 RVA: 0x0009779D File Offset: 0x0009599D
		// (set) Token: 0x0600402B RID: 16427 RVA: 0x000977A5 File Offset: 0x000959A5
		[XmlElement(Order = 19)]
		public CT_SignedTwipsMeasure spacing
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

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x0600402C RID: 16428 RVA: 0x000977AE File Offset: 0x000959AE
		// (set) Token: 0x0600402D RID: 16429 RVA: 0x000977B6 File Offset: 0x000959B6
		[XmlElement(Order = 20)]
		public CT_TextScale w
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

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x0600402E RID: 16430 RVA: 0x000977BF File Offset: 0x000959BF
		// (set) Token: 0x0600402F RID: 16431 RVA: 0x000977C7 File Offset: 0x000959C7
		[XmlElement(Order = 21)]
		public CT_HpsMeasure kern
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

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x06004030 RID: 16432 RVA: 0x000977D0 File Offset: 0x000959D0
		// (set) Token: 0x06004031 RID: 16433 RVA: 0x000977D8 File Offset: 0x000959D8
		[XmlElement(Order = 22)]
		public CT_SignedHpsMeasure position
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

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x06004032 RID: 16434 RVA: 0x000977E1 File Offset: 0x000959E1
		// (set) Token: 0x06004033 RID: 16435 RVA: 0x000977E9 File Offset: 0x000959E9
		[XmlElement(Order = 23)]
		public CT_HpsMeasure sz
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

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x06004034 RID: 16436 RVA: 0x000977F2 File Offset: 0x000959F2
		// (set) Token: 0x06004035 RID: 16437 RVA: 0x000977FA File Offset: 0x000959FA
		[XmlElement(Order = 24)]
		public CT_HpsMeasure szCs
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

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x06004036 RID: 16438 RVA: 0x00097803 File Offset: 0x00095A03
		// (set) Token: 0x06004037 RID: 16439 RVA: 0x0009780B File Offset: 0x00095A0B
		[XmlElement(Order = 25)]
		public CT_Highlight highlight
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

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x06004038 RID: 16440 RVA: 0x00097814 File Offset: 0x00095A14
		// (set) Token: 0x06004039 RID: 16441 RVA: 0x0009781C File Offset: 0x00095A1C
		[XmlElement(Order = 26)]
		public CT_Underline u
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

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x0600403A RID: 16442 RVA: 0x00097825 File Offset: 0x00095A25
		// (set) Token: 0x0600403B RID: 16443 RVA: 0x0009782D File Offset: 0x00095A2D
		[XmlElement(Order = 27)]
		public CT_TextEffect effect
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

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x0600403C RID: 16444 RVA: 0x00097836 File Offset: 0x00095A36
		// (set) Token: 0x0600403D RID: 16445 RVA: 0x0009783E File Offset: 0x00095A3E
		[XmlElement(Order = 28)]
		public CT_Border bdr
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

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x0600403E RID: 16446 RVA: 0x00097847 File Offset: 0x00095A47
		// (set) Token: 0x0600403F RID: 16447 RVA: 0x0009784F File Offset: 0x00095A4F
		[XmlElement(Order = 29)]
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

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x06004040 RID: 16448 RVA: 0x00097858 File Offset: 0x00095A58
		// (set) Token: 0x06004041 RID: 16449 RVA: 0x00097860 File Offset: 0x00095A60
		[XmlElement(Order = 30)]
		public CT_FitText fitText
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

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x06004042 RID: 16450 RVA: 0x00097869 File Offset: 0x00095A69
		// (set) Token: 0x06004043 RID: 16451 RVA: 0x00097871 File Offset: 0x00095A71
		[XmlElement(Order = 31)]
		public CT_VerticalAlignRun vertAlign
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

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x06004044 RID: 16452 RVA: 0x0009787A File Offset: 0x00095A7A
		// (set) Token: 0x06004045 RID: 16453 RVA: 0x00097882 File Offset: 0x00095A82
		[XmlElement(Order = 32)]
		public CT_OnOff rtl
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

		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x0009788B File Offset: 0x00095A8B
		// (set) Token: 0x06004047 RID: 16455 RVA: 0x00097893 File Offset: 0x00095A93
		[XmlElement(Order = 33)]
		public CT_OnOff cs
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

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x06004048 RID: 16456 RVA: 0x0009789C File Offset: 0x00095A9C
		// (set) Token: 0x06004049 RID: 16457 RVA: 0x000978A4 File Offset: 0x00095AA4
		[XmlElement(Order = 34)]
		public CT_Em em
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

		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x0600404A RID: 16458 RVA: 0x000978AD File Offset: 0x00095AAD
		// (set) Token: 0x0600404B RID: 16459 RVA: 0x000978B5 File Offset: 0x00095AB5
		[XmlElement(Order = 35)]
		public CT_Language lang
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

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x0600404C RID: 16460 RVA: 0x000978BE File Offset: 0x00095ABE
		// (set) Token: 0x0600404D RID: 16461 RVA: 0x000978C6 File Offset: 0x00095AC6
		[XmlElement(Order = 36)]
		public CT_EastAsianLayout eastAsianLayout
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

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x0600404E RID: 16462 RVA: 0x000978CF File Offset: 0x00095ACF
		// (set) Token: 0x0600404F RID: 16463 RVA: 0x000978D7 File Offset: 0x00095AD7
		[XmlElement(Order = 37)]
		public CT_OnOff specVanish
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

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x06004050 RID: 16464 RVA: 0x000978E0 File Offset: 0x00095AE0
		// (set) Token: 0x06004051 RID: 16465 RVA: 0x000978E8 File Offset: 0x00095AE8
		[XmlElement(Order = 38)]
		public CT_OnOff oMath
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

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x06004052 RID: 16466 RVA: 0x000978F1 File Offset: 0x00095AF1
		// (set) Token: 0x06004053 RID: 16467 RVA: 0x000978F9 File Offset: 0x00095AF9
		[XmlElement(Order = 39)]
		public CT_RPrChange rPrChange
		{
			get
			{
				return this.rPrChangeField;
			}
			set
			{
				this.rPrChangeField = value;
			}
		}

		// Token: 0x06004054 RID: 16468 RVA: 0x00097902 File Offset: 0x00095B02
		public bool IsSetLang()
		{
			return this.langField != null;
		}

		// Token: 0x06004055 RID: 16469 RVA: 0x00097910 File Offset: 0x00095B10
		public CT_Language AddNewLang()
		{
			if (this.langField == null)
			{
				this.langField = new CT_Language();
			}
			return this.langField;
		}

		// Token: 0x06004056 RID: 16470 RVA: 0x0009792B File Offset: 0x00095B2B
		public CT_Fonts AddNewRFonts()
		{
			if (this.rFontsField == null)
			{
				this.rFontsField = new CT_Fonts();
			}
			return this.rFontsField;
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x00097946 File Offset: 0x00095B46
		public CT_OnOff AddNewB()
		{
			if (this.bField == null)
			{
				this.bField = new CT_OnOff();
			}
			return this.bField;
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x00097961 File Offset: 0x00095B61
		public CT_OnOff AddNewBCs()
		{
			if (this.bCsField == null)
			{
				this.bCsField = new CT_OnOff();
			}
			return this.bCsField;
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x0009797C File Offset: 0x00095B7C
		public CT_Color AddNewColor()
		{
			if (this.colorField == null)
			{
				this.colorField = new CT_Color();
			}
			return this.colorField;
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x00097997 File Offset: 0x00095B97
		public CT_HpsMeasure AddNewSz()
		{
			if (this.szField == null)
			{
				this.szField = new CT_HpsMeasure();
			}
			return this.szField;
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x000979B2 File Offset: 0x00095BB2
		public CT_HpsMeasure AddNewSzCs()
		{
			if (this.szCsField == null)
			{
				this.szCsField = new CT_HpsMeasure();
			}
			return this.szCsField;
		}

		// Token: 0x0600405C RID: 16476 RVA: 0x000979CD File Offset: 0x00095BCD
		public bool IsSetPosition()
		{
			return this.positionField != null && !string.IsNullOrEmpty(this.positionField.val);
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x000979EC File Offset: 0x00095BEC
		public CT_SignedHpsMeasure AddNewPosition()
		{
			if (this.positionField == null)
			{
				this.positionField = new CT_SignedHpsMeasure();
			}
			return this.positionField;
		}

		// Token: 0x0600405E RID: 16478 RVA: 0x00097A07 File Offset: 0x00095C07
		public bool IsSetB()
		{
			return this.bField != null;
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x00097A15 File Offset: 0x00095C15
		public bool IsSetI()
		{
			return this.iField != null;
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x00097A23 File Offset: 0x00095C23
		public CT_OnOff AddNewI()
		{
			if (this.iField == null)
			{
				this.iField = new CT_OnOff();
			}
			return this.iField;
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x00097A3E File Offset: 0x00095C3E
		public void AddNewNoProof()
		{
			if (this.noProofField == null)
			{
				this.noProofField = new CT_OnOff();
			}
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x00097A53 File Offset: 0x00095C53
		public bool IsSetU()
		{
			return this.uField != null && this.uField.val != ST_Underline.none;
		}

		// Token: 0x06004063 RID: 16483 RVA: 0x00097A71 File Offset: 0x00095C71
		public CT_Underline AddNewU()
		{
			if (this.uField == null)
			{
				this.uField = new CT_Underline();
			}
			return this.uField;
		}

		// Token: 0x06004064 RID: 16484 RVA: 0x00097A8C File Offset: 0x00095C8C
		public bool IsSetStrike()
		{
			return this.strike != null;
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x00097A9A File Offset: 0x00095C9A
		public CT_OnOff AddNewStrike()
		{
			if (this.strikeField == null)
			{
				this.strikeField = new CT_OnOff();
			}
			return this.strikeField;
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x00097AB5 File Offset: 0x00095CB5
		public bool IsSetVertAlign()
		{
			return this.vertAlignField != null;
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x00097AC3 File Offset: 0x00095CC3
		public CT_VerticalAlignRun AddNewVertAlign()
		{
			if (this.vertAlignField == null)
			{
				this.vertAlignField = new CT_VerticalAlignRun();
			}
			return this.vertAlignField;
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x00097ADE File Offset: 0x00095CDE
		public bool IsSetRFonts()
		{
			return this.rFontsField != null;
		}

		// Token: 0x06004069 RID: 16489 RVA: 0x00097AEC File Offset: 0x00095CEC
		public bool IsSetSz()
		{
			return this.szField != null && this.szField.val != 0UL;
		}

		// Token: 0x0600406A RID: 16490 RVA: 0x00097B0A File Offset: 0x00095D0A
		public bool IsSetColor()
		{
			return this.colorField != null && !string.IsNullOrEmpty(this.colorField.val);
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x00097B29 File Offset: 0x00095D29
		public bool IsSetDstrike()
		{
			return this.dstrikeField != null;
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x00097B37 File Offset: 0x00095D37
		public CT_OnOff AddNewDstrike()
		{
			if (this.dstrikeField == null)
			{
				this.dstrikeField = new CT_OnOff();
			}
			return this.dstrikeField;
		}

		// Token: 0x0600406D RID: 16493 RVA: 0x00097B52 File Offset: 0x00095D52
		public bool IsSetEmboss()
		{
			return this.embossField != null;
		}

		// Token: 0x0600406E RID: 16494 RVA: 0x00097B60 File Offset: 0x00095D60
		public CT_OnOff AddNewEmboss()
		{
			if (this.embossField == null)
			{
				this.embossField = new CT_OnOff();
			}
			return this.embossField;
		}

		// Token: 0x0600406F RID: 16495 RVA: 0x00097B7B File Offset: 0x00095D7B
		public bool IsSetImprint()
		{
			return this.imprintField != null;
		}

		// Token: 0x06004070 RID: 16496 RVA: 0x00097B89 File Offset: 0x00095D89
		public CT_OnOff AddNewImprint()
		{
			if (this.imprintField == null)
			{
				this.imprintField = new CT_OnOff();
			}
			return this.imprintField;
		}

		// Token: 0x06004071 RID: 16497 RVA: 0x00097BA4 File Offset: 0x00095DA4
		public bool IsSetShadow()
		{
			return this.shadowField != null;
		}

		// Token: 0x06004072 RID: 16498 RVA: 0x00097BB2 File Offset: 0x00095DB2
		public CT_OnOff AddNewShadow()
		{
			if (this.shadowField == null)
			{
				this.shadowField = new CT_OnOff();
			}
			return this.shadowField;
		}

		// Token: 0x06004073 RID: 16499 RVA: 0x00097BCD File Offset: 0x00095DCD
		public bool IsSetCaps()
		{
			return this.capsField != null;
		}

		// Token: 0x06004074 RID: 16500 RVA: 0x00097BDB File Offset: 0x00095DDB
		public CT_OnOff AddNewCaps()
		{
			if (this.capsField == null)
			{
				this.capsField = new CT_OnOff();
			}
			return this.capsField;
		}

		// Token: 0x06004075 RID: 16501 RVA: 0x00097BF6 File Offset: 0x00095DF6
		public bool IsSetSmallCaps()
		{
			return this.smallCapsField != null;
		}

		// Token: 0x06004076 RID: 16502 RVA: 0x00097C04 File Offset: 0x00095E04
		public CT_OnOff AddNewSmallCaps()
		{
			if (this.smallCapsField == null)
			{
				this.smallCapsField = new CT_OnOff();
			}
			return this.smallCapsField;
		}

		// Token: 0x06004077 RID: 16503 RVA: 0x00097C1F File Offset: 0x00095E1F
		public bool IsSetKern()
		{
			return this.kernField != null;
		}

		// Token: 0x06004078 RID: 16504 RVA: 0x00097C2D File Offset: 0x00095E2D
		public CT_HpsMeasure AddNewKern()
		{
			if (this.kernField == null)
			{
				this.kernField = new CT_HpsMeasure();
			}
			return this.kernField;
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x00097C48 File Offset: 0x00095E48
		public bool IsSetSpacing()
		{
			return this.spacingField != null;
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x00097C56 File Offset: 0x00095E56
		public CT_SignedTwipsMeasure AddNewSpacing()
		{
			if (this.spacingField == null)
			{
				this.spacingField = new CT_SignedTwipsMeasure();
			}
			return this.spacingField;
		}

		// Token: 0x040028BF RID: 10431
		private CT_String rStyleField;

		// Token: 0x040028C0 RID: 10432
		private CT_Fonts rFontsField;

		// Token: 0x040028C1 RID: 10433
		private CT_OnOff bField;

		// Token: 0x040028C2 RID: 10434
		private CT_OnOff bCsField;

		// Token: 0x040028C3 RID: 10435
		private CT_OnOff iField;

		// Token: 0x040028C4 RID: 10436
		private CT_OnOff iCsField;

		// Token: 0x040028C5 RID: 10437
		private CT_OnOff capsField;

		// Token: 0x040028C6 RID: 10438
		private CT_OnOff smallCapsField;

		// Token: 0x040028C7 RID: 10439
		private CT_OnOff strikeField;

		// Token: 0x040028C8 RID: 10440
		private CT_OnOff dstrikeField;

		// Token: 0x040028C9 RID: 10441
		private CT_OnOff outlineField;

		// Token: 0x040028CA RID: 10442
		private CT_OnOff shadowField;

		// Token: 0x040028CB RID: 10443
		private CT_OnOff embossField;

		// Token: 0x040028CC RID: 10444
		private CT_OnOff imprintField;

		// Token: 0x040028CD RID: 10445
		private CT_OnOff noProofField;

		// Token: 0x040028CE RID: 10446
		private CT_OnOff snapToGridField;

		// Token: 0x040028CF RID: 10447
		private CT_OnOff vanishField;

		// Token: 0x040028D0 RID: 10448
		private CT_OnOff webHiddenField;

		// Token: 0x040028D1 RID: 10449
		private CT_Color colorField;

		// Token: 0x040028D2 RID: 10450
		private CT_SignedTwipsMeasure spacingField;

		// Token: 0x040028D3 RID: 10451
		private CT_TextScale wField;

		// Token: 0x040028D4 RID: 10452
		private CT_HpsMeasure kernField;

		// Token: 0x040028D5 RID: 10453
		private CT_SignedHpsMeasure positionField;

		// Token: 0x040028D6 RID: 10454
		private CT_HpsMeasure szField;

		// Token: 0x040028D7 RID: 10455
		private CT_HpsMeasure szCsField;

		// Token: 0x040028D8 RID: 10456
		private CT_Highlight highlightField;

		// Token: 0x040028D9 RID: 10457
		private CT_Underline uField;

		// Token: 0x040028DA RID: 10458
		private CT_TextEffect effectField;

		// Token: 0x040028DB RID: 10459
		private CT_Border bdrField;

		// Token: 0x040028DC RID: 10460
		private CT_Shd shdField;

		// Token: 0x040028DD RID: 10461
		private CT_FitText fitTextField;

		// Token: 0x040028DE RID: 10462
		private CT_VerticalAlignRun vertAlignField;

		// Token: 0x040028DF RID: 10463
		private CT_OnOff rtlField;

		// Token: 0x040028E0 RID: 10464
		private CT_OnOff csField;

		// Token: 0x040028E1 RID: 10465
		private CT_Em emField;

		// Token: 0x040028E2 RID: 10466
		private CT_Language langField;

		// Token: 0x040028E3 RID: 10467
		private CT_EastAsianLayout eastAsianLayoutField;

		// Token: 0x040028E4 RID: 10468
		private CT_OnOff specVanishField;

		// Token: 0x040028E5 RID: 10469
		private CT_OnOff oMathField;

		// Token: 0x040028E6 RID: 10470
		private CT_RPrChange rPrChangeField;
	}
}
