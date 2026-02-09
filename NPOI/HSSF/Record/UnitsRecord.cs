using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001F0 RID: 496
	public class UnitsRecord : StandardRecord
	{
		// Token: 0x060011FA RID: 4602 RVA: 0x00041FDE File Offset: 0x000401DE
		public UnitsRecord()
		{
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x00041FE6 File Offset: 0x000401E6
		public UnitsRecord(RecordInputStream in1)
		{
			this.field_1_units = in1.ReadShort();
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00041FFC File Offset: 0x000401FC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[UNITS]\n");
			stringBuilder.Append("    .units                = ").Append("0x").Append(HexDump.ToHex(this.Units)).Append(" (").Append(this.Units).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/UNITS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x0004207E File Offset: 0x0004027E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_units);
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0004208C File Offset: 0x0004028C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x0004208F File Offset: 0x0004028F
		public override short Sid
		{
			get
			{
				return 4097;
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00042098 File Offset: 0x00040298
		public override object Clone()
		{
			return new UnitsRecord
			{
				field_1_units = this.field_1_units
			};
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x000420B8 File Offset: 0x000402B8
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x000420C0 File Offset: 0x000402C0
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

		// Token: 0x04000A6F RID: 2671
		public const short sid = 4097;

		// Token: 0x04000A70 RID: 2672
		private short field_1_units;
	}
}
