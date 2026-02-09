using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000239 RID: 569
	public class HSSFFontFormatting
	{
		// Token: 0x060014B8 RID: 5304 RVA: 0x000381BE File Offset: 0x000363BE
		public HSSFFontFormatting(CFRuleRecord cfRuleRecord)
		{
			this.fontFormatting = cfRuleRecord.FontFormatting;
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x000381D2 File Offset: 0x000363D2
		protected FontFormatting GetFontFormattingBlock()
		{
			return this.fontFormatting;
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x000381DA File Offset: 0x000363DA
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x000381E8 File Offset: 0x000363E8
		public short EscapementType
		{
			get
			{
				return this.fontFormatting.EscapementType;
			}
			set
			{
				switch (value)
				{
				case 0:
					this.fontFormatting.EscapementType = value;
					this.fontFormatting.IsEscapementTypeModified = false;
					return;
				case 1:
				case 2:
					this.fontFormatting.EscapementType = value;
					this.fontFormatting.IsEscapementTypeModified = true;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x0003823B File Offset: 0x0003643B
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x00038248 File Offset: 0x00036448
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

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00038256 File Offset: 0x00036456
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x00038263 File Offset: 0x00036463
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

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x00038271 File Offset: 0x00036471
		public short FontWeight
		{
			get
			{
				return this.fontFormatting.FontWeight;
			}
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x0003827E File Offset: 0x0003647E
		protected byte[] GetRawRecord()
		{
			return this.fontFormatting.GetRawRecord();
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0003828B File Offset: 0x0003648B
		// (set) Token: 0x060014C3 RID: 5315 RVA: 0x00038298 File Offset: 0x00036498
		public short UnderlineType
		{
			get
			{
				return this.fontFormatting.UnderlineType;
			}
			set
			{
				switch (value)
				{
				case 0:
					this.fontFormatting.UnderlineType = value;
					this.IsUnderlineTypeModified = false;
					return;
				case 1:
				case 2:
					break;
				default:
					switch (value)
					{
					case 33:
					case 34:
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

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x000382F2 File Offset: 0x000364F2
		public bool IsBold
		{
			get
			{
				return this.fontFormatting.IsFontWeightModified && this.fontFormatting.IsBold;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x0003830E File Offset: 0x0003650E
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x0003831B File Offset: 0x0003651B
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

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x00038329 File Offset: 0x00036529
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x00038336 File Offset: 0x00036536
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

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00038344 File Offset: 0x00036544
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00038351 File Offset: 0x00036551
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

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x0003835F File Offset: 0x0003655F
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x0003836C File Offset: 0x0003656C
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

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x0003837A File Offset: 0x0003657A
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x00038387 File Offset: 0x00036587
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

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x00038395 File Offset: 0x00036595
		public bool IsItalic
		{
			get
			{
				return this.fontFormatting.IsFontStyleModified && this.fontFormatting.IsItalic;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x000383B1 File Offset: 0x000365B1
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x000383CD File Offset: 0x000365CD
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

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x000383E7 File Offset: 0x000365E7
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00038403 File Offset: 0x00036603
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

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x0003841D File Offset: 0x0003661D
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x00038439 File Offset: 0x00036639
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

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00038453 File Offset: 0x00036653
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x00038460 File Offset: 0x00036660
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

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x0003846E File Offset: 0x0003666E
		public bool IsFontWeightModified
		{
			get
			{
				return this.fontFormatting.IsFontWeightModified;
			}
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0003847C File Offset: 0x0003667C
		public void SetFontStyle(bool italic, bool bold)
		{
			bool flag = italic || bold;
			this.fontFormatting.IsItalic = italic;
			this.fontFormatting.IsBold = bold;
			this.fontFormatting.IsFontStyleModified = flag;
			this.fontFormatting.IsFontWeightModified = flag;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x000384C1 File Offset: 0x000366C1
		public void ResetFontStyle()
		{
			this.SetFontStyle(false, false);
		}

		// Token: 0x04000932 RID: 2354
		public const short SS_NONE = 0;

		// Token: 0x04000933 RID: 2355
		public const short SS_SUPER = 1;

		// Token: 0x04000934 RID: 2356
		public const short SS_SUB = 2;

		// Token: 0x04000935 RID: 2357
		public const byte U_NONE = 0;

		// Token: 0x04000936 RID: 2358
		public const byte U_SINGLE = 1;

		// Token: 0x04000937 RID: 2359
		public const byte U_DOUBLE = 2;

		// Token: 0x04000938 RID: 2360
		public const byte U_SINGLE_ACCOUNTING = 33;

		// Token: 0x04000939 RID: 2361
		public const byte U_DOUBLE_ACCOUNTING = 34;

		// Token: 0x0400093A RID: 2362
		private FontFormatting fontFormatting;
	}
}
