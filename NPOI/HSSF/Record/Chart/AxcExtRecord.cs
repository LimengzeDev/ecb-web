using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000046 RID: 70
	public class AxcExtRecord : StandardRecord
	{
		// Token: 0x06000138 RID: 312 RVA: 0x000080E8 File Offset: 0x000062E8
		public AxcExtRecord()
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008164 File Offset: 0x00006364
		public AxcExtRecord(RecordInputStream in1)
		{
			this.field_1_catMin = in1.ReadShort();
			this.field_2_catMax = in1.ReadShort();
			this.field_3_catMajor = in1.ReadShort();
			this.field_4_duMajor = in1.ReadShort();
			this.field_5_catMinor = in1.ReadShort();
			this.field_6_duMinor = in1.ReadShort();
			this.field_7_duBase = in1.ReadShort();
			this.field_8_catCrossDate = in1.ReadShort();
			this.field_9_options = in1.ReadShort();
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000824C File Offset: 0x0000644C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXCEXT]\n");
			stringBuilder.Append("    .catMin      = ").Append("0x").Append(HexDump.ToHex(this.MinimumDate)).Append(" (").Append(this.MinimumDate).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .catMax      = ").Append("0x").Append(HexDump.ToHex(this.MaximumDate)).Append(" (").Append(this.MaximumDate).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .catMajor       = ").Append("0x").Append(HexDump.ToHex(this.MajorInterval)).Append(" (").Append(this.MajorInterval).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .duMajor            = ").Append("0x").Append(HexDump.ToHex((short)this.MajorUnit)).Append(" (").Append(this.MajorUnit).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .catMinor       = ").Append("0x").Append(HexDump.ToHex(this.MinorInterval)).Append(" (").Append(this.MinorInterval).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .duMinor            = ").Append("0x").Append(HexDump.ToHex((short)this.MinorUnit)).Append(" (").Append(this.MinorUnit).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .duBase             = ").Append("0x").Append(HexDump.ToHex((short)this.BaseUnit)).Append(" (").Append(this.BaseUnit).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .catCrossDate        = ").Append("0x").Append(HexDump.ToHex(this.CrossDate)).Append(" (").Append(this.CrossDate).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .fAutoMin           = ").Append(this.IsAutoMin).Append('\n');
			stringBuilder.Append("         .fAutoMax           = ").Append(this.IsAutoMax).Append('\n');
			stringBuilder.Append("         .fAutoMajor         = ").Append(this.IsAutoMajor).Append('\n');
			stringBuilder.Append("         .fAutoMinor         = ").Append(this.IsAutoMinor).Append('\n');
			stringBuilder.Append("         .fDateAxis          = ").Append(this.IsDateAxis).Append('\n');
			stringBuilder.Append("         .fAutoBase          = ").Append(this.IsAutoBase).Append('\n');
			stringBuilder.Append("         .fAutoCross         = ").Append(this.IsAutoCross).Append('\n');
			stringBuilder.Append("         .fAutoDate          = ").Append(this.IsAutoDate).Append('\n');
			stringBuilder.Append("[/AXCEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008658 File Offset: 0x00006858
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_catMin);
			out1.WriteShort((int)this.field_2_catMax);
			out1.WriteShort((int)this.field_3_catMajor);
			out1.WriteShort((int)this.field_4_duMajor);
			out1.WriteShort((int)this.field_5_catMinor);
			out1.WriteShort((int)this.field_6_duMinor);
			out1.WriteShort((int)this.field_7_duBase);
			out1.WriteShort((int)this.field_8_catCrossDate);
			out1.WriteShort((int)this.field_9_options);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000086D1 File Offset: 0x000068D1
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000086D5 File Offset: 0x000068D5
		public override short Sid
		{
			get
			{
				return 4194;
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000086DC File Offset: 0x000068DC
		public override object Clone()
		{
			return new AxcExtRecord
			{
				field_1_catMin = this.field_1_catMin,
				field_2_catMax = this.field_2_catMax,
				field_3_catMajor = this.field_3_catMajor,
				field_4_duMajor = this.field_4_duMajor,
				field_5_catMinor = this.field_5_catMinor,
				field_6_duMinor = this.field_6_duMinor,
				field_7_duBase = this.field_7_duBase,
				field_8_catCrossDate = this.field_8_catCrossDate,
				field_9_options = this.field_9_options
			};
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000875C File Offset: 0x0000695C
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00008764 File Offset: 0x00006964
		public short MinimumDate
		{
			get
			{
				return this.field_1_catMin;
			}
			set
			{
				this.field_1_catMin = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000876D File Offset: 0x0000696D
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00008775 File Offset: 0x00006975
		public short MaximumDate
		{
			get
			{
				return this.field_2_catMax;
			}
			set
			{
				this.field_2_catMax = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000877E File Offset: 0x0000697E
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00008786 File Offset: 0x00006986
		public short MajorInterval
		{
			get
			{
				return this.field_3_catMajor;
			}
			set
			{
				this.field_3_catMajor = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000878F File Offset: 0x0000698F
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00008797 File Offset: 0x00006997
		public DateUnit MajorUnit
		{
			get
			{
				return (DateUnit)this.field_4_duMajor;
			}
			set
			{
				this.field_4_duMajor = (short)value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000087A1 File Offset: 0x000069A1
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000087A9 File Offset: 0x000069A9
		public short MinorInterval
		{
			get
			{
				return this.field_5_catMinor;
			}
			set
			{
				this.field_5_catMinor = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000087B2 File Offset: 0x000069B2
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000087BA File Offset: 0x000069BA
		public DateUnit MinorUnit
		{
			get
			{
				return (DateUnit)this.field_6_duMinor;
			}
			set
			{
				this.field_6_duMinor = (short)value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000087C4 File Offset: 0x000069C4
		// (set) Token: 0x0600014C RID: 332 RVA: 0x000087CC File Offset: 0x000069CC
		public DateUnit BaseUnit
		{
			get
			{
				return (DateUnit)this.field_7_duBase;
			}
			set
			{
				this.field_7_duBase = (short)value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000087D6 File Offset: 0x000069D6
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000087DE File Offset: 0x000069DE
		public short CrossDate
		{
			get
			{
				return this.field_8_catCrossDate;
			}
			set
			{
				this.field_8_catCrossDate = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000087E7 File Offset: 0x000069E7
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000087EF File Offset: 0x000069EF
		public short Options
		{
			get
			{
				return this.field_9_options;
			}
			set
			{
				this.field_9_options = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000087F8 File Offset: 0x000069F8
		// (set) Token: 0x06000152 RID: 338 RVA: 0x0000880B File Offset: 0x00006A0B
		public bool IsAutoMin
		{
			get
			{
				return this.fAutoMin.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoMin.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00008825 File Offset: 0x00006A25
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00008838 File Offset: 0x00006A38
		public bool IsAutoMax
		{
			get
			{
				return this.fAutoMax.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoMax.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00008852 File Offset: 0x00006A52
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00008865 File Offset: 0x00006A65
		public bool IsAutoMajor
		{
			get
			{
				return this.fAutoMajor.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoMajor.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000887F File Offset: 0x00006A7F
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00008892 File Offset: 0x00006A92
		public bool IsAutoMinor
		{
			get
			{
				return this.fAutoMinor.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoMinor.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000088AC File Offset: 0x00006AAC
		// (set) Token: 0x0600015A RID: 346 RVA: 0x000088BF File Offset: 0x00006ABF
		public bool IsDateAxis
		{
			get
			{
				return this.fDateAxis.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fDateAxis.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000088D9 File Offset: 0x00006AD9
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000088EC File Offset: 0x00006AEC
		public bool IsAutoBase
		{
			get
			{
				return this.fAutoBase.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoBase.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00008906 File Offset: 0x00006B06
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00008919 File Offset: 0x00006B19
		public bool IsAutoCross
		{
			get
			{
				return this.fAutoCross.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoCross.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00008933 File Offset: 0x00006B33
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00008946 File Offset: 0x00006B46
		public bool IsAutoDate
		{
			get
			{
				return this.fAutoDate.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.fAutoDate.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x0400012D RID: 301
		public const short sid = 4194;

		// Token: 0x0400012E RID: 302
		private short field_1_catMin;

		// Token: 0x0400012F RID: 303
		private short field_2_catMax;

		// Token: 0x04000130 RID: 304
		private short field_3_catMajor;

		// Token: 0x04000131 RID: 305
		private short field_4_duMajor;

		// Token: 0x04000132 RID: 306
		private short field_5_catMinor;

		// Token: 0x04000133 RID: 307
		private short field_6_duMinor;

		// Token: 0x04000134 RID: 308
		private short field_7_duBase;

		// Token: 0x04000135 RID: 309
		private short field_8_catCrossDate;

		// Token: 0x04000136 RID: 310
		private short field_9_options;

		// Token: 0x04000137 RID: 311
		private BitField fAutoMin = BitFieldFactory.GetInstance(1);

		// Token: 0x04000138 RID: 312
		private BitField fAutoMax = BitFieldFactory.GetInstance(2);

		// Token: 0x04000139 RID: 313
		private BitField fAutoMajor = BitFieldFactory.GetInstance(4);

		// Token: 0x0400013A RID: 314
		private BitField fAutoMinor = BitFieldFactory.GetInstance(8);

		// Token: 0x0400013B RID: 315
		private BitField fDateAxis = BitFieldFactory.GetInstance(16);

		// Token: 0x0400013C RID: 316
		private BitField fAutoBase = BitFieldFactory.GetInstance(32);

		// Token: 0x0400013D RID: 317
		private BitField fAutoCross = BitFieldFactory.GetInstance(64);

		// Token: 0x0400013E RID: 318
		private BitField fAutoDate = BitFieldFactory.GetInstance(128);
	}
}
