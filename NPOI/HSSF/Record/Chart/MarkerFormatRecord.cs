using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000EA RID: 234
	public class MarkerFormatRecord : StandardRecord
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00014F8C File Offset: 0x0001318C
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00014F90 File Offset: 0x00013190
		public MarkerFormatRecord()
		{
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00014FC0 File Offset: 0x000131C0
		public MarkerFormatRecord(RecordInputStream ris)
		{
			this.field_1_rgbFore = ris.ReadInt();
			this.field_2_rgbBack = ris.ReadInt();
			this.field_3_imk = ris.ReadShort();
			this.field_4_flag = ris.ReadShort();
			this.field_5_icvFore = ris.ReadShort();
			this.field_6_icvBack = ris.ReadShort();
			this.field_7_miSize = ris.ReadInt();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00015050 File Offset: 0x00013250
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_rgbFore);
			out1.WriteInt(this.field_2_rgbBack);
			out1.WriteShort((int)this.field_3_imk);
			out1.WriteShort((int)this.field_4_flag);
			out1.WriteShort((int)this.field_5_icvFore);
			out1.WriteShort((int)this.field_6_icvBack);
			out1.WriteInt(this.field_7_miSize);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000150B4 File Offset: 0x000132B4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MARKERFORMAT]").AppendLine().Append("   .rgbFore          =").Append(HexDump.ToHex(this.field_1_rgbFore)).Append("(").Append(this.field_1_rgbFore).AppendLine(")").Append("   .rgbBack          =").Append(HexDump.ToHex(this.field_2_rgbBack)).Append("(").Append(this.field_2_rgbBack).AppendLine(")").Append("   .imk              =").Append(HexDump.ToHex(this.field_3_imk)).Append("(").Append(this.field_3_imk).AppendLine(")").Append("   .flag             =").Append(HexDump.ToHex(this.field_4_flag)).Append("(").Append(this.field_4_flag).AppendLine(")").Append("       .fAuto        =").Append(this.Auto).AppendLine().Append("       .fNotShowInt  =").Append(this.NotShowInt).AppendLine().Append("       .fNotShowBrd  =").Append(this.NotShowBorder).AppendLine().Append("   .icvFore          =").Append(HexDump.ToHex(this.field_5_icvFore)).Append("(").Append(this.field_5_icvFore).AppendLine(")").Append("   .icvBack          =").Append(HexDump.ToHex(this.field_6_icvBack)).Append("(").Append(this.field_6_icvBack).AppendLine(")").Append("   .miSize           =").Append(HexDump.ToHex(this.field_7_miSize)).Append("(").Append(this.field_7_miSize).AppendLine(")").AppendLine("[/MARKERFORMAT]");
			return stringBuilder.ToString();
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000152C8 File Offset: 0x000134C8
		public override object Clone()
		{
			return new MarkerFormatRecord
			{
				Auto = this.Auto,
				DataMarkerType = this.DataMarkerType,
				IcvBack = this.IcvBack,
				IcvFore = this.IcvFore,
				NotShowBorder = this.NotShowBorder,
				NotShowInt = this.NotShowInt,
				RGBBack = this.RGBBack,
				RGBFore = this.RGBFore,
				Size = this.Size
			};
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00015348 File Offset: 0x00013548
		public override short Sid
		{
			get
			{
				return 4105;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001534F File Offset: 0x0001354F
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00015357 File Offset: 0x00013557
		public int RGBFore
		{
			get
			{
				return this.field_1_rgbFore;
			}
			set
			{
				this.field_1_rgbFore = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00015360 File Offset: 0x00013560
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x00015368 File Offset: 0x00013568
		public int RGBBack
		{
			get
			{
				return this.field_2_rgbBack;
			}
			set
			{
				this.field_2_rgbBack = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00015371 File Offset: 0x00013571
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00015379 File Offset: 0x00013579
		public short DataMarkerType
		{
			get
			{
				return this.field_3_imk;
			}
			set
			{
				this.field_3_imk = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00015382 File Offset: 0x00013582
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00015395 File Offset: 0x00013595
		public bool Auto
		{
			get
			{
				return this.fAuto.IsSet((int)this.field_4_flag);
			}
			set
			{
				this.field_4_flag = this.fAuto.SetShortBoolean(this.field_4_flag, value);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x000153AF File Offset: 0x000135AF
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x000153C2 File Offset: 0x000135C2
		public bool NotShowInt
		{
			get
			{
				return this.fNotShowInt.IsSet((int)this.field_4_flag);
			}
			set
			{
				this.field_4_flag = this.fNotShowInt.SetShortBoolean(this.field_4_flag, value);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x000153DC File Offset: 0x000135DC
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x000153EF File Offset: 0x000135EF
		public bool NotShowBorder
		{
			get
			{
				return this.fNotShowBrd.IsSet((int)this.field_4_flag);
			}
			set
			{
				this.field_4_flag = this.fNotShowBrd.SetShortBoolean(this.field_4_flag, value);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00015409 File Offset: 0x00013609
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00015411 File Offset: 0x00013611
		public short IcvFore
		{
			get
			{
				return this.field_5_icvFore;
			}
			set
			{
				this.field_5_icvFore = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001541A File Offset: 0x0001361A
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00015422 File Offset: 0x00013622
		public short IcvBack
		{
			get
			{
				return this.field_6_icvBack;
			}
			set
			{
				this.field_6_icvBack = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001542B File Offset: 0x0001362B
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00015433 File Offset: 0x00013633
		public int Size
		{
			get
			{
				return this.field_7_miSize;
			}
			set
			{
				this.field_7_miSize = value;
			}
		}

		// Token: 0x040003FD RID: 1021
		public const short sid = 4105;

		// Token: 0x040003FE RID: 1022
		private int field_1_rgbFore;

		// Token: 0x040003FF RID: 1023
		private int field_2_rgbBack;

		// Token: 0x04000400 RID: 1024
		private short field_3_imk;

		// Token: 0x04000401 RID: 1025
		private short field_4_flag;

		// Token: 0x04000402 RID: 1026
		private short field_5_icvFore;

		// Token: 0x04000403 RID: 1027
		private short field_6_icvBack;

		// Token: 0x04000404 RID: 1028
		private int field_7_miSize;

		// Token: 0x04000405 RID: 1029
		private BitField fAuto = BitFieldFactory.GetInstance(1);

		// Token: 0x04000406 RID: 1030
		private BitField fNotShowInt = BitFieldFactory.GetInstance(16);

		// Token: 0x04000407 RID: 1031
		private BitField fNotShowBrd = BitFieldFactory.GetInstance(32);
	}
}
