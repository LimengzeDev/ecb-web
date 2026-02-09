using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001DF RID: 479
	public class LegendRecord : StandardRecord
	{
		// Token: 0x060010D2 RID: 4306 RVA: 0x0003EC18 File Offset: 0x0003CE18
		public LegendRecord()
		{
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0003EC78 File Offset: 0x0003CE78
		public LegendRecord(RecordInputStream in1)
		{
			this.field_1_xAxisUpperLeft = in1.ReadInt();
			this.field_2_yAxisUpperLeft = in1.ReadInt();
			this.field_3_xSize = in1.ReadInt();
			this.field_4_ySize = in1.ReadInt();
			this.field_5_type = (byte)in1.ReadByte();
			this.field_6_spacing = (byte)in1.ReadByte();
			this.field_7_options = in1.ReadShort();
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0003ED2C File Offset: 0x0003CF2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LEGEND]\n");
			stringBuilder.Append("    .xAxisUpperLeft       = ").Append("0x").Append(HexDump.ToHex(this.XAxisUpperLeft)).Append(" (").Append(this.XAxisUpperLeft).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .yAxisUpperLeft       = ").Append("0x").Append(HexDump.ToHex(this.YAxisUpperLeft)).Append(" (").Append(this.YAxisUpperLeft).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .xSize                = ").Append("0x").Append(HexDump.ToHex(this.XSize)).Append(" (").Append(this.XSize).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .ySize                = ").Append("0x").Append(HexDump.ToHex(this.YSize)).Append(" (").Append(this.YSize).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .type                 = ").Append("0x").Append(HexDump.ToHex(this.Type)).Append(" (").Append(this.Type).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .spacing              = ").Append("0x").Append(HexDump.ToHex(this.Spacing)).Append(" (").Append(this.Spacing).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .autoPosition             = ").Append(this.IsAutoPosition).Append('\n');
			stringBuilder.Append("         .autoSeries               = ").Append(this.IsAutoSeries).Append('\n');
			stringBuilder.Append("         .autoXPositioning         = ").Append(this.IsAutoXPositioning).Append('\n');
			stringBuilder.Append("         .autoYPositioning         = ").Append(this.IsAutoYPositioning).Append('\n');
			stringBuilder.Append("         .vertical                 = ").Append(this.IsVertical).Append('\n');
			stringBuilder.Append("         .dataTable                = ").Append(this.IsDataTable).Append('\n');
			stringBuilder.Append("[/LEGEND]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0003F048 File Offset: 0x0003D248
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_xAxisUpperLeft);
			out1.WriteInt(this.field_2_yAxisUpperLeft);
			out1.WriteInt(this.field_3_xSize);
			out1.WriteInt(this.field_4_ySize);
			out1.WriteByte((int)this.field_5_type);
			out1.WriteByte((int)this.field_6_spacing);
			out1.WriteShort((int)this.field_7_options);
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0003F0A9 File Offset: 0x0003D2A9
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0003F0AD File Offset: 0x0003D2AD
		public override short Sid
		{
			get
			{
				return 4117;
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0003F0B4 File Offset: 0x0003D2B4
		public override object Clone()
		{
			return new LegendRecord
			{
				field_1_xAxisUpperLeft = this.field_1_xAxisUpperLeft,
				field_2_yAxisUpperLeft = this.field_2_yAxisUpperLeft,
				field_3_xSize = this.field_3_xSize,
				field_4_ySize = this.field_4_ySize,
				field_5_type = this.field_5_type,
				field_6_spacing = this.field_6_spacing,
				field_7_options = this.field_7_options
			};
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0003F11C File Offset: 0x0003D31C
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x0003F124 File Offset: 0x0003D324
		public int XAxisUpperLeft
		{
			get
			{
				return this.field_1_xAxisUpperLeft;
			}
			set
			{
				this.field_1_xAxisUpperLeft = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0003F12D File Offset: 0x0003D32D
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x0003F135 File Offset: 0x0003D335
		public int YAxisUpperLeft
		{
			get
			{
				return this.field_2_yAxisUpperLeft;
			}
			set
			{
				this.field_2_yAxisUpperLeft = value;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x0003F13E File Offset: 0x0003D33E
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x0003F146 File Offset: 0x0003D346
		public int XSize
		{
			get
			{
				return this.field_3_xSize;
			}
			set
			{
				this.field_3_xSize = value;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x0003F14F File Offset: 0x0003D34F
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x0003F157 File Offset: 0x0003D357
		public int YSize
		{
			get
			{
				return this.field_4_ySize;
			}
			set
			{
				this.field_4_ySize = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0003F160 File Offset: 0x0003D360
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x0003F168 File Offset: 0x0003D368
		public byte Type
		{
			get
			{
				return this.field_5_type;
			}
			set
			{
				this.field_5_type = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0003F171 File Offset: 0x0003D371
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x0003F179 File Offset: 0x0003D379
		public byte Spacing
		{
			get
			{
				return this.field_6_spacing;
			}
			set
			{
				this.field_6_spacing = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x0003F182 File Offset: 0x0003D382
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x0003F18A File Offset: 0x0003D38A
		public short Options
		{
			get
			{
				return this.field_7_options;
			}
			set
			{
				this.field_7_options = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0003F193 File Offset: 0x0003D393
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x0003F1A6 File Offset: 0x0003D3A6
		public bool IsAutoPosition
		{
			get
			{
				return this.autoPosition.IsSet((int)this.field_7_options);
			}
			set
			{
				this.field_7_options = this.autoPosition.SetShortBoolean(this.field_7_options, value);
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0003F1C0 File Offset: 0x0003D3C0
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x0003F1D3 File Offset: 0x0003D3D3
		public bool IsAutoSeries
		{
			get
			{
				return this.autoSeries.IsSet((int)this.field_7_options);
			}
			set
			{
				this.field_7_options = this.autoSeries.SetShortBoolean(this.field_7_options, value);
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0003F1ED File Offset: 0x0003D3ED
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x0003F200 File Offset: 0x0003D400
		public bool IsAutoXPositioning
		{
			get
			{
				return this.autoXPositioning.IsSet((int)this.field_7_options);
			}
			set
			{
				this.field_7_options = this.autoXPositioning.SetShortBoolean(this.field_7_options, value);
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0003F21A File Offset: 0x0003D41A
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x0003F22D File Offset: 0x0003D42D
		public bool IsAutoYPositioning
		{
			get
			{
				return this.autoYPositioning.IsSet((int)this.field_7_options);
			}
			set
			{
				this.field_7_options = this.autoYPositioning.SetShortBoolean(this.field_7_options, value);
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0003F247 File Offset: 0x0003D447
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0003F25A File Offset: 0x0003D45A
		public bool IsVertical
		{
			get
			{
				return this.vertical.IsSet((int)this.field_7_options);
			}
			set
			{
				this.field_7_options = this.vertical.SetShortBoolean(this.field_7_options, value);
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0003F274 File Offset: 0x0003D474
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0003F287 File Offset: 0x0003D487
		public bool IsDataTable
		{
			get
			{
				return this.dataTable.IsSet((int)this.field_7_options);
			}
			set
			{
				this.field_7_options = this.dataTable.SetShortBoolean(this.field_7_options, value);
			}
		}

		// Token: 0x040009B5 RID: 2485
		public const short sid = 4117;

		// Token: 0x040009B6 RID: 2486
		public const byte TYPE_BOTTOM = 0;

		// Token: 0x040009B7 RID: 2487
		public const byte TYPE_CORNER = 1;

		// Token: 0x040009B8 RID: 2488
		public const byte TYPE_TOP = 2;

		// Token: 0x040009B9 RID: 2489
		public const byte TYPE_RIGHT = 3;

		// Token: 0x040009BA RID: 2490
		public const byte TYPE_LEFT = 4;

		// Token: 0x040009BB RID: 2491
		public const byte TYPE_UNDOCKED = 7;

		// Token: 0x040009BC RID: 2492
		public const byte SPACING_CLOSE = 0;

		// Token: 0x040009BD RID: 2493
		public const byte SPACING_MEDIUM = 1;

		// Token: 0x040009BE RID: 2494
		public const byte SPACING_OPEN = 2;

		// Token: 0x040009BF RID: 2495
		private int field_1_xAxisUpperLeft;

		// Token: 0x040009C0 RID: 2496
		private int field_2_yAxisUpperLeft;

		// Token: 0x040009C1 RID: 2497
		private int field_3_xSize;

		// Token: 0x040009C2 RID: 2498
		private int field_4_ySize;

		// Token: 0x040009C3 RID: 2499
		private byte field_5_type;

		// Token: 0x040009C4 RID: 2500
		private byte field_6_spacing;

		// Token: 0x040009C5 RID: 2501
		private short field_7_options;

		// Token: 0x040009C6 RID: 2502
		private BitField autoPosition = BitFieldFactory.GetInstance(1);

		// Token: 0x040009C7 RID: 2503
		private BitField autoSeries = BitFieldFactory.GetInstance(2);

		// Token: 0x040009C8 RID: 2504
		private BitField autoXPositioning = BitFieldFactory.GetInstance(4);

		// Token: 0x040009C9 RID: 2505
		private BitField autoYPositioning = BitFieldFactory.GetInstance(8);

		// Token: 0x040009CA RID: 2506
		private BitField vertical = BitFieldFactory.GetInstance(16);

		// Token: 0x040009CB RID: 2507
		private BitField dataTable = BitFieldFactory.GetInstance(32);
	}
}
