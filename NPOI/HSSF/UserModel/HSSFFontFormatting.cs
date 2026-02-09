using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000364 RID: 868
	public class HSSFFontFormatting : IFontFormatting
	{
		// Token: 0x060021FC RID: 8700 RVA: 0x00071939 File Offset: 0x0006FB39
		public HSSFFontFormatting(CFRuleRecord cfRuleRecord)
		{
			this.fontFormatting = cfRuleRecord.FontFormatting;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0007194D File Offset: 0x0006FB4D
		protected FontFormatting GetFontFormattingBlock()
		{
			return this.fontFormatting;
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x00071955 File Offset: 0x0006FB55
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x00071964 File Offset: 0x0006FB64
		public FontSuperScript EscapementType
		{
			get
			{
				return this.fontFormatting.EscapementType;
			}
			set
			{
				switch (value)
				{
				case FontSuperScript.None:
					this.fontFormatting.EscapementType = value;
					this.fontFormatting.IsEscapementTypeModified = false;
					return;
				case FontSuperScript.Super:
				case FontSuperScript.Sub:
					this.fontFormatting.EscapementType = value;
					this.fontFormatting.IsEscapementTypeModified = true;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000719B7 File Offset: 0x0006FBB7
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x000719C4 File Offset: 0x0006FBC4
		public short FontColorIndex
		{
			get
			{
				return this.fontFormatting.FontColorIndex;
			}
			set
			{
				this.fontFormatting.FontColorIndex = value;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000719D2 File Offset: 0x0006FBD2
		// (set) Token: 0x06002203 RID: 8707 RVA: 0x000719DF File Offset: 0x0006FBDF
		public int FontHeight
		{
			get
			{
				return this.fontFormatting.FontHeight;
			}
			set
			{
				this.fontFormatting.FontHeight = value;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000719ED File Offset: 0x0006FBED
		public short FontWeight
		{
			get
			{
				return this.fontFormatting.FontWeight;
			}
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000719FA File Offset: 0x0006FBFA
		protected byte[] GetRawRecord()
		{
			return this.fontFormatting.GetRawRecord();
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x00071A07 File Offset: 0x0006FC07
		// (set) Token: 0x06002207 RID: 8711 RVA: 0x00071A14 File Offset: 0x0006FC14
		public FontUnderlineType UnderlineType
		{
			get
			{
				return this.fontFormatting.UnderlineType;
			}
			set
			{
				switch (value)
				{
				case FontUnderlineType.None:
					this.fontFormatting.UnderlineType = value;
					this.IsUnderlineTypeModified = false;
					return;
				case FontUnderlineType.Single:
				case FontUnderlineType.Double:
					break;
				default:
					switch (value)
					{
					case FontUnderlineType.SingleAccounting:
					case FontUnderlineType.DoubleAccounting:
						break;
					default:
						return;
					}
					break;
				}
				this.fontFormatting.UnderlineType = value;
				this.IsUnderlineTypeModified = true;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002208 RID: 8712 RVA: 0x00071A6E File Offset: 0x0006FC6E
		public bool IsBold
		{
			get
			{
				return this.fontFormatting.IsFontWeightModified && this.fontFormatting.IsBold;
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x00071A8A File Offset: 0x0006FC8A
		// (set) Token: 0x0600220A RID: 8714 RVA: 0x00071A97 File Offset: 0x0006FC97
		public bool IsEscapementTypeModified
		{
			get
			{
				return this.fontFormatting.IsEscapementTypeModified;
			}
			set
			{
				this.fontFormatting.IsEscapementTypeModified = value;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x00071AA5 File Offset: 0x0006FCA5
		// (set) Token: 0x0600220C RID: 8716 RVA: 0x00071AB2 File Offset: 0x0006FCB2
		public bool IsFontCancellationModified
		{
			get
			{
				return this.fontFormatting.IsFontCancellationModified;
			}
			set
			{
				this.fontFormatting.IsFontCancellationModified = value;
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x00071AC0 File Offset: 0x0006FCC0
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x00071ACD File Offset: 0x0006FCCD
		public bool IsFontOutlineModified
		{
			get
			{
				return this.fontFormatting.IsFontOutlineModified;
			}
			set
			{
				this.fontFormatting.IsFontOutlineModified = value;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x00071ADB File Offset: 0x0006FCDB
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x00071AE8 File Offset: 0x0006FCE8
		public bool IsFontShadowModified
		{
			get
			{
				return this.fontFormatting.IsFontShadowModified;
			}
			set
			{
				this.fontFormatting.IsFontShadowModified = value;
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x00071AF6 File Offset: 0x0006FCF6
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x00071B03 File Offset: 0x0006FD03
		public bool IsFontStyleModified
		{
			get
			{
				return this.fontFormatting.IsFontStyleModified;
			}
			set
			{
				this.fontFormatting.IsFontStyleModified = value;
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x00071B11 File Offset: 0x0006FD11
		public bool IsItalic
		{
			get
			{
				return this.fontFormatting.IsFontStyleModified && this.fontFormatting.IsItalic;
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x00071B2D File Offset: 0x0006FD2D
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x00071B49 File Offset: 0x0006FD49
		public bool IsOutlineOn
		{
			get
			{
				return this.fontFormatting.IsFontOutlineModified && this.fontFormatting.IsOutlineOn;
			}
			set
			{
				this.fontFormatting.IsOutlineOn = value;
				this.fontFormatting.IsFontOutlineModified = value;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x00071B63 File Offset: 0x0006FD63
		// (set) Token: 0x06002217 RID: 8727 RVA: 0x00071B7F File Offset: 0x0006FD7F
		public bool IsShadowOn
		{
			get
			{
				return this.fontFormatting.IsFontOutlineModified && this.fontFormatting.IsShadowOn;
			}
			set
			{
				this.fontFormatting.IsShadowOn = value;
				this.fontFormatting.IsFontShadowModified = value;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x00071B99 File Offset: 0x0006FD99
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x00071BB5 File Offset: 0x0006FDB5
		public bool IsStrikeout
		{
			get
			{
				return this.fontFormatting.IsFontCancellationModified && this.fontFormatting.IsStruckout;
			}
			set
			{
				this.fontFormatting.IsStruckout = value;
				this.fontFormatting.IsFontCancellationModified = value;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00071BCF File Offset: 0x0006FDCF
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x00071BDC File Offset: 0x0006FDDC
		public bool IsUnderlineTypeModified
		{
			get
			{
				return this.fontFormatting.IsUnderlineTypeModified;
			}
			set
			{
				this.fontFormatting.IsUnderlineTypeModified = value;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x00071BEA File Offset: 0x0006FDEA
		public bool IsFontWeightModified
		{
			get
			{
				return this.fontFormatting.IsFontWeightModified;
			}
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x00071BF8 File Offset: 0x0006FDF8
		public void SetFontStyle(bool italic, bool bold)
		{
			bool flag = italic || bold;
			this.fontFormatting.IsItalic = italic;
			this.fontFormatting.IsBold = bold;
			this.fontFormatting.IsFontStyleModified = flag;
			this.fontFormatting.IsFontWeightModified = flag;
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x00071C3D File Offset: 0x0006FE3D
		public void ResetFontStyle()
		{
			this.SetFontStyle(false, false);
		}

		// Token: 0x040011A9 RID: 4521
		private FontFormatting fontFormatting;
	}
}
