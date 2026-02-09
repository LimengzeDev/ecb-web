using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200014D RID: 333
	public class AxisOptionsRecord : StandardRecord
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x0001C980 File Offset: 0x0001AB80
		public AxisOptionsRecord()
		{
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0001C9FC File Offset: 0x0001ABFC
		public AxisOptionsRecord(RecordInputStream in1)
		{
			this.field_1_minimumCategory = in1.ReadShort();
			this.field_2_maximumCategory = in1.ReadShort();
			this.field_3_majorUnitValue = in1.ReadShort();
			this.field_4_majorUnit = in1.ReadShort();
			this.field_5_minorUnitValue = in1.ReadShort();
			this.field_6_minorUnit = in1.ReadShort();
			this.field_7_baseUnit = in1.ReadShort();
			this.field_8_crossingPoint = in1.ReadShort();
			this.field_9_options = in1.ReadShort();
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0001CAE4 File Offset: 0x0001ACE4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXCEXT]\n");
			stringBuilder.Append("    .minimumCategory      = ").Append("0x").Append(HexDump.ToHex(this.MinimumCategory)).Append(" (").Append(this.MinimumCategory).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .maximumCategory      = ").Append("0x").Append(HexDump.ToHex(this.MaximumCategory)).Append(" (").Append(this.MaximumCategory).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .majorUnitValue       = ").Append("0x").Append(HexDump.ToHex(this.MajorUnitValue)).Append(" (").Append(this.MajorUnitValue).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .majorUnit            = ").Append("0x").Append(HexDump.ToHex(this.MajorUnit)).Append(" (").Append(this.MajorUnit).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .minorUnitValue       = ").Append("0x").Append(HexDump.ToHex(this.MinorUnitValue)).Append(" (").Append(this.MinorUnitValue).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .minorUnit            = ").Append("0x").Append(HexDump.ToHex(this.MinorUnit)).Append(" (").Append(this.MinorUnit).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .baseUnit             = ").Append("0x").Append(HexDump.ToHex(this.BaseUnit)).Append(" (").Append(this.BaseUnit).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .crossingPoint        = ").Append("0x").Append(HexDump.ToHex(this.CrossingPoint)).Append(" (").Append(this.CrossingPoint).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .defaultMinimum           = ").Append(this.IsDefaultMinimum).Append('\n');
			stringBuilder.Append("         .defaultMaximum           = ").Append(this.IsDefaultMaximum).Append('\n');
			stringBuilder.Append("         .defaultMajor             = ").Append(this.IsDefaultMajor).Append('\n');
			stringBuilder.Append("         .defaultMinorUnit         = ").Append(this.IsDefaultMinorUnit).Append('\n');
			stringBuilder.Append("         .IsDate                   = ").Append(this.IsDate).Append('\n');
			stringBuilder.Append("         .defaultBase              = ").Append(this.IsDefaultBase).Append('\n');
			stringBuilder.Append("         .defaultCross             = ").Append(this.IsDefaultCross).Append('\n');
			stringBuilder.Append("         .defaultDateSettings      = ").Append(this.IsDefaultDateSettings).Append('\n');
			stringBuilder.Append("[/AXCEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0001CEE0 File Offset: 0x0001B0E0
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_minimumCategory);
			out1.WriteShort((int)this.field_2_maximumCategory);
			out1.WriteShort((int)this.field_3_majorUnitValue);
			out1.WriteShort((int)this.field_4_majorUnit);
			out1.WriteShort((int)this.field_5_minorUnitValue);
			out1.WriteShort((int)this.field_6_minorUnit);
			out1.WriteShort((int)this.field_7_baseUnit);
			out1.WriteShort((int)this.field_8_crossingPoint);
			out1.WriteShort((int)this.field_9_options);
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x0001CF59 File Offset: 0x0001B159
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0001CF5D File Offset: 0x0001B15D
		public override short Sid
		{
			get
			{
				return 4194;
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0001CF64 File Offset: 0x0001B164
		public override object Clone()
		{
			return new AxisOptionsRecord
			{
				field_1_minimumCategory = this.field_1_minimumCategory,
				field_2_maximumCategory = this.field_2_maximumCategory,
				field_3_majorUnitValue = this.field_3_majorUnitValue,
				field_4_majorUnit = this.field_4_majorUnit,
				field_5_minorUnitValue = this.field_5_minorUnitValue,
				field_6_minorUnit = this.field_6_minorUnit,
				field_7_baseUnit = this.field_7_baseUnit,
				field_8_crossingPoint = this.field_8_crossingPoint,
				field_9_options = this.field_9_options
			};
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0001CFE4 File Offset: 0x0001B1E4
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x0001CFEC File Offset: 0x0001B1EC
		public short MinimumCategory
		{
			get
			{
				return this.field_1_minimumCategory;
			}
			set
			{
				this.field_1_minimumCategory = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0001CFF5 File Offset: 0x0001B1F5
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x0001CFFD File Offset: 0x0001B1FD
		public short MaximumCategory
		{
			get
			{
				return this.field_2_maximumCategory;
			}
			set
			{
				this.field_2_maximumCategory = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0001D006 File Offset: 0x0001B206
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x0001D00E File Offset: 0x0001B20E
		public short MajorUnitValue
		{
			get
			{
				return this.field_3_majorUnitValue;
			}
			set
			{
				this.field_3_majorUnitValue = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0001D017 File Offset: 0x0001B217
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x0001D01F File Offset: 0x0001B21F
		public short MajorUnit
		{
			get
			{
				return this.field_4_majorUnit;
			}
			set
			{
				this.field_4_majorUnit = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x0001D028 File Offset: 0x0001B228
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x0001D030 File Offset: 0x0001B230
		public short MinorUnitValue
		{
			get
			{
				return this.field_5_minorUnitValue;
			}
			set
			{
				this.field_5_minorUnitValue = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0001D039 File Offset: 0x0001B239
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x0001D041 File Offset: 0x0001B241
		public short MinorUnit
		{
			get
			{
				return this.field_6_minorUnit;
			}
			set
			{
				this.field_6_minorUnit = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0001D04A File Offset: 0x0001B24A
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x0001D052 File Offset: 0x0001B252
		public short BaseUnit
		{
			get
			{
				return this.field_7_baseUnit;
			}
			set
			{
				this.field_7_baseUnit = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0001D05B File Offset: 0x0001B25B
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x0001D063 File Offset: 0x0001B263
		public short CrossingPoint
		{
			get
			{
				return this.field_8_crossingPoint;
			}
			set
			{
				this.field_8_crossingPoint = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x0001D06C File Offset: 0x0001B26C
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x0001D074 File Offset: 0x0001B274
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x0001D07D File Offset: 0x0001B27D
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x0001D090 File Offset: 0x0001B290
		public bool IsDefaultMinimum
		{
			get
			{
				return this.defaultMinimum.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultMinimum.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x0001D0AA File Offset: 0x0001B2AA
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x0001D0BD File Offset: 0x0001B2BD
		public bool IsDefaultMaximum
		{
			get
			{
				return this.defaultMaximum.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultMaximum.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x0001D0D7 File Offset: 0x0001B2D7
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x0001D0EA File Offset: 0x0001B2EA
		public bool IsDefaultMajor
		{
			get
			{
				return this.defaultMajor.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultMajor.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x0001D104 File Offset: 0x0001B304
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x0001D117 File Offset: 0x0001B317
		public bool IsDefaultMinorUnit
		{
			get
			{
				return this.defaultMinorUnit.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultMinorUnit.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0001D131 File Offset: 0x0001B331
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0001D144 File Offset: 0x0001B344
		public bool IsDate
		{
			get
			{
				return this.isDate.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.isDate.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0001D15E File Offset: 0x0001B35E
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x0001D171 File Offset: 0x0001B371
		public bool IsDefaultBase
		{
			get
			{
				return this.defaultBase.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultBase.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0001D18B File Offset: 0x0001B38B
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0001D19E File Offset: 0x0001B39E
		public bool IsDefaultCross
		{
			get
			{
				return this.defaultCross.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultCross.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0001D1B8 File Offset: 0x0001B3B8
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x0001D1CB File Offset: 0x0001B3CB
		public bool IsDefaultDateSettings
		{
			get
			{
				return this.defaultDateSettings.IsSet((int)this.field_9_options);
			}
			set
			{
				this.field_9_options = this.defaultDateSettings.SetShortBoolean(this.field_9_options, value);
			}
		}

		// Token: 0x04000474 RID: 1140
		public const short sid = 4194;

		// Token: 0x04000475 RID: 1141
		private short field_1_minimumCategory;

		// Token: 0x04000476 RID: 1142
		private short field_2_maximumCategory;

		// Token: 0x04000477 RID: 1143
		private short field_3_majorUnitValue;

		// Token: 0x04000478 RID: 1144
		private short field_4_majorUnit;

		// Token: 0x04000479 RID: 1145
		private short field_5_minorUnitValue;

		// Token: 0x0400047A RID: 1146
		private short field_6_minorUnit;

		// Token: 0x0400047B RID: 1147
		private short field_7_baseUnit;

		// Token: 0x0400047C RID: 1148
		private short field_8_crossingPoint;

		// Token: 0x0400047D RID: 1149
		private short field_9_options;

		// Token: 0x0400047E RID: 1150
		private BitField defaultMinimum = BitFieldFactory.GetInstance(1);

		// Token: 0x0400047F RID: 1151
		private BitField defaultMaximum = BitFieldFactory.GetInstance(2);

		// Token: 0x04000480 RID: 1152
		private BitField defaultMajor = BitFieldFactory.GetInstance(4);

		// Token: 0x04000481 RID: 1153
		private BitField defaultMinorUnit = BitFieldFactory.GetInstance(8);

		// Token: 0x04000482 RID: 1154
		private BitField isDate = BitFieldFactory.GetInstance(16);

		// Token: 0x04000483 RID: 1155
		private BitField defaultBase = BitFieldFactory.GetInstance(32);

		// Token: 0x04000484 RID: 1156
		private BitField defaultCross = BitFieldFactory.GetInstance(64);

		// Token: 0x04000485 RID: 1157
		private BitField defaultDateSettings = BitFieldFactory.GetInstance(128);
	}
}
