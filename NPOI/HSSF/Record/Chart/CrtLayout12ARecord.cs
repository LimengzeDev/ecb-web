using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000E6 RID: 230
	public class CrtLayout12ARecord : StandardRecord
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x000140D5 File Offset: 0x000122D5
		public CrtLayout12ARecord()
		{
			this.frtHeader.rt = 2215;
			this.frtHeader.grbitFrt = 0;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00014108 File Offset: 0x00012308
		public override object Clone()
		{
			return new CrtLayout12ARecord
			{
				IsLayoutTargetInner = this.IsLayoutTargetInner,
				CheckSum = this.CheckSum,
				DX = this.DX,
				DY = this.DY,
				HeightMode = this.HeightMode,
				WidthMode = this.WidthMode,
				X = this.X,
				XMode = this.XMode,
				Y = this.Y,
				YMode = this.YMode,
				XTL = this.XTL,
				YTL = this.YTL,
				XBR = this.XBR,
				YBR = this.YBR
			};
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000141C4 File Offset: 0x000123C4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CRTLAYOUT12A]").AppendLine().Append("   .rt               =").Append(HexDump.ToHex((int)this.frtHeader.rt)).Append("(").Append(this.frtHeader.rt).AppendLine(")").Append("   .grbit            =").Append(HexDump.ToHex((int)this.frtHeader.grbitFrt)).Append("(").Append(this.frtHeader.grbitFrt).AppendLine(")").Append("   .reserved         =").Append(HexDump.ToHex(0)).Append("(").Append(0).AppendLine(")").Append("   .dwCheckSum       =").Append(HexDump.ToHex(this.field_1_dwCheckSum)).Append("(").Append(this.field_1_dwCheckSum).AppendLine(")").Append("   .option           =").Append(HexDump.ToHex(this.field_2_option)).Append("(").Append(this.field_2_option).AppendLine(")").Append("       .fLayoutTargetInner =").Append(this.IsLayoutTargetInner).AppendLine().Append("   .xTL              =").Append(HexDump.ToHex(this.field_3_xTL)).Append("(").Append(this.field_3_xTL).AppendLine(")").Append("   .yTL              =").Append(HexDump.ToHex(this.field_4_yTL)).Append("(").Append(this.field_4_yTL).AppendLine(")").Append("   .xBR              =").Append(HexDump.ToHex(this.field_5_xBR)).Append("(").Append(this.field_5_xBR).AppendLine(")").Append("   .yBR              =").Append(HexDump.ToHex(this.field_6_yBR)).Append("(").Append(this.field_6_yBR).AppendLine(")").Append("   .wXMode           =").Append(HexDump.ToHex(this.field_7_wXMode)).Append("(").Append(this.field_7_wXMode).AppendLine(")").Append("   .wYMode           =").Append(HexDump.ToHex(this.field_8_wYMode)).Append("(").Append(this.field_8_wYMode).AppendLine(")").Append("   .wWidthMode       =").Append(HexDump.ToHex(this.field_9_wWidthMode)).Append("(").Append(this.field_9_wWidthMode).AppendLine(")").Append("   .wHeightMode      =").Append(HexDump.ToHex(this.field_10_wHeightMode)).Append("(").Append(this.field_10_wHeightMode).AppendLine(")").Append("   .x                =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_11_x))).Append("(").Append(this.field_11_x).AppendLine(")").Append("   .y                =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_12_y))).Append("(").Append(this.field_12_y).AppendLine(")").Append("   .dx               =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_13_dx))).Append("(").Append(this.field_13_dx).AppendLine(")").Append("   .dy               =").Append(HexDump.ToHex(BitConverter.DoubleToInt64Bits(this.field_14_dy))).Append("(").Append(this.field_14_dy).AppendLine(")").AppendLine("[/CRTLAYOUT12A]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000145FC File Offset: 0x000127FC
		public CrtLayout12ARecord(RecordInputStream ris)
		{
			this.frtHeader.rt = (ushort)ris.ReadUShort();
			this.frtHeader.grbitFrt = (ushort)ris.ReadUShort();
			ris.ReadLong();
			this.field_1_dwCheckSum = ris.ReadInt();
			this.field_2_option = ris.ReadShort();
			this.field_3_xTL = ris.ReadShort();
			this.field_4_yTL = ris.ReadShort();
			this.field_5_xBR = ris.ReadShort();
			this.field_6_yBR = ris.ReadShort();
			this.field_7_wXMode = ris.ReadShort();
			this.field_8_wYMode = ris.ReadShort();
			this.field_9_wWidthMode = ris.ReadShort();
			this.field_10_wHeightMode = ris.ReadShort();
			this.field_11_x = ris.ReadDouble();
			this.field_12_y = ris.ReadDouble();
			this.field_13_dx = ris.ReadDouble();
			this.field_14_dy = ris.ReadDouble();
			this.reserved2 = ris.ReadShort();
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x000146FA File Offset: 0x000128FA
		protected override int DataSize
		{
			get
			{
				return 68;
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00014700 File Offset: 0x00012900
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.frtHeader.rt);
			out1.WriteShort((int)this.frtHeader.grbitFrt);
			out1.WriteLong(this.frtHeader.reserved);
			out1.WriteInt(this.field_1_dwCheckSum);
			out1.WriteShort((int)this.field_2_option);
			out1.WriteShort((int)this.field_3_xTL);
			out1.WriteShort((int)this.field_4_yTL);
			out1.WriteShort((int)this.field_5_xBR);
			out1.WriteShort((int)this.field_6_yBR);
			out1.WriteShort((int)this.field_7_wXMode);
			out1.WriteShort((int)this.field_8_wYMode);
			out1.WriteShort((int)this.field_9_wWidthMode);
			out1.WriteShort((int)this.field_10_wHeightMode);
			out1.WriteDouble(this.field_11_x);
			out1.WriteDouble(this.field_12_y);
			out1.WriteDouble(this.field_13_dx);
			out1.WriteDouble(this.field_14_dy);
			out1.WriteShort((int)this.reserved2);
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x000147F4 File Offset: 0x000129F4
		public override short Sid
		{
			get
			{
				return 2215;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x000147FB File Offset: 0x000129FB
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0001480E File Offset: 0x00012A0E
		public bool IsLayoutTargetInner
		{
			get
			{
				return this.fLayoutTargetInner.IsSet((int)this.field_2_option);
			}
			set
			{
				this.field_2_option = this.fLayoutTargetInner.SetShortBoolean(this.field_2_option, value);
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00014828 File Offset: 0x00012A28
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00014830 File Offset: 0x00012A30
		public int CheckSum
		{
			get
			{
				return this.field_1_dwCheckSum;
			}
			set
			{
				this.field_1_dwCheckSum = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00014839 File Offset: 0x00012A39
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00014841 File Offset: 0x00012A41
		public short XTL
		{
			get
			{
				return this.field_3_xTL;
			}
			set
			{
				this.field_3_xTL = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001484A File Offset: 0x00012A4A
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x00014852 File Offset: 0x00012A52
		public short YTL
		{
			get
			{
				return this.field_4_yTL;
			}
			set
			{
				this.field_4_yTL = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001485B File Offset: 0x00012A5B
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00014863 File Offset: 0x00012A63
		public short XBR
		{
			get
			{
				return this.field_5_xBR;
			}
			set
			{
				this.field_5_xBR = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001486C File Offset: 0x00012A6C
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00014874 File Offset: 0x00012A74
		public short YBR
		{
			get
			{
				return this.field_6_yBR;
			}
			set
			{
				this.field_6_yBR = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001487D File Offset: 0x00012A7D
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00014885 File Offset: 0x00012A85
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

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001488E File Offset: 0x00012A8E
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00014896 File Offset: 0x00012A96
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

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001489F File Offset: 0x00012A9F
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x000148A7 File Offset: 0x00012AA7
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x000148B0 File Offset: 0x00012AB0
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x000148B8 File Offset: 0x00012AB8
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000148C1 File Offset: 0x00012AC1
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000148C9 File Offset: 0x00012AC9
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000148D2 File Offset: 0x00012AD2
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x000148DA File Offset: 0x00012ADA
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x000148E3 File Offset: 0x00012AE3
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x000148EB File Offset: 0x00012AEB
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x000148F4 File Offset: 0x00012AF4
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x000148FC File Offset: 0x00012AFC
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

		// Token: 0x040003D3 RID: 979
		public const short sid = 2215;

		// Token: 0x040003D4 RID: 980
		private FrtHeader frtHeader;

		// Token: 0x040003D5 RID: 981
		private int field_1_dwCheckSum;

		// Token: 0x040003D6 RID: 982
		private short field_2_option;

		// Token: 0x040003D7 RID: 983
		private short field_3_xTL;

		// Token: 0x040003D8 RID: 984
		private short field_4_yTL;

		// Token: 0x040003D9 RID: 985
		private short field_5_xBR;

		// Token: 0x040003DA RID: 986
		private short field_6_yBR;

		// Token: 0x040003DB RID: 987
		private short field_7_wXMode;

		// Token: 0x040003DC RID: 988
		private short field_8_wYMode;

		// Token: 0x040003DD RID: 989
		private short field_9_wWidthMode;

		// Token: 0x040003DE RID: 990
		private short field_10_wHeightMode;

		// Token: 0x040003DF RID: 991
		private double field_11_x;

		// Token: 0x040003E0 RID: 992
		private double field_12_y;

		// Token: 0x040003E1 RID: 993
		private double field_13_dx;

		// Token: 0x040003E2 RID: 994
		private double field_14_dy;

		// Token: 0x040003E3 RID: 995
		private short reserved2;

		// Token: 0x040003E4 RID: 996
		private BitField fLayoutTargetInner = BitFieldFactory.GetInstance(1);
	}
}
