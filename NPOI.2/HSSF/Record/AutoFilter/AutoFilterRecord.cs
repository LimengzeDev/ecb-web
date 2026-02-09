using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x020002AA RID: 682
	public class AutoFilterRecord : StandardRecord
	{
		// Token: 0x06001896 RID: 6294 RVA: 0x00044F1D File Offset: 0x0004311D
		public AutoFilterRecord()
		{
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00044F3C File Offset: 0x0004313C
		public AutoFilterRecord(RecordInputStream in1)
		{
			this.field_1_iEntry = in1.ReadShort();
			this.field_2_grbit = in1.ReadShort();
			this.field_3_doper1 = new DOPERRecord(in1);
			this.field_4_doper2 = new DOPERRecord(in1);
			if (this.field_3_doper1.DataType == DOPERType.String && this.field_3_doper1.LengthOfString > 0)
			{
				this.rgch1_multibyte = (in1.ReadByte() != 0);
				if (this.rgch1_multibyte)
				{
					this.field_5_rgch1 = in1.ReadUnicodeLEString((int)this.field_3_doper1.LengthOfString);
				}
				else
				{
					this.field_5_rgch1 = in1.ReadCompressedUnicode((int)this.field_3_doper1.LengthOfString);
				}
			}
			if (this.field_4_doper2.DataType == DOPERType.String && this.field_4_doper2.LengthOfString > 0)
			{
				this.rgch2_multibyte = (in1.ReadByte() != 0);
				if (this.rgch2_multibyte)
				{
					this.field_6_rgch2 = in1.ReadUnicodeLEString((int)this.field_4_doper2.LengthOfString);
					return;
				}
				this.field_6_rgch2 = in1.ReadCompressedUnicode((int)this.field_4_doper2.LengthOfString);
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x00045060 File Offset: 0x00043260
		public override short Sid
		{
			get
			{
				return 158;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x00045067 File Offset: 0x00043267
		// (set) Token: 0x0600189A RID: 6298 RVA: 0x0004506F File Offset: 0x0004326F
		public short iEntry
		{
			get
			{
				return this.field_1_iEntry;
			}
			set
			{
				this.field_1_iEntry = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x00045078 File Offset: 0x00043278
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x0004508A File Offset: 0x0004328A
		public short wJoin
		{
			get
			{
				return AutoFilterRecord.wJoinFlag.GetShortValue(this.field_2_grbit);
			}
			set
			{
				this.field_2_grbit = AutoFilterRecord.wJoinFlag.SetShortValue(this.field_2_grbit, value);
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x000450A3 File Offset: 0x000432A3
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x000450B5 File Offset: 0x000432B5
		public bool IsFirstConditionSimple
		{
			get
			{
				return AutoFilterRecord.fSimple1Flag.IsSet((int)this.field_2_grbit);
			}
			set
			{
				this.field_2_grbit = AutoFilterRecord.fSimple1Flag.SetShortBoolean(this.field_2_grbit, value);
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x000450CE File Offset: 0x000432CE
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x000450E0 File Offset: 0x000432E0
		public bool IsSecondConditionSimple
		{
			get
			{
				return AutoFilterRecord.fSimple2Flag.IsSet((int)this.field_2_grbit);
			}
			set
			{
				this.field_2_grbit = AutoFilterRecord.fSimple2Flag.SetShortBoolean(this.field_2_grbit, value);
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x000450F9 File Offset: 0x000432F9
		public DOPERRecord Doper1
		{
			get
			{
				return this.field_3_doper1;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x00045101 File Offset: 0x00043301
		public DOPERRecord Doper2
		{
			get
			{
				return this.field_4_doper2;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x00045109 File Offset: 0x00043309
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x00045114 File Offset: 0x00043314
		public string Doper1RGCH
		{
			get
			{
				return this.field_5_rgch1;
			}
			set
			{
				if (this.field_5_rgch1.Length > 252)
				{
					throw new ArgumentOutOfRangeException("The length of string must be less than or equal to 252");
				}
				this.field_5_rgch1 = value;
				this.field_3_doper1.DataType = DOPERType.String;
				this.field_3_doper1.LengthOfString = (byte)this.field_5_rgch1.Length;
				this.rgch1_multibyte = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x00045174 File Offset: 0x00043374
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x0004517C File Offset: 0x0004337C
		public string Doper2RGCH
		{
			get
			{
				return this.field_6_rgch2;
			}
			set
			{
				if (this.field_6_rgch2.Length > 252)
				{
					throw new ArgumentOutOfRangeException("The length of string must be less than or equal to 252");
				}
				this.field_6_rgch2 = value;
				this.field_4_doper2.DataType = DOPERType.String;
				this.field_4_doper2.LengthOfString = (byte)this.field_6_rgch2.Length;
				this.rgch2_multibyte = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x000451DC File Offset: 0x000433DC
		protected override int DataSize
		{
			get
			{
				int num = 24;
				if (this.field_3_doper1.LengthOfString > 0)
				{
					num += 1 + this.field_5_rgch1.Length;
				}
				if (this.field_4_doper2.LengthOfString > 0)
				{
					num += 1 + this.field_6_rgch2.Length;
				}
				return num;
			}
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00045229 File Offset: 0x00043429
		public override int Serialize(int offset, byte[] data)
		{
			return base.Serialize(offset, data);
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00045234 File Offset: 0x00043434
		public override object Clone()
		{
			return new AutoFilterRecord
			{
				field_1_iEntry = this.field_1_iEntry,
				field_2_grbit = this.field_2_grbit,
				field_3_doper1 = this.field_3_doper1,
				field_4_doper2 = this.field_4_doper2,
				field_5_rgch1 = this.field_5_rgch1,
				field_6_rgch2 = this.field_6_rgch2
			};
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00045290 File Offset: 0x00043490
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_iEntry);
			out1.WriteShort((int)this.field_2_grbit);
			this.field_3_doper1.Serialize(out1);
			this.field_4_doper2.Serialize(out1);
			if (this.field_3_doper1.LengthOfString > 0)
			{
				out1.WriteByte(this.rgch1_multibyte ? 1 : 0);
				if (this.rgch1_multibyte)
				{
					StringUtil.PutUnicodeLE(this.field_5_rgch1, out1);
				}
				else
				{
					StringUtil.PutCompressedUnicode(this.field_5_rgch1, out1);
				}
			}
			if (this.field_4_doper2.LengthOfString > 0)
			{
				out1.WriteByte(this.rgch2_multibyte ? 1 : 0);
				if (this.rgch2_multibyte)
				{
					StringUtil.PutUnicodeLE(this.field_6_rgch2, out1);
					return;
				}
				StringUtil.PutCompressedUnicode(this.field_6_rgch2, out1);
			}
		}

		// Token: 0x04000BC5 RID: 3013
		public const short sid = 158;

		// Token: 0x04000BC6 RID: 3014
		private short field_1_iEntry;

		// Token: 0x04000BC7 RID: 3015
		private short field_2_grbit;

		// Token: 0x04000BC8 RID: 3016
		private static BitField wJoinFlag = BitFieldFactory.GetInstance(3);

		// Token: 0x04000BC9 RID: 3017
		private static BitField fSimple1Flag = BitFieldFactory.GetInstance(4);

		// Token: 0x04000BCA RID: 3018
		private static BitField fSimple2Flag = BitFieldFactory.GetInstance(8);

		// Token: 0x04000BCB RID: 3019
		private static BitField fTop10Flag = BitFieldFactory.GetInstance(16);

		// Token: 0x04000BCC RID: 3020
		private static BitField fTopFlag = BitFieldFactory.GetInstance(32);

		// Token: 0x04000BCD RID: 3021
		private static BitField fPercentFlag = BitFieldFactory.GetInstance(64);

		// Token: 0x04000BCE RID: 3022
		private static BitField wTop10Flag = BitFieldFactory.GetInstance(65408);

		// Token: 0x04000BCF RID: 3023
		private DOPERRecord field_3_doper1;

		// Token: 0x04000BD0 RID: 3024
		private DOPERRecord field_4_doper2;

		// Token: 0x04000BD1 RID: 3025
		private string field_5_rgch1 = string.Empty;

		// Token: 0x04000BD2 RID: 3026
		private string field_6_rgch2 = string.Empty;

		// Token: 0x04000BD3 RID: 3027
		private bool rgch1_multibyte;

		// Token: 0x04000BD4 RID: 3028
		private bool rgch2_multibyte;
	}
}
