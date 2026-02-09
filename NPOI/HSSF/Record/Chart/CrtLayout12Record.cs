using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000E8 RID: 232
	public class CrtLayout12Record : StandardRecord
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x00014908 File Offset: 0x00012B08
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CRTLAYOUT12]").AppendLine().Append("   .rt               =").Append(HexDump.ToHex(this.field_1_frtHeader_rt)).Append("(").Append(this.field_1_frtHeader_rt).AppendLine(")").Append("   .grbit            =").Append(HexDump.ToHex(this.field_2_frtHeader_grbitFrt)).Append("(").Append(this.field_2_frtHeader_grbitFrt).AppendLine(")").Append("   .reserved         =").Append(HexDump.ToHex(0)).Append("(").Append(0).AppendLine(")").Append("   .dwCheckSum       =").Append(HexDump.ToHex(this.field_5_dwCheckSum)).Append("(").Append(this.field_5_dwCheckSum).AppendLine(")").Append("   .option           =").Append(HexDump.ToHex(this.field_6_option)).Append("(").Append(this.field_6_option).AppendLine(")").Append("       .autolayouttype =").Append(this.autolayouttype.GetValue((int)this.field_6_option)).AppendLine().Append("   .wXMode           =").Append(HexDump.ToHex(this.field_7_wXMode)).Append("(").Append(this.field_7_wXMode).AppendLine(")").Append("   .wYMode           =").Append(HexDump.ToHex(this.field_8_wYMode)).Append("(").Append(this.field_8_wYMode).AppendLine(")").Append("   .wWidthMode       =").Append(HexDump.ToHex(this.field_9_wWidthMode)).Append("(").Append(this.field_9_wWidthMode).AppendLine(")").Append("   .wHeightMode      =").Append(HexDump.ToHex(this.field_10_wHeightMode)).Append("(").Append(this.field_10_wHeightMode).AppendLine(")").Append("   .x                =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_11_x))).Append("(").Append(this.field_11_x).AppendLine(")").Append("   .y                =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_12_y))).Append("(").Append(this.field_12_y).AppendLine(")").Append("   .dx               =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_13_dx))).Append("(").Append(this.field_13_dx).AppendLine(")").Append("   .dy               =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_14_dy))).Append("(").Append(this.field_14_dy).AppendLine(")").AppendLine("[/CRTLAYOUT12]");
			return stringBuilder.ToString();
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00014C50 File Offset: 0x00012E50
		public CrtLayout12Record()
		{
			this.field_1_frtHeader_rt = 2205;
			this.field_2_frtHeader_grbitFrt = 0;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00014C78 File Offset: 0x00012E78
		public CrtLayout12Record(RecordInputStream ris)
		{
			this.field_1_frtHeader_rt = ris.ReadShort();
			this.field_2_frtHeader_grbitFrt = ris.ReadShort();
			ris.ReadLong();
			this.field_5_dwCheckSum = ris.ReadInt();
			this.field_6_option = ris.ReadShort();
			this.field_7_wXMode = ris.ReadShort();
			this.field_8_wYMode = ris.ReadShort();
			this.field_9_wWidthMode = ris.ReadShort();
			this.field_10_wHeightMode = ris.ReadShort();
			this.field_11_x = ris.ReadDouble();
			this.field_12_y = ris.ReadDouble();
			this.field_13_dx = ris.ReadDouble();
			this.field_14_dy = ris.ReadDouble();
			ris.ReadShort();
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00014D36 File Offset: 0x00012F36
		protected override int DataSize
		{
			get
			{
				return 60;
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00014D3C File Offset: 0x00012F3C
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_frtHeader_rt);
			out1.WriteShort((int)this.field_2_frtHeader_grbitFrt);
			out1.WriteInt(0);
			out1.WriteInt(0);
			out1.WriteInt(this.field_5_dwCheckSum);
			out1.WriteShort((int)this.field_6_option);
			out1.WriteShort((int)this.field_7_wXMode);
			out1.WriteShort((int)this.field_8_wYMode);
			out1.WriteShort((int)this.field_9_wWidthMode);
			out1.WriteShort((int)this.field_10_wHeightMode);
			out1.WriteDouble(this.field_11_x);
			out1.WriteDouble(this.field_12_y);
			out1.WriteDouble(this.field_13_dx);
			out1.WriteDouble(this.field_14_dy);
			out1.WriteShort(0);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00014DEE File Offset: 0x00012FEE
		public override short Sid
		{
			get
			{
				return 2205;
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00014DF8 File Offset: 0x00012FF8
		public override object Clone()
		{
			return new CrtLayout12Record
			{
				AutoLayoutType = this.AutoLayoutType,
				CheckSum = this.CheckSum,
				DX = this.DX,
				DY = this.DY,
				HeightMode = this.HeightMode,
				WidthMode = this.WidthMode,
				X = this.X,
				XMode = this.XMode,
				Y = this.Y,
				YMode = this.YMode
			};
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00014E84 File Offset: 0x00013084
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00014E97 File Offset: 0x00013097
		public int AutoLayoutType
		{
			get
			{
				return this.autolayouttype.GetValue((int)this.field_6_option);
			}
			set
			{
				this.field_6_option = this.autolayouttype.SetShortValue(this.field_6_option, (short)value);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00014EB2 File Offset: 0x000130B2
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00014EBA File Offset: 0x000130BA
		public int CheckSum
		{
			get
			{
				return this.field_5_dwCheckSum;
			}
			set
			{
				this.field_5_dwCheckSum = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00014EC3 File Offset: 0x000130C3
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00014ECB File Offset: 0x000130CB
		public CrtLayout12Mode XMode
		{
			get
			{
				return (CrtLayout12Mode)this.field_7_wXMode;
			}
			set
			{
				this.field_7_wXMode = (short)value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00014ED4 File Offset: 0x000130D4
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00014EDC File Offset: 0x000130DC
		public CrtLayout12Mode YMode
		{
			get
			{
				return (CrtLayout12Mode)this.field_8_wYMode;
			}
			set
			{
				this.field_8_wYMode = (short)value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00014EE5 File Offset: 0x000130E5
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00014EED File Offset: 0x000130ED
		public CrtLayout12Mode WidthMode
		{
			get
			{
				return (CrtLayout12Mode)this.field_9_wWidthMode;
			}
			set
			{
				this.field_9_wWidthMode = (short)value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00014EF6 File Offset: 0x000130F6
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00014EFE File Offset: 0x000130FE
		public CrtLayout12Mode HeightMode
		{
			get
			{
				return (CrtLayout12Mode)this.field_10_wHeightMode;
			}
			set
			{
				this.field_10_wHeightMode = (short)value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00014F07 File Offset: 0x00013107
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00014F0F File Offset: 0x0001310F
		public double X
		{
			get
			{
				return this.field_11_x;
			}
			set
			{
				this.field_11_x = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00014F18 File Offset: 0x00013118
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00014F20 File Offset: 0x00013120
		public double Y
		{
			get
			{
				return this.field_12_y;
			}
			set
			{
				this.field_12_y = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00014F29 File Offset: 0x00013129
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00014F31 File Offset: 0x00013131
		public double DX
		{
			get
			{
				return this.field_13_dx;
			}
			set
			{
				this.field_13_dx = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00014F3A File Offset: 0x0001313A
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00014F42 File Offset: 0x00013142
		public double DY
		{
			get
			{
				return this.field_14_dy;
			}
			set
			{
				this.field_14_dy = value;
			}
		}

		// Token: 0x040003E9 RID: 1001
		public const short sid = 2205;

		// Token: 0x040003EA RID: 1002
		private short field_1_frtHeader_rt;

		// Token: 0x040003EB RID: 1003
		private short field_2_frtHeader_grbitFrt;

		// Token: 0x040003EC RID: 1004
		private int field_5_dwCheckSum;

		// Token: 0x040003ED RID: 1005
		private short field_6_option;

		// Token: 0x040003EE RID: 1006
		private short field_7_wXMode;

		// Token: 0x040003EF RID: 1007
		private short field_8_wYMode;

		// Token: 0x040003F0 RID: 1008
		private short field_9_wWidthMode;

		// Token: 0x040003F1 RID: 1009
		private short field_10_wHeightMode;

		// Token: 0x040003F2 RID: 1010
		private double field_11_x;

		// Token: 0x040003F3 RID: 1011
		private double field_12_y;

		// Token: 0x040003F4 RID: 1012
		private double field_13_dx;

		// Token: 0x040003F5 RID: 1013
		private double field_14_dy;

		// Token: 0x040003F6 RID: 1014
		public static int AutoLayoutType_Bottom = 0;

		// Token: 0x040003F7 RID: 1015
		public static int AutoLayoutType_TopRightCorner = 1;

		// Token: 0x040003F8 RID: 1016
		public static int AutoLayoutType_Top = 2;

		// Token: 0x040003F9 RID: 1017
		public static int AutoLayoutType_Right = 3;

		// Token: 0x040003FA RID: 1018
		public static int AutoLayoutType_Left = 4;

		// Token: 0x040003FB RID: 1019
		private BitField autolayouttype = BitFieldFactory.GetInstance(30);
	}
}
