using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000223 RID: 547
	public class UnitsRecord : StandardRecord
	{
		// Token: 0x060013B3 RID: 5043 RVA: 0x00033C60 File Offset: 0x00031E60
		public UnitsRecord()
		{
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00033C68 File Offset: 0x00031E68
		public UnitsRecord(RecordInputStream in1)
		{
			this.field_1_units = in1.ReadShort();
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00033C7C File Offset: 0x00031E7C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[UNITS]\n");
			stringBuilder.Append("    .units                = ").Append("0x").Append(HexDump.ToHex(this.Units)).Append(" (").Append(this.Units).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/UNITS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00033CFE File Offset: 0x00031EFE
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_units);
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x00033D0C File Offset: 0x00031F0C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00033D0F File Offset: 0x00031F0F
		public override short Sid
		{
			get
			{
				return 4097;
			}
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00033D18 File Offset: 0x00031F18
		public override object Clone()
		{
			return new UnitsRecord
			{
				field_1_units = this.field_1_units
			};
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00033D38 File Offset: 0x00031F38
		// (set) Token: 0x060013BB RID: 5051 RVA: 0x00033D40 File Offset: 0x00031F40
		public short Units
		{
			get
			{
				return this.field_1_units;
			}
			set
			{
				this.field_1_units = value;
			}
		}

		// Token: 0x040008EB RID: 2283
		public const short sid = 4097;

		// Token: 0x040008EC RID: 2284
		private short field_1_units;
	}
}
