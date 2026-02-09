using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000618 RID: 1560
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ParaRPrOriginal
	{
		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x06004081 RID: 16513 RVA: 0x00097DEB File Offset: 0x00095FEB
		// (set) Token: 0x06004082 RID: 16514 RVA: 0x00097DF3 File Offset: 0x00095FF3
		[XmlElement(Order = 0)]
		public CT_TrackChange ins
		{
			get
			{
				return this.insField;
			}
			set
			{
				this.insField = value;
			}
		}

		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x06004083 RID: 16515 RVA: 0x00097DFC File Offset: 0x00095FFC
		// (set) Token: 0x06004084 RID: 16516 RVA: 0x00097E04 File Offset: 0x00096004
		[XmlElement(Order = 1)]
		public CT_TrackChange del
		{
			get
			{
				return this.delField;
			}
			set
			{
				this.delField = value;
			}
		}

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x06004085 RID: 16517 RVA: 0x00097E0D File Offset: 0x0009600D
		// (set) Token: 0x06004086 RID: 16518 RVA: 0x00097E15 File Offset: 0x00096015
		[XmlElement(Order = 2)]
		public CT_TrackChange moveFrom
		{
			get
			{
				return this.moveFromField;
			}
			set
			{
				this.moveFromField = value;
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x06004087 RID: 16519 RVA: 0x00097E1E File Offset: 0x0009601E
		// (set) Token: 0x06004088 RID: 16520 RVA: 0x00097E26 File Offset: 0x00096026
		[XmlElement(Order = 3)]
		public CT_TrackChange moveTo
		{
			get
			{
				return this.moveToField;
			}
			set
			{
				this.moveToField = value;
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x06004089 RID: 16521 RVA: 0x00097E2F File Offset: 0x0009602F
		// (set) Token: 0x0600408A RID: 16522 RVA: 0x00097E37 File Offset: 0x00096037
		[XmlElement(Order = 4)]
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

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x0600408B RID: 16523 RVA: 0x00097E40 File Offset: 0x00096040
		// (set) Token: 0x0600408C RID: 16524 RVA: 0x00097E48 File Offset: 0x00096048
		[XmlElement(Order = 4)]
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

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x0600408D RID: 16525 RVA: 0x00097E51 File Offset: 0x00096051
		// (set) Token: 0x0600408E RID: 16526 RVA: 0x00097E59 File Offset: 0x00096059
		[XmlElement(Order = 4)]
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

		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x0600408F RID: 16527 RVA: 0x00097E62 File Offset: 0x00096062
		// (set) Token: 0x06004090 RID: 16528 RVA: 0x00097E6A File Offset: 0x0009606A
		[XmlElement(Order = 4)]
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

		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x06004091 RID: 16529 RVA: 0x00097E73 File Offset: 0x00096073
		// (set) Token: 0x06004092 RID: 16530 RVA: 0x00097E7B File Offset: 0x0009607B
		[XmlElement(Order = 4)]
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

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x06004093 RID: 16531 RVA: 0x00097E84 File Offset: 0x00096084
		// (set) Token: 0x06004094 RID: 16532 RVA: 0x00097E8C File Offset: 0x0009608C
		[XmlElement(Order = 4)]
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

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x06004095 RID: 16533 RVA: 0x00097E95 File Offset: 0x00096095
		// (set) Token: 0x06004096 RID: 16534 RVA: 0x00097E9D File Offset: 0x0009609D
		[XmlElement(Order = 4)]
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

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x00097EA6 File Offset: 0x000960A6
		// (set) Token: 0x06004098 RID: 16536 RVA: 0x00097EAE File Offset: 0x000960AE
		[XmlElement(Order = 4)]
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

		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x06004099 RID: 16537 RVA: 0x00097EB7 File Offset: 0x000960B7
		// (set) Token: 0x0600409A RID: 16538 RVA: 0x00097EBF File Offset: 0x000960BF
		[XmlElement(Order = 4)]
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

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x0600409B RID: 16539 RVA: 0x00097EC8 File Offset: 0x000960C8
		// (set) Token: 0x0600409C RID: 16540 RVA: 0x00097ED0 File Offset: 0x000960D0
		[XmlElement(Order = 4)]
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

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x0600409D RID: 16541 RVA: 0x00097ED9 File Offset: 0x000960D9
		// (set) Token: 0x0600409E RID: 16542 RVA: 0x00097EE1 File Offset: 0x000960E1
		[XmlElement(Order = 4)]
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

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x00097EEA File Offset: 0x000960EA
		// (set) Token: 0x060040A0 RID: 16544 RVA: 0x00097EF2 File Offset: 0x000960F2
		[XmlElement(Order = 4)]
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

		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x060040A1 RID: 16545 RVA: 0x00097EFB File Offset: 0x000960FB
		// (set) Token: 0x060040A2 RID: 16546 RVA: 0x00097F03 File Offset: 0x00096103
		[XmlElement(Order = 4)]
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

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x060040A3 RID: 16547 RVA: 0x00097F0C File Offset: 0x0009610C
		// (set) Token: 0x060040A4 RID: 16548 RVA: 0x00097F14 File Offset: 0x00096114
		[XmlElement(Order = 4)]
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

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x060040A5 RID: 16549 RVA: 0x00097F1D File Offset: 0x0009611D
		// (set) Token: 0x060040A6 RID: 16550 RVA: 0x00097F25 File Offset: 0x00096125
		[XmlElement(Order = 4)]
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

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x060040A7 RID: 16551 RVA: 0x00097F2E File Offset: 0x0009612E
		// (set) Token: 0x060040A8 RID: 16552 RVA: 0x00097F36 File Offset: 0x00096136
		[XmlElement(Order = 4)]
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

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x060040A9 RID: 16553 RVA: 0x00097F3F File Offset: 0x0009613F
		// (set) Token: 0x060040AA RID: 16554 RVA: 0x00097F47 File Offset: 0x00096147
		[XmlElement(Order = 4)]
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

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x060040AB RID: 16555 RVA: 0x00097F50 File Offset: 0x00096150
		// (set) Token: 0x060040AC RID: 16556 RVA: 0x00097F58 File Offset: 0x00096158
		[XmlElement(Order = 4)]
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

		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x060040AD RID: 16557 RVA: 0x00097F61 File Offset: 0x00096161
		// (set) Token: 0x060040AE RID: 16558 RVA: 0x00097F69 File Offset: 0x00096169
		[XmlElement(Order = 4)]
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

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x060040AF RID: 16559 RVA: 0x00097F72 File Offset: 0x00096172
		// (set) Token: 0x060040B0 RID: 16560 RVA: 0x00097F7A File Offset: 0x0009617A
		[XmlElement(Order = 4)]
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

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x060040B1 RID: 16561 RVA: 0x00097F83 File Offset: 0x00096183
		// (set) Token: 0x060040B2 RID: 16562 RVA: 0x00097F8B File Offset: 0x0009618B
		[XmlElement(Order = 4)]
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

		// Token: 0x17001875 RID: 6261
		// (get) Token: 0x060040B3 RID: 16563 RVA: 0x00097F94 File Offset: 0x00096194
		// (set) Token: 0x060040B4 RID: 16564 RVA: 0x00097F9C File Offset: 0x0009619C
		[XmlElement(Order = 4)]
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

		// Token: 0x17001876 RID: 6262
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x00097FA5 File Offset: 0x000961A5
		// (set) Token: 0x060040B6 RID: 16566 RVA: 0x00097FAD File Offset: 0x000961AD
		[XmlElement(Order = 4)]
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

		// Token: 0x17001877 RID: 6263
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x00097FB6 File Offset: 0x000961B6
		// (set) Token: 0x060040B8 RID: 16568 RVA: 0x00097FBE File Offset: 0x000961BE
		[XmlElement(Order = 4)]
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

		// Token: 0x17001878 RID: 6264
		// (get) Token: 0x060040B9 RID: 16569 RVA: 0x00097FC7 File Offset: 0x000961C7
		// (set) Token: 0x060040BA RID: 16570 RVA: 0x00097FCF File Offset: 0x000961CF
		[XmlElement(Order = 4)]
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

		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x00097FD8 File Offset: 0x000961D8
		// (set) Token: 0x060040BC RID: 16572 RVA: 0x00097FE0 File Offset: 0x000961E0
		[XmlElement(Order = 4)]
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

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x060040BD RID: 16573 RVA: 0x00097FE9 File Offset: 0x000961E9
		// (set) Token: 0x060040BE RID: 16574 RVA: 0x00097FF1 File Offset: 0x000961F1
		[XmlElement(Order = 4)]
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

		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x060040BF RID: 16575 RVA: 0x00097FFA File Offset: 0x000961FA
		// (set) Token: 0x060040C0 RID: 16576 RVA: 0x00098002 File Offset: 0x00096202
		[XmlElement(Order = 4)]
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

		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x060040C1 RID: 16577 RVA: 0x0009800B File Offset: 0x0009620B
		// (set) Token: 0x060040C2 RID: 16578 RVA: 0x00098013 File Offset: 0x00096213
		[XmlElement(Order = 4)]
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

		// Token: 0x1700187D RID: 6269
		// (get) Token: 0x060040C3 RID: 16579 RVA: 0x0009801C File Offset: 0x0009621C
		// (set) Token: 0x060040C4 RID: 16580 RVA: 0x00098024 File Offset: 0x00096224
		[XmlElement(Order = 4)]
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

		// Token: 0x1700187E RID: 6270
		// (get) Token: 0x060040C5 RID: 16581 RVA: 0x0009802D File Offset: 0x0009622D
		// (set) Token: 0x060040C6 RID: 16582 RVA: 0x00098035 File Offset: 0x00096235
		[XmlElement(Order = 4)]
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

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x060040C7 RID: 16583 RVA: 0x0009803E File Offset: 0x0009623E
		// (set) Token: 0x060040C8 RID: 16584 RVA: 0x00098046 File Offset: 0x00096246
		[XmlElement(Order = 4)]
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

		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x060040C9 RID: 16585 RVA: 0x0009804F File Offset: 0x0009624F
		// (set) Token: 0x060040CA RID: 16586 RVA: 0x00098057 File Offset: 0x00096257
		[XmlElement(Order = 4)]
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

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x060040CB RID: 16587 RVA: 0x00098060 File Offset: 0x00096260
		// (set) Token: 0x060040CC RID: 16588 RVA: 0x00098068 File Offset: 0x00096268
		[XmlElement(Order = 4)]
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

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x060040CD RID: 16589 RVA: 0x00098071 File Offset: 0x00096271
		// (set) Token: 0x060040CE RID: 16590 RVA: 0x00098079 File Offset: 0x00096279
		[XmlElement(Order = 4)]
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

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x060040CF RID: 16591 RVA: 0x00098082 File Offset: 0x00096282
		// (set) Token: 0x060040D0 RID: 16592 RVA: 0x0009808A File Offset: 0x0009628A
		[XmlElement(Order = 4)]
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

		// Token: 0x17001884 RID: 6276
		// (get) Token: 0x060040D1 RID: 16593 RVA: 0x00098093 File Offset: 0x00096293
		// (set) Token: 0x060040D2 RID: 16594 RVA: 0x0009809B File Offset: 0x0009629B
		[XmlElement(Order = 4)]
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

		// Token: 0x17001885 RID: 6277
		// (get) Token: 0x060040D3 RID: 16595 RVA: 0x000980A4 File Offset: 0x000962A4
		// (set) Token: 0x060040D4 RID: 16596 RVA: 0x000980AC File Offset: 0x000962AC
		[XmlElement(Order = 4)]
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

		// Token: 0x17001886 RID: 6278
		// (get) Token: 0x060040D5 RID: 16597 RVA: 0x000980B5 File Offset: 0x000962B5
		// (set) Token: 0x060040D6 RID: 16598 RVA: 0x000980BD File Offset: 0x000962BD
		[XmlElement(Order = 4)]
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

		// Token: 0x060040D7 RID: 16599 RVA: 0x000980C8 File Offset: 0x000962C8
		public static CT_ParaRPrOriginal Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ParaRPrOriginal ct_ParaRPrOriginal = new CT_ParaRPrOriginal();
			ct_ParaRPrOriginal.webHidden = new List<CT_OnOff>();
			ct_ParaRPrOriginal.b = new List<CT_OnOff>();
			ct_ParaRPrOriginal.bCs = new List<CT_OnOff>();
			ct_ParaRPrOriginal.bdr = new List<CT_Border>();
			ct_ParaRPrOriginal.caps = new List<CT_OnOff>();
			ct_ParaRPrOriginal.color = new List<CT_Color>();
			ct_ParaRPrOriginal.cs = new List<CT_OnOff>();
			ct_ParaRPrOriginal.dstrike = new List<CT_OnOff>();
			ct_ParaRPrOriginal.eastAsianLayout = new List<CT_EastAsianLayout>();
			ct_ParaRPrOriginal.effect = new List<CT_TextEffect>();
			ct_ParaRPrOriginal.em = new List<CT_Em>();
			ct_ParaRPrOriginal.emboss = new List<CT_OnOff>();
			ct_ParaRPrOriginal.fitText = new List<CT_FitText>();
			ct_ParaRPrOriginal.highlight = new List<CT_Highlight>();
			ct_ParaRPrOriginal.i = new List<CT_OnOff>();
			ct_ParaRPrOriginal.iCs = new List<CT_OnOff>();
			ct_ParaRPrOriginal.imprint = new List<CT_OnOff>();
			ct_ParaRPrOriginal.kern = new List<CT_HpsMeasure>();
			ct_ParaRPrOriginal.lang = new List<CT_Language>();
			ct_ParaRPrOriginal.noProof = new List<CT_OnOff>();
			ct_ParaRPrOriginal.oMath = new List<CT_OnOff>();
			ct_ParaRPrOriginal.outline = new List<CT_OnOff>();
			ct_ParaRPrOriginal.position = new List<CT_SignedHpsMeasure>();
			ct_ParaRPrOriginal.rFonts = new List<CT_Fonts>();
			ct_ParaRPrOriginal.rStyle = new List<CT_String>();
			ct_ParaRPrOriginal.rtl = new List<CT_OnOff>();
			ct_ParaRPrOriginal.shadow = new List<CT_OnOff>();
			ct_ParaRPrOriginal.shd = new List<CT_Shd>();
			ct_ParaRPrOriginal.smallCaps = new List<CT_OnOff>();
			ct_ParaRPrOriginal.snapToGrid = new List<CT_OnOff>();
			ct_ParaRPrOriginal.spacing = new List<CT_SignedTwipsMeasure>();
			ct_ParaRPrOriginal.specVanish = new List<CT_OnOff>();
			ct_ParaRPrOriginal.strike = new List<CT_OnOff>();
			ct_ParaRPrOriginal.sz = new List<CT_HpsMeasure>();
			ct_ParaRPrOriginal.szCs = new List<CT_HpsMeasure>();
			ct_ParaRPrOriginal.u = new List<CT_Underline>();
			ct_ParaRPrOriginal.vanish = new List<CT_OnOff>();
			ct_ParaRPrOriginal.vertAlign = new List<CT_VerticalAlignRun>();
			ct_ParaRPrOriginal.w = new List<CT_TextScale>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ins")
				{
					ct_ParaRPrOriginal.ins = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_ParaRPrOriginal.del = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_ParaRPrOriginal.moveFrom = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_ParaRPrOriginal.moveTo = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webHidden")
				{
					ct_ParaRPrOriginal.webHidden.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_ParaRPrOriginal.b.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bCs")
				{
					ct_ParaRPrOriginal.bCs.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bdr")
				{
					ct_ParaRPrOriginal.bdr.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "caps")
				{
					ct_ParaRPrOriginal.caps.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_ParaRPrOriginal.color.Add(CT_Color.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "cs")
				{
					ct_ParaRPrOriginal.cs.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "dstrike")
				{
					ct_ParaRPrOriginal.dstrike.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "eastAsianLayout")
				{
					ct_ParaRPrOriginal.eastAsianLayout.Add(CT_EastAsianLayout.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "effect")
				{
					ct_ParaRPrOriginal.effect.Add(CT_TextEffect.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "em")
				{
					ct_ParaRPrOriginal.em.Add(CT_Em.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "emboss")
				{
					ct_ParaRPrOriginal.emboss.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "fitText")
				{
					ct_ParaRPrOriginal.fitText.Add(CT_FitText.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "highlight")
				{
					ct_ParaRPrOriginal.highlight.Add(CT_Highlight.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "i")
				{
					ct_ParaRPrOriginal.i.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "iCs")
				{
					ct_ParaRPrOriginal.iCs.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "imprint")
				{
					ct_ParaRPrOriginal.imprint.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "kern")
				{
					ct_ParaRPrOriginal.kern.Add(CT_HpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "lang")
				{
					ct_ParaRPrOriginal.lang.Add(CT_Language.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "noProof")
				{
					ct_ParaRPrOriginal.noProof.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_ParaRPrOriginal.oMath.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "outline")
				{
					ct_ParaRPrOriginal.outline.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "position")
				{
					ct_ParaRPrOriginal.position.Add(CT_SignedHpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rFonts")
				{
					ct_ParaRPrOriginal.rFonts.Add(CT_Fonts.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rStyle")
				{
					ct_ParaRPrOriginal.rStyle.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rtl")
				{
					ct_ParaRPrOriginal.rtl.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_ParaRPrOriginal.shadow.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_ParaRPrOriginal.shd.Add(CT_Shd.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "smallCaps")
				{
					ct_ParaRPrOriginal.smallCaps.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "snapToGrid")
				{
					ct_ParaRPrOriginal.snapToGrid.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "spacing")
				{
					ct_ParaRPrOriginal.spacing.Add(CT_SignedTwipsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "specVanish")
				{
					ct_ParaRPrOriginal.specVanish.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "strike")
				{
					ct_ParaRPrOriginal.strike.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "sz")
				{
					ct_ParaRPrOriginal.sz.Add(CT_HpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "szCs")
				{
					ct_ParaRPrOriginal.szCs.Add(CT_HpsMeasure.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "u")
				{
					ct_ParaRPrOriginal.u.Add(CT_Underline.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "vanish")
				{
					ct_ParaRPrOriginal.vanish.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "vertAlign")
				{
					ct_ParaRPrOriginal.vertAlign.Add(CT_VerticalAlignRun.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "w")
				{
					ct_ParaRPrOriginal.w.Add(CT_TextScale.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ParaRPrOriginal;
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x000989A8 File Offset: 0x00096BA8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}>", nodeName));
			if (this.ins != null)
			{
				this.ins.Write(sw, "ins");
			}
			if (this.del != null)
			{
				this.del.Write(sw, "del");
			}
			if (this.moveFrom != null)
			{
				this.moveFrom.Write(sw, "moveFrom");
			}
			if (this.moveTo != null)
			{
				this.moveTo.Write(sw, "moveTo");
			}
			if (this.webHidden != null)
			{
				foreach (CT_OnOff ct_OnOff in this.webHidden)
				{
					ct_OnOff.Write(sw, "webHidden");
				}
			}
			if (this.b != null)
			{
				foreach (CT_OnOff ct_OnOff2 in this.b)
				{
					ct_OnOff2.Write(sw, "b");
				}
			}
			if (this.bCs != null)
			{
				foreach (CT_OnOff ct_OnOff3 in this.bCs)
				{
					ct_OnOff3.Write(sw, "bCs");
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
				foreach (CT_OnOff ct_OnOff4 in this.caps)
				{
					ct_OnOff4.Write(sw, "caps");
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
				foreach (CT_OnOff ct_OnOff5 in this.cs)
				{
					ct_OnOff5.Write(sw, "cs");
				}
			}
			if (this.dstrike != null)
			{
				foreach (CT_OnOff ct_OnOff6 in this.dstrike)
				{
					ct_OnOff6.Write(sw, "dstrike");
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
				foreach (CT_OnOff ct_OnOff7 in this.emboss)
				{
					ct_OnOff7.Write(sw, "emboss");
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
				foreach (CT_OnOff ct_OnOff8 in this.i)
				{
					ct_OnOff8.Write(sw, "i");
				}
			}
			if (this.iCs != null)
			{
				foreach (CT_OnOff ct_OnOff9 in this.iCs)
				{
					ct_OnOff9.Write(sw, "iCs");
				}
			}
			if (this.imprint != null)
			{
				foreach (CT_OnOff ct_OnOff10 in this.imprint)
				{
					ct_OnOff10.Write(sw, "imprint");
				}
			}
			if (this.kern != null)
			{
				foreach (CT_HpsMeasure ct_HpsMeasure in this.kern)
				{
					ct_HpsMeasure.Write(sw, "kern");
				}
			}
			if (this.lang != null)
			{
				foreach (CT_Language ct_Language in this.lang)
				{
					ct_Language.Write(sw, "lang");
				}
			}
			if (this.noProof != null)
			{
				foreach (CT_OnOff ct_OnOff11 in this.noProof)
				{
					ct_OnOff11.Write(sw, "noProof");
				}
			}
			if (this.oMath != null)
			{
				foreach (CT_OnOff ct_OnOff12 in this.oMath)
				{
					ct_OnOff12.Write(sw, "oMath");
				}
			}
			if (this.outline != null)
			{
				foreach (CT_OnOff ct_OnOff13 in this.outline)
				{
					ct_OnOff13.Write(sw, "outline");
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
				foreach (CT_OnOff ct_OnOff14 in this.rtl)
				{
					ct_OnOff14.Write(sw, "rtl");
				}
			}
			if (this.shadow != null)
			{
				foreach (CT_OnOff ct_OnOff15 in this.shadow)
				{
					ct_OnOff15.Write(sw, "shadow");
				}
			}
			if (this.shd != null)
			{
				foreach (CT_Shd ct_Shd in this.shd)
				{
					ct_Shd.Write(sw, "shd");
				}
			}
			if (this.smallCaps != null)
			{
				foreach (CT_OnOff ct_OnOff16 in this.smallCaps)
				{
					ct_OnOff16.Write(sw, "smallCaps");
				}
			}
			if (this.snapToGrid != null)
			{
				foreach (CT_OnOff ct_OnOff17 in this.snapToGrid)
				{
					ct_OnOff17.Write(sw, "snapToGrid");
				}
			}
			if (this.spacing != null)
			{
				foreach (CT_SignedTwipsMeasure ct_SignedTwipsMeasure in this.spacing)
				{
					ct_SignedTwipsMeasure.Write(sw, "spacing");
				}
			}
			if (this.specVanish != null)
			{
				foreach (CT_OnOff ct_OnOff18 in this.specVanish)
				{
					ct_OnOff18.Write(sw, "specVanish");
				}
			}
			if (this.strike != null)
			{
				foreach (CT_OnOff ct_OnOff19 in this.strike)
				{
					ct_OnOff19.Write(sw, "strike");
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
			if (this.u != null)
			{
				foreach (CT_Underline ct_Underline in this.u)
				{
					ct_Underline.Write(sw, "u");
				}
			}
			if (this.vanish != null)
			{
				foreach (CT_OnOff ct_OnOff20 in this.vanish)
				{
					ct_OnOff20.Write(sw, "vanish");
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
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x040028E8 RID: 10472
		private CT_TrackChange insField;

		// Token: 0x040028E9 RID: 10473
		private CT_TrackChange delField;

		// Token: 0x040028EA RID: 10474
		private CT_TrackChange moveFromField;

		// Token: 0x040028EB RID: 10475
		private CT_TrackChange moveToField;

		// Token: 0x040028EC RID: 10476
		private List<CT_OnOff> webHiddenField;

		// Token: 0x040028ED RID: 10477
		private List<CT_OnOff> bField;

		// Token: 0x040028EE RID: 10478
		private List<CT_OnOff> bCsField;

		// Token: 0x040028EF RID: 10479
		private List<CT_Border> bdrField;

		// Token: 0x040028F0 RID: 10480
		private List<CT_OnOff> capsField;

		// Token: 0x040028F1 RID: 10481
		private List<CT_Color> colorField;

		// Token: 0x040028F2 RID: 10482
		private List<CT_OnOff> csField;

		// Token: 0x040028F3 RID: 10483
		private List<CT_OnOff> dstrikeField;

		// Token: 0x040028F4 RID: 10484
		private List<CT_EastAsianLayout> eastAsianLayoutField;

		// Token: 0x040028F5 RID: 10485
		private List<CT_TextEffect> effectField;

		// Token: 0x040028F6 RID: 10486
		private List<CT_Em> emField;

		// Token: 0x040028F7 RID: 10487
		private List<CT_OnOff> embossField;

		// Token: 0x040028F8 RID: 10488
		private List<CT_FitText> fitTextField;

		// Token: 0x040028F9 RID: 10489
		private List<CT_Highlight> highlightField;

		// Token: 0x040028FA RID: 10490
		private List<CT_OnOff> iField;

		// Token: 0x040028FB RID: 10491
		private List<CT_OnOff> iCsField;

		// Token: 0x040028FC RID: 10492
		private List<CT_OnOff> imprintField;

		// Token: 0x040028FD RID: 10493
		private List<CT_HpsMeasure> kernField;

		// Token: 0x040028FE RID: 10494
		private List<CT_Language> langField;

		// Token: 0x040028FF RID: 10495
		private List<CT_OnOff> noProofField;

		// Token: 0x04002900 RID: 10496
		private List<CT_OnOff> oMathField;

		// Token: 0x04002901 RID: 10497
		private List<CT_OnOff> outlineField;

		// Token: 0x04002902 RID: 10498
		private List<CT_SignedHpsMeasure> positionField;

		// Token: 0x04002903 RID: 10499
		private List<CT_Fonts> rFontsField;

		// Token: 0x04002904 RID: 10500
		private List<CT_String> rStyleField;

		// Token: 0x04002905 RID: 10501
		private List<CT_OnOff> rtlField;

		// Token: 0x04002906 RID: 10502
		private List<CT_OnOff> shadowField;

		// Token: 0x04002907 RID: 10503
		private List<CT_Shd> shdField;

		// Token: 0x04002908 RID: 10504
		private List<CT_OnOff> smallCapsField;

		// Token: 0x04002909 RID: 10505
		private List<CT_OnOff> snapToGridField;

		// Token: 0x0400290A RID: 10506
		private List<CT_SignedTwipsMeasure> spacingField;

		// Token: 0x0400290B RID: 10507
		private List<CT_OnOff> specVanishField;

		// Token: 0x0400290C RID: 10508
		private List<CT_OnOff> strikeField;

		// Token: 0x0400290D RID: 10509
		private List<CT_HpsMeasure> szField;

		// Token: 0x0400290E RID: 10510
		private List<CT_HpsMeasure> szCsField;

		// Token: 0x0400290F RID: 10511
		private List<CT_Underline> uField;

		// Token: 0x04002910 RID: 10512
		private List<CT_OnOff> vanishField;

		// Token: 0x04002911 RID: 10513
		private List<CT_VerticalAlignRun> vertAlignField;

		// Token: 0x04002912 RID: 10514
		private List<CT_TextScale> wField;
	}
}
