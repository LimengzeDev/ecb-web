using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A5 RID: 421
	public class SheetExtRecord : StandardRecord
	{
		// Token: 0x06001044 RID: 4164 RVA: 0x0002B3A8 File Offset: 0x000295A8
		public SheetExtRecord()
		{
			this.rt = 2146;
			this.IsAutoColor = true;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0002B414 File Offset: 0x00029614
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

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0002B50A File Offset: 0x0002970A
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x0002B51D File Offset: 0x0002971D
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

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0002B537 File Offset: 0x00029737
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x0002B543 File Offset: 0x00029743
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

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0002B558 File Offset: 0x00029758
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x0002B56B File Offset: 0x0002976B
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

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0002B586 File Offset: 0x00029786
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x0002B59C File Offset: 0x0002979C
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

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0002B5BA File Offset: 0x000297BA
		protected override int DataSize
		{
			get
			{
				return 20 + ((this.cb == 40) ? 20 : 0);
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0002B5CE File Offset: 0x000297CE
		public override short Sid
		{
			get
			{
				return 2146;
			}
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0002B5D8 File Offset: 0x000297D8
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x06001051 RID: 4177 RVA: 0x0002B678 File Offset: 0x00029878
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SHEETEXT]");
			stringBuilder.Append("[/SHEETEXT]");
			return stringBuilder.ToString();
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0002B6AC File Offset: 0x000298AC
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

		// Token: 0x04000715 RID: 1813
		public const short sid = 2146;

		// Token: 0x04000716 RID: 1814
		private short rt;

		// Token: 0x04000717 RID: 1815
		private short grbitFrt;

		// Token: 0x04000718 RID: 1816
		private int cb;

		// Token: 0x04000719 RID: 1817
		private BitField icvPlain = BitFieldFactory.GetInstance(127);

		// Token: 0x0400071A RID: 1818
		private short optionflag = 255;

		// Token: 0x0400071B RID: 1819
		private short optionflag2;

		// Token: 0x0400071C RID: 1820
		private BitField icvPlain12 = BitFieldFactory.GetInstance(127);

		// Token: 0x0400071D RID: 1821
		private BitField fCondFmtCalc = BitFieldFactory.GetInstance(128);

		// Token: 0x0400071E RID: 1822
		private BitField fNotPublished = BitFieldFactory.GetInstance(256);

		// Token: 0x0400071F RID: 1823
		private int xclrType;

		// Token: 0x04000720 RID: 1824
		private int xclrValue;

		// Token: 0x04000721 RID: 1825
		private long numTint;
	}
}
