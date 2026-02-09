using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200013D RID: 317
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextParagraphProperties
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x0001B00C File Offset: 0x0001920C
		public CT_TextParagraphProperties()
		{
			this.algn = ST_TextAlignType.l;
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0001B01C File Offset: 0x0001921C
		public static CT_TextParagraphProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextParagraphProperties ct_TextParagraphProperties = new CT_TextParagraphProperties();
			ct_TextParagraphProperties.marL = XmlHelper.ReadInt(node.Attributes["marL"]);
			ct_TextParagraphProperties.marR = XmlHelper.ReadInt(node.Attributes["marR"]);
			ct_TextParagraphProperties.lvl = XmlHelper.ReadInt(node.Attributes["lvl"]);
			ct_TextParagraphProperties.indent = XmlHelper.ReadInt(node.Attributes["indent"]);
			if (node.Attributes["algn"] != null)
			{
				ct_TextParagraphProperties.algn = (ST_TextAlignType)Enum.Parse(typeof(ST_TextAlignType), node.Attributes["algn"].Value);
			}
			else
			{
				ct_TextParagraphProperties.algn = ST_TextAlignType.l;
			}
			ct_TextParagraphProperties.defTabSz = XmlHelper.ReadInt(node.Attributes["defTabSz"]);
			ct_TextParagraphProperties.rtl = XmlHelper.ReadBool(node.Attributes["rtl"]);
			ct_TextParagraphProperties.eaLnBrk = XmlHelper.ReadBool(node.Attributes["eaLnBrk"]);
			if (node.Attributes["fontAlgn"] != null)
			{
				ct_TextParagraphProperties.fontAlgn = (ST_TextFontAlignType)Enum.Parse(typeof(ST_TextFontAlignType), node.Attributes["fontAlgn"].Value);
			}
			ct_TextParagraphProperties.latinLnBrk = XmlHelper.ReadBool(node.Attributes["latinLnBrk"]);
			ct_TextParagraphProperties.hangingPunct = XmlHelper.ReadBool(node.Attributes["hangingPunct"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "lnSpc")
				{
					ct_TextParagraphProperties.lnSpc = CT_TextSpacing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spcBef")
				{
					ct_TextParagraphProperties.spcBef = CT_TextSpacing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spcAft")
				{
					ct_TextParagraphProperties.spcAft = CT_TextSpacing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buClrTx")
				{
					ct_TextParagraphProperties.buClrTx = new CT_TextBulletColorFollowText();
				}
				else if (xmlNode.LocalName == "buClr")
				{
					ct_TextParagraphProperties.buClr = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buSzTx")
				{
					ct_TextParagraphProperties.buSzTx = new CT_TextBulletSizeFollowText();
				}
				else if (xmlNode.LocalName == "buSzPct")
				{
					ct_TextParagraphProperties.buSzPct = CT_TextBulletSizePercent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buSzPts")
				{
					ct_TextParagraphProperties.buSzPts = CT_TextBulletSizePoint.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buFontTx")
				{
					ct_TextParagraphProperties.buFontTx = new CT_TextBulletTypefaceFollowText();
				}
				else if (xmlNode.LocalName == "buFont")
				{
					ct_TextParagraphProperties.buFont = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buNone")
				{
					ct_TextParagraphProperties.buNone = new CT_TextNoBullet();
				}
				else if (xmlNode.LocalName == "buAutoNum")
				{
					ct_TextParagraphProperties.buAutoNum = CT_TextAutonumberBullet.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buChar")
				{
					ct_TextParagraphProperties.buChar = CT_TextCharBullet.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "buBlip")
				{
					ct_TextParagraphProperties.buBlip = CT_TextBlipBullet.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "defRPr")
				{
					ct_TextParagraphProperties.defRPr = CT_TextCharacterProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TextParagraphProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tabLst")
				{
					ct_TextParagraphProperties.tabLst = CT_TextTabStopList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextParagraphProperties;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0001B458 File Offset: 0x00019658
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "marL", this.marL);
			XmlHelper.WriteAttribute(sw, "marR", this.marR);
			XmlHelper.WriteAttribute(sw, "lvl", this.lvl, true);
			XmlHelper.WriteAttribute(sw, "indent", this.indent);
			if (this.algn != ST_TextAlignType.l)
			{
				XmlHelper.WriteAttribute(sw, "algn", this.algn.ToString());
			}
			XmlHelper.WriteAttribute(sw, "defTabSz", this.defTabSz);
			XmlHelper.WriteAttribute(sw, "rtl", this.rtl, false);
			XmlHelper.WriteAttribute(sw, "eaLnBrk", this.eaLnBrk, false);
			if (this.fontAlgn != ST_TextFontAlignType.auto)
			{
				XmlHelper.WriteAttribute(sw, "fontAlgn", this.fontAlgn.ToString());
			}
			XmlHelper.WriteAttribute(sw, "latinLnBrk", this.latinLnBrk, false);
			XmlHelper.WriteAttribute(sw, "hangingPunct", this.hangingPunct, false);
			sw.Write(">");
			if (this.lnSpc != null)
			{
				this.lnSpc.Write(sw, "lnSpc");
			}
			if (this.spcBef != null)
			{
				this.spcBef.Write(sw, "spcBef");
			}
			if (this.spcAft != null)
			{
				this.spcAft.Write(sw, "spcAft");
			}
			if (this.buClrTx != null)
			{
				sw.Write("<a:buClrTx/>");
			}
			if (this.buClr != null)
			{
				this.buClr.Write(sw, "buClr");
			}
			if (this.buSzTx != null)
			{
				sw.Write("<a:buSzTx/>");
			}
			if (this.buSzPct != null)
			{
				this.buSzPct.Write(sw, "buSzPct");
			}
			if (this.buSzPts != null)
			{
				this.buSzPts.Write(sw, "buSzPts");
			}
			if (this.buFontTx != null)
			{
				sw.Write("<a:buFontTx/>");
			}
			if (this.buFont != null)
			{
				this.buFont.Write(sw, "buFont");
			}
			if (this.buNone != null)
			{
				sw.Write("<a:buNone/>");
			}
			if (this.buAutoNum != null)
			{
				this.buAutoNum.Write(sw, "buAutoNum");
			}
			if (this.buChar != null)
			{
				this.buChar.Write(sw, "buChar");
			}
			if (this.buBlip != null)
			{
				this.buBlip.Write(sw, "buBlip");
			}
			if (this.tabLstField != null)
			{
				this.tabLstField.Write(sw, "tabLst");
			}
			if (this.defRPr != null)
			{
				this.defRPr.Write(sw, "defRPr");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x0001B707 File Offset: 0x00019907
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x0001B70F File Offset: 0x0001990F
		[XmlElement(Order = 0)]
		public CT_TextSpacing lnSpc
		{
			get
			{
				return this.lnSpcField;
			}
			set
			{
				this.lnSpcField = value;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x0001B718 File Offset: 0x00019918
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x0001B720 File Offset: 0x00019920
		[XmlElement(Order = 1)]
		public CT_TextSpacing spcBef
		{
			get
			{
				return this.spcBefField;
			}
			set
			{
				this.spcBefField = value;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0001B729 File Offset: 0x00019929
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x0001B731 File Offset: 0x00019931
		[XmlElement(Order = 2)]
		public CT_TextSpacing spcAft
		{
			get
			{
				return this.spcAftField;
			}
			set
			{
				this.spcAftField = value;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x0001B73A File Offset: 0x0001993A
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x0001B742 File Offset: 0x00019942
		[XmlElement(Order = 3)]
		public CT_TextBulletColorFollowText buClrTx
		{
			get
			{
				return this.buClrTxField;
			}
			set
			{
				this.buClrTxField = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x0001B74B File Offset: 0x0001994B
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x0001B753 File Offset: 0x00019953
		[XmlElement(Order = 4)]
		public CT_Color buClr
		{
			get
			{
				return this.buClrField;
			}
			set
			{
				this.buClrField = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0001B75C File Offset: 0x0001995C
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x0001B764 File Offset: 0x00019964
		[XmlElement(Order = 5)]
		public CT_TextBulletSizeFollowText buSzTx
		{
			get
			{
				return this.buSzTxField;
			}
			set
			{
				this.buSzTxField = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x0001B76D File Offset: 0x0001996D
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x0001B775 File Offset: 0x00019975
		[XmlElement(Order = 6)]
		public CT_TextBulletSizePercent buSzPct
		{
			get
			{
				return this.buSzPctField;
			}
			set
			{
				this.buSzPctField = value;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x0001B77E File Offset: 0x0001997E
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x0001B786 File Offset: 0x00019986
		[XmlElement(Order = 7)]
		public CT_TextBulletSizePoint buSzPts
		{
			get
			{
				return this.buSzPtsField;
			}
			set
			{
				this.buSzPtsField = value;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x0001B78F File Offset: 0x0001998F
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x0001B797 File Offset: 0x00019997
		[XmlElement(Order = 8)]
		public CT_TextBulletTypefaceFollowText buFontTx
		{
			get
			{
				return this.buFontTxField;
			}
			set
			{
				this.buFontTxField = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x0001B7A0 File Offset: 0x000199A0
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x0001B7A8 File Offset: 0x000199A8
		[XmlElement(Order = 9)]
		public CT_TextFont buFont
		{
			get
			{
				return this.buFontField;
			}
			set
			{
				this.buFontField = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x0001B7B1 File Offset: 0x000199B1
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x0001B7B9 File Offset: 0x000199B9
		[XmlElement(Order = 10)]
		public CT_TextNoBullet buNone
		{
			get
			{
				return this.buNoneField;
			}
			set
			{
				this.buNoneField = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x0001B7C2 File Offset: 0x000199C2
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x0001B7CA File Offset: 0x000199CA
		[XmlElement(Order = 11)]
		public CT_TextAutonumberBullet buAutoNum
		{
			get
			{
				return this.buAutoNumField;
			}
			set
			{
				this.buAutoNumField = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x0001B7D3 File Offset: 0x000199D3
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x0001B7DB File Offset: 0x000199DB
		[XmlElement(Order = 12)]
		public CT_TextCharBullet buChar
		{
			get
			{
				return this.buCharField;
			}
			set
			{
				this.buCharField = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x0001B7E4 File Offset: 0x000199E4
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x0001B7EC File Offset: 0x000199EC
		[XmlElement(Order = 13)]
		public CT_TextBlipBullet buBlip
		{
			get
			{
				return this.buBlipField;
			}
			set
			{
				this.buBlipField = value;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x0001B7F5 File Offset: 0x000199F5
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x0001B7FD File Offset: 0x000199FD
		[XmlElement(Order = 14)]
		public CT_TextTabStopList tabLst
		{
			get
			{
				return this.tabLstField;
			}
			set
			{
				this.tabLstField = value;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x0001B806 File Offset: 0x00019A06
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x0001B80E File Offset: 0x00019A0E
		[XmlElement(Order = 15)]
		public CT_TextCharacterProperties defRPr
		{
			get
			{
				return this.defRPrField;
			}
			set
			{
				this.defRPrField = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x0001B817 File Offset: 0x00019A17
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0001B81F File Offset: 0x00019A1F
		[XmlElement(Order = 16)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0001B828 File Offset: 0x00019A28
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0001B830 File Offset: 0x00019A30
		[XmlAttribute]
		public int marL
		{
			get
			{
				return this.marLField;
			}
			set
			{
				this.marLField = value;
				this.marLFieldSpecified = true;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0001B840 File Offset: 0x00019A40
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0001B848 File Offset: 0x00019A48
		[XmlIgnore]
		public bool marLSpecified
		{
			get
			{
				return this.marLFieldSpecified;
			}
			set
			{
				this.marLFieldSpecified = value;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0001B851 File Offset: 0x00019A51
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0001B859 File Offset: 0x00019A59
		[XmlAttribute]
		public int marR
		{
			get
			{
				return this.marRField;
			}
			set
			{
				this.marRField = value;
				this.marRFieldSpecified = true;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0001B869 File Offset: 0x00019A69
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x0001B871 File Offset: 0x00019A71
		[XmlIgnore]
		public bool marRSpecified
		{
			get
			{
				return this.marRFieldSpecified;
			}
			set
			{
				this.marRFieldSpecified = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0001B87A File Offset: 0x00019A7A
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0001B882 File Offset: 0x00019A82
		[XmlAttribute]
		public int lvl
		{
			get
			{
				return this.lvlField;
			}
			set
			{
				this.lvlField = value;
				this.lvlFieldSpecified = true;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0001B892 File Offset: 0x00019A92
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x0001B89A File Offset: 0x00019A9A
		[XmlIgnore]
		public bool lvlSpecified
		{
			get
			{
				return this.lvlFieldSpecified;
			}
			set
			{
				this.lvlFieldSpecified = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0001B8A3 File Offset: 0x00019AA3
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x0001B8AB File Offset: 0x00019AAB
		[XmlAttribute]
		public int indent
		{
			get
			{
				return this.indentField;
			}
			set
			{
				this.indentField = value;
				this.indentFieldSpecified = true;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0001B8BB File Offset: 0x00019ABB
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x0001B8C3 File Offset: 0x00019AC3
		[XmlIgnore]
		public bool indentSpecified
		{
			get
			{
				return this.indentFieldSpecified;
			}
			set
			{
				this.indentFieldSpecified = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0001B8CC File Offset: 0x00019ACC
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x0001B8D4 File Offset: 0x00019AD4
		[XmlAttribute]
		public ST_TextAlignType algn
		{
			get
			{
				return this.algnField;
			}
			set
			{
				this.algnField = value;
				this.algnFieldSpecified = true;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0001B8E4 File Offset: 0x00019AE4
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0001B8EC File Offset: 0x00019AEC
		[XmlIgnore]
		public bool algnSpecified
		{
			get
			{
				return this.algnFieldSpecified;
			}
			set
			{
				this.algnFieldSpecified = value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0001B8F5 File Offset: 0x00019AF5
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0001B8FD File Offset: 0x00019AFD
		[XmlAttribute]
		public int defTabSz
		{
			get
			{
				return this.defTabSzField;
			}
			set
			{
				this.defTabSzField = value;
				this.defTabSzFieldSpecified = true;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0001B90D File Offset: 0x00019B0D
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x0001B915 File Offset: 0x00019B15
		[XmlIgnore]
		public bool defTabSzSpecified
		{
			get
			{
				return this.defTabSzFieldSpecified;
			}
			set
			{
				this.defTabSzFieldSpecified = value;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0001B91E File Offset: 0x00019B1E
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x0001B926 File Offset: 0x00019B26
		[XmlAttribute]
		public bool rtl
		{
			get
			{
				return this.rtlField;
			}
			set
			{
				this.rtlField = value;
				this.rtlFieldSpecified = value;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0001B936 File Offset: 0x00019B36
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x0001B93E File Offset: 0x00019B3E
		[XmlIgnore]
		public bool rtlSpecified
		{
			get
			{
				return this.rtlFieldSpecified;
			}
			set
			{
				this.rtlFieldSpecified = value;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0001B947 File Offset: 0x00019B47
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x0001B94F File Offset: 0x00019B4F
		[XmlAttribute]
		public bool eaLnBrk
		{
			get
			{
				return this.eaLnBrkField;
			}
			set
			{
				this.eaLnBrkField = value;
				this.eaLnBrkFieldSpecified = value;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0001B95F File Offset: 0x00019B5F
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x0001B967 File Offset: 0x00019B67
		[XmlIgnore]
		public bool eaLnBrkSpecified
		{
			get
			{
				return this.eaLnBrkFieldSpecified;
			}
			set
			{
				this.eaLnBrkFieldSpecified = value;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0001B970 File Offset: 0x00019B70
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x0001B978 File Offset: 0x00019B78
		[XmlAttribute]
		public ST_TextFontAlignType fontAlgn
		{
			get
			{
				return this.fontAlgnField;
			}
			set
			{
				this.fontAlgnField = value;
				this.fontAlgnFieldSpecified = true;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0001B988 File Offset: 0x00019B88
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x0001B990 File Offset: 0x00019B90
		[XmlIgnore]
		public bool fontAlgnSpecified
		{
			get
			{
				return this.fontAlgnFieldSpecified;
			}
			set
			{
				this.fontAlgnFieldSpecified = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0001B999 File Offset: 0x00019B99
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x0001B9A1 File Offset: 0x00019BA1
		[XmlAttribute]
		public bool latinLnBrk
		{
			get
			{
				return this.latinLnBrkField;
			}
			set
			{
				this.latinLnBrkField = value;
				this.latinLnBrkFieldSpecified = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0001B9B1 File Offset: 0x00019BB1
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x0001B9B9 File Offset: 0x00019BB9
		[XmlIgnore]
		public bool latinLnBrkSpecified
		{
			get
			{
				return this.latinLnBrkFieldSpecified;
			}
			set
			{
				this.latinLnBrkFieldSpecified = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0001B9C2 File Offset: 0x00019BC2
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x0001B9CA File Offset: 0x00019BCA
		[XmlAttribute]
		public bool hangingPunct
		{
			get
			{
				return this.hangingPunctField;
			}
			set
			{
				this.hangingPunctField = value;
				this.hangingPunctFieldSpecified = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0001B9DA File Offset: 0x00019BDA
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x0001B9E2 File Offset: 0x00019BE2
		[XmlIgnore]
		public bool hangingPunctSpecified
		{
			get
			{
				return this.hangingPunctFieldSpecified;
			}
			set
			{
				this.hangingPunctFieldSpecified = value;
			}
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0001B9EB File Offset: 0x00019BEB
		public bool IsSetAlgn()
		{
			return this.algnFieldSpecified;
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0001B9F3 File Offset: 0x00019BF3
		public bool IsSetBuNone()
		{
			return this.buNoneField != null;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0001BA01 File Offset: 0x00019C01
		public bool IsSetBuFont()
		{
			return this.buFontField != null;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0001BA0F File Offset: 0x00019C0F
		public bool IsSetBuChar()
		{
			return this.buCharField != null;
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0001BA1D File Offset: 0x00019C1D
		public bool IsSetBuAutoNum()
		{
			return this.buAutoNumField != null;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0001BA2B File Offset: 0x00019C2B
		public void AddNewBuNone()
		{
			this.buNoneField = new CT_TextNoBullet();
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0001BA38 File Offset: 0x00019C38
		public bool IsSetBuBlip()
		{
			return this.buBlipField != null;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0001BA46 File Offset: 0x00019C46
		public bool IsSetBuClr()
		{
			return this.buClrField != null;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0001BA54 File Offset: 0x00019C54
		public bool IsSetBuClrTx()
		{
			return this.buClrTxField != null;
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0001BA62 File Offset: 0x00019C62
		public bool IsSetBuFontTx()
		{
			return this.buFontTxField != null;
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0001BA70 File Offset: 0x00019C70
		public bool IsSetBuSzPct()
		{
			return this.buSzPctField != null;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0001BA7E File Offset: 0x00019C7E
		public bool IsSetBuSzPts()
		{
			return this.buSzPtsField != null;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0001BA8C File Offset: 0x00019C8C
		public bool IsSetBuSzTx()
		{
			return this.buSzTxField != null;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0001BA9A File Offset: 0x00019C9A
		public CT_TextCharBullet AddNewBuChar()
		{
			this.buCharField = new CT_TextCharBullet();
			return this.buCharField;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0001BAAD File Offset: 0x00019CAD
		public CT_TextFont AddNewBuFont()
		{
			this.buFontField = new CT_TextFont();
			return this.buFontField;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0001BAC0 File Offset: 0x00019CC0
		public void UnsetBuNone()
		{
			this.buNoneField = null;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0001BAC9 File Offset: 0x00019CC9
		public void UnsetBuSzTx()
		{
			this.buSzTxField = null;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0001BAD2 File Offset: 0x00019CD2
		public void UnsetBuSzPts()
		{
			this.buSzPtsField = null;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0001BADB File Offset: 0x00019CDB
		public void UnsetBuAutoNum()
		{
			this.buAutoNumField = null;
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0001BAE4 File Offset: 0x00019CE4
		public void UnsetBuBlip()
		{
			this.buBlipField = null;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0001BAED File Offset: 0x00019CED
		public void UnsetBuChar()
		{
			this.buCharField = null;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0001BAF6 File Offset: 0x00019CF6
		public void UnsetBuClr()
		{
			this.buClrField = null;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0001BAFF File Offset: 0x00019CFF
		public void UnsetBuClrTx()
		{
			this.buClrTxField = null;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0001BB08 File Offset: 0x00019D08
		public void UnsetBuFont()
		{
			this.buFontField = null;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0001BB11 File Offset: 0x00019D11
		public void UnsetBuFontTx()
		{
			this.buFontTxField = null;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0001BB1A File Offset: 0x00019D1A
		public void UnsetBuSzPct()
		{
			this.buSzPctField = null;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0001BB23 File Offset: 0x00019D23
		public void UnsetAlgn()
		{
			this.algnFieldSpecified = false;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0001BB2C File Offset: 0x00019D2C
		public bool IsSetFontAlgn()
		{
			return this.fontAlgnFieldSpecified;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0001BB34 File Offset: 0x00019D34
		public void UnsetFontAlgn()
		{
			this.fontAlgnFieldSpecified = false;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0001BB3D File Offset: 0x00019D3D
		public CT_Color AddNewBuClr()
		{
			this.buClrField = new CT_Color();
			return this.buClrField;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0001BB50 File Offset: 0x00019D50
		public CT_TextBulletSizePercent AddNewBuSzPct()
		{
			this.buSzPctField = new CT_TextBulletSizePercent();
			return this.buSzPctField;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0001BB63 File Offset: 0x00019D63
		public CT_TextBulletSizePoint AddNewBuSzPts()
		{
			this.buSzPtsField = new CT_TextBulletSizePoint();
			return this.buSzPtsField;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0001BB76 File Offset: 0x00019D76
		public bool IsSetIndent()
		{
			return this.indentFieldSpecified;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0001BB7E File Offset: 0x00019D7E
		public void UnsetIndent()
		{
			this.indentFieldSpecified = false;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0001BB87 File Offset: 0x00019D87
		public bool IsSetMarL()
		{
			return this.marLFieldSpecified;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0001BB8F File Offset: 0x00019D8F
		public void UnsetMarL()
		{
			this.marLFieldSpecified = false;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0001BB98 File Offset: 0x00019D98
		public bool IsSetMarR()
		{
			return this.marRFieldSpecified;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0001BBA0 File Offset: 0x00019DA0
		public void UnsetMarR()
		{
			this.marRFieldSpecified = false;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0001BBA9 File Offset: 0x00019DA9
		public bool IsSetDefTabSz()
		{
			return this.defTabSzFieldSpecified;
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0001BBB1 File Offset: 0x00019DB1
		public bool IsSetTabLst()
		{
			return this.tabLstField != null;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0001BBBF File Offset: 0x00019DBF
		public CT_TextTabStopList AddNewTabLst()
		{
			this.tabLstField = new CT_TextTabStopList();
			return this.tabLstField;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0001BBD2 File Offset: 0x00019DD2
		public bool IsSetLnSpc()
		{
			return this.lnSpcField != null;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0001BBE0 File Offset: 0x00019DE0
		public bool IsSetSpcBef()
		{
			return this.spcBefField != null;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0001BBEE File Offset: 0x00019DEE
		public bool IsSetSpcAft()
		{
			return this.spcAftField != null;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0001BBFC File Offset: 0x00019DFC
		public CT_TextAutonumberBullet AddNewBuAutoNum()
		{
			this.buAutoNumField = new CT_TextAutonumberBullet();
			return this.buAutoNumField;
		}

		// Token: 0x04000628 RID: 1576
		private CT_TextSpacing lnSpcField;

		// Token: 0x04000629 RID: 1577
		private CT_TextSpacing spcBefField;

		// Token: 0x0400062A RID: 1578
		private CT_TextSpacing spcAftField;

		// Token: 0x0400062B RID: 1579
		private CT_TextBulletColorFollowText buClrTxField;

		// Token: 0x0400062C RID: 1580
		private CT_Color buClrField;

		// Token: 0x0400062D RID: 1581
		private CT_TextBulletSizeFollowText buSzTxField;

		// Token: 0x0400062E RID: 1582
		private CT_TextBulletSizePercent buSzPctField;

		// Token: 0x0400062F RID: 1583
		private CT_TextBulletSizePoint buSzPtsField;

		// Token: 0x04000630 RID: 1584
		private CT_TextBulletTypefaceFollowText buFontTxField;

		// Token: 0x04000631 RID: 1585
		private CT_TextFont buFontField;

		// Token: 0x04000632 RID: 1586
		private CT_TextNoBullet buNoneField;

		// Token: 0x04000633 RID: 1587
		private CT_TextAutonumberBullet buAutoNumField;

		// Token: 0x04000634 RID: 1588
		private CT_TextCharBullet buCharField;

		// Token: 0x04000635 RID: 1589
		private CT_TextBlipBullet buBlipField;

		// Token: 0x04000636 RID: 1590
		private CT_TextTabStopList tabLstField;

		// Token: 0x04000637 RID: 1591
		private CT_TextCharacterProperties defRPrField;

		// Token: 0x04000638 RID: 1592
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000639 RID: 1593
		private int marLField;

		// Token: 0x0400063A RID: 1594
		private bool marLFieldSpecified;

		// Token: 0x0400063B RID: 1595
		private int marRField;

		// Token: 0x0400063C RID: 1596
		private bool marRFieldSpecified;

		// Token: 0x0400063D RID: 1597
		private int lvlField;

		// Token: 0x0400063E RID: 1598
		private bool lvlFieldSpecified;

		// Token: 0x0400063F RID: 1599
		private int indentField;

		// Token: 0x04000640 RID: 1600
		private bool indentFieldSpecified;

		// Token: 0x04000641 RID: 1601
		private ST_TextAlignType algnField;

		// Token: 0x04000642 RID: 1602
		private bool algnFieldSpecified;

		// Token: 0x04000643 RID: 1603
		private int defTabSzField;

		// Token: 0x04000644 RID: 1604
		private bool defTabSzFieldSpecified;

		// Token: 0x04000645 RID: 1605
		private bool rtlField;

		// Token: 0x04000646 RID: 1606
		private bool rtlFieldSpecified;

		// Token: 0x04000647 RID: 1607
		private bool eaLnBrkField;

		// Token: 0x04000648 RID: 1608
		private bool eaLnBrkFieldSpecified;

		// Token: 0x04000649 RID: 1609
		private ST_TextFontAlignType fontAlgnField;

		// Token: 0x0400064A RID: 1610
		private bool fontAlgnFieldSpecified;

		// Token: 0x0400064B RID: 1611
		private bool latinLnBrkField;

		// Token: 0x0400064C RID: 1612
		private bool latinLnBrkFieldSpecified;

		// Token: 0x0400064D RID: 1613
		private bool hangingPunctField;

		// Token: 0x0400064E RID: 1614
		private bool hangingPunctFieldSpecified;
	}
}
