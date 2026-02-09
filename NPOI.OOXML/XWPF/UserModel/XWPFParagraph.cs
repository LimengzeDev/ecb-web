using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.Util;
using NPOI.WP.UserModel;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000CA RID: 202
	public class XWPFParagraph : IBodyElement, IRunBody, ISDTContents, IParagraph
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x00028FE8 File Offset: 0x000271E8
		public XWPFParagraph(CT_P prgrph, IBody part)
		{
			this.paragraph = prgrph;
			this.part = part;
			this.document = part.GetXWPFDocument();
			if (this.document == null)
			{
				throw new NullReferenceException();
			}
			this.runs = new List<XWPFRun>();
			this.iRuns = new List<IRunElement>();
			this.BuildRunsInOrderFromXml(this.paragraph.Items);
			foreach (XWPFRun xwpfrun in this.runs)
			{
				CT_R ctr = xwpfrun.GetCTR();
				if (this.document != null)
				{
					for (int i = 0; i < ctr.Items.Count; i++)
					{
						object obj = ctr.Items[i];
						if (obj is CT_FtnEdnRef)
						{
							CT_FtnEdnRef ct_FtnEdnRef = (CT_FtnEdnRef)obj;
							this.footnoteText.Append("[").Append(ct_FtnEdnRef.id).Append(": ");
							XWPFFootnote xwpffootnote;
							if (ctr.ItemsElementName.Count > i && ctr.ItemsElementName[i] == RunItemsChoiceType.endnoteReference)
							{
								xwpffootnote = this.document.GetEndnoteByID(int.Parse(ct_FtnEdnRef.id));
								if (xwpffootnote == null)
								{
									xwpffootnote = this.document.GetFootnoteByID(int.Parse(ct_FtnEdnRef.id));
								}
							}
							else
							{
								xwpffootnote = this.document.GetFootnoteByID(int.Parse(ct_FtnEdnRef.id));
								if (xwpffootnote == null)
								{
									xwpffootnote = this.document.GetEndnoteByID(int.Parse(ct_FtnEdnRef.id));
								}
							}
							if (xwpffootnote != null)
							{
								bool flag = true;
								foreach (XWPFParagraph xwpfparagraph in xwpffootnote.Paragraphs)
								{
									if (!flag)
									{
										this.footnoteText.Append("\n");
										flag = false;
									}
									this.footnoteText.Append(xwpfparagraph.Text);
								}
							}
							this.footnoteText.Append("]");
						}
					}
				}
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00029238 File Offset: 0x00027438
		private void BuildRunsInOrderFromXml(ArrayList items)
		{
			foreach (object obj in items)
			{
				if (obj is CT_R)
				{
					XWPFRun item = new XWPFRun((CT_R)obj, this);
					this.runs.Add(item);
					this.iRuns.Add(item);
				}
				if (obj is CT_Hyperlink1)
				{
					CT_Hyperlink1 ct_Hyperlink = (CT_Hyperlink1)obj;
					foreach (CT_R run in ct_Hyperlink.GetRList())
					{
						XWPFHyperlinkRun item2 = new XWPFHyperlinkRun(ct_Hyperlink, run, this);
						this.runs.Add(item2);
						this.iRuns.Add(item2);
					}
				}
				if (obj is CT_SdtBlock)
				{
					XWPFSDT item3 = new XWPFSDT((CT_SdtBlock)obj, this.part);
					this.iRuns.Add(item3);
				}
				if (obj is CT_SdtRun)
				{
					XWPFSDT item4 = new XWPFSDT((CT_SdtRun)obj, this.part);
					this.iRuns.Add(item4);
				}
				if (obj is CT_RunTrackChange)
				{
					foreach (CT_R r in ((CT_RunTrackChange)obj).GetRList())
					{
						XWPFRun item5 = new XWPFRun(r, this);
						this.runs.Add(item5);
						this.iRuns.Add(item5);
					}
				}
				if (obj is CT_SimpleField)
				{
					foreach (CT_R r2 in ((CT_SimpleField)obj).GetRList())
					{
						XWPFRun item6 = new XWPFRun(r2, this);
						this.runs.Add(item6);
						this.iRuns.Add(item6);
					}
				}
				if (obj is CT_SmartTagRun)
				{
					this.BuildRunsInOrderFromXml((obj as CT_SmartTagRun).Items);
				}
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00029498 File Offset: 0x00027698
		internal CT_P GetCTP()
		{
			return this.paragraph;
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x000294A0 File Offset: 0x000276A0
		public IList<XWPFRun> Runs
		{
			get
			{
				return this.runs.AsReadOnly();
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x000294AD File Offset: 0x000276AD
		public List<IRunElement> IRuns
		{
			get
			{
				return this.iRuns;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x000294B5 File Offset: 0x000276B5
		public bool IsEmpty
		{
			get
			{
				return this.paragraph.Items.Count == 0 && (this.paragraph.pPr == null || this.paragraph.pPr.IsEmpty);
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x000294EA File Offset: 0x000276EA
		public XWPFDocument Document
		{
			get
			{
				return this.document;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x000294F4 File Offset: 0x000276F4
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (IRunElement runElement in this.iRuns)
				{
					if (runElement is XWPFSDT)
					{
						stringBuilder.Append(((XWPFSDT)runElement).Content.Text);
					}
					else
					{
						stringBuilder.Append(runElement.ToString());
					}
				}
				stringBuilder.Append(this.footnoteText);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00029588 File Offset: 0x00027788
		public string StyleID
		{
			get
			{
				if (this.paragraph.pPr != null && this.paragraph.pPr.pStyle != null && this.paragraph.pPr.pStyle.val != null)
				{
					return this.paragraph.pPr.pStyle.val;
				}
				return null;
			}
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000295E4 File Offset: 0x000277E4
		public string GetNumID()
		{
			if (this.paragraph.pPr != null && this.paragraph.pPr.numPr != null && this.paragraph.pPr.numPr.numId != null)
			{
				return this.paragraph.pPr.numPr.numId.val;
			}
			return null;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00029644 File Offset: 0x00027844
		public string GetNumIlvl()
		{
			if (this.paragraph.pPr != null && this.paragraph.pPr.numPr != null && this.paragraph.pPr.numPr.ilvl != null)
			{
				return this.paragraph.pPr.numPr.ilvl.val;
			}
			return null;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000296A4 File Offset: 0x000278A4
		public string GetNumFmt()
		{
			string numID = this.GetNumID();
			XWPFNumbering numbering = this.document.GetNumbering();
			if (numID != null && numbering != null)
			{
				XWPFNum num = numbering.GetNum(numID);
				if (num != null)
				{
					string numIlvl = this.GetNumIlvl();
					string val = num.GetCTNum().abstractNumId.val;
					CT_AbstractNum abstractNum = numbering.GetAbstractNum(val).GetAbstractNum();
					CT_Lvl ct_Lvl = null;
					for (int i = 0; i < abstractNum.lvl.Count; i++)
					{
						CT_Lvl ct_Lvl2 = abstractNum.lvl[i];
						if (ct_Lvl2.ilvl.Equals(numIlvl))
						{
							ct_Lvl = ct_Lvl2;
							break;
						}
					}
					if (ct_Lvl != null && ct_Lvl.numFmt != null)
					{
						return ct_Lvl.numFmt.val.ToString();
					}
				}
			}
			return null;
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00029770 File Offset: 0x00027970
		public string NumLevelText
		{
			get
			{
				string numID = this.GetNumID();
				XWPFNumbering xwpfnumbering = this.document.CreateNumbering();
				if (numID != null && xwpfnumbering != null)
				{
					XWPFNum num = xwpfnumbering.GetNum(numID);
					if (num != null)
					{
						string numIlvl = this.GetNumIlvl();
						CT_Num ctnum = num.GetCTNum();
						if (ctnum == null)
						{
							return null;
						}
						CT_DecimalNumber abstractNumId = ctnum.abstractNumId;
						if (abstractNumId == null)
						{
							return null;
						}
						string val = abstractNumId.val;
						if (val == null)
						{
							return null;
						}
						XWPFAbstractNum abstractNum = xwpfnumbering.GetAbstractNum(val);
						if (abstractNum == null)
						{
							return null;
						}
						CT_AbstractNum ctabstractNum = abstractNum.GetCTAbstractNum();
						if (ctabstractNum == null)
						{
							return null;
						}
						CT_Lvl ct_Lvl = null;
						for (int i = 0; i < ctabstractNum.SizeOfLvlArray(); i++)
						{
							CT_Lvl lvlArray = ctabstractNum.GetLvlArray(i);
							if (lvlArray != null && lvlArray.ilvl != null && lvlArray.ilvl.Equals(numIlvl))
							{
								ct_Lvl = lvlArray;
								break;
							}
						}
						if (ct_Lvl != null && ct_Lvl.lvlText != null && ct_Lvl.lvlText.val != null)
						{
							return ct_Lvl.lvlText.val.ToString();
						}
					}
				}
				return null;
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00029870 File Offset: 0x00027A70
		public string GetNumStartOverride()
		{
			string numID = this.GetNumID();
			XWPFNumbering xwpfnumbering = this.document.CreateNumbering();
			if (numID != null && xwpfnumbering != null)
			{
				XWPFNum num = xwpfnumbering.GetNum(numID);
				if (num != null)
				{
					CT_Num ctnum = num.GetCTNum();
					if (ctnum == null)
					{
						return null;
					}
					string numIlvl = this.GetNumIlvl();
					CT_NumLvl ct_NumLvl = null;
					for (int i = 0; i < ctnum.SizeOfLvlOverrideArray(); i++)
					{
						CT_NumLvl lvlOverrideArray = ctnum.GetLvlOverrideArray(i);
						if (lvlOverrideArray != null && lvlOverrideArray.ilvl != null && lvlOverrideArray.ilvl.Equals(numIlvl))
						{
							ct_NumLvl = lvlOverrideArray;
							break;
						}
					}
					if (ct_NumLvl != null && ct_NumLvl.startOverride != null)
					{
						return ct_NumLvl.startOverride.val;
					}
				}
			}
			return null;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00029918 File Offset: 0x00027B18
		public void SetNumID(string numId)
		{
			if (this.paragraph.pPr == null)
			{
				this.paragraph.AddNewPPr();
			}
			if (this.paragraph.pPr.numPr == null)
			{
				this.paragraph.pPr.AddNewNumPr();
			}
			if (this.paragraph.pPr.numPr.numId == null)
			{
				this.paragraph.pPr.numPr.AddNewNumId();
			}
			this.paragraph.pPr.numPr.ilvl = new CT_DecimalNumber();
			this.paragraph.pPr.numPr.ilvl.val = "0";
			this.paragraph.pPr.numPr.numId.val = numId;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000299E4 File Offset: 0x00027BE4
		public void SetNumID(string numId, string ilvl)
		{
			if (this.paragraph.pPr == null)
			{
				this.paragraph.AddNewPPr();
			}
			if (this.paragraph.pPr.numPr == null)
			{
				this.paragraph.pPr.AddNewNumPr();
			}
			if (this.paragraph.pPr.numPr.numId == null)
			{
				this.paragraph.pPr.numPr.AddNewNumId();
			}
			this.paragraph.pPr.numPr.ilvl = new CT_DecimalNumber();
			this.paragraph.pPr.numPr.ilvl.val = ilvl;
			this.paragraph.pPr.numPr.numId.val = numId;
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00029AAC File Offset: 0x00027CAC
		public string ParagraphText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (XWPFRun xwpfrun in this.runs)
				{
					stringBuilder.Append(xwpfrun.ToString());
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x00029B14 File Offset: 0x00027D14
		public string PictureText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (XWPFRun xwpfrun in this.runs)
				{
					stringBuilder.Append(xwpfrun.PictureText);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00029B7C File Offset: 0x00027D7C
		public string FootnoteText
		{
			get
			{
				return this.footnoteText.ToString();
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00029B8C File Offset: 0x00027D8C
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x00029BC0 File Offset: 0x00027DC0
		public ParagraphAlignment Alignment
		{
			get
			{
				CT_PPr ctppr = this.GetCTPPr();
				if (ctppr != null && ctppr.IsSetJc())
				{
					return EnumConverter.ValueOf<ParagraphAlignment, ST_Jc>(ctppr.jc.val);
				}
				return ParagraphAlignment.LEFT;
			}
			set
			{
				CT_PPr ctppr = this.GetCTPPr();
				CT_Jc ct_Jc = ctppr.IsSetJc() ? ctppr.jc : ctppr.AddNewJc();
				ct_Jc.val = EnumConverter.ValueOf<ST_Jc, ParagraphAlignment>(value);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00029BF7 File Offset: 0x00027DF7
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x00029BFF File Offset: 0x00027DFF
		public int FontAlignment
		{
			get
			{
				return (int)this.Alignment;
			}
			set
			{
				this.Alignment = (ParagraphAlignment)value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00029C08 File Offset: 0x00027E08
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x00029C3C File Offset: 0x00027E3C
		public TextAlignment VerticalAlignment
		{
			get
			{
				CT_PPr ctppr = this.GetCTPPr();
				if (ctppr != null && ctppr.IsSetTextAlignment())
				{
					return EnumConverter.ValueOf<TextAlignment, ST_TextAlignment>(ctppr.textAlignment.val);
				}
				return TextAlignment.AUTO;
			}
			set
			{
				CT_PPr ctppr = this.GetCTPPr();
				CT_TextAlignment ct_TextAlignment = ctppr.IsSetTextAlignment() ? ctppr.textAlignment : ctppr.AddNewTextAlignment();
				ct_TextAlignment.val = EnumConverter.ValueOf<ST_TextAlignment, TextAlignment>(value);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00029C74 File Offset: 0x00027E74
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x00029CA8 File Offset: 0x00027EA8
		public Borders BorderTop
		{
			get
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(false);
				CT_Border ct_Border = null;
				if (ctpbrd != null)
				{
					ct_Border = ctpbrd.top;
				}
				ST_Border val = (ct_Border != null) ? ct_Border.val : ST_Border.none;
				return EnumConverter.ValueOf<Borders, ST_Border>(val);
			}
			set
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(true);
				if (ctpbrd == null)
				{
					throw new RuntimeException("invalid paragraph state");
				}
				CT_Border ct_Border = ctpbrd.IsSetTop() ? ctpbrd.top : ctpbrd.AddNewTop();
				if (value == Borders.None)
				{
					ctpbrd.UnsetTop();
					return;
				}
				ct_Border.val = EnumConverter.ValueOf<ST_Border, Borders>(value);
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x00029CFC File Offset: 0x00027EFC
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x00029D30 File Offset: 0x00027F30
		public Borders BorderBottom
		{
			get
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(false);
				CT_Border ct_Border = null;
				if (ctpbrd != null)
				{
					ct_Border = ctpbrd.bottom;
				}
				ST_Border val = (ct_Border != null) ? ct_Border.val : ST_Border.none;
				return EnumConverter.ValueOf<Borders, ST_Border>(val);
			}
			set
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(true);
				CT_Border ct_Border = ctpbrd.IsSetBottom() ? ctpbrd.bottom : ctpbrd.AddNewBottom();
				if (value == Borders.None)
				{
					ctpbrd.UnsetBottom();
					return;
				}
				ct_Border.val = EnumConverter.ValueOf<ST_Border, Borders>(value);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00029D74 File Offset: 0x00027F74
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x00029DA8 File Offset: 0x00027FA8
		public Borders BorderLeft
		{
			get
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(false);
				CT_Border ct_Border = null;
				if (ctpbrd != null)
				{
					ct_Border = ctpbrd.left;
				}
				ST_Border val = (ct_Border != null) ? ct_Border.val : ST_Border.none;
				return EnumConverter.ValueOf<Borders, ST_Border>(val);
			}
			set
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(true);
				CT_Border ct_Border = ctpbrd.IsSetLeft() ? ctpbrd.left : ctpbrd.AddNewLeft();
				if (value == Borders.None)
				{
					ctpbrd.UnsetLeft();
					return;
				}
				ct_Border.val = EnumConverter.ValueOf<ST_Border, Borders>(value);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00029DEC File Offset: 0x00027FEC
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x00029E20 File Offset: 0x00028020
		public Borders BorderRight
		{
			get
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(false);
				CT_Border ct_Border = null;
				if (ctpbrd != null)
				{
					ct_Border = ctpbrd.right;
				}
				ST_Border val = (ct_Border != null) ? ct_Border.val : ST_Border.none;
				return EnumConverter.ValueOf<Borders, ST_Border>(val);
			}
			set
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(true);
				CT_Border ct_Border = ctpbrd.IsSetRight() ? ctpbrd.right : ctpbrd.AddNewRight();
				if (value == Borders.None)
				{
					ctpbrd.UnsetRight();
					return;
				}
				ct_Border.val = EnumConverter.ValueOf<ST_Border, Borders>(value);
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00029E63 File Offset: 0x00028063
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x00029E84 File Offset: 0x00028084
		public ST_Shd FillPattern
		{
			get
			{
				if (!this.GetCTPPr().IsSetShd())
				{
					return ST_Shd.nil;
				}
				return this.GetCTPPr().shd.val;
			}
			set
			{
				CT_Shd ct_Shd;
				if (!this.GetCTPPr().IsSetShd())
				{
					ct_Shd = this.GetCTPPr().AddNewShd();
				}
				else
				{
					ct_Shd = this.GetCTPPr().shd;
				}
				ct_Shd.val = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00029EC1 File Offset: 0x000280C1
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x00029EE4 File Offset: 0x000280E4
		public string FillBackgroundColor
		{
			get
			{
				if (!this.GetCTPPr().IsSetShd())
				{
					return null;
				}
				return this.GetCTPPr().shd.fill;
			}
			set
			{
				CT_Shd ct_Shd;
				if (!this.GetCTPPr().IsSetShd())
				{
					ct_Shd = this.GetCTPPr().AddNewShd();
				}
				else
				{
					ct_Shd = this.GetCTPPr().shd;
				}
				ct_Shd.color = "auto";
				ct_Shd.fill = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00029F2C File Offset: 0x0002812C
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00029F60 File Offset: 0x00028160
		public Borders BorderBetween
		{
			get
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(false);
				CT_Border ct_Border = null;
				if (ctpbrd != null)
				{
					ct_Border = ctpbrd.between;
				}
				ST_Border val = (ct_Border != null) ? ct_Border.val : ST_Border.none;
				return EnumConverter.ValueOf<Borders, ST_Border>(val);
			}
			set
			{
				CT_PBdr ctpbrd = this.GetCTPBrd(true);
				CT_Border ct_Border = ctpbrd.IsSetBetween() ? ctpbrd.between : ctpbrd.AddNewBetween();
				if (value == Borders.None)
				{
					ctpbrd.UnsetBetween();
					return;
				}
				ct_Border.val = EnumConverter.ValueOf<ST_Border, Borders>(value);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00029FA4 File Offset: 0x000281A4
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x00029FD8 File Offset: 0x000281D8
		public bool IsPageBreak
		{
			get
			{
				CT_PPr ctppr = this.GetCTPPr();
				CT_OnOff ct_OnOff = ctppr.IsSetPageBreakBefore() ? ctppr.pageBreakBefore : null;
				return ct_OnOff != null && ct_OnOff.val;
			}
			set
			{
				CT_PPr ctppr = this.GetCTPPr();
				CT_OnOff ct_OnOff = ctppr.IsSetPageBreakBefore() ? ctppr.pageBreakBefore : ctppr.AddNewPageBreakBefore();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x0002A00C File Offset: 0x0002820C
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x0002A038 File Offset: 0x00028238
		public int SpacingAfter
		{
			get
			{
				CT_Spacing ctspacing = this.GetCTSpacing(false);
				if (ctspacing == null || !ctspacing.IsSetAfter())
				{
					return -1;
				}
				return (int)ctspacing.after;
			}
			set
			{
				CT_Spacing ctspacing = this.GetCTSpacing(true);
				if (ctspacing != null)
				{
					ctspacing.after = (ulong)((long)value);
				}
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0002A058 File Offset: 0x00028258
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x0002A088 File Offset: 0x00028288
		public int SpacingAfterLines
		{
			get
			{
				CT_Spacing ctspacing = this.GetCTSpacing(false);
				if (ctspacing == null || !ctspacing.IsSetAfterLines())
				{
					return -1;
				}
				return int.Parse(ctspacing.afterLines);
			}
			set
			{
				CT_Spacing ctspacing = this.GetCTSpacing(true);
				ctspacing.afterLines = value.ToString();
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0002A0AC File Offset: 0x000282AC
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x0002A0D8 File Offset: 0x000282D8
		public int SpacingBefore
		{
			get
			{
				CT_Spacing ctspacing = this.GetCTSpacing(false);
				if (ctspacing == null || !ctspacing.IsSetBefore())
				{
					return -1;
				}
				return (int)ctspacing.before;
			}
			set
			{
				CT_Spacing ctspacing = this.GetCTSpacing(true);
				ctspacing.before = (ulong)((long)value);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x0002A0F8 File Offset: 0x000282F8
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x0002A128 File Offset: 0x00028328
		public int SpacingBeforeLines
		{
			get
			{
				CT_Spacing ctspacing = this.GetCTSpacing(false);
				if (ctspacing == null || !ctspacing.IsSetBeforeLines())
				{
					return -1;
				}
				return int.Parse(ctspacing.beforeLines);
			}
			set
			{
				CT_Spacing ctspacing = this.GetCTSpacing(true);
				ctspacing.beforeLines = value.ToString();
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0002A14C File Offset: 0x0002834C
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0002A17C File Offset: 0x0002837C
		public LineSpacingRule SpacingLineRule
		{
			get
			{
				CT_Spacing ctspacing = this.GetCTSpacing(false);
				if (ctspacing == null || !ctspacing.IsSetLineRule())
				{
					return LineSpacingRule.AUTO;
				}
				return EnumConverter.ValueOf<LineSpacingRule, ST_LineSpacingRule>(ctspacing.lineRule);
			}
			set
			{
				CT_Spacing ctspacing = this.GetCTSpacing(true);
				ctspacing.lineRule = EnumConverter.ValueOf<ST_LineSpacingRule, LineSpacingRule>(value);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0002A1A0 File Offset: 0x000283A0
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x0002A1D0 File Offset: 0x000283D0
		public int IndentationLeft
		{
			get
			{
				CT_Ind ctind = this.GetCTInd(false);
				if (ctind == null || !ctind.IsSetLeft())
				{
					return -1;
				}
				return int.Parse(ctind.left);
			}
			set
			{
				CT_Ind ctind = this.GetCTInd(true);
				ctind.left = value.ToString();
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0002A1F4 File Offset: 0x000283F4
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x0002A224 File Offset: 0x00028424
		public int IndentationRight
		{
			get
			{
				CT_Ind ctind = this.GetCTInd(false);
				if (ctind == null || !ctind.IsSetRight())
				{
					return -1;
				}
				return int.Parse(ctind.right);
			}
			set
			{
				CT_Ind ctind = this.GetCTInd(true);
				ctind.right = value.ToString();
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x0002A248 File Offset: 0x00028448
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x0002A274 File Offset: 0x00028474
		public int IndentationHanging
		{
			get
			{
				CT_Ind ctind = this.GetCTInd(false);
				if (ctind == null || !ctind.IsSetHanging())
				{
					return -1;
				}
				return (int)ctind.hanging;
			}
			set
			{
				CT_Ind ctind = this.GetCTInd(true);
				ctind.hanging = (ulong)((long)value);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0002A294 File Offset: 0x00028494
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0002A2C0 File Offset: 0x000284C0
		public int IndentationFirstLine
		{
			get
			{
				CT_Ind ctind = this.GetCTInd(false);
				if (ctind == null || !ctind.IsSetFirstLine())
				{
					return -1;
				}
				return (int)ctind.firstLine;
			}
			set
			{
				CT_Ind ctind = this.GetCTInd(true);
				ctind.firstLine = (long)value;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x0002A2DD File Offset: 0x000284DD
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x0002A2E5 File Offset: 0x000284E5
		public int IndentFromLeft
		{
			get
			{
				return this.IndentationLeft;
			}
			set
			{
				this.IndentationLeft = value;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0002A2EE File Offset: 0x000284EE
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0002A2F6 File Offset: 0x000284F6
		public int IndentFromRight
		{
			get
			{
				return this.IndentationRight;
			}
			set
			{
				this.IndentationRight = value;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0002A2FF File Offset: 0x000284FF
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x0002A307 File Offset: 0x00028507
		public int FirstLineIndent
		{
			get
			{
				return this.IndentationFirstLine;
			}
			set
			{
				this.IndentationFirstLine = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0002A310 File Offset: 0x00028510
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0002A344 File Offset: 0x00028544
		public bool IsWordWrapped
		{
			get
			{
				CT_OnOff ct_OnOff = this.GetCTPPr().IsSetWordWrap() ? this.GetCTPPr().wordWrap : null;
				return ct_OnOff != null && ct_OnOff.val;
			}
			set
			{
				CT_OnOff ct_OnOff = this.GetCTPPr().IsSetWordWrap() ? this.GetCTPPr().wordWrap : this.GetCTPPr().AddNewWordWrap();
				if (value)
				{
					ct_OnOff.val = true;
					return;
				}
				ct_OnOff.UnSetVal();
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0002A388 File Offset: 0x00028588
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x0002A390 File Offset: 0x00028590
		[Obsolete]
		public bool IsWordWrap
		{
			get
			{
				return this.IsWordWrapped;
			}
			set
			{
				this.IsWordWrapped = value;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0002A39C File Offset: 0x0002859C
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x0002A3D0 File Offset: 0x000285D0
		public string Style
		{
			get
			{
				CT_PPr ctppr = this.GetCTPPr();
				CT_String ct_String = ctppr.IsSetPStyle() ? ctppr.pStyle : null;
				if (ct_String == null)
				{
					return null;
				}
				return ct_String.val;
			}
			set
			{
				CT_PPr ctppr = this.GetCTPPr();
				CT_String ct_String = (ctppr.pStyle != null) ? ctppr.pStyle : ctppr.AddNewPStyle();
				ct_String.val = value;
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0002A404 File Offset: 0x00028604
		private CT_PBdr GetCTPBrd(bool create)
		{
			CT_PPr ctppr = this.GetCTPPr();
			CT_PBdr ct_PBdr = ctppr.IsSetPBdr() ? ctppr.pBdr : null;
			if (create && ct_PBdr == null)
			{
				ct_PBdr = ctppr.AddNewPBdr();
			}
			return ct_PBdr;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0002A438 File Offset: 0x00028638
		private CT_Spacing GetCTSpacing(bool create)
		{
			CT_PPr ctppr = this.GetCTPPr();
			CT_Spacing ct_Spacing = (ctppr.spacing == null) ? null : ctppr.spacing;
			if (create && ct_Spacing == null)
			{
				ct_Spacing = ctppr.AddNewSpacing();
			}
			return ct_Spacing;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0002A46C File Offset: 0x0002866C
		private CT_Ind GetCTInd(bool create)
		{
			CT_PPr ctppr = this.GetCTPPr();
			CT_Ind ct_Ind = (ctppr.ind == null) ? null : ctppr.ind;
			if (create && ct_Ind == null)
			{
				ct_Ind = ctppr.AddNewInd();
			}
			return ct_Ind;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0002A4A0 File Offset: 0x000286A0
		internal CT_PPr GetCTPPr()
		{
			return (this.paragraph.pPr == null) ? this.paragraph.AddNewPPr() : this.paragraph.pPr;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0002A4D4 File Offset: 0x000286D4
		protected internal void AddRun(CT_R run)
		{
			int count = this.paragraph.GetRList().Count;
			this.paragraph.AddNewR();
			this.paragraph.SetRArray(count, run);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0002A50C File Offset: 0x0002870C
		public void ReplaceText(string oldText, string newText)
		{
			TextSegment textSegment = this.SearchText(oldText, new PositionInParagraph
			{
				Run = 0
			});
			if (textSegment.BeginRun == textSegment.EndRun)
			{
				this.runs[textSegment.BeginRun].ReplaceText(oldText, newText);
				return;
			}
			this.runs[textSegment.BeginRun].ReplaceText(this.runs[textSegment.BeginRun].Text.Substring(textSegment.BeginChar), newText);
			this.runs[textSegment.EndRun].ReplaceText(this.runs[textSegment.EndRun].Text.Substring(0, textSegment.EndChar + 1), "");
			for (int i = textSegment.EndRun - 1; i > textSegment.BeginRun; i--)
			{
				this.RemoveRun(i);
			}
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0002A5F0 File Offset: 0x000287F0
		public TextSegment SearchText(string searched, PositionInParagraph startPos)
		{
			int run = startPos.Run;
			int text = startPos.Text;
			int @char = startPos.Char;
			int beginRun = 0;
			int num = 0;
			bool flag = false;
			for (int i = run; i < this.paragraph.GetRList().Count; i++)
			{
				int beginText = 0;
				int beginChar = 0;
				int num2 = 0;
				CT_R ct_R = this.paragraph.GetRList()[i];
				foreach (object obj in ct_R.Items)
				{
					if (obj is CT_Text)
					{
						if (num2 >= text)
						{
							string value = ((CT_Text)obj).Value;
							int j;
							if (i == run)
							{
								j = @char;
							}
							else
							{
								j = 0;
							}
							while (j < value.Length)
							{
								if (value[j] == searched[0] && num == 0)
								{
									beginText = num2;
									beginChar = j;
									beginRun = i;
									flag = true;
								}
								if (value[j] == searched[num])
								{
									if (num + 1 < searched.Length)
									{
										num++;
									}
									else if (flag)
									{
										return new TextSegment
										{
											BeginRun = beginRun,
											BeginText = beginText,
											BeginChar = beginChar,
											EndRun = i,
											EndText = num2,
											EndChar = j
										};
									}
								}
								else
								{
									num = 0;
								}
								j++;
							}
						}
						num2++;
					}
					else if (!(obj is CT_ProofErr) && !(obj is CT_RPr))
					{
						num = 0;
					}
				}
			}
			return null;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0002A7BC File Offset: 0x000289BC
		public XWPFRun CreateRun()
		{
			XWPFRun xwpfrun = new XWPFRun(this.paragraph.AddNewR(), this);
			this.runs.Add(xwpfrun);
			this.iRuns.Add(xwpfrun);
			return xwpfrun;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0002A7F4 File Offset: 0x000289F4
		public XWPFRun InsertNewRun(int pos)
		{
			if (pos >= 0 && pos <= this.paragraph.SizeOfRArray())
			{
				CT_R r = this.paragraph.InsertNewR(pos);
				XWPFRun xwpfrun = new XWPFRun(r, this);
				int index = this.iRuns.Count;
				if (pos < this.runs.Count)
				{
					XWPFRun item = this.runs[pos];
					int num = this.iRuns.IndexOf(item);
					if (num != -1)
					{
						index = num;
					}
				}
				this.iRuns.Insert(index, xwpfrun);
				this.runs.Insert(pos, xwpfrun);
				return xwpfrun;
			}
			return null;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0002A884 File Offset: 0x00028A84
		public string GetText(TextSegment segment)
		{
			int beginRun = segment.BeginRun;
			int beginText = segment.BeginText;
			int beginChar = segment.BeginChar;
			int endRun = segment.EndRun;
			int endText = segment.EndText;
			int endChar = segment.EndChar;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = beginRun; i <= endRun; i++)
			{
				int num = 0;
				int num2 = this.paragraph.GetRList()[i].GetTList().Count - 1;
				if (i == beginRun)
				{
					num = beginText;
				}
				if (i == endRun)
				{
					num2 = endText;
				}
				for (int j = num; j <= num2; j++)
				{
					string value = this.paragraph.GetRList()[i].GetTArray(j).Value;
					int num3 = 0;
					int num4 = value.Length - 1;
					if (j == beginText && i == beginRun)
					{
						num3 = beginChar;
					}
					if (j == endText && i == endRun)
					{
						num4 = endChar;
					}
					stringBuilder.Append(value.Substring(num3, num4 - num3 + 1));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0002A98C File Offset: 0x00028B8C
		public bool RemoveRun(int pos)
		{
			if (pos >= 0 && pos < this.paragraph.SizeOfRArray())
			{
				XWPFRun item = this.runs[pos];
				this.runs.RemoveAt(pos);
				this.iRuns.Remove(item);
				this.GetCTP().RemoveR(pos);
				return true;
			}
			return false;
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0002A9E0 File Offset: 0x00028BE0
		public BodyElementType ElementType
		{
			get
			{
				return BodyElementType.PARAGRAPH;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0002A9E3 File Offset: 0x00028BE3
		public IBody Body
		{
			get
			{
				return this.part;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x0002A9EB File Offset: 0x00028BEB
		public POIXMLDocumentPart Part
		{
			get
			{
				if (this.part != null)
				{
					return this.part.Part;
				}
				return null;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0002AA02 File Offset: 0x00028C02
		public BodyType PartType
		{
			get
			{
				return this.part.PartType;
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0002AA0F File Offset: 0x00028C0F
		public void AddRun(XWPFRun r)
		{
			if (!this.runs.Contains(r))
			{
				this.runs.Add(r);
			}
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0002AA2C File Offset: 0x00028C2C
		public XWPFRun GetRun(CT_R r)
		{
			for (int i = 0; i < this.runs.Count; i++)
			{
				if (this.runs[i].GetCTR() == r)
				{
					return this.runs[i];
				}
			}
			return null;
		}

		// Token: 0x040003AA RID: 938
		private CT_P paragraph;

		// Token: 0x040003AB RID: 939
		protected IBody part;

		// Token: 0x040003AC RID: 940
		protected XWPFDocument document;

		// Token: 0x040003AD RID: 941
		protected List<XWPFRun> runs;

		// Token: 0x040003AE RID: 942
		protected List<IRunElement> iRuns;

		// Token: 0x040003AF RID: 943
		private StringBuilder footnoteText = new StringBuilder();
	}
}
