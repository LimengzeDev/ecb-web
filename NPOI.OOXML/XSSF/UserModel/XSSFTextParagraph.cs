using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200007F RID: 127
	public class XSSFTextParagraph : IEnumerator<XSSFTextRun>, IDisposable, IEnumerator, IEnumerable<XSSFTextRun>, IEnumerable
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x0001ED6C File Offset: 0x0001CF6C
		public XSSFTextParagraph(CT_TextParagraph p, CT_Shape ctShape)
		{
			this._p = p;
			this._shape = ctShape;
			this._Runs = new List<XSSFTextRun>();
			foreach (object obj in this._p.r)
			{
				if (obj is CT_RegularTextRun)
				{
					CT_RegularTextRun r = (CT_RegularTextRun)obj;
					this._Runs.Add(new XSSFTextRun(r, this));
				}
				else if (obj is CT_TextLineBreak)
				{
					CT_TextLineBreak ct_TextLineBreak = (CT_TextLineBreak)obj;
					CT_RegularTextRun ct_RegularTextRun = new CT_RegularTextRun();
					ct_RegularTextRun.rPr = ct_TextLineBreak.rPr;
					ct_RegularTextRun.t = "\n";
					this._Runs.Add(new XSSFTextRun(ct_RegularTextRun, this));
				}
				else if (obj is CT_TextField)
				{
					CT_TextField ct_TextField = (CT_TextField)obj;
					CT_RegularTextRun ct_RegularTextRun2 = new CT_RegularTextRun();
					ct_RegularTextRun2.rPr = ct_TextField.rPr;
					ct_RegularTextRun2.t = ct_TextField.t;
					this._Runs.Add(new XSSFTextRun(ct_RegularTextRun2, this));
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0001EE90 File Offset: 0x0001D090
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (XSSFTextRun xssftextRun in this._Runs)
				{
					stringBuilder.Append(xssftextRun.Text);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001EEF8 File Offset: 0x0001D0F8
		public CT_TextParagraph GetXmlObject()
		{
			return this._p;
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0001EF00 File Offset: 0x0001D100
		public CT_Shape ParentShape
		{
			get
			{
				return this._shape;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0001EF08 File Offset: 0x0001D108
		public List<XSSFTextRun> TextRuns
		{
			get
			{
				return this._Runs;
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0001EF10 File Offset: 0x0001D110
		public XSSFTextRun AddNewTextRun()
		{
			CT_RegularTextRun ct_RegularTextRun = this._p.AddNewR();
			CT_TextCharacterProperties ct_TextCharacterProperties = ct_RegularTextRun.AddNewRPr();
			ct_TextCharacterProperties.lang = "en-US";
			XSSFTextRun xssftextRun = new XSSFTextRun(ct_RegularTextRun, this);
			this._Runs.Add(xssftextRun);
			return xssftextRun;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0001EF50 File Offset: 0x0001D150
		public XSSFTextRun AddLineBreak()
		{
			CT_TextLineBreak ct_TextLineBreak = this._p.AddNewBr();
			CT_TextCharacterProperties ct_TextCharacterProperties = ct_TextLineBreak.AddNewRPr();
			if (this._Runs.Count > 0)
			{
				CT_TextCharacterProperties rpr = this._Runs[this._Runs.Count - 1].GetRPr();
				ct_TextCharacterProperties = rpr;
			}
			XSSFTextRun xssftextRun = new XSSFLineBreak(new CT_RegularTextRun
			{
				rPr = ct_TextCharacterProperties,
				t = "\n"
			}, this, ct_TextCharacterProperties);
			this._Runs.Add(xssftextRun);
			return xssftextRun;
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0001EFD0 File Offset: 0x0001D1D0
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0001F014 File Offset: 0x0001D214
		public TextAlign TextAlign
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyTextAlignFetcher paragraphPropertyTextAlignFetcher = new XSSFTextParagraph.ParagraphPropertyTextAlignFetcher(this.Level);
				this.fetchParagraphProperty(paragraphPropertyTextAlignFetcher);
				if (paragraphPropertyTextAlignFetcher.GetValue() != null)
				{
					return paragraphPropertyTextAlignFetcher.GetValue().Value;
				}
				return TextAlign.LEFT;
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (value == TextAlign.None)
				{
					if (ct_TextParagraphProperties.IsSetAlgn())
					{
						ct_TextParagraphProperties.UnsetAlgn();
						return;
					}
				}
				else
				{
					ct_TextParagraphProperties.algn = (ST_TextAlignType)(value - 1);
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0001F064 File Offset: 0x0001D264
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0001F0A8 File Offset: 0x0001D2A8
		public TextFontAlign TextFontAlign
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherTextFontAlign paragraphPropertyFetcherTextFontAlign = new XSSFTextParagraph.ParagraphPropertyFetcherTextFontAlign(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherTextFontAlign);
				if (paragraphPropertyFetcherTextFontAlign.GetValue() != null)
				{
					return paragraphPropertyFetcherTextFontAlign.GetValue().Value;
				}
				return TextFontAlign.BASELINE;
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (value == TextFontAlign.None)
				{
					if (ct_TextParagraphProperties.IsSetFontAlgn())
					{
						ct_TextParagraphProperties.UnsetFontAlgn();
						return;
					}
				}
				else
				{
					ct_TextParagraphProperties.fontAlgn = (ST_TextFontAlignType)(value - 1);
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0001F120 File Offset: 0x0001D320
		public string BulletFont
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBulletFont paragraphPropertyFetcherBulletFont = new XSSFTextParagraph.ParagraphPropertyFetcherBulletFont(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBulletFont);
				return paragraphPropertyFetcherBulletFont.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				CT_TextFont ct_TextFont = ct_TextParagraphProperties.IsSetBuFont() ? ct_TextParagraphProperties.buFont : ct_TextParagraphProperties.AddNewBuFont();
				ct_TextFont.typeface = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x0001F174 File Offset: 0x0001D374
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x0001F19C File Offset: 0x0001D39C
		public string BulletCharacter
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBulletCharacter paragraphPropertyFetcherBulletCharacter = new XSSFTextParagraph.ParagraphPropertyFetcherBulletCharacter(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBulletCharacter);
				return paragraphPropertyFetcherBulletCharacter.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				CT_TextCharBullet ct_TextCharBullet = ct_TextParagraphProperties.IsSetBuChar() ? ct_TextParagraphProperties.buChar : ct_TextParagraphProperties.AddNewBuChar();
				ct_TextCharBullet.@char = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0001F1F0 File Offset: 0x0001D3F0
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x0001F218 File Offset: 0x0001D418
		public Color BulletFontColor
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBulletFontColor paragraphPropertyFetcherBulletFontColor = new XSSFTextParagraph.ParagraphPropertyFetcherBulletFontColor(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBulletFontColor);
				return paragraphPropertyFetcherBulletFontColor.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				CT_Color ct_Color = ct_TextParagraphProperties.IsSetBuClr() ? ct_TextParagraphProperties.buClr : ct_TextParagraphProperties.AddNewBuClr();
				CT_SRgbColor ct_SRgbColor = ct_Color.IsSetSrgbClr() ? ct_Color.srgbClr : ct_Color.AddNewSrgbClr();
				ct_SRgbColor.val = new byte[]
				{
					value.R,
					value.G,
					value.B
				};
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0001F2A8 File Offset: 0x0001D4A8
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x0001F2F4 File Offset: 0x0001D4F4
		public double BulletFontSize
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBulletFontSize paragraphPropertyFetcherBulletFontSize = new XSSFTextParagraph.ParagraphPropertyFetcherBulletFontSize(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBulletFontSize);
				if (paragraphPropertyFetcherBulletFontSize.GetValue() != null)
				{
					return paragraphPropertyFetcherBulletFontSize.GetValue().Value;
				}
				return 100.0;
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (value >= 0.0)
				{
					CT_TextBulletSizePercent ct_TextBulletSizePercent = ct_TextParagraphProperties.IsSetBuSzPct() ? ct_TextParagraphProperties.buSzPct : ct_TextParagraphProperties.AddNewBuSzPct();
					ct_TextBulletSizePercent.val = (int)(value * 1000.0);
					if (ct_TextParagraphProperties.IsSetBuSzPts())
					{
						ct_TextParagraphProperties.UnsetBuSzPts();
						return;
					}
				}
				else
				{
					CT_TextBulletSizePoint ct_TextBulletSizePoint = ct_TextParagraphProperties.IsSetBuSzPts() ? ct_TextParagraphProperties.buSzPts : ct_TextParagraphProperties.AddNewBuSzPts();
					ct_TextBulletSizePoint.val = (int)(-value * 100.0);
					if (ct_TextParagraphProperties.IsSetBuSzPct())
					{
						ct_TextParagraphProperties.UnsetBuSzPct();
					}
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0001F3A4 File Offset: 0x0001D5A4
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x0001F3CC File Offset: 0x0001D5CC
		public double Indent
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherIndent paragraphPropertyFetcherIndent = new XSSFTextParagraph.ParagraphPropertyFetcherIndent(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherIndent);
				return paragraphPropertyFetcherIndent.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (value == -1.0)
				{
					if (ct_TextParagraphProperties.IsSetIndent())
					{
						ct_TextParagraphProperties.UnsetIndent();
						return;
					}
				}
				else
				{
					ct_TextParagraphProperties.indent = Units.ToEMU(value);
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0001F428 File Offset: 0x0001D628
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x0001F450 File Offset: 0x0001D650
		public double LeftMargin
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherLeftMargin paragraphPropertyFetcherLeftMargin = new XSSFTextParagraph.ParagraphPropertyFetcherLeftMargin(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherLeftMargin);
				return paragraphPropertyFetcherLeftMargin.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (value == -1.0)
				{
					if (ct_TextParagraphProperties.IsSetMarL())
					{
						ct_TextParagraphProperties.UnsetMarL();
						return;
					}
				}
				else
				{
					ct_TextParagraphProperties.marL = Units.ToEMU(value);
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0001F4AC File Offset: 0x0001D6AC
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0001F4D4 File Offset: 0x0001D6D4
		public double RightMargin
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherRightMargin paragraphPropertyFetcherRightMargin = new XSSFTextParagraph.ParagraphPropertyFetcherRightMargin(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherRightMargin);
				return paragraphPropertyFetcherRightMargin.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (value == -1.0)
				{
					if (ct_TextParagraphProperties.IsSetMarR())
					{
						ct_TextParagraphProperties.UnsetMarR();
						return;
					}
				}
				else
				{
					ct_TextParagraphProperties.marR = Units.ToEMU(value);
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0001F530 File Offset: 0x0001D730
		public double DefaultTabSize
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherDefaultTabSize paragraphPropertyFetcherDefaultTabSize = new XSSFTextParagraph.ParagraphPropertyFetcherDefaultTabSize(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherDefaultTabSize);
				return paragraphPropertyFetcherDefaultTabSize.GetValue();
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0001F558 File Offset: 0x0001D758
		public double GetTabStop(int idx)
		{
			XSSFTextParagraph.ParagraphPropertyFetcherTabStop paragraphPropertyFetcherTabStop = new XSSFTextParagraph.ParagraphPropertyFetcherTabStop(this.Level, idx);
			this.fetchParagraphProperty(paragraphPropertyFetcherTabStop);
			return paragraphPropertyFetcherTabStop.GetValue();
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0001F580 File Offset: 0x0001D780
		public void AddTabStop(double value)
		{
			CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
			CT_TextTabStopList ct_TextTabStopList = ct_TextParagraphProperties.IsSetTabLst() ? ct_TextParagraphProperties.tabLst : ct_TextParagraphProperties.AddNewTabLst();
			ct_TextTabStopList.AddNewTab().pos = Units.ToEMU(value);
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0001F5DC File Offset: 0x0001D7DC
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x0001F670 File Offset: 0x0001D870
		public double LineSpacing
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherLineSpacing paragraphPropertyFetcherLineSpacing = new XSSFTextParagraph.ParagraphPropertyFetcherLineSpacing(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherLineSpacing);
				double num = (paragraphPropertyFetcherLineSpacing.GetValue() == null) ? 100.0 : paragraphPropertyFetcherLineSpacing.GetValue().Value;
				if (num > 0.0)
				{
					CT_TextNormalAutofit normAutofit = this._shape.txBody.bodyPr.normAutofit;
					if (normAutofit != null)
					{
						double num2 = 1.0 - (double)normAutofit.lnSpcReduction / 100000.0;
						num *= num2;
					}
				}
				return num;
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				CT_TextSpacing ct_TextSpacing = new CT_TextSpacing();
				if (value >= 0.0)
				{
					ct_TextSpacing.AddNewSpcPct().val = (int)(value * 1000.0);
				}
				else
				{
					ct_TextSpacing.AddNewSpcPts().val = (int)(-value * 100.0);
				}
				ct_TextParagraphProperties.lnSpc = ct_TextSpacing;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0001F6F0 File Offset: 0x0001D8F0
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x0001F71C File Offset: 0x0001D91C
		public double SpaceBefore
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherSpaceBefore paragraphPropertyFetcherSpaceBefore = new XSSFTextParagraph.ParagraphPropertyFetcherSpaceBefore(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherSpaceBefore);
				return paragraphPropertyFetcherSpaceBefore.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				CT_TextSpacing ct_TextSpacing = new CT_TextSpacing();
				if (value >= 0.0)
				{
					ct_TextSpacing.AddNewSpcPct().val = (int)(value * 1000.0);
				}
				else
				{
					ct_TextSpacing.AddNewSpcPts().val = (int)(-value * 100.0);
				}
				ct_TextParagraphProperties.spcBef = ct_TextSpacing;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x0001F79C File Offset: 0x0001D99C
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x0001F7C4 File Offset: 0x0001D9C4
		public double SpaceAfter
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherSpaceAfter paragraphPropertyFetcherSpaceAfter = new XSSFTextParagraph.ParagraphPropertyFetcherSpaceAfter(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherSpaceAfter);
				return paragraphPropertyFetcherSpaceAfter.GetValue();
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				CT_TextSpacing ct_TextSpacing = new CT_TextSpacing();
				if (value >= 0.0)
				{
					ct_TextSpacing.AddNewSpcPct().val = (int)(value * 1000.0);
				}
				else
				{
					ct_TextSpacing.AddNewSpcPts().val = (int)(-value * 100.0);
				}
				ct_TextParagraphProperties.spcAft = ct_TextSpacing;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x0001F844 File Offset: 0x0001DA44
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x0001F868 File Offset: 0x0001DA68
		public int Level
		{
			get
			{
				CT_TextParagraphProperties pPr = this._p.pPr;
				if (pPr == null)
				{
					return 0;
				}
				return pPr.lvl;
			}
			set
			{
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				ct_TextParagraphProperties.lvl = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0001F8A4 File Offset: 0x0001DAA4
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x0001F8E8 File Offset: 0x0001DAE8
		public bool IsBullet
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBullet paragraphPropertyFetcherBullet = new XSSFTextParagraph.ParagraphPropertyFetcherBullet(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBullet);
				return paragraphPropertyFetcherBullet.GetValue() != null && paragraphPropertyFetcherBullet.GetValue().Value;
			}
			set
			{
				if (this.IsBullet == value)
				{
					return;
				}
				CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
				if (!value)
				{
					ct_TextParagraphProperties.AddNewBuNone();
					if (ct_TextParagraphProperties.IsSetBuAutoNum())
					{
						ct_TextParagraphProperties.UnsetBuAutoNum();
					}
					if (ct_TextParagraphProperties.IsSetBuBlip())
					{
						ct_TextParagraphProperties.UnsetBuBlip();
					}
					if (ct_TextParagraphProperties.IsSetBuChar())
					{
						ct_TextParagraphProperties.UnsetBuChar();
					}
					if (ct_TextParagraphProperties.IsSetBuClr())
					{
						ct_TextParagraphProperties.UnsetBuClr();
					}
					if (ct_TextParagraphProperties.IsSetBuClrTx())
					{
						ct_TextParagraphProperties.UnsetBuClrTx();
					}
					if (ct_TextParagraphProperties.IsSetBuFont())
					{
						ct_TextParagraphProperties.UnsetBuFont();
					}
					if (ct_TextParagraphProperties.IsSetBuFontTx())
					{
						ct_TextParagraphProperties.UnsetBuFontTx();
					}
					if (ct_TextParagraphProperties.IsSetBuSzPct())
					{
						ct_TextParagraphProperties.UnsetBuSzPct();
					}
					if (ct_TextParagraphProperties.IsSetBuSzPts())
					{
						ct_TextParagraphProperties.UnsetBuSzPts();
					}
					if (ct_TextParagraphProperties.IsSetBuSzTx())
					{
						ct_TextParagraphProperties.UnsetBuSzTx();
						return;
					}
				}
				else
				{
					if (ct_TextParagraphProperties.IsSetBuNone())
					{
						ct_TextParagraphProperties.UnsetBuNone();
					}
					if (!ct_TextParagraphProperties.IsSetBuFont())
					{
						ct_TextParagraphProperties.AddNewBuFont().typeface = "Arial";
					}
					if (!ct_TextParagraphProperties.IsSetBuAutoNum())
					{
						ct_TextParagraphProperties.AddNewBuChar().@char = "•";
					}
				}
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0001F9FC File Offset: 0x0001DBFC
		public void SetBullet(ListAutoNumber scheme, int startAt)
		{
			if (startAt < 1)
			{
				throw new ArgumentException("Start Number must be greater or equal that 1");
			}
			CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
			CT_TextAutonumberBullet ct_TextAutonumberBullet = ct_TextParagraphProperties.IsSetBuAutoNum() ? ct_TextParagraphProperties.buAutoNum : ct_TextParagraphProperties.AddNewBuAutoNum();
			ct_TextAutonumberBullet.type = (ST_TextAutonumberScheme)scheme;
			ct_TextAutonumberBullet.startAt = startAt;
			if (!ct_TextParagraphProperties.IsSetBuFont())
			{
				ct_TextParagraphProperties.AddNewBuFont().typeface = "Arial";
			}
			if (ct_TextParagraphProperties.IsSetBuNone())
			{
				ct_TextParagraphProperties.UnsetBuNone();
			}
			if (ct_TextParagraphProperties.IsSetBuBlip())
			{
				ct_TextParagraphProperties.UnsetBuBlip();
			}
			if (ct_TextParagraphProperties.IsSetBuChar())
			{
				ct_TextParagraphProperties.UnsetBuChar();
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0001FAA8 File Offset: 0x0001DCA8
		public void SetBullet(ListAutoNumber scheme)
		{
			CT_TextParagraphProperties ct_TextParagraphProperties = this._p.IsSetPPr() ? this._p.pPr : this._p.AddNewPPr();
			CT_TextAutonumberBullet ct_TextAutonumberBullet = ct_TextParagraphProperties.IsSetBuAutoNum() ? ct_TextParagraphProperties.buAutoNum : ct_TextParagraphProperties.AddNewBuAutoNum();
			ct_TextAutonumberBullet.type = (ST_TextAutonumberScheme)scheme;
			if (!ct_TextParagraphProperties.IsSetBuFont())
			{
				ct_TextParagraphProperties.AddNewBuFont().typeface = "Arial";
			}
			if (ct_TextParagraphProperties.IsSetBuNone())
			{
				ct_TextParagraphProperties.UnsetBuNone();
			}
			if (ct_TextParagraphProperties.IsSetBuBlip())
			{
				ct_TextParagraphProperties.UnsetBuBlip();
			}
			if (ct_TextParagraphProperties.IsSetBuChar())
			{
				ct_TextParagraphProperties.UnsetBuChar();
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x0001FB3C File Offset: 0x0001DD3C
		public bool IsBulletAutoNumber
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherIsBulletAutoNumber paragraphPropertyFetcherIsBulletAutoNumber = new XSSFTextParagraph.ParagraphPropertyFetcherIsBulletAutoNumber(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherIsBulletAutoNumber);
				return paragraphPropertyFetcherIsBulletAutoNumber.GetValue();
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0001FB64 File Offset: 0x0001DD64
		public int BulletAutoNumberStart
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBulletAutoNumberStart paragraphPropertyFetcherBulletAutoNumberStart = new XSSFTextParagraph.ParagraphPropertyFetcherBulletAutoNumberStart(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBulletAutoNumberStart);
				return paragraphPropertyFetcherBulletAutoNumberStart.GetValue();
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0001FB8C File Offset: 0x0001DD8C
		public ListAutoNumber BulletAutoNumberScheme
		{
			get
			{
				XSSFTextParagraph.ParagraphPropertyFetcherBulletAutoNumberScheme paragraphPropertyFetcherBulletAutoNumberScheme = new XSSFTextParagraph.ParagraphPropertyFetcherBulletAutoNumberScheme(this.Level);
				this.fetchParagraphProperty(paragraphPropertyFetcherBulletAutoNumberScheme);
				if (paragraphPropertyFetcherBulletAutoNumberScheme.GetValue() != null)
				{
					return paragraphPropertyFetcherBulletAutoNumberScheme.GetValue().Value;
				}
				return ListAutoNumber.ARABIC_PLAIN;
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001FBD0 File Offset: 0x0001DDD0
		private bool fetchParagraphProperty(ParagraphPropertyFetcher visitor)
		{
			bool flag = false;
			if (this._p.IsSetPPr())
			{
				flag = visitor.Fetch(this._p.pPr);
			}
			if (!flag)
			{
				flag = visitor.Fetch(this._shape);
			}
			return flag;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001FC0F File Offset: 0x0001DE0F
		public override string ToString()
		{
			return "[" + base.GetType().ToString() + "]" + this.Text;
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0001FC31 File Offset: 0x0001DE31
		public XSSFTextRun Current
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0001FC38 File Offset: 0x0001DE38
		public void Dispose()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x0001FC3F File Offset: 0x0001DE3F
		object IEnumerator.Current
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001FC46 File Offset: 0x0001DE46
		public bool MoveNext()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001FC4D File Offset: 0x0001DE4D
		public void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001FC54 File Offset: 0x0001DE54
		public IEnumerator<XSSFTextRun> GetEnumerator()
		{
			return this._Runs.GetEnumerator();
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001FC66 File Offset: 0x0001DE66
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._Runs.GetEnumerator();
		}

		// Token: 0x040001D0 RID: 464
		private CT_TextParagraph _p;

		// Token: 0x040001D1 RID: 465
		private CT_Shape _shape;

		// Token: 0x040001D2 RID: 466
		private List<XSSFTextRun> _Runs;

		// Token: 0x02000080 RID: 128
		private class ParagraphPropertyTextAlignFetcher : ParagraphPropertyFetcher<TextAlign?>
		{
			// Token: 0x0600082B RID: 2091 RVA: 0x0001FC78 File Offset: 0x0001DE78
			public ParagraphPropertyTextAlignFetcher(int level) : base(level)
			{
			}

			// Token: 0x0600082C RID: 2092 RVA: 0x0001FC84 File Offset: 0x0001DE84
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetAlgn())
				{
					TextAlign value = (TextAlign)(props.algn + 1);
					base.SetValue(new TextAlign?(value));
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000081 RID: 129
		private class ParagraphPropertyFetcherTextFontAlign : ParagraphPropertyFetcher<TextFontAlign?>
		{
			// Token: 0x0600082D RID: 2093 RVA: 0x0001FCB1 File Offset: 0x0001DEB1
			public ParagraphPropertyFetcherTextFontAlign(int level) : base(level)
			{
			}

			// Token: 0x0600082E RID: 2094 RVA: 0x0001FCBC File Offset: 0x0001DEBC
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetFontAlgn())
				{
					TextFontAlign value = (TextFontAlign)(props.fontAlgn + 1);
					base.SetValue(new TextFontAlign?(value));
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000082 RID: 130
		private class ParagraphPropertyFetcherBulletFont : ParagraphPropertyFetcher<string>
		{
			// Token: 0x0600082F RID: 2095 RVA: 0x0001FCE9 File Offset: 0x0001DEE9
			public ParagraphPropertyFetcherBulletFont(int level) : base(level)
			{
			}

			// Token: 0x06000830 RID: 2096 RVA: 0x0001FCF2 File Offset: 0x0001DEF2
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuFont())
				{
					base.SetValue(props.buFont.typeface);
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000083 RID: 131
		private class ParagraphPropertyFetcherBulletCharacter : ParagraphPropertyFetcher<string>
		{
			// Token: 0x06000831 RID: 2097 RVA: 0x0001FD10 File Offset: 0x0001DF10
			public ParagraphPropertyFetcherBulletCharacter(int level) : base(level)
			{
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x0001FD19 File Offset: 0x0001DF19
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuChar())
				{
					base.SetValue(props.buChar.@char);
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000084 RID: 132
		private class ParagraphPropertyFetcherBulletFontColor : ParagraphPropertyFetcher<Color>
		{
			// Token: 0x06000833 RID: 2099 RVA: 0x0001FD37 File Offset: 0x0001DF37
			public ParagraphPropertyFetcherBulletFontColor(int level) : base(level)
			{
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x0001FD40 File Offset: 0x0001DF40
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuClr() && props.buClr.IsSetSrgbClr())
				{
					CT_SRgbColor srgbClr = props.buClr.srgbClr;
					byte[] val = srgbClr.val;
					base.SetValue(Color.FromArgb((int)(byte.MaxValue & val[0]), (int)(byte.MaxValue & val[1]), (int)(byte.MaxValue & val[2])));
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000085 RID: 133
		private class ParagraphPropertyFetcherBulletFontSize : ParagraphPropertyFetcher<double?>
		{
			// Token: 0x06000835 RID: 2101 RVA: 0x0001FD9E File Offset: 0x0001DF9E
			public ParagraphPropertyFetcherBulletFontSize(int level) : base(level)
			{
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x0001FDA8 File Offset: 0x0001DFA8
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuSzPct())
				{
					base.SetValue(new double?((double)props.buSzPct.val * 0.001));
					return true;
				}
				if (props.IsSetBuSzPts())
				{
					base.SetValue(new double?((double)(-(double)props.buSzPts.val) * 0.01));
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000086 RID: 134
		private class ParagraphPropertyFetcherIndent : ParagraphPropertyFetcher<double>
		{
			// Token: 0x06000837 RID: 2103 RVA: 0x0001FE0D File Offset: 0x0001E00D
			public ParagraphPropertyFetcherIndent(int level) : base(level)
			{
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x0001FE16 File Offset: 0x0001E016
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetIndent())
				{
					base.SetValue(Units.ToPoints((long)props.indent));
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000087 RID: 135
		private class ParagraphPropertyFetcherLeftMargin : ParagraphPropertyFetcher<double>
		{
			// Token: 0x06000839 RID: 2105 RVA: 0x0001FE35 File Offset: 0x0001E035
			public ParagraphPropertyFetcherLeftMargin(int level) : base(level)
			{
			}

			// Token: 0x0600083A RID: 2106 RVA: 0x0001FE40 File Offset: 0x0001E040
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetMarL())
				{
					double value = Units.ToPoints((long)props.marL);
					base.SetValue(value);
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000088 RID: 136
		private class ParagraphPropertyFetcherRightMargin : ParagraphPropertyFetcher<double>
		{
			// Token: 0x0600083B RID: 2107 RVA: 0x0001FE6C File Offset: 0x0001E06C
			public ParagraphPropertyFetcherRightMargin(int level) : base(level)
			{
			}

			// Token: 0x0600083C RID: 2108 RVA: 0x0001FE78 File Offset: 0x0001E078
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetMarR())
				{
					double value = Units.ToPoints((long)props.marR);
					base.SetValue(value);
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000089 RID: 137
		private class ParagraphPropertyFetcherDefaultTabSize : ParagraphPropertyFetcher<double>
		{
			// Token: 0x0600083D RID: 2109 RVA: 0x0001FEA4 File Offset: 0x0001E0A4
			public ParagraphPropertyFetcherDefaultTabSize(int level) : base(level)
			{
			}

			// Token: 0x0600083E RID: 2110 RVA: 0x0001FEB0 File Offset: 0x0001E0B0
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetDefTabSz())
				{
					double value = Units.ToPoints((long)props.defTabSz);
					base.SetValue(value);
					return true;
				}
				return false;
			}
		}

		// Token: 0x0200008A RID: 138
		private class ParagraphPropertyFetcherTabStop : ParagraphPropertyFetcher<double>
		{
			// Token: 0x0600083F RID: 2111 RVA: 0x0001FEDC File Offset: 0x0001E0DC
			public ParagraphPropertyFetcherTabStop(int level, int idx) : base(level)
			{
				this.idx = idx;
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x0001FEEC File Offset: 0x0001E0EC
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetTabLst())
				{
					CT_TextTabStopList tabLst = props.tabLst;
					if (this.idx < tabLst.SizeOfTabArray())
					{
						CT_TextTabStop tabArray = tabLst.GetTabArray(this.idx);
						double value = Units.ToPoints((long)tabArray.pos);
						base.SetValue(value);
						return true;
					}
				}
				return false;
			}

			// Token: 0x040001D3 RID: 467
			private int idx;
		}

		// Token: 0x0200008B RID: 139
		private class ParagraphPropertyFetcherLineSpacing : ParagraphPropertyFetcher<double?>
		{
			// Token: 0x06000841 RID: 2113 RVA: 0x0001FF3A File Offset: 0x0001E13A
			public ParagraphPropertyFetcherLineSpacing(int level) : base(level)
			{
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x0001FF44 File Offset: 0x0001E144
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetLnSpc())
				{
					CT_TextSpacing lnSpc = props.lnSpc;
					if (lnSpc.IsSetSpcPct())
					{
						base.SetValue(new double?((double)lnSpc.spcPct.val * 0.001));
					}
					else if (lnSpc.IsSetSpcPts())
					{
						base.SetValue(new double?((double)(-(double)lnSpc.spcPts.val) * 0.01));
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x0200008C RID: 140
		private class ParagraphPropertyFetcherSpaceBefore : ParagraphPropertyFetcher<double>
		{
			// Token: 0x06000843 RID: 2115 RVA: 0x0001FFB8 File Offset: 0x0001E1B8
			public ParagraphPropertyFetcherSpaceBefore(int level) : base(level)
			{
			}

			// Token: 0x06000844 RID: 2116 RVA: 0x0001FFC4 File Offset: 0x0001E1C4
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetSpcBef())
				{
					CT_TextSpacing spcBef = props.spcBef;
					if (spcBef.IsSetSpcPct())
					{
						base.SetValue((double)spcBef.spcPct.val * 0.001);
					}
					else if (spcBef.IsSetSpcPts())
					{
						base.SetValue((double)(-(double)spcBef.spcPts.val) * 0.01);
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x0200008D RID: 141
		private class ParagraphPropertyFetcherSpaceAfter : ParagraphPropertyFetcher<double>
		{
			// Token: 0x06000845 RID: 2117 RVA: 0x0002002E File Offset: 0x0001E22E
			public ParagraphPropertyFetcherSpaceAfter(int level) : base(level)
			{
			}

			// Token: 0x06000846 RID: 2118 RVA: 0x00020038 File Offset: 0x0001E238
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetSpcAft())
				{
					CT_TextSpacing spcAft = props.spcAft;
					if (spcAft.IsSetSpcPct())
					{
						base.SetValue((double)spcAft.spcPct.val * 0.001);
					}
					else if (spcAft.IsSetSpcPts())
					{
						base.SetValue((double)(-(double)spcAft.spcPts.val) * 0.01);
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x0200008E RID: 142
		private class ParagraphPropertyFetcherBullet : ParagraphPropertyFetcher<bool?>
		{
			// Token: 0x06000847 RID: 2119 RVA: 0x000200A2 File Offset: 0x0001E2A2
			public ParagraphPropertyFetcherBullet(int level) : base(level)
			{
			}

			// Token: 0x06000848 RID: 2120 RVA: 0x000200AB File Offset: 0x0001E2AB
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuNone())
				{
					base.SetValue(new bool?(false));
					return true;
				}
				if (props.IsSetBuFont() && (props.IsSetBuChar() || props.IsSetBuAutoNum()))
				{
					base.SetValue(new bool?(true));
					return true;
				}
				return false;
			}
		}

		// Token: 0x0200008F RID: 143
		private class ParagraphPropertyFetcherIsBulletAutoNumber : ParagraphPropertyFetcher<bool>
		{
			// Token: 0x06000849 RID: 2121 RVA: 0x000200EA File Offset: 0x0001E2EA
			public ParagraphPropertyFetcherIsBulletAutoNumber(int level) : base(level)
			{
			}

			// Token: 0x0600084A RID: 2122 RVA: 0x000200F3 File Offset: 0x0001E2F3
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuAutoNum())
				{
					base.SetValue(true);
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000090 RID: 144
		private class ParagraphPropertyFetcherBulletAutoNumberStart : ParagraphPropertyFetcher<int>
		{
			// Token: 0x0600084B RID: 2123 RVA: 0x00020107 File Offset: 0x0001E307
			public ParagraphPropertyFetcherBulletAutoNumberStart(int level) : base(level)
			{
			}

			// Token: 0x0600084C RID: 2124 RVA: 0x00020110 File Offset: 0x0001E310
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuAutoNum() && props.buAutoNum.IsSetStartAt())
				{
					base.SetValue(props.buAutoNum.startAt);
					return true;
				}
				return false;
			}
		}

		// Token: 0x02000091 RID: 145
		private class ParagraphPropertyFetcherBulletAutoNumberScheme : ParagraphPropertyFetcher<ListAutoNumber?>
		{
			// Token: 0x0600084D RID: 2125 RVA: 0x0002013B File Offset: 0x0001E33B
			public ParagraphPropertyFetcherBulletAutoNumberScheme(int level) : base(level)
			{
			}

			// Token: 0x0600084E RID: 2126 RVA: 0x00020144 File Offset: 0x0001E344
			public override bool Fetch(CT_TextParagraphProperties props)
			{
				if (props.IsSetBuAutoNum())
				{
					base.SetValue(new ListAutoNumber?((ListAutoNumber)props.buAutoNum.type));
					return true;
				}
				return false;
			}
		}
	}
}
