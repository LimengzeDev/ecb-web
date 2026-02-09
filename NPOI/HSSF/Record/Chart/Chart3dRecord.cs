using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000E5 RID: 229
	public class Chart3dRecord : StandardRecord
	{
		// Token: 0x06000560 RID: 1376 RVA: 0x00013AEC File Offset: 0x00011CEC
		public Chart3dRecord()
		{
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00013B4C File Offset: 0x00011D4C
		public Chart3dRecord(RecordInputStream in1)
		{
			this.field_1_anRot = in1.ReadShort();
			this.field_2_anElev = in1.ReadShort();
			this.field_3_pcDist = in1.ReadShort();
			this.field_4_pcHeight = in1.ReadShort();
			this.field_5_pcDepth = in1.ReadShort();
			this.field_6_pcGap = in1.ReadShort();
			this.field_7_option = in1.ReadShort();
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00013BFD File Offset: 0x00011DFD
		protected override int DataSize
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00013C04 File Offset: 0x00011E04
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_anRot);
			out1.WriteShort((int)this.field_2_anElev);
			out1.WriteShort((int)this.field_3_pcDist);
			out1.WriteShort((int)this.field_4_pcHeight);
			out1.WriteShort((int)this.field_5_pcDepth);
			out1.WriteShort((int)this.field_6_pcGap);
			out1.WriteShort((int)this.field_7_option);
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00013C65 File Offset: 0x00011E65
		public override short Sid
		{
			get
			{
				return 4154;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00013C6C File Offset: 0x00011E6C
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00013C74 File Offset: 0x00011E74
		public int Rotation
		{
			get
			{
				return (int)this.field_1_anRot;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				if (value > 360)
				{
					value = 360;
				}
				this.field_1_anRot = (short)value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00013C94 File Offset: 0x00011E94
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00013C9C File Offset: 0x00011E9C
		public int Elev
		{
			get
			{
				return (int)this.field_2_anElev;
			}
			set
			{
				if (value < -90)
				{
					value = -90;
				}
				if (value > 90)
				{
					value = 90;
				}
				this.field_2_anElev = (short)value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00013CB8 File Offset: 0x00011EB8
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00013CC0 File Offset: 0x00011EC0
		public int Dist
		{
			get
			{
				return (int)this.field_3_pcDist;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				if (value > 200)
				{
					value = 200;
				}
				this.field_3_pcDist = (short)value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00013CE0 File Offset: 0x00011EE0
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00013CE8 File Offset: 0x00011EE8
		public int Height
		{
			get
			{
				return (int)this.field_4_pcHeight;
			}
			set
			{
				this.field_4_pcHeight = (short)value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00013CF2 File Offset: 0x00011EF2
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x00013CFA File Offset: 0x00011EFA
		public int Depth
		{
			get
			{
				return (int)this.field_5_pcDepth;
			}
			set
			{
				this.field_5_pcDepth = (short)value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00013D04 File Offset: 0x00011F04
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00013D0C File Offset: 0x00011F0C
		public int Gap
		{
			get
			{
				return (int)this.field_6_pcGap;
			}
			set
			{
				this.field_6_pcGap = (short)value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00013D16 File Offset: 0x00011F16
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00013D29 File Offset: 0x00011F29
		public bool IsPerspective
		{
			get
			{
				return this.fPerspective.IsSet((int)this.field_7_option);
			}
			set
			{
				this.field_7_option = this.fPerspective.SetShortBoolean(this.field_7_option, value);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00013D43 File Offset: 0x00011F43
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00013D56 File Offset: 0x00011F56
		public bool IsCluster
		{
			get
			{
				return this.fCluster.IsSet((int)this.field_7_option);
			}
			set
			{
				this.field_7_option = this.fCluster.SetShortBoolean(this.field_7_option, value);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00013D70 File Offset: 0x00011F70
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00013D83 File Offset: 0x00011F83
		public bool Is3DScaling
		{
			get
			{
				return this.f3DScaling.IsSet((int)this.field_7_option);
			}
			set
			{
				this.field_7_option = this.f3DScaling.SetShortBoolean(this.field_7_option, value);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00013D9D File Offset: 0x00011F9D
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00013DB0 File Offset: 0x00011FB0
		public bool IsNotPieChart
		{
			get
			{
				return this.fNotPieChart.IsSet((int)this.field_7_option);
			}
			set
			{
				this.field_7_option = this.fNotPieChart.SetShortBoolean(this.field_7_option, value);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00013DCA File Offset: 0x00011FCA
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00013DDD File Offset: 0x00011FDD
		public bool IsWalls2D
		{
			get
			{
				return this.fWalls2D.IsSet((int)this.field_7_option);
			}
			set
			{
				this.field_7_option = this.fWalls2D.SetShortBoolean(this.field_7_option, value);
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00013DF8 File Offset: 0x00011FF8
		public override object Clone()
		{
			return new Chart3dRecord
			{
				Depth = this.Depth,
				Dist = this.Dist,
				Elev = this.Elev,
				Height = this.Height,
				Gap = this.Gap,
				Is3DScaling = this.Is3DScaling,
				IsCluster = this.IsCluster,
				IsNotPieChart = this.IsNotPieChart,
				IsPerspective = this.IsPerspective,
				IsWalls2D = this.IsWalls2D,
				Rotation = this.Rotation
			};
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00013E90 File Offset: 0x00012090
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CHART3D]").AppendLine().Append("   .anRot              =").Append(HexDump.ToHex(this.field_1_anRot)).Append("(").Append(this.field_1_anRot).AppendLine(")").Append("   .anElev             =").Append(HexDump.ToHex(this.field_2_anElev)).Append("(").Append(this.field_2_anElev).AppendLine(")").Append("   .pcDist             =").Append(HexDump.ToHex(this.field_3_pcDist)).Append("(").Append(this.field_3_pcDist).AppendLine(")").Append("   .pcHeight           =").Append(HexDump.ToHex(this.field_4_pcHeight)).Append("(").Append(this.field_4_pcHeight).AppendLine(")").Append("   .pcDepth            =").Append(HexDump.ToHex(this.field_5_pcDepth)).Append("(").Append(this.field_5_pcDepth).AppendLine(")").Append("   .pcGap              =").Append(HexDump.ToHex(this.field_6_pcGap)).Append("(").Append(this.field_6_pcGap).AppendLine(")").Append("   .option             =").Append(HexDump.ToHex(this.field_7_option)).Append("(").Append(this.field_7_option).AppendLine(")").Append("       .fPerspective       =").Append(this.IsPerspective).AppendLine().Append("       .fCluster           =").Append(this.IsCluster).AppendLine().Append("       .f3DScaling         =").Append(this.Is3DScaling).AppendLine().Append("       .fNotPieChart       =").Append(this.IsNotPieChart).AppendLine().Append("       .fWalls2D           =").Append(this.IsWalls2D).AppendLine().AppendLine("[/CHART3D]");
			return stringBuilder.ToString();
		}

		// Token: 0x040003C5 RID: 965
		public const short sid = 4154;

		// Token: 0x040003C6 RID: 966
		private short field_1_anRot;

		// Token: 0x040003C7 RID: 967
		private short field_2_anElev;

		// Token: 0x040003C8 RID: 968
		private short field_3_pcDist;

		// Token: 0x040003C9 RID: 969
		private short field_4_pcHeight;

		// Token: 0x040003CA RID: 970
		private short field_5_pcDepth;

		// Token: 0x040003CB RID: 971
		private short field_6_pcGap;

		// Token: 0x040003CC RID: 972
		private short field_7_option;

		// Token: 0x040003CD RID: 973
		private BitField fPerspective = BitFieldFactory.GetInstance(1);

		// Token: 0x040003CE RID: 974
		private BitField fCluster = BitFieldFactory.GetInstance(2);

		// Token: 0x040003CF RID: 975
		private BitField f3DScaling = BitFieldFactory.GetInstance(4);

		// Token: 0x040003D0 RID: 976
		private BitField reserved1 = BitFieldFactory.GetInstance(8);

		// Token: 0x040003D1 RID: 977
		private BitField fNotPieChart = BitFieldFactory.GetInstance(16);

		// Token: 0x040003D2 RID: 978
		private BitField fWalls2D = BitFieldFactory.GetInstance(32);
	}
}
