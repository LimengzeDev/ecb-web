using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FC RID: 252
	public class SheetExtRecord : StandardRecord
	{
		// Token: 0x06000690 RID: 1680 RVA: 0x000173D8 File Offset: 0x000155D8
		public SheetExtRecord()
		{
			this.rt = 2146;
			this.IsAutoColor = true;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00017444 File Offset: 0x00015644
		public SheetExtRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			if (this.rt != 2146)
			{
				throw new ArgumentException("frtHeader.rt must be equals 0x0862 in SheetExt record");
			}
			this.grbitFrt = in1.ReadShort();
			in1.ReadInt();
			in1.ReadInt();
			this.cb = in1.ReadInt();
			this.optionflag = in1.ReadShort();
			in1.ReadShort();
			if (this.cb == 40)
			{
				this.optionflag2 = in1.ReadShort();
				this.xclrType = in1.ReadInt();
				this.xclrValue = in1.ReadInt();
				this.numTint = in1.ReadLong();
				in1.ReadShort();
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0001753A File Offset: 0x0001573A
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0001754D File Offset: 0x0001574D
		public short TabColorIndex
		{
			get
			{
				return this.icvPlain.GetShortValue(this.optionflag);
			}
			set
			{
				this.optionflag = this.icvPlain.SetShortValue(this.optionflag, value);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00017567 File Offset: 0x00015767
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00017573 File Offset: 0x00015773
		public bool IsAutoColor
		{
			get
			{
				return this.TabColorIndex == 127;
			}
			set
			{
				if (value)
				{
					this.TabColorIndex = 127;
					return;
				}
				this.TabColorIndex = 8;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00017588 File Offset: 0x00015788
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001759B File Offset: 0x0001579B
		public bool EvaluateConditionalFormatting
		{
			get
			{
				return this.fCondFmtCalc.IsSet((int)this.optionflag2);
			}
			set
			{
				this.optionflag2 = (short)this.fCondFmtCalc.SetBoolean((int)this.optionflag2, value);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x000175B6 File Offset: 0x000157B6
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x000175CC File Offset: 0x000157CC
		public bool IsSheetPublished
		{
			get
			{
				return !this.fNotPublished.IsSet((int)this.optionflag2);
			}
			set
			{
				this.optionflag2 = (short)this.fNotPublished.SetBoolean((int)this.optionflag2, !value);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000175EA File Offset: 0x000157EA
		protected override int DataSize
		{
			get
			{
				return 20 + ((this.cb == 40) ? 20 : 0);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x000175FE File Offset: 0x000157FE
		public override short Sid
		{
			get
			{
				return 2146;
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00017608 File Offset: 0x00015808
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteInt(0);
			out1.WriteInt(0);
			this.cb = this.DataSize;
			out1.WriteInt(this.cb);
			out1.WriteShort((int)this.optionflag);
			out1.WriteShort(0);
			if (this.cb == 40)
			{
				out1.WriteShort((int)this.optionflag2);
				out1.WriteInt(this.xclrType);
				out1.WriteInt(this.xclrValue);
				out1.WriteLong(this.numTint);
				out1.WriteShort(0);
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000176A8 File Offset: 0x000158A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SHEETEXT]");
			stringBuilder.Append("[/SHEETEXT]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000176DC File Offset: 0x000158DC
		public override object Clone()
		{
			SheetExtRecord sheetExtRecord = new SheetExtRecord();
			sheetExtRecord.rt = this.rt;
			sheetExtRecord.grbitFrt = this.grbitFrt;
			sheetExtRecord.cb = this.DataSize;
			sheetExtRecord.optionflag = this.optionflag;
			if (this.cb == 40)
			{
				sheetExtRecord.optionflag2 = this.optionflag2;
				sheetExtRecord.xclrType = this.xclrType;
				sheetExtRecord.xclrValue = this.xclrValue;
				sheetExtRecord.numTint = this.numTint;
			}
			return sheetExtRecord;
		}

		// Token: 0x0400045B RID: 1115
		public const short sid = 2146;

		// Token: 0x0400045C RID: 1116
		private short rt;

		// Token: 0x0400045D RID: 1117
		private short grbitFrt;

		// Token: 0x0400045E RID: 1118
		private int cb;

		// Token: 0x0400045F RID: 1119
		private BitField icvPlain = BitFieldFactory.GetInstance(127);

		// Token: 0x04000460 RID: 1120
		private short optionflag = 255;

		// Token: 0x04000461 RID: 1121
		private short optionflag2;

		// Token: 0x04000462 RID: 1122
		private BitField icvPlain12 = BitFieldFactory.GetInstance(127);

		// Token: 0x04000463 RID: 1123
		private BitField fCondFmtCalc = BitFieldFactory.GetInstance(128);

		// Token: 0x04000464 RID: 1124
		private BitField fNotPublished = BitFieldFactory.GetInstance(256);

		// Token: 0x04000465 RID: 1125
		private int xclrType;

		// Token: 0x04000466 RID: 1126
		private int xclrValue;

		// Token: 0x04000467 RID: 1127
		private long numTint;
	}
}
