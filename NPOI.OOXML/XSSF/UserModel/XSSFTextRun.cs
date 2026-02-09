using System;
using System.Drawing;
using NPOI.OpenXmlFormats.Dml;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000068 RID: 104
	public class XSSFTextRun
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x00018BC2 File Offset: 0x00016DC2
		public XSSFTextRun(CT_RegularTextRun r, XSSFTextParagraph p)
		{
			this._r = r;
			this._p = p;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00018BD8 File Offset: 0x00016DD8
		public XSSFTextParagraph ParentParagraph
		{
			get
			{
				return this._p;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00018BE0 File Offset: 0x00016DE0
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x00018BED File Offset: 0x00016DED
		public string Text
		{
			get
			{
				return this._r.t;
			}
			set
			{
				this._r.t = value;
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00018BFB File Offset: 0x00016DFB
		public CT_RegularTextRun GetXmlObject()
		{
			return this._r;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00018C04 File Offset: 0x00016E04
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x00018C68 File Offset: 0x00016E68
		public Color FontColor
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				if (rpr.IsSetSolidFill())
				{
					CT_SolidColorFillProperties solidFill = rpr.solidFill;
					if (solidFill.IsSetSrgbClr())
					{
						CT_SRgbColor srgbClr = solidFill.srgbClr;
						byte[] val = srgbClr.val;
						return Color.FromArgb((int)(byte.MaxValue & val[0]), (int)(byte.MaxValue & val[1]), (int)(byte.MaxValue & val[2]));
					}
				}
				return Color.FromArgb(0, 0, 0);
			}
			set
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				CT_SolidColorFillProperties ct_SolidColorFillProperties = rpr.IsSetSolidFill() ? rpr.solidFill : rpr.AddNewSolidFill();
				CT_SRgbColor ct_SRgbColor = ct_SolidColorFillProperties.IsSetSrgbClr() ? ct_SolidColorFillProperties.srgbClr : ct_SolidColorFillProperties.AddNewSrgbClr();
				ct_SRgbColor.val = new byte[]
				{
					value.R,
					value.G,
					value.B
				};
				if (ct_SolidColorFillProperties.IsSetHslClr())
				{
					ct_SolidColorFillProperties.UnsetHslClr();
				}
				if (ct_SolidColorFillProperties.IsSetPrstClr())
				{
					ct_SolidColorFillProperties.UnsetPrstClr();
				}
				if (ct_SolidColorFillProperties.IsSetSchemeClr())
				{
					ct_SolidColorFillProperties.UnsetSchemeClr();
				}
				if (ct_SolidColorFillProperties.IsSetScrgbClr())
				{
					ct_SolidColorFillProperties.UnsetScrgbClr();
				}
				if (ct_SolidColorFillProperties.IsSetSysClr())
				{
					ct_SolidColorFillProperties.UnsetSysClr();
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00018D1C File Offset: 0x00016F1C
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00018D94 File Offset: 0x00016F94
		public double FontSize
		{
			get
			{
				double num = 1.0;
				double num2 = 11.0;
				CT_TextNormalAutofit normAutofit = this.ParentParagraph.ParentShape.txBody.bodyPr.normAutofit;
				if (normAutofit != null)
				{
					num = (double)normAutofit.fontScale / 100000.0;
				}
				CT_TextCharacterProperties rpr = this.GetRPr();
				if (rpr.IsSetSz())
				{
					num2 = (double)rpr.sz * 0.01;
				}
				return num2 * num;
			}
			set
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				if (value == -1.0)
				{
					if (rpr.IsSetSz())
					{
						rpr.UnsetSz();
						return;
					}
				}
				else
				{
					if (value < 1.0)
					{
						throw new ArgumentException("Minimum font size is 1pt but was " + value);
					}
					rpr.sz = (int)(100.0 * value);
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00018DF8 File Offset: 0x00016FF8
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00018E30 File Offset: 0x00017030
		public double CharacterSpacing
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				if (rpr.IsSetSpc())
				{
					return (double)rpr.spc * 0.01;
				}
				return 0.0;
			}
			set
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				if (value == 0.0)
				{
					if (rpr.IsSetSpc())
					{
						rpr.UnsetSpc();
						return;
					}
				}
				else
				{
					rpr.spc = (int)(100.0 * value);
				}
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00018E71 File Offset: 0x00017071
		public void SetFont(string typeface)
		{
			this.SetFontFamily(typeface, byte.MaxValue, byte.MaxValue, false);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00018E88 File Offset: 0x00017088
		public void SetFontFamily(string typeface, byte charset, byte pictAndFamily, bool isSymbol)
		{
			CT_TextCharacterProperties rpr = this.GetRPr();
			if (typeface == null)
			{
				if (rpr.IsSetLatin())
				{
					rpr.UnsetLatin();
				}
				if (rpr.IsSetCs())
				{
					rpr.UnsetCs();
				}
				if (rpr.IsSetSym())
				{
					rpr.UnsetSym();
					return;
				}
			}
			else
			{
				if (isSymbol)
				{
					CT_TextFont ct_TextFont = rpr.IsSetSym() ? rpr.sym : rpr.AddNewSym();
					ct_TextFont.typeface = typeface;
					return;
				}
				CT_TextFont ct_TextFont2 = rpr.IsSetLatin() ? rpr.latin : rpr.AddNewLatin();
				ct_TextFont2.typeface = typeface;
				if ((sbyte)charset != -1)
				{
					ct_TextFont2.charset = (sbyte)charset;
				}
				if ((sbyte)pictAndFamily != -1)
				{
					ct_TextFont2.pitchFamily = (sbyte)pictAndFamily;
				}
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00018F28 File Offset: 0x00017128
		public string FontFamily
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				CT_TextFont latin = rpr.latin;
				if (latin != null)
				{
					return latin.typeface;
				}
				return "Calibri";
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00018F54 File Offset: 0x00017154
		public byte PitchAndFamily
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				CT_TextFont latin = rpr.latin;
				if (latin != null)
				{
					return (byte)latin.pitchFamily;
				}
				return 0;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00018F7C File Offset: 0x0001717C
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x00018FA6 File Offset: 0x000171A6
		public bool IsStrikethrough
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				return rpr.IsSetStrike() && rpr.strike != ST_TextStrikeType.noStrike;
			}
			set
			{
				this.GetRPr().strike = (value ? ST_TextStrikeType.sngStrike : ST_TextStrikeType.noStrike);
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00018FBC File Offset: 0x000171BC
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00018FE3 File Offset: 0x000171E3
		public bool IsSuperscript
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				return rpr.IsSetBaseline() && rpr.baseline > 0;
			}
			set
			{
				this.SetBaselineOffset(value ? 30.0 : 0.0);
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00019002 File Offset: 0x00017202
		public void SetBaselineOffset(double baselineOffset)
		{
			this.GetRPr().baseline = (int)baselineOffset * 1000;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00019018 File Offset: 0x00017218
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001903F File Offset: 0x0001723F
		public bool IsSubscript
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				return rpr.IsSetBaseline() && rpr.baseline < 0;
			}
			set
			{
				this.SetBaselineOffset(value ? -25.0 : 0.0);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00019060 File Offset: 0x00017260
		public TextCap TextCap
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				if (rpr.IsSetCap())
				{
					return EnumConverter.ValueOf<TextCap, ST_TextCapsType>(rpr.cap);
				}
				return TextCap.NONE;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x000190B0 File Offset: 0x000172B0
		public bool IsBold
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				return rpr.IsSetB() && rpr.b;
			}
			set
			{
				this.GetRPr().b = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x000190C0 File Offset: 0x000172C0
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x000190E4 File Offset: 0x000172E4
		public bool IsItalic
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				return rpr.IsSetI() && rpr.i;
			}
			set
			{
				this.GetRPr().i = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x000190F4 File Offset: 0x000172F4
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0001911E File Offset: 0x0001731E
		public bool IsUnderline
		{
			get
			{
				CT_TextCharacterProperties rpr = this.GetRPr();
				return rpr.IsSetU() && rpr.u != ST_TextUnderlineType.none;
			}
			set
			{
				this.GetRPr().u = (value ? ST_TextUnderlineType.sng : ST_TextUnderlineType.none);
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00019132 File Offset: 0x00017332
		internal CT_TextCharacterProperties GetRPr()
		{
			if (!this._r.IsSetRPr())
			{
				return this._r.AddNewRPr();
			}
			return this._r.rPr;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00019158 File Offset: 0x00017358
		public override string ToString()
		{
			return "[" + base.GetType().ToString() + "]" + this.Text;
		}

		// Token: 0x04000169 RID: 361
		private CT_RegularTextRun _r;

		// Token: 0x0400016A RID: 362
		private XSSFTextParagraph _p;
	}
}
