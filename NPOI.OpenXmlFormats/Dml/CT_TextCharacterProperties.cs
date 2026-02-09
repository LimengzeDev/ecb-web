using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000150 RID: 336
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TextCharacterProperties
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x0001C77C File Offset: 0x0001A97C
		public static CT_TextCharacterProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextCharacterProperties ct_TextCharacterProperties = new CT_TextCharacterProperties();
			ct_TextCharacterProperties.kumimoji = XmlHelper.ReadBool(node.Attributes["kumimoji"]);
			ct_TextCharacterProperties.lang = XmlHelper.ReadString(node.Attributes["lang"]);
			ct_TextCharacterProperties.altLang = XmlHelper.ReadString(node.Attributes["altLang"]);
			ct_TextCharacterProperties.sz = XmlHelper.ReadInt(node.Attributes["sz"]);
			if (node.Attributes["b"] != null)
			{
				ct_TextCharacterProperties.b = XmlHelper.ReadBool(node.Attributes["b"]);
			}
			if (node.Attributes["i"] != null)
			{
				ct_TextCharacterProperties.i = XmlHelper.ReadBool(node.Attributes["i"]);
			}
			if (node.Attributes["u"] != null)
			{
				ct_TextCharacterProperties.u = (ST_TextUnderlineType)Enum.Parse(typeof(ST_TextUnderlineType), node.Attributes["u"].Value);
			}
			if (node.Attributes["strike"] != null)
			{
				ct_TextCharacterProperties.strike = (ST_TextStrikeType)Enum.Parse(typeof(ST_TextStrikeType), node.Attributes["strike"].Value);
			}
			ct_TextCharacterProperties.kern = XmlHelper.ReadInt(node.Attributes["kern"]);
			if (node.Attributes["cap"] != null)
			{
				ct_TextCharacterProperties.cap = (ST_TextCapsType)Enum.Parse(typeof(ST_TextCapsType), node.Attributes["cap"].Value);
			}
			ct_TextCharacterProperties.spc = XmlHelper.ReadInt(node.Attributes["spc"]);
			ct_TextCharacterProperties.normalizeH = XmlHelper.ReadBool(node.Attributes["normalizeH"]);
			ct_TextCharacterProperties.baseline = XmlHelper.ReadInt(node.Attributes["baseline"]);
			ct_TextCharacterProperties.noProof = XmlHelper.ReadBool(node.Attributes["noProof"]);
			if (node.Attributes["dirty"] != null)
			{
				ct_TextCharacterProperties.dirty = XmlHelper.ReadBool(node.Attributes["dirty"]);
			}
			ct_TextCharacterProperties.err = XmlHelper.ReadBool(node.Attributes["err"]);
			if (node.Attributes["smtClean"] != null)
			{
				ct_TextCharacterProperties.smtClean = XmlHelper.ReadBool(node.Attributes["smtClean"]);
			}
			ct_TextCharacterProperties.smtId = XmlHelper.ReadUInt(node.Attributes["smtId"]);
			ct_TextCharacterProperties.bmk = XmlHelper.ReadString(node.Attributes["bmk"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ln")
				{
					ct_TextCharacterProperties.ln = CT_LineProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noFill")
				{
					ct_TextCharacterProperties.noFill = new CT_NoFillProperties();
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_TextCharacterProperties.solidFill = CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_TextCharacterProperties.gradFill = CT_GradientFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "blipFill")
				{
					ct_TextCharacterProperties.blipFill = CT_BlipFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_TextCharacterProperties.pattFill = CT_PatternFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_TextCharacterProperties.grpFill = new CT_GroupFillProperties();
				}
				else if (xmlNode.LocalName == "effectLst")
				{
					ct_TextCharacterProperties.effectLst = CT_EffectList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectDag")
				{
					ct_TextCharacterProperties.effectDag = CT_EffectContainer.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "highlight")
				{
					ct_TextCharacterProperties.highlight = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "uLnTx")
				{
					ct_TextCharacterProperties.uLnTx = new CT_TextUnderlineLineFollowText();
				}
				else if (xmlNode.LocalName == "uLn")
				{
					ct_TextCharacterProperties.uLn = CT_LineProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "uFillTx")
				{
					ct_TextCharacterProperties.uFillTx = new CT_TextUnderlineFillFollowText();
				}
				else if (xmlNode.LocalName == "uFill")
				{
					ct_TextCharacterProperties.uFill = CT_TextUnderlineFillGroupWrapper.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "latin")
				{
					ct_TextCharacterProperties.latin = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ea")
				{
					ct_TextCharacterProperties.ea = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cs")
				{
					ct_TextCharacterProperties.cs = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sym")
				{
					ct_TextCharacterProperties.sym = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hlinkClick")
				{
					ct_TextCharacterProperties.hlinkClick = CT_Hyperlink.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hlinkMouseOver")
				{
					ct_TextCharacterProperties.hlinkMouseOver = CT_Hyperlink.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TextCharacterProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextCharacterProperties;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0001CD88 File Offset: 0x0001AF88
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "kumimoji", this.kumimoji, false);
			XmlHelper.WriteAttribute(sw, "lang", this.lang);
			XmlHelper.WriteAttribute(sw, "altLang", this.altLang);
			XmlHelper.WriteAttribute(sw, "sz", this.sz);
			XmlHelper.WriteAttribute(sw, "b", this.b, true);
			if (this.i)
			{
				XmlHelper.WriteAttribute(sw, "i", this.i);
			}
			if (this.u != ST_TextUnderlineType.none)
			{
				XmlHelper.WriteAttribute(sw, "u", this.u.ToString());
			}
			if (this.strike != ST_TextStrikeType.noStrike)
			{
				XmlHelper.WriteAttribute(sw, "strike", this.strike.ToString());
			}
			XmlHelper.WriteAttribute(sw, "kern", this.kern);
			if (this.cap != ST_TextCapsType.none)
			{
				XmlHelper.WriteAttribute(sw, "cap", this.cap.ToString());
			}
			XmlHelper.WriteAttribute(sw, "spc", this.spc);
			XmlHelper.WriteAttribute(sw, "normalizeH", this.normalizeH, false);
			XmlHelper.WriteAttribute(sw, "baseline", this.baseline);
			XmlHelper.WriteAttribute(sw, "noProof", this.noProof, false);
			if (!this.dirty)
			{
				XmlHelper.WriteAttribute(sw, "dirty", this.dirty);
			}
			XmlHelper.WriteAttribute(sw, "err", this.err, false);
			if (!this.smtCleanField)
			{
				XmlHelper.WriteAttribute(sw, "smtClean", this.smtClean);
			}
			XmlHelper.WriteAttribute(sw, "smtId", this.smtId);
			XmlHelper.WriteAttribute(sw, "bmk", this.bmk);
			sw.Write(">");
			if (this.ln != null)
			{
				this.ln.Write(sw, "ln");
			}
			if (this.noFill != null)
			{
				sw.Write("<a:noFill/>");
			}
			if (this.solidFill != null)
			{
				this.solidFill.Write(sw, "solidFill");
			}
			if (this.gradFill != null)
			{
				this.gradFill.Write(sw, "gradFill");
			}
			if (this.blipFill != null)
			{
				this.blipFill.Write(sw, "a:blipFill");
			}
			if (this.pattFill != null)
			{
				this.pattFill.Write(sw, "pattFill");
			}
			if (this.grpFill != null)
			{
				sw.Write("<a:grpFill/>");
			}
			if (this.effectLst != null)
			{
				this.effectLst.Write(sw, "effectLst");
			}
			if (this.effectDag != null)
			{
				this.effectDag.Write(sw, "effectDag");
			}
			if (this.highlight != null)
			{
				this.highlight.Write(sw, "highlight");
			}
			if (this.uLnTx != null)
			{
				sw.Write("<a:uLnTx/>");
			}
			if (this.uLn != null)
			{
				this.uLn.Write(sw, "uLn");
			}
			if (this.uFillTx != null)
			{
				sw.Write("<a:uFillTx/>");
			}
			if (this.uFill != null)
			{
				this.uFill.Write(sw, "uFill");
			}
			if (this.latin != null)
			{
				this.latin.Write(sw, "latin");
			}
			if (this.ea != null)
			{
				this.ea.Write(sw, "ea");
			}
			if (this.cs != null)
			{
				this.cs.Write(sw, "cs");
			}
			if (this.sym != null)
			{
				this.sym.Write(sw, "sym");
			}
			if (this.hlinkClick != null)
			{
				this.hlinkClick.Write(sw, "hlinkClick");
			}
			if (this.hlinkMouseOver != null)
			{
				this.hlinkMouseOver.Write(sw, "hlinkMouseOver");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0001D14D File Offset: 0x0001B34D
		public CT_TextCharacterProperties()
		{
			this.strike = ST_TextStrikeType.noStrike;
			this.dirtyField = true;
			this.errField = false;
			this.smtCleanField = true;
			this.smtIdField = 0U;
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0001D186 File Offset: 0x0001B386
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0001D18E File Offset: 0x0001B38E
		[XmlElement(Order = 0)]
		public CT_LineProperties ln
		{
			get
			{
				return this.lnField;
			}
			set
			{
				this.lnField = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0001D197 File Offset: 0x0001B397
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0001D19F File Offset: 0x0001B39F
		[XmlElement(Order = 1)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0001D1A8 File Offset: 0x0001B3A8
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
		[XmlElement(Order = 2)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0001D1B9 File Offset: 0x0001B3B9
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x0001D1C1 File Offset: 0x0001B3C1
		[XmlElement(Order = 3)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0001D1CA File Offset: 0x0001B3CA
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x0001D1D2 File Offset: 0x0001B3D2
		[XmlElement(Order = 4)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0001D1DB File Offset: 0x0001B3DB
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x0001D1E3 File Offset: 0x0001B3E3
		[XmlElement(Order = 5)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0001D1EC File Offset: 0x0001B3EC
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x0001D1F4 File Offset: 0x0001B3F4
		[XmlElement(Order = 6)]
		public CT_GroupFillProperties grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0001D1FD File Offset: 0x0001B3FD
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x0001D205 File Offset: 0x0001B405
		[XmlElement(Order = 7)]
		public CT_EffectList effectLst
		{
			get
			{
				return this.effectLstField;
			}
			set
			{
				this.effectLstField = value;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0001D20E File Offset: 0x0001B40E
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0001D216 File Offset: 0x0001B416
		[XmlElement(Order = 8)]
		public CT_EffectContainer effectDag
		{
			get
			{
				return this.effectDagField;
			}
			set
			{
				this.effectDagField = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0001D21F File Offset: 0x0001B41F
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0001D227 File Offset: 0x0001B427
		[XmlElement(Order = 9)]
		public CT_Color highlight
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

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0001D230 File Offset: 0x0001B430
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x0001D238 File Offset: 0x0001B438
		[XmlElement(Order = 10)]
		public CT_TextUnderlineLineFollowText uLnTx
		{
			get
			{
				return this.uLnTxField;
			}
			set
			{
				this.uLnTxField = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0001D241 File Offset: 0x0001B441
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x0001D249 File Offset: 0x0001B449
		[XmlElement(Order = 11)]
		public CT_LineProperties uLn
		{
			get
			{
				return this.uLnField;
			}
			set
			{
				this.uLnField = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0001D252 File Offset: 0x0001B452
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x0001D25A File Offset: 0x0001B45A
		[XmlElement(Order = 12)]
		public CT_TextUnderlineFillFollowText uFillTx
		{
			get
			{
				return this.uFillTxField;
			}
			set
			{
				this.uFillTxField = value;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0001D263 File Offset: 0x0001B463
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x0001D26B File Offset: 0x0001B46B
		[XmlElement(Order = 13)]
		public CT_TextUnderlineFillGroupWrapper uFill
		{
			get
			{
				return this.uFillField;
			}
			set
			{
				this.uFillField = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0001D274 File Offset: 0x0001B474
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x0001D27C File Offset: 0x0001B47C
		[XmlElement(Order = 14)]
		public CT_TextFont latin
		{
			get
			{
				return this.latinField;
			}
			set
			{
				this.latinField = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x0001D285 File Offset: 0x0001B485
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x0001D28D File Offset: 0x0001B48D
		[XmlElement(Order = 15)]
		public CT_TextFont ea
		{
			get
			{
				return this.eaField;
			}
			set
			{
				this.eaField = value;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0001D296 File Offset: 0x0001B496
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x0001D29E File Offset: 0x0001B49E
		[XmlElement(Order = 16)]
		public CT_TextFont cs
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

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0001D2A7 File Offset: 0x0001B4A7
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x0001D2AF File Offset: 0x0001B4AF
		[XmlElement(Order = 17)]
		public CT_TextFont sym
		{
			get
			{
				return this.symField;
			}
			set
			{
				this.symField = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x0001D2C0 File Offset: 0x0001B4C0
		[XmlElement(Order = 18)]
		public CT_Hyperlink hlinkClick
		{
			get
			{
				return this.hlinkClickField;
			}
			set
			{
				this.hlinkClickField = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0001D2C9 File Offset: 0x0001B4C9
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0001D2D1 File Offset: 0x0001B4D1
		[XmlElement(Order = 19)]
		public CT_Hyperlink hlinkMouseOver
		{
			get
			{
				return this.hlinkMouseOverField;
			}
			set
			{
				this.hlinkMouseOverField = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0001D2DA File Offset: 0x0001B4DA
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0001D2E2 File Offset: 0x0001B4E2
		[XmlElement(Order = 20)]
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

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0001D2EB File Offset: 0x0001B4EB
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0001D2F3 File Offset: 0x0001B4F3
		[XmlAttribute]
		public bool kumimoji
		{
			get
			{
				return this.kumimojiField;
			}
			set
			{
				this.kumimojiField = value;
				this.kumimojiFieldSpecified = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0001D303 File Offset: 0x0001B503
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x0001D30B File Offset: 0x0001B50B
		[XmlIgnore]
		public bool kumimojiSpecified
		{
			get
			{
				return this.kumimojiFieldSpecified;
			}
			set
			{
				this.kumimojiFieldSpecified = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x0001D314 File Offset: 0x0001B514
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0001D31C File Offset: 0x0001B51C
		[XmlAttribute]
		public string lang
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

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0001D325 File Offset: 0x0001B525
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0001D32D File Offset: 0x0001B52D
		[XmlAttribute]
		public string altLang
		{
			get
			{
				return this.altLangField;
			}
			set
			{
				this.altLangField = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x0001D336 File Offset: 0x0001B536
		// (set) Token: 0x06000D33 RID: 3379 RVA: 0x0001D33E File Offset: 0x0001B53E
		[XmlAttribute]
		public int sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
				this.szFieldSpecified = true;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0001D34E File Offset: 0x0001B54E
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x0001D356 File Offset: 0x0001B556
		[XmlIgnore]
		public bool szSpecified
		{
			get
			{
				return this.szFieldSpecified;
			}
			set
			{
				this.szFieldSpecified = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x0001D35F File Offset: 0x0001B55F
		// (set) Token: 0x06000D37 RID: 3383 RVA: 0x0001D367 File Offset: 0x0001B567
		[XmlAttribute]
		public bool b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
				this.bFieldSpecified = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x0001D377 File Offset: 0x0001B577
		// (set) Token: 0x06000D39 RID: 3385 RVA: 0x0001D37F File Offset: 0x0001B57F
		[XmlIgnore]
		public bool bSpecified
		{
			get
			{
				return this.bFieldSpecified;
			}
			set
			{
				this.bFieldSpecified = value;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x0001D388 File Offset: 0x0001B588
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x0001D390 File Offset: 0x0001B590
		[XmlAttribute]
		public bool i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
				this.iFieldSpecified = value;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x0001D3A0 File Offset: 0x0001B5A0
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x0001D3A8 File Offset: 0x0001B5A8
		[XmlIgnore]
		public bool iSpecified
		{
			get
			{
				return this.iFieldSpecified;
			}
			set
			{
				this.iFieldSpecified = value;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x0001D3B1 File Offset: 0x0001B5B1
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x0001D3B9 File Offset: 0x0001B5B9
		[XmlAttribute]
		public ST_TextUnderlineType u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
				this.uFieldSpecified = (value != ST_TextUnderlineType.none);
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0001D3CF File Offset: 0x0001B5CF
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0001D3D7 File Offset: 0x0001B5D7
		[XmlIgnore]
		public bool uSpecified
		{
			get
			{
				return this.uFieldSpecified;
			}
			set
			{
				this.uFieldSpecified = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0001D3E0 File Offset: 0x0001B5E0
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
		[XmlAttribute]
		public ST_TextStrikeType strike
		{
			get
			{
				return this.strikeField;
			}
			set
			{
				this.strikeField = value;
				this.strikeFieldSpecified = (value != ST_TextStrikeType.noStrike);
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0001D3FE File Offset: 0x0001B5FE
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x0001D406 File Offset: 0x0001B606
		[XmlIgnore]
		public bool strikeSpecified
		{
			get
			{
				return this.strikeFieldSpecified;
			}
			set
			{
				this.strikeFieldSpecified = value;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0001D40F File Offset: 0x0001B60F
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x0001D417 File Offset: 0x0001B617
		[XmlAttribute]
		public int kern
		{
			get
			{
				return this.kernField;
			}
			set
			{
				this.kernField = value;
				this.kernFieldSpecified = true;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x0001D427 File Offset: 0x0001B627
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x0001D42F File Offset: 0x0001B62F
		[XmlIgnore]
		public bool kernSpecified
		{
			get
			{
				return this.kernFieldSpecified;
			}
			set
			{
				this.kernFieldSpecified = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0001D438 File Offset: 0x0001B638
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0001D440 File Offset: 0x0001B640
		[XmlAttribute]
		public ST_TextCapsType cap
		{
			get
			{
				return this.capField;
			}
			set
			{
				this.capField = value;
				this.capFieldSpecified = (value != ST_TextCapsType.none);
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0001D456 File Offset: 0x0001B656
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x0001D45E File Offset: 0x0001B65E
		[XmlIgnore]
		public bool capSpecified
		{
			get
			{
				return this.capFieldSpecified;
			}
			set
			{
				this.capFieldSpecified = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0001D467 File Offset: 0x0001B667
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x0001D46F File Offset: 0x0001B66F
		[XmlAttribute]
		public int spc
		{
			get
			{
				return this.spcField;
			}
			set
			{
				this.spcField = value;
				this.spcFieldSpecified = true;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0001D47F File Offset: 0x0001B67F
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0001D487 File Offset: 0x0001B687
		[XmlIgnore]
		public bool spcSpecified
		{
			get
			{
				return this.spcFieldSpecified;
			}
			set
			{
				this.spcFieldSpecified = value;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0001D490 File Offset: 0x0001B690
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0001D498 File Offset: 0x0001B698
		[XmlAttribute]
		public bool normalizeH
		{
			get
			{
				return this.normalizeHField;
			}
			set
			{
				this.normalizeHField = value;
				this.normalizeHFieldSpecified = true;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x0001D4B0 File Offset: 0x0001B6B0
		[XmlIgnore]
		public bool normalizeHSpecified
		{
			get
			{
				return this.normalizeHFieldSpecified;
			}
			set
			{
				this.normalizeHFieldSpecified = value;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0001D4B9 File Offset: 0x0001B6B9
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0001D4C1 File Offset: 0x0001B6C1
		[XmlAttribute]
		public int baseline
		{
			get
			{
				return this.baselineField;
			}
			set
			{
				this.baselineField = value;
				this.baselineFieldSpecified = true;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0001D4D1 File Offset: 0x0001B6D1
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x0001D4D9 File Offset: 0x0001B6D9
		[XmlIgnore]
		public bool baselineSpecified
		{
			get
			{
				return this.baselineFieldSpecified;
			}
			set
			{
				this.baselineFieldSpecified = value;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0001D4E2 File Offset: 0x0001B6E2
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x0001D4EA File Offset: 0x0001B6EA
		[XmlAttribute]
		public bool noProof
		{
			get
			{
				return this.noProofField;
			}
			set
			{
				this.noProofField = value;
				this.noProofFieldSpecified = value;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0001D4FA File Offset: 0x0001B6FA
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0001D502 File Offset: 0x0001B702
		[XmlIgnore]
		public bool noProofSpecified
		{
			get
			{
				return this.noProofFieldSpecified;
			}
			set
			{
				this.noProofFieldSpecified = value;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x0001D50B File Offset: 0x0001B70B
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x0001D513 File Offset: 0x0001B713
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dirty
		{
			get
			{
				return this.dirtyField;
			}
			set
			{
				this.dirtyField = value;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0001D51C File Offset: 0x0001B71C
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x0001D524 File Offset: 0x0001B724
		[DefaultValue(false)]
		[XmlAttribute]
		public bool err
		{
			get
			{
				return this.errField;
			}
			set
			{
				this.errField = value;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0001D52D File Offset: 0x0001B72D
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x0001D535 File Offset: 0x0001B735
		[DefaultValue(true)]
		[XmlAttribute]
		public bool smtClean
		{
			get
			{
				return this.smtCleanField;
			}
			set
			{
				this.smtCleanField = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0001D53E File Offset: 0x0001B73E
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x0001D546 File Offset: 0x0001B746
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint smtId
		{
			get
			{
				return this.smtIdField;
			}
			set
			{
				this.smtIdField = value;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0001D54F File Offset: 0x0001B74F
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x0001D557 File Offset: 0x0001B757
		[XmlAttribute]
		public string bmk
		{
			get
			{
				return this.bmkField;
			}
			set
			{
				this.bmkField = value;
			}
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0001D560 File Offset: 0x0001B760
		public CT_TextFont AddNewLatin()
		{
			this.latinField = new CT_TextFont();
			return this.latinField;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0001D573 File Offset: 0x0001B773
		public bool IsSetSolidFill()
		{
			return this.solidFill != null;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0001D581 File Offset: 0x0001B781
		public CT_SolidColorFillProperties AddNewSolidFill()
		{
			this.solidFillField = new CT_SolidColorFillProperties();
			return this.solidFillField;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0001D594 File Offset: 0x0001B794
		public bool IsSetStrike()
		{
			return this.strikeFieldSpecified;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0001D59C File Offset: 0x0001B79C
		public bool IsSetBaseline()
		{
			return this.baselineFieldSpecified && this.baselineField != 0;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0001D5B4 File Offset: 0x0001B7B4
		public bool IsSetB()
		{
			return this.bFieldSpecified;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0001D5BC File Offset: 0x0001B7BC
		public bool IsSetI()
		{
			return this.iFieldSpecified;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0001D5C4 File Offset: 0x0001B7C4
		public bool IsSetU()
		{
			return this.uFieldSpecified;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0001D5CC File Offset: 0x0001B7CC
		public bool IsSetCap()
		{
			return this.capFieldSpecified;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0001D5D4 File Offset: 0x0001B7D4
		public bool IsSetSz()
		{
			return this.szFieldSpecified;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0001D5DC File Offset: 0x0001B7DC
		public void UnsetSz()
		{
			this.szFieldSpecified = false;
			this.szField = 0;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		public bool IsSetSpc()
		{
			return this.spcFieldSpecified;
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		public void UnsetSpc()
		{
			this.spcFieldSpecified = false;
			this.spcField = 0;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0001D604 File Offset: 0x0001B804
		public bool IsSetLatin()
		{
			return this.latinField != null;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0001D612 File Offset: 0x0001B812
		public void UnsetLatin()
		{
			this.latinField = null;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0001D61B File Offset: 0x0001B81B
		public bool IsSetCs()
		{
			return this.csField != null;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0001D629 File Offset: 0x0001B829
		public void UnsetCs()
		{
			this.csField = null;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0001D632 File Offset: 0x0001B832
		public bool IsSetSym()
		{
			return this.symField != null;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0001D640 File Offset: 0x0001B840
		public void UnsetSym()
		{
			this.symField = null;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0001D649 File Offset: 0x0001B849
		public CT_TextFont AddNewSym()
		{
			this.symField = new CT_TextFont();
			return this.symField;
		}

		// Token: 0x040006A2 RID: 1698
		private CT_LineProperties lnField;

		// Token: 0x040006A3 RID: 1699
		private CT_NoFillProperties noFillField;

		// Token: 0x040006A4 RID: 1700
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x040006A5 RID: 1701
		private CT_GradientFillProperties gradFillField;

		// Token: 0x040006A6 RID: 1702
		private CT_BlipFillProperties blipFillField;

		// Token: 0x040006A7 RID: 1703
		private CT_PatternFillProperties pattFillField;

		// Token: 0x040006A8 RID: 1704
		private CT_GroupFillProperties grpFillField;

		// Token: 0x040006A9 RID: 1705
		private CT_EffectList effectLstField;

		// Token: 0x040006AA RID: 1706
		private CT_EffectContainer effectDagField;

		// Token: 0x040006AB RID: 1707
		private CT_Color highlightField;

		// Token: 0x040006AC RID: 1708
		private CT_TextUnderlineLineFollowText uLnTxField;

		// Token: 0x040006AD RID: 1709
		private CT_LineProperties uLnField;

		// Token: 0x040006AE RID: 1710
		private CT_TextUnderlineFillFollowText uFillTxField;

		// Token: 0x040006AF RID: 1711
		private CT_TextUnderlineFillGroupWrapper uFillField;

		// Token: 0x040006B0 RID: 1712
		private CT_TextFont latinField;

		// Token: 0x040006B1 RID: 1713
		private CT_TextFont eaField;

		// Token: 0x040006B2 RID: 1714
		private CT_TextFont csField;

		// Token: 0x040006B3 RID: 1715
		private CT_TextFont symField;

		// Token: 0x040006B4 RID: 1716
		private CT_Hyperlink hlinkClickField;

		// Token: 0x040006B5 RID: 1717
		private CT_Hyperlink hlinkMouseOverField;

		// Token: 0x040006B6 RID: 1718
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040006B7 RID: 1719
		private bool kumimojiField;

		// Token: 0x040006B8 RID: 1720
		private bool kumimojiFieldSpecified;

		// Token: 0x040006B9 RID: 1721
		private string langField;

		// Token: 0x040006BA RID: 1722
		private string altLangField;

		// Token: 0x040006BB RID: 1723
		private int szField;

		// Token: 0x040006BC RID: 1724
		private bool szFieldSpecified;

		// Token: 0x040006BD RID: 1725
		private bool bField;

		// Token: 0x040006BE RID: 1726
		private bool bFieldSpecified;

		// Token: 0x040006BF RID: 1727
		private bool iField;

		// Token: 0x040006C0 RID: 1728
		private bool iFieldSpecified;

		// Token: 0x040006C1 RID: 1729
		private ST_TextUnderlineType uField;

		// Token: 0x040006C2 RID: 1730
		private bool uFieldSpecified;

		// Token: 0x040006C3 RID: 1731
		private ST_TextStrikeType strikeField;

		// Token: 0x040006C4 RID: 1732
		private bool strikeFieldSpecified;

		// Token: 0x040006C5 RID: 1733
		private int kernField;

		// Token: 0x040006C6 RID: 1734
		private bool kernFieldSpecified;

		// Token: 0x040006C7 RID: 1735
		private ST_TextCapsType capField;

		// Token: 0x040006C8 RID: 1736
		private bool capFieldSpecified;

		// Token: 0x040006C9 RID: 1737
		private int spcField;

		// Token: 0x040006CA RID: 1738
		private bool spcFieldSpecified;

		// Token: 0x040006CB RID: 1739
		private bool normalizeHField;

		// Token: 0x040006CC RID: 1740
		private bool normalizeHFieldSpecified;

		// Token: 0x040006CD RID: 1741
		private int baselineField;

		// Token: 0x040006CE RID: 1742
		private bool baselineFieldSpecified;

		// Token: 0x040006CF RID: 1743
		private bool noProofField;

		// Token: 0x040006D0 RID: 1744
		private bool noProofFieldSpecified;

		// Token: 0x040006D1 RID: 1745
		private bool dirtyField = true;

		// Token: 0x040006D2 RID: 1746
		private bool errField;

		// Token: 0x040006D3 RID: 1747
		private bool smtCleanField = true;

		// Token: 0x040006D4 RID: 1748
		private uint smtIdField;

		// Token: 0x040006D5 RID: 1749
		private string bmkField;
	}
}
