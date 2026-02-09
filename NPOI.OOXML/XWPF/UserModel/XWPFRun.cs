using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Picture;
using NPOI.OpenXmlFormats.Dml.WordProcessing;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.Util;
using NPOI.WP.UserModel;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C5 RID: 197
	public class XWPFRun : ISDTContents, IRunElement, ICharacterRun
	{
		// Token: 0x06000A2B RID: 2603 RVA: 0x000273A8 File Offset: 0x000255A8
		public XWPFRun(CT_R r, IRunBody p)
		{
			this.run = r;
			this.parent = p;
			IList<CT_Drawing> drawingList = r.GetDrawingList();
			foreach (CT_Drawing ct_Drawing in drawingList)
			{
				List<CT_Anchor> anchorList = ct_Drawing.GetAnchorList();
				foreach (CT_Anchor ct_Anchor in anchorList)
				{
					if (ct_Anchor.docPr != null)
					{
						this.Document.DrawingIdManager.Reserve((long)((ulong)ct_Anchor.docPr.id));
					}
				}
				List<CT_Inline> inlineList = ct_Drawing.GetInlineList();
				foreach (CT_Inline ct_Inline in inlineList)
				{
					if (ct_Inline.docPr != null)
					{
						this.Document.DrawingIdManager.Reserve((long)((ulong)ct_Inline.docPr.id));
					}
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			List<object> list = new List<object>();
			foreach (NPOI.OpenXmlFormats.Wordprocessing.CT_Picture item in r.GetPictList())
			{
				list.Add(item);
			}
			foreach (CT_Drawing item2 in drawingList)
			{
				list.Add(item2);
			}
			this.pictureText = stringBuilder.ToString();
			this.pictures = new List<XWPFPicture>();
			foreach (object o in list)
			{
				foreach (NPOI.OpenXmlFormats.Dml.Picture.CT_Picture ctPic in this.GetCTPictures(o))
				{
					XWPFPicture item3 = new XWPFPicture(ctPic, this);
					this.pictures.Add(item3);
				}
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00027614 File Offset: 0x00025814
		[Obsolete("Use XWPFRun(CTR, IRunBody)")]
		public XWPFRun(CT_R r, XWPFParagraph p) : this(r, p)
		{
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00027620 File Offset: 0x00025820
		private List<NPOI.OpenXmlFormats.Dml.Picture.CT_Picture> GetCTPictures(object o)
		{
			List<NPOI.OpenXmlFormats.Dml.Picture.CT_Picture> result = new List<NPOI.OpenXmlFormats.Dml.Picture.CT_Picture>();
			if (o is CT_Drawing)
			{
				CT_Drawing ct_Drawing = o as CT_Drawing;
				if (ct_Drawing.inline == null)
				{
					return result;
				}
				using (List<CT_Inline>.Enumerator enumerator = ct_Drawing.inline.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CT_Inline ct_Inline = enumerator.Current;
						this.GetPictures(ct_Inline.graphic.graphicData, result);
					}
					return result;
				}
			}
			if (o is CT_GraphicalObjectData)
			{
				this.GetPictures(o as CT_GraphicalObjectData, result);
			}
			return result;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000276B4 File Offset: 0x000258B4
		private void GetPictures(CT_GraphicalObjectData god, List<NPOI.OpenXmlFormats.Dml.Picture.CT_Picture> pictures)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(NPOI.OpenXmlFormats.Dml.Picture.CT_Picture));
			foreach (string s in god.Any)
			{
				StringReader input = new StringReader(s);
				NPOI.OpenXmlFormats.Dml.Picture.CT_Picture item = xmlSerializer.Deserialize(XmlReader.Create(input)) as NPOI.OpenXmlFormats.Dml.Picture.CT_Picture;
				pictures.Add(item);
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00027734 File Offset: 0x00025934
		public CT_R GetCTR()
		{
			return this.run;
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0002773C File Offset: 0x0002593C
		public IRunBody Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00027744 File Offset: 0x00025944
		public XWPFParagraph Paragraph
		{
			get
			{
				if (this.parent is XWPFParagraph)
				{
					return (XWPFParagraph)this.parent;
				}
				return null;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00027760 File Offset: 0x00025960
		public XWPFDocument Document
		{
			get
			{
				if (this.parent != null)
				{
					return this.parent.Document;
				}
				return null;
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00027777 File Offset: 0x00025977
		private bool IsCTOnOff(CT_OnOff onoff)
		{
			return !onoff.IsSetVal() || onoff.val;
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002778C File Offset: 0x0002598C
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x000277C0 File Offset: 0x000259C0
		public bool IsBold
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetB() && this.IsCTOnOff(rPr.b);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetB() ? ct_RPr.b : ct_RPr.AddNewB();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00027814 File Offset: 0x00025A14
		public string GetColor()
		{
			string result = null;
			if (this.run.IsSetRPr())
			{
				CT_RPr rPr = this.run.rPr;
				if (rPr.IsSetColor())
				{
					NPOI.OpenXmlFormats.Wordprocessing.CT_Color color = rPr.color;
					result = color.val;
				}
			}
			return result;
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00027854 File Offset: 0x00025A54
		public void SetColor(string rgbStr)
		{
			CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
			NPOI.OpenXmlFormats.Wordprocessing.CT_Color ct_Color = ct_RPr.IsSetColor() ? ct_RPr.color : ct_RPr.AddNewColor();
			ct_Color.val = rgbStr;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000278A5 File Offset: 0x00025AA5
		public string GetText(int pos)
		{
			if (this.run.SizeOfTArray() != 0)
			{
				return this.run.GetTArray(pos).Value;
			}
			return null;
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x000278C7 File Offset: 0x00025AC7
		public string PictureText
		{
			get
			{
				return this.pictureText;
			}
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x000278D0 File Offset: 0x00025AD0
		public void ReplaceText(string oldText, string newText)
		{
			string text = this.Text.Replace(oldText, newText);
			this.SetText(text);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000278F2 File Offset: 0x00025AF2
		public void SetText(string value)
		{
			this.SetText(value, 0);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000278FC File Offset: 0x00025AFC
		public void AppendText(string value)
		{
			this.SetText(value, this.run.GetTList().Count);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00027918 File Offset: 0x00025B18
		public void SetText(string value, int pos)
		{
			int num = this.run.SizeOfTArray();
			if (pos > num)
			{
				throw new IndexOutOfRangeException("Value too large for the parameter position");
			}
			CT_Text ct_Text = (pos < num && pos >= 0) ? this.run.GetTArray(pos) : this.run.AddNewT();
			ct_Text.Value = value;
			XWPFRun.preserveSpaces(ct_Text);
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00027970 File Offset: 0x00025B70
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x000279A4 File Offset: 0x00025BA4
		public bool IsItalic
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetI() && this.IsCTOnOff(rPr.i);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetI() ? ct_RPr.i : ct_RPr.AddNewI();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x000279F8 File Offset: 0x00025BF8
		public UnderlinePatterns Underline
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				if (rPr != null && rPr.IsSetU())
				{
					ST_Underline val = rPr.u.val;
					return EnumConverter.ValueOf<UnderlinePatterns, ST_Underline>(rPr.u.val);
				}
				return UnderlinePatterns.None;
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00027A3D File Offset: 0x00025C3D
		internal void InsertText(CT_Text text, int textIndex)
		{
			this.run.GetTList().Insert(textIndex, text);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00027A54 File Offset: 0x00025C54
		public void InsertText(string text, int startIndex)
		{
			List<CT_Text> tlist = this.run.GetTList();
			int num = 0;
			for (int i = 0; i < tlist.Count; i++)
			{
				int num2 = num;
				num += tlist[i].Value.Length;
				if (num > startIndex)
				{
					tlist[i].Value = tlist[i].Value.Insert(startIndex - num2, text);
					return;
				}
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00027AC0 File Offset: 0x00025CC0
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.run.Items.Count; i++)
				{
					object obj = this.run.Items[i];
					if (obj is CT_Text && this.run.ItemsElementName[i] != RunItemsChoiceType.instrText)
					{
						stringBuilder.Append(((CT_Text)obj).Value);
					}
					if (obj is CT_FldChar)
					{
						CT_FldChar ct_FldChar = (CT_FldChar)obj;
						if (ct_FldChar.fldCharType == ST_FldCharType.begin && ct_FldChar.ffData != null)
						{
							foreach (CT_FFCheckBox ct_FFCheckBox in ct_FldChar.ffData.GetCheckBoxList())
							{
								if (ct_FFCheckBox.@default.val)
								{
									stringBuilder.Append("|X|");
								}
								else
								{
									stringBuilder.Append("|_|");
								}
							}
						}
					}
					if (obj is CT_PTab)
					{
						stringBuilder.Append("\t");
					}
					if (obj is CT_Br)
					{
						stringBuilder.Append("\n");
					}
					if (obj is CT_Empty)
					{
						if (this.run.ItemsElementName[i] == RunItemsChoiceType.tab)
						{
							stringBuilder.Append("\t");
						}
						if (this.run.ItemsElementName[i] == RunItemsChoiceType.br)
						{
							stringBuilder.Append("\n");
						}
						if (this.run.ItemsElementName[i] == RunItemsChoiceType.cr)
						{
							stringBuilder.Append("\n");
						}
					}
					if (obj is CT_FtnEdnRef)
					{
						CT_FtnEdnRef ct_FtnEdnRef = (CT_FtnEdnRef)obj;
						string value = ct_FtnEdnRef.DomNode.LocalName.Equals("footnoteReference") ? ("[footnoteRef:" + ct_FtnEdnRef.id + "]") : ("[endnoteRef:" + ct_FtnEdnRef.id + "]");
						stringBuilder.Append(value);
					}
				}
				if (this.pictureText != null && this.pictureText.Length > 0)
				{
					stringBuilder.Append("\n").Append(this.pictureText);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00027CE8 File Offset: 0x00025EE8
		public void SetUnderline(UnderlinePatterns value)
		{
			CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
			CT_Underline ct_Underline = (ct_RPr.u == null) ? ct_RPr.AddNewU() : ct_RPr.u;
			ct_Underline.val = EnumConverter.ValueOf<ST_Underline, UnderlinePatterns>(value);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00027D40 File Offset: 0x00025F40
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x00027D74 File Offset: 0x00025F74
		public bool IsStrikeThrough
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetStrike() && this.IsCTOnOff(rPr.strike);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetStrike() ? ct_RPr.strike : ct_RPr.AddNewStrike();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00027DC5 File Offset: 0x00025FC5
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00027DCD File Offset: 0x00025FCD
		[Obsolete]
		public bool IsStrike
		{
			get
			{
				return this.IsStrikeThrough;
			}
			set
			{
				this.IsStrikeThrough = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00027DD8 File Offset: 0x00025FD8
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x00027E0C File Offset: 0x0002600C
		public bool IsDoubleStrikeThrough
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetDstrike() && this.IsCTOnOff(rPr.dstrike);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetDstrike() ? ct_RPr.dstrike : ct_RPr.AddNewDstrike();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00027E60 File Offset: 0x00026060
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x00027E94 File Offset: 0x00026094
		public bool IsSmallCaps
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetSmallCaps() && this.IsCTOnOff(rPr.smallCaps);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetSmallCaps() ? ct_RPr.smallCaps : ct_RPr.AddNewSmallCaps();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00027EE8 File Offset: 0x000260E8
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00027F1C File Offset: 0x0002611C
		public bool IsCapitalized
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetCaps() && this.IsCTOnOff(rPr.caps);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetCaps() ? ct_RPr.caps : ct_RPr.AddNewCaps();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00027F70 File Offset: 0x00026170
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x00027FA4 File Offset: 0x000261A4
		public bool IsShadowed
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetShadow() && this.IsCTOnOff(rPr.shadow);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetShadow() ? ct_RPr.shadow : ct_RPr.AddNewShadow();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00027FF8 File Offset: 0x000261F8
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0002802C File Offset: 0x0002622C
		public bool IsImprinted
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetImprint() && this.IsCTOnOff(rPr.imprint);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetImprint() ? ct_RPr.imprint : ct_RPr.AddNewImprint();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00028080 File Offset: 0x00026280
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x000280B4 File Offset: 0x000262B4
		public bool IsEmbossed
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				return rPr != null && rPr.IsSetEmboss() && this.IsCTOnOff(rPr.emboss);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_OnOff ct_OnOff = ct_RPr.IsSetEmboss() ? ct_RPr.emboss : ct_RPr.AddNewEmboss();
				ct_OnOff.val = value;
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00028108 File Offset: 0x00026308
		[Obsolete]
		public void SetStrike(bool value)
		{
			CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
			CT_OnOff ct_OnOff = ct_RPr.IsSetStrike() ? ct_RPr.strike : ct_RPr.AddNewStrike();
			ct_OnOff.val = value;
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0002815C File Offset: 0x0002635C
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00028194 File Offset: 0x00026394
		public VerticalAlign Subscript
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				if (rPr == null || !rPr.IsSetVertAlign())
				{
					return VerticalAlign.BASELINE;
				}
				return EnumConverter.ValueOf<VerticalAlign, ST_VerticalAlignRun>(rPr.vertAlign.val);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_VerticalAlignRun ct_VerticalAlignRun = ct_RPr.IsSetVertAlign() ? ct_RPr.vertAlign : ct_RPr.AddNewVertAlign();
				ct_VerticalAlignRun.val = EnumConverter.ValueOf<ST_VerticalAlignRun, VerticalAlign>(value);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x000281EC File Offset: 0x000263EC
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x00028220 File Offset: 0x00026420
		public int Kerning
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				if (rPr == null || !rPr.IsSetKern())
				{
					return 0;
				}
				return (int)rPr.kern.val;
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_HpsMeasure ct_HpsMeasure = ct_RPr.IsSetKern() ? ct_RPr.kern : ct_RPr.AddNewKern();
				ct_HpsMeasure.val = (ulong)((long)value);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00028274 File Offset: 0x00026474
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x000282AC File Offset: 0x000264AC
		public int CharacterSpacing
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				if (rPr == null || !rPr.IsSetSpacing())
				{
					return 0;
				}
				return int.Parse(rPr.spacing.val);
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_SignedTwipsMeasure ct_SignedTwipsMeasure = ct_RPr.IsSetSpacing() ? ct_RPr.spacing : ct_RPr.AddNewSpacing();
				ct_SignedTwipsMeasure.val = value.ToString();
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00028303 File Offset: 0x00026503
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0002830C File Offset: 0x0002650C
		public string FontFamily
		{
			get
			{
				return this.GetFontFamily(FontCharRange.None);
			}
			set
			{
				this.SetFontFamily(value, FontCharRange.None);
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00028316 File Offset: 0x00026516
		public string FontName
		{
			get
			{
				return this.FontFamily;
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00028320 File Offset: 0x00026520
		public string GetFontFamily(FontCharRange fcr)
		{
			CT_RPr rPr = this.run.rPr;
			if (rPr == null || !rPr.IsSetRFonts())
			{
				return null;
			}
			CT_Fonts rFonts = rPr.rFonts;
			switch ((fcr == FontCharRange.None) ? FontCharRange.Ascii : fcr)
			{
			default:
				return rFonts.ascii;
			case FontCharRange.CS:
				return rFonts.cs;
			case FontCharRange.EastAsia:
				return rFonts.eastAsia;
			case FontCharRange.HAnsi:
				return rFonts.hAnsi;
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00028388 File Offset: 0x00026588
		public void SetFontFamily(string fontFamily, FontCharRange fcr)
		{
			CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
			CT_Fonts ct_Fonts = ct_RPr.IsSetRFonts() ? ct_RPr.rFonts : ct_RPr.AddNewRFonts();
			if (fcr == FontCharRange.None)
			{
				ct_Fonts.ascii = fontFamily;
				if (!ct_Fonts.IsSetHAnsi())
				{
					ct_Fonts.hAnsi = fontFamily;
				}
				if (!ct_Fonts.IsSetCs())
				{
					ct_Fonts.cs = fontFamily;
				}
				if (!ct_Fonts.IsSetEastAsia())
				{
					ct_Fonts.eastAsia = fontFamily;
					return;
				}
			}
			else
			{
				switch (fcr)
				{
				case FontCharRange.Ascii:
					ct_Fonts.ascii = fontFamily;
					return;
				case FontCharRange.CS:
					ct_Fonts.cs = fontFamily;
					return;
				case FontCharRange.EastAsia:
					ct_Fonts.eastAsia = fontFamily;
					return;
				case FontCharRange.HAnsi:
					ct_Fonts.hAnsi = fontFamily;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00028444 File Offset: 0x00026644
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x00028478 File Offset: 0x00026678
		public int FontSize
		{
			get
			{
				CT_RPr rPr = this.run.rPr;
				if (rPr == null || !rPr.IsSetSz())
				{
					return -1;
				}
				return (int)rPr.sz.val / 2;
			}
			set
			{
				CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
				CT_HpsMeasure ct_HpsMeasure = ct_RPr.IsSetSz() ? ct_RPr.sz : ct_RPr.AddNewSz();
				ct_HpsMeasure.val = (ulong)((long)value * 2L);
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x000284D0 File Offset: 0x000266D0
		public int GetTextPosition()
		{
			CT_RPr rPr = this.run.rPr;
			if (rPr == null || !rPr.IsSetPosition())
			{
				return -1;
			}
			return int.Parse(rPr.position.val);
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00028508 File Offset: 0x00026708
		public void SetTextPosition(int val)
		{
			CT_RPr ct_RPr = this.run.IsSetRPr() ? this.run.rPr : this.run.AddNewRPr();
			CT_SignedHpsMeasure ct_SignedHpsMeasure = ct_RPr.IsSetPosition() ? ct_RPr.position : ct_RPr.AddNewPosition();
			ct_SignedHpsMeasure.val = val.ToString();
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002855F File Offset: 0x0002675F
		public void RemoveBreak()
		{
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00028561 File Offset: 0x00026761
		public void AddBreak()
		{
			this.run.AddNewBr();
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00028570 File Offset: 0x00026770
		public void AddBreak(BreakType type)
		{
			CT_Br ct_Br = this.run.AddNewBr();
			ct_Br.type = EnumConverter.ValueOf<ST_BrType, BreakType>(type);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00028598 File Offset: 0x00026798
		public void AddBreak(BreakClear Clear)
		{
			CT_Br ct_Br = this.run.AddNewBr();
			ct_Br.type = EnumConverter.ValueOf<ST_BrType, BreakType>(BreakType.TEXTWRAPPING);
			ct_Br.clear = EnumConverter.ValueOf<ST_BrClear, BreakClear>(Clear);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x000285C9 File Offset: 0x000267C9
		public void AddTab()
		{
			this.run.AddNewTab();
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x000285D7 File Offset: 0x000267D7
		public void RemoveTab()
		{
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x000285D9 File Offset: 0x000267D9
		public void AddCarriageReturn()
		{
			this.run.AddNewCr();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000285E7 File Offset: 0x000267E7
		public void RemoveCarriageReturn(int i)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000285F0 File Offset: 0x000267F0
		public XWPFPicture AddPicture(Stream pictureData, int pictureType, string filename, int width, int height)
		{
			XWPFDocument document = this.parent.Document;
			string id = document.AddPictureData(pictureData, pictureType);
			XWPFPictureData xwpfpictureData = (XWPFPictureData)document.GetRelationById(id);
			CT_Drawing ct_Drawing = this.run.AddNewDrawing();
			CT_Inline ct_Inline = ct_Drawing.AddNewInline();
			new XmlDocument();
			ct_Inline.graphic = new CT_GraphicalObject();
			ct_Inline.graphic.graphicData = new CT_GraphicalObjectData();
			ct_Inline.graphic.graphicData.uri = "http://schemas.openxmlformats.org/drawingml/2006/picture";
			ct_Inline.distT = 0U;
			ct_Inline.distR = 0U;
			ct_Inline.distB = 0U;
			ct_Inline.distL = 0U;
			NPOI.OpenXmlFormats.Dml.WordProcessing.CT_NonVisualDrawingProps ct_NonVisualDrawingProps = ct_Inline.AddNewDocPr();
			long num = this.parent.Document.DrawingIdManager.ReserveNew();
			ct_NonVisualDrawingProps.id = (uint)num;
			ct_NonVisualDrawingProps.name = "Drawing " + num;
			ct_NonVisualDrawingProps.descr = filename;
			NPOI.OpenXmlFormats.Dml.WordProcessing.CT_PositiveSize2D ct_PositiveSize2D = ct_Inline.AddNewExtent();
			ct_PositiveSize2D.cx = (long)width;
			ct_PositiveSize2D.cy = (long)height;
			NPOI.OpenXmlFormats.Dml.Picture.CT_Picture ct_Picture = new NPOI.OpenXmlFormats.Dml.Picture.CT_Picture();
			CT_PictureNonVisual ct_PictureNonVisual = ct_Picture.AddNewNvPicPr();
			NPOI.OpenXmlFormats.Dml.CT_NonVisualDrawingProps ct_NonVisualDrawingProps2 = ct_PictureNonVisual.AddNewCNvPr();
			ct_NonVisualDrawingProps2.id = 0U;
			ct_NonVisualDrawingProps2.name = "Picture " + num;
			ct_NonVisualDrawingProps2.descr = filename;
			CT_NonVisualPictureProperties ct_NonVisualPictureProperties = ct_PictureNonVisual.AddNewCNvPicPr();
			ct_NonVisualPictureProperties.AddNewPicLocks().noChangeAspect = true;
			CT_BlipFillProperties ct_BlipFillProperties = ct_Picture.AddNewBlipFill();
			CT_Blip ct_Blip = ct_BlipFillProperties.AddNewBlip();
			ct_Blip.embed = xwpfpictureData.GetPackageRelationship().Id;
			ct_BlipFillProperties.AddNewStretch().AddNewFillRect();
			CT_ShapeProperties ct_ShapeProperties = ct_Picture.AddNewSpPr();
			CT_Transform2D ct_Transform2D = ct_ShapeProperties.AddNewXfrm();
			CT_Point2D ct_Point2D = ct_Transform2D.AddNewOff();
			ct_Point2D.x = 0L;
			ct_Point2D.y = 0L;
			NPOI.OpenXmlFormats.Dml.CT_PositiveSize2D ct_PositiveSize2D2 = ct_Transform2D.AddNewExt();
			ct_PositiveSize2D2.cx = (long)width;
			ct_PositiveSize2D2.cy = (long)height;
			CT_PresetGeometry2D ct_PresetGeometry2D = ct_ShapeProperties.AddNewPrstGeom();
			ct_PresetGeometry2D.prst = ST_ShapeType.rect;
			ct_PresetGeometry2D.AddNewAvLst();
			using (MemoryStream memoryStream = new MemoryStream())
			{
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				ct_Picture.Write(streamWriter, "pic:pic");
				streamWriter.Flush();
				memoryStream.Position = 0L;
				StreamReader streamReader = new StreamReader(memoryStream);
				string el = streamReader.ReadToEnd();
				ct_Inline.graphic.graphicData.AddPicElement(el);
			}
			XWPFPicture xwpfpicture = new XWPFPicture(ct_Picture, this);
			this.pictures.Add(xwpfpicture);
			return xwpfpicture;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00028868 File Offset: 0x00026A68
		public List<XWPFPicture> GetEmbeddedPictures()
		{
			return this.pictures;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00028870 File Offset: 0x00026A70
		private static void preserveSpaces(CT_Text xs)
		{
			string value = xs.Value;
			if (value != null && (value.StartsWith(" ") || value.EndsWith(" ")))
			{
				xs.space = "preserve";
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x000288AC File Offset: 0x00026AAC
		public override string ToString()
		{
			return this.Text;
		}

		// Token: 0x0400039D RID: 925
		private CT_R run;

		// Token: 0x0400039E RID: 926
		private string pictureText;

		// Token: 0x0400039F RID: 927
		private IRunBody parent;

		// Token: 0x040003A0 RID: 928
		private List<XWPFPicture> pictures;
	}
}
