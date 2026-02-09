using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200009B RID: 155
	public class LegendRecord : StandardRecord
	{
		// Token: 0x0600049A RID: 1178 RVA: 0x0000B89C File Offset: 0x00009A9C
		public LegendRecord()
		{
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0000B8FC File Offset: 0x00009AFC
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

		// Token: 0x0600049C RID: 1180 RVA: 0x0000B9B0 File Offset: 0x00009BB0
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

		// Token: 0x0600049D RID: 1181 RVA: 0x0000BCCC File Offset: 0x00009ECC
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_xAxisUpperLeft);
			out1.WriteInt(this.field_2_yAxisUpperLeft);
			out1.WriteInt(this.field_3_xSize);
			out1.WriteInt(this.field_4_ySize);
			out1.WriteByte((int)this.field_5_type);
			out1.WriteByte((int)this.field_6_spacing);
			out1.WriteShort((int)this.field_7_options);
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000BD2D File Offset: 0x00009F2D
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0000BD31 File Offset: 0x00009F31
		public override short Sid
		{
			get
			{
				return 4117;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000BD38 File Offset: 0x00009F38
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

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000BDA0 File Offset: 0x00009FA0
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x0000BDA8 File Offset: 0x00009FA8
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

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000BDB1 File Offset: 0x00009FB1
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0000BDB9 File Offset: 0x00009FB9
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

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000BDC2 File Offset: 0x00009FC2
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0000BDCA File Offset: 0x00009FCA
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

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000BDD3 File Offset: 0x00009FD3
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0000BDDB File Offset: 0x00009FDB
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

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0000BDE4 File Offset: 0x00009FE4
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0000BDEC File Offset: 0x00009FEC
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0000BDF5 File Offset: 0x00009FF5
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0000BDFD File Offset: 0x00009FFD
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000BE06 File Offset: 0x0000A006
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x0000BE0E File Offset: 0x0000A00E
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000BE17 File Offset: 0x0000A017
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0000BE2A File Offset: 0x0000A02A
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000BE44 File Offset: 0x0000A044
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0000BE57 File Offset: 0x0000A057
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000BE71 File Offset: 0x0000A071
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0000BE84 File Offset: 0x0000A084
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

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000BE9E File Offset: 0x0000A09E
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x0000BEB1 File Offset: 0x0000A0B1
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

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0000BECB File Offset: 0x0000A0CB
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0000BEDE File Offset: 0x0000A0DE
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

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000BEF8 File Offset: 0x0000A0F8
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x0000BF0B File Offset: 0x0000A10B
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

		// Token: 0x04000217 RID: 535
		public const short sid = 4117;

		// Token: 0x04000218 RID: 536
		private int field_1_xAxisUpperLeft;

		// Token: 0x04000219 RID: 537
		private int field_2_yAxisUpperLeft;

		// Token: 0x0400021A RID: 538
		private int field_3_xSize;

		// Token: 0x0400021B RID: 539
		private int field_4_ySize;

		// Token: 0x0400021C RID: 540
		private byte field_5_type;

		// Token: 0x0400021D RID: 541
		public static byte TYPE_BOTTOM = 0;

		// Token: 0x0400021E RID: 542
		public static byte TYPE_CORNER = 1;

		// Token: 0x0400021F RID: 543
		public static byte TYPE_TOP = 2;

		// Token: 0x04000220 RID: 544
		public static byte TYPE_RIGHT = 3;

		// Token: 0x04000221 RID: 545
		public static byte TYPE_LEFT = 4;

		// Token: 0x04000222 RID: 546
		public static byte TYPE_UNDOCKED = 7;

		// Token: 0x04000223 RID: 547
		private byte field_6_spacing;

		// Token: 0x04000224 RID: 548
		public static byte SPACING_CLOSE = 0;

		// Token: 0x04000225 RID: 549
		public static byte SPACING_MEDIUM = 1;

		// Token: 0x04000226 RID: 550
		public static byte SPACING_OPEN = 2;

		// Token: 0x04000227 RID: 551
		private short field_7_options;

		// Token: 0x04000228 RID: 552
		private BitField autoPosition = BitFieldFactory.GetInstance(1);

		// Token: 0x04000229 RID: 553
		private BitField autoSeries = BitFieldFactory.GetInstance(2);

		// Token: 0x0400022A RID: 554
		private BitField autoXPositioning = BitFieldFactory.GetInstance(4);

		// Token: 0x0400022B RID: 555
		private BitField autoYPositioning = BitFieldFactory.GetInstance(8);

		// Token: 0x0400022C RID: 556
		private BitField vertical = BitFieldFactory.GetInstance(16);

		// Token: 0x0400022D RID: 557
		private BitField dataTable = BitFieldFactory.GetInstance(32);
	}
}
