using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x020000E3 RID: 227
	public class AutoFilterRecord : StandardRecord
	{
		// Token: 0x06000544 RID: 1348 RVA: 0x00013622 File Offset: 0x00011822
		public AutoFilterRecord()
		{
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00013640 File Offset: 0x00011840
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

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00013764 File Offset: 0x00011964
		public override short Sid
		{
			get
			{
				return 158;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001376B File Offset: 0x0001196B
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00013773 File Offset: 0x00011973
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

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001377C File Offset: 0x0001197C
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001378E File Offset: 0x0001198E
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

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x000137A7 File Offset: 0x000119A7
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x000137B9 File Offset: 0x000119B9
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

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x000137D2 File Offset: 0x000119D2
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x000137E4 File Offset: 0x000119E4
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

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x000137FD File Offset: 0x000119FD
		public DOPERRecord Doper1
		{
			get
			{
				return this.field_3_doper1;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00013805 File Offset: 0x00011A05
		public DOPERRecord Doper2
		{
			get
			{
				return this.field_4_doper2;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001380D File Offset: 0x00011A0D
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00013818 File Offset: 0x00011A18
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

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00013878 File Offset: 0x00011A78
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00013880 File Offset: 0x00011A80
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

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x000138E0 File Offset: 0x00011AE0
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

		// Token: 0x06000556 RID: 1366 RVA: 0x0001392D File Offset: 0x00011B2D
		public override int Serialize(int offset, byte[] data)
		{
			return base.Serialize(offset, data);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00013938 File Offset: 0x00011B38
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

		// Token: 0x06000558 RID: 1368 RVA: 0x00013994 File Offset: 0x00011B94
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x040003B4 RID: 948
		public const short sid = 158;

		// Token: 0x040003B5 RID: 949
		private short field_1_iEntry;

		// Token: 0x040003B6 RID: 950
		private short field_2_grbit;

		// Token: 0x040003B7 RID: 951
		private static readonly BitField wJoinFlag = BitFieldFactory.GetInstance(3);

		// Token: 0x040003B8 RID: 952
		private static readonly BitField fSimple1Flag = BitFieldFactory.GetInstance(4);

		// Token: 0x040003B9 RID: 953
		private static readonly BitField fSimple2Flag = BitFieldFactory.GetInstance(8);

		// Token: 0x040003BA RID: 954
		private static readonly BitField fTop10Flag = BitFieldFactory.GetInstance(16);

		// Token: 0x040003BB RID: 955
		private static readonly BitField fTopFlag = BitFieldFactory.GetInstance(32);

		// Token: 0x040003BC RID: 956
		private static readonly BitField fPercentFlag = BitFieldFactory.GetInstance(64);

		// Token: 0x040003BD RID: 957
		private static readonly BitField wTop10Flag = BitFieldFactory.GetInstance(65408);

		// Token: 0x040003BE RID: 958
		private DOPERRecord field_3_doper1;

		// Token: 0x040003BF RID: 959
		private DOPERRecord field_4_doper2;

		// Token: 0x040003C0 RID: 960
		private string field_5_rgch1 = string.Empty;

		// Token: 0x040003C1 RID: 961
		private string field_6_rgch2 = string.Empty;

		// Token: 0x040003C2 RID: 962
		private bool rgch1_multibyte;

		// Token: 0x040003C3 RID: 963
		private bool rgch2_multibyte;
	}
}
