using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200060E RID: 1550
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_ParaRPr
	{
		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x06003ED8 RID: 16088 RVA: 0x00094047 File Offset: 0x00092247
		// (set) Token: 0x06003ED9 RID: 16089 RVA: 0x0009404F File Offset: 0x0009224F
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

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x06003EDA RID: 16090 RVA: 0x00094058 File Offset: 0x00092258
		// (set) Token: 0x06003EDB RID: 16091 RVA: 0x00094060 File Offset: 0x00092260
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

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x00094069 File Offset: 0x00092269
		// (set) Token: 0x06003EDD RID: 16093 RVA: 0x00094071 File Offset: 0x00092271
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

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x0009407A File Offset: 0x0009227A
		// (set) Token: 0x06003EDF RID: 16095 RVA: 0x00094082 File Offset: 0x00092282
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

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x0009408B File Offset: 0x0009228B
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x00094093 File Offset: 0x00092293
		[XmlElement(Order = 4)]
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

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x0009409C File Offset: 0x0009229C
		// (set) Token: 0x06003EE3 RID: 16099 RVA: 0x000940A4 File Offset: 0x000922A4
		[XmlElement(Order = 5)]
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

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x000940AD File Offset: 0x000922AD
		// (set) Token: 0x06003EE5 RID: 16101 RVA: 0x000940B5 File Offset: 0x000922B5
		[XmlElement(Order = 6)]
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

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x06003EE6 RID: 16102 RVA: 0x000940BE File Offset: 0x000922BE
		// (set) Token: 0x06003EE7 RID: 16103 RVA: 0x000940C6 File Offset: 0x000922C6
		[XmlElement(Order = 7)]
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

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x000940CF File Offset: 0x000922CF
		// (set) Token: 0x06003EE9 RID: 16105 RVA: 0x000940D7 File Offset: 0x000922D7
		[XmlElement(Order = 8)]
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

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x000940E0 File Offset: 0x000922E0
		// (set) Token: 0x06003EEB RID: 16107 RVA: 0x000940E8 File Offset: 0x000922E8
		[XmlElement(Order = 9)]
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

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x000940F1 File Offset: 0x000922F1
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x000940F9 File Offset: 0x000922F9
		[XmlElement(Order = 10)]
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

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x06003EEE RID: 16110 RVA: 0x00094102 File Offset: 0x00092302
		// (set) Token: 0x06003EEF RID: 16111 RVA: 0x0009410A File Offset: 0x0009230A
		[XmlElement(Order = 11)]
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

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x00094113 File Offset: 0x00092313
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x0009411B File Offset: 0x0009231B
		[XmlElement(Order = 12)]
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

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x00094124 File Offset: 0x00092324
		// (set) Token: 0x06003EF3 RID: 16115 RVA: 0x0009412C File Offset: 0x0009232C
		[XmlElement(Order = 13)]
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

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x00094135 File Offset: 0x00092335
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x0009413D File Offset: 0x0009233D
		[XmlElement(Order = 14)]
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

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x00094146 File Offset: 0x00092346
		// (set) Token: 0x06003EF7 RID: 16119 RVA: 0x0009414E File Offset: 0x0009234E
		[XmlElement(Order = 15)]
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

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x00094157 File Offset: 0x00092357
		// (set) Token: 0x06003EF9 RID: 16121 RVA: 0x0009415F File Offset: 0x0009235F
		[XmlElement(Order = 16)]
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

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x00094168 File Offset: 0x00092368
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x00094170 File Offset: 0x00092370
		[XmlElement(Order = 17)]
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

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x00094179 File Offset: 0x00092379
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x00094181 File Offset: 0x00092381
		[XmlElement(Order = 18)]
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

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x06003EFE RID: 16126 RVA: 0x0009418A File Offset: 0x0009238A
		// (set) Token: 0x06003EFF RID: 16127 RVA: 0x00094192 File Offset: 0x00092392
		[XmlElement(Order = 19)]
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

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x06003F00 RID: 16128 RVA: 0x0009419B File Offset: 0x0009239B
		// (set) Token: 0x06003F01 RID: 16129 RVA: 0x000941A3 File Offset: 0x000923A3
		[XmlElement(Order = 20)]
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

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x06003F02 RID: 16130 RVA: 0x000941AC File Offset: 0x000923AC
		// (set) Token: 0x06003F03 RID: 16131 RVA: 0x000941B4 File Offset: 0x000923B4
		[XmlElement(Order = 21)]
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

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x06003F04 RID: 16132 RVA: 0x000941BD File Offset: 0x000923BD
		// (set) Token: 0x06003F05 RID: 16133 RVA: 0x000941C5 File Offset: 0x000923C5
		[XmlElement(Order = 22)]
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

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x000941CE File Offset: 0x000923CE
		// (set) Token: 0x06003F07 RID: 16135 RVA: 0x000941D6 File Offset: 0x000923D6
		[XmlElement(Order = 23)]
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

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x06003F08 RID: 16136 RVA: 0x000941DF File Offset: 0x000923DF
		// (set) Token: 0x06003F09 RID: 16137 RVA: 0x000941E7 File Offset: 0x000923E7
		[XmlElement(Order = 24)]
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

		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x000941F0 File Offset: 0x000923F0
		// (set) Token: 0x06003F0B RID: 16139 RVA: 0x000941F8 File Offset: 0x000923F8
		[XmlElement(Order = 25)]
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

		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x00094201 File Offset: 0x00092401
		// (set) Token: 0x06003F0D RID: 16141 RVA: 0x00094209 File Offset: 0x00092409
		[XmlElement(Order = 26)]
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

		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x06003F0E RID: 16142 RVA: 0x00094212 File Offset: 0x00092412
		// (set) Token: 0x06003F0F RID: 16143 RVA: 0x0009421A File Offset: 0x0009241A
		[XmlElement(Order = 27)]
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

		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x06003F10 RID: 16144 RVA: 0x00094223 File Offset: 0x00092423
		// (set) Token: 0x06003F11 RID: 16145 RVA: 0x0009422B File Offset: 0x0009242B
		[XmlElement(Order = 28)]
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

		// Token: 0x170017D5 RID: 6101
		// (get) Token: 0x06003F12 RID: 16146 RVA: 0x00094234 File Offset: 0x00092434
		// (set) Token: 0x06003F13 RID: 16147 RVA: 0x0009423C File Offset: 0x0009243C
		[XmlElement(Order = 29)]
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

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x06003F14 RID: 16148 RVA: 0x00094245 File Offset: 0x00092445
		// (set) Token: 0x06003F15 RID: 16149 RVA: 0x0009424D File Offset: 0x0009244D
		[XmlElement(Order = 30)]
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

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x00094256 File Offset: 0x00092456
		// (set) Token: 0x06003F17 RID: 16151 RVA: 0x0009425E File Offset: 0x0009245E
		[XmlElement(Order = 31)]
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

		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x00094267 File Offset: 0x00092467
		// (set) Token: 0x06003F19 RID: 16153 RVA: 0x0009426F File Offset: 0x0009246F
		[XmlElement(Order = 32)]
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

		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x06003F1A RID: 16154 RVA: 0x00094278 File Offset: 0x00092478
		// (set) Token: 0x06003F1B RID: 16155 RVA: 0x00094280 File Offset: 0x00092480
		[XmlElement(Order = 33)]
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

		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x06003F1C RID: 16156 RVA: 0x00094289 File Offset: 0x00092489
		// (set) Token: 0x06003F1D RID: 16157 RVA: 0x00094291 File Offset: 0x00092491
		[XmlElement(Order = 34)]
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

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x06003F1E RID: 16158 RVA: 0x0009429A File Offset: 0x0009249A
		// (set) Token: 0x06003F1F RID: 16159 RVA: 0x000942A2 File Offset: 0x000924A2
		[XmlElement(Order = 35)]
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

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x06003F20 RID: 16160 RVA: 0x000942AB File Offset: 0x000924AB
		// (set) Token: 0x06003F21 RID: 16161 RVA: 0x000942B3 File Offset: 0x000924B3
		[XmlElement(Order = 36)]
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

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x06003F22 RID: 16162 RVA: 0x000942BC File Offset: 0x000924BC
		// (set) Token: 0x06003F23 RID: 16163 RVA: 0x000942C4 File Offset: 0x000924C4
		[XmlElement(Order = 37)]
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

		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x06003F24 RID: 16164 RVA: 0x000942CD File Offset: 0x000924CD
		// (set) Token: 0x06003F25 RID: 16165 RVA: 0x000942D5 File Offset: 0x000924D5
		[XmlElement(Order = 38)]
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

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x06003F26 RID: 16166 RVA: 0x000942DE File Offset: 0x000924DE
		// (set) Token: 0x06003F27 RID: 16167 RVA: 0x000942E6 File Offset: 0x000924E6
		[XmlElement(Order = 39)]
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

		// Token: 0x170017E0 RID: 6112
		// (get) Token: 0x06003F28 RID: 16168 RVA: 0x000942EF File Offset: 0x000924EF
		// (set) Token: 0x06003F29 RID: 16169 RVA: 0x000942F7 File Offset: 0x000924F7
		[XmlElement(Order = 40)]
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

		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x06003F2A RID: 16170 RVA: 0x00094300 File Offset: 0x00092500
		// (set) Token: 0x06003F2B RID: 16171 RVA: 0x00094308 File Offset: 0x00092508
		[XmlElement(Order = 41)]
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

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x06003F2C RID: 16172 RVA: 0x00094311 File Offset: 0x00092511
		// (set) Token: 0x06003F2D RID: 16173 RVA: 0x00094319 File Offset: 0x00092519
		[XmlElement(Order = 42)]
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

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x06003F2E RID: 16174 RVA: 0x00094322 File Offset: 0x00092522
		// (set) Token: 0x06003F2F RID: 16175 RVA: 0x0009432A File Offset: 0x0009252A
		[XmlElement(Order = 43)]
		public CT_ParaRPrChange rPrChange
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

		// Token: 0x06003F30 RID: 16176 RVA: 0x00094333 File Offset: 0x00092533
		public CT_OnOff AddNewNoProof()
		{
			if (this.noProofField == null)
			{
				this.noProofField = new CT_OnOff();
			}
			return this.noProofField;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x00094350 File Offset: 0x00092550
		public static CT_ParaRPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ParaRPr ct_ParaRPr = new CT_ParaRPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ins")
				{
					ct_ParaRPr.ins = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_ParaRPr.del = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_ParaRPr.moveFrom = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_ParaRPr.moveTo = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rStyle")
				{
					ct_ParaRPr.rStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rFonts")
				{
					ct_ParaRPr.rFonts = CT_Fonts.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_ParaRPr.b = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bCs")
				{
					ct_ParaRPr.bCs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "i")
				{
					ct_ParaRPr.i = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "iCs")
				{
					ct_ParaRPr.iCs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "caps")
				{
					ct_ParaRPr.caps = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smallCaps")
				{
					ct_ParaRPr.smallCaps = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strike")
				{
					ct_ParaRPr.strike = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dstrike")
				{
					ct_ParaRPr.dstrike = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outline")
				{
					ct_ParaRPr.outline = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_ParaRPr.shadow = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "emboss")
				{
					ct_ParaRPr.emboss = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "imprint")
				{
					ct_ParaRPr.imprint = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noProof")
				{
					ct_ParaRPr.noProof = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "snapToGrid")
				{
					ct_ParaRPr.snapToGrid = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vanish")
				{
					ct_ParaRPr.vanish = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webHidden")
				{
					ct_ParaRPr.webHidden = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_ParaRPr.color = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spacing")
				{
					ct_ParaRPr.spacing = CT_SignedTwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "w")
				{
					ct_ParaRPr.w = CT_TextScale.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "kern")
				{
					ct_ParaRPr.kern = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "position")
				{
					ct_ParaRPr.position = CT_SignedHpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sz")
				{
					ct_ParaRPr.sz = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "szCs")
				{
					ct_ParaRPr.szCs = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "highlight")
				{
					ct_ParaRPr.highlight = CT_Highlight.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "u")
				{
					ct_ParaRPr.u = CT_Underline.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effect")
				{
					ct_ParaRPr.effect = CT_TextEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bdr")
				{
					ct_ParaRPr.bdr = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_ParaRPr.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fitText")
				{
					ct_ParaRPr.fitText = CT_FitText.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vertAlign")
				{
					ct_ParaRPr.vertAlign = CT_VerticalAlignRun.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rtl")
				{
					ct_ParaRPr.rtl = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cs")
				{
					ct_ParaRPr.cs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "em")
				{
					ct_ParaRPr.em = CT_Em.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lang")
				{
					ct_ParaRPr.lang = CT_Language.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "eastAsianLayout")
				{
					ct_ParaRPr.eastAsianLayout = CT_EastAsianLayout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "specVanish")
				{
					ct_ParaRPr.specVanish = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_ParaRPr.oMath = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rPrChange")
				{
					ct_ParaRPr.rPrChange = CT_ParaRPrChange.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ParaRPr;
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x000949E4 File Offset: 0x00092BE4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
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

		// Token: 0x0400283F RID: 10303
		private CT_TrackChange insField;

		// Token: 0x04002840 RID: 10304
		private CT_TrackChange delField;

		// Token: 0x04002841 RID: 10305
		private CT_TrackChange moveFromField;

		// Token: 0x04002842 RID: 10306
		private CT_TrackChange moveToField;

		// Token: 0x04002843 RID: 10307
		private CT_String rStyleField;

		// Token: 0x04002844 RID: 10308
		private CT_Fonts rFontsField;

		// Token: 0x04002845 RID: 10309
		private CT_OnOff bField;

		// Token: 0x04002846 RID: 10310
		private CT_OnOff bCsField;

		// Token: 0x04002847 RID: 10311
		private CT_OnOff iField;

		// Token: 0x04002848 RID: 10312
		private CT_OnOff iCsField;

		// Token: 0x04002849 RID: 10313
		private CT_OnOff capsField;

		// Token: 0x0400284A RID: 10314
		private CT_OnOff smallCapsField;

		// Token: 0x0400284B RID: 10315
		private CT_OnOff strikeField;

		// Token: 0x0400284C RID: 10316
		private CT_OnOff dstrikeField;

		// Token: 0x0400284D RID: 10317
		private CT_OnOff outlineField;

		// Token: 0x0400284E RID: 10318
		private CT_OnOff shadowField;

		// Token: 0x0400284F RID: 10319
		private CT_OnOff embossField;

		// Token: 0x04002850 RID: 10320
		private CT_OnOff imprintField;

		// Token: 0x04002851 RID: 10321
		private CT_OnOff noProofField;

		// Token: 0x04002852 RID: 10322
		private CT_OnOff snapToGridField;

		// Token: 0x04002853 RID: 10323
		private CT_OnOff vanishField;

		// Token: 0x04002854 RID: 10324
		private CT_OnOff webHiddenField;

		// Token: 0x04002855 RID: 10325
		private CT_Color colorField;

		// Token: 0x04002856 RID: 10326
		private CT_SignedTwipsMeasure spacingField;

		// Token: 0x04002857 RID: 10327
		private CT_TextScale wField;

		// Token: 0x04002858 RID: 10328
		private CT_HpsMeasure kernField;

		// Token: 0x04002859 RID: 10329
		private CT_SignedHpsMeasure positionField;

		// Token: 0x0400285A RID: 10330
		private CT_HpsMeasure szField;

		// Token: 0x0400285B RID: 10331
		private CT_HpsMeasure szCsField;

		// Token: 0x0400285C RID: 10332
		private CT_Highlight highlightField;

		// Token: 0x0400285D RID: 10333
		private CT_Underline uField;

		// Token: 0x0400285E RID: 10334
		private CT_TextEffect effectField;

		// Token: 0x0400285F RID: 10335
		private CT_Border bdrField;

		// Token: 0x04002860 RID: 10336
		private CT_Shd shdField;

		// Token: 0x04002861 RID: 10337
		private CT_FitText fitTextField;

		// Token: 0x04002862 RID: 10338
		private CT_VerticalAlignRun vertAlignField;

		// Token: 0x04002863 RID: 10339
		private CT_OnOff rtlField;

		// Token: 0x04002864 RID: 10340
		private CT_OnOff csField;

		// Token: 0x04002865 RID: 10341
		private CT_Em emField;

		// Token: 0x04002866 RID: 10342
		private CT_Language langField;

		// Token: 0x04002867 RID: 10343
		private CT_EastAsianLayout eastAsianLayoutField;

		// Token: 0x04002868 RID: 10344
		private CT_OnOff specVanishField;

		// Token: 0x04002869 RID: 10345
		private CT_OnOff oMathField;

		// Token: 0x0400286A RID: 10346
		private CT_ParaRPrChange rPrChangeField;
	}
}
