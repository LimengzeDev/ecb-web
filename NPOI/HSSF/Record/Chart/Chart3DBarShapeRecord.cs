using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200004F RID: 79
	public class Chart3DBarShapeRecord : StandardRecord
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x00009267 File Offset: 0x00007467
		public Chart3DBarShapeRecord()
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000926F File Offset: 0x0000746F
		public Chart3DBarShapeRecord(RecordInputStream in1)
		{
			this.field_1_riser = (byte)in1.ReadByte();
			this.field_2_taper = (byte)in1.ReadByte();
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00009294 File Offset: 0x00007494
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[Chart3DBarShape]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.Riser)).Append(" (").Append(this.Riser).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .x                    = ").Append("0x").Append(HexDump.ToHex(this.Taper)).Append(" (").Append(this.Taper).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/Chart3DBarShape]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00009367 File Offset: 0x00007567
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this.field_1_riser);
			out1.WriteByte((int)this.field_2_taper);
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00009381 File Offset: 0x00007581
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00009384 File Offset: 0x00007584
		public override object Clone()
		{
			return new Chart3DBarShapeRecord
			{
				Riser = this.Riser,
				Taper = this.Taper
			};
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000093B0 File Offset: 0x000075B0
		public override short Sid
		{
			get
			{
				return 4191;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000093B7 File Offset: 0x000075B7
		// (set) Token: 0x060001AF RID: 431 RVA: 0x000093BF File Offset: 0x000075BF
		public byte Riser
		{
			get
			{
				return this.field_1_riser;
			}
			set
			{
				this.field_1_riser = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000093C8 File Offset: 0x000075C8
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x000093D0 File Offset: 0x000075D0
		public byte Taper
		{
			get
			{
				return this.field_2_taper;
			}
			set
			{
				this.field_2_taper = value;
			}
		}

		// Token: 0x04000167 RID: 359
		public const short sid = 4191;

		// Token: 0x04000168 RID: 360
		private byte field_1_riser;

		// Token: 0x04000169 RID: 361
		private byte field_2_taper;
	}
}
