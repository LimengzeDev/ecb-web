using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E8 RID: 488
	public class SeriesIndexRecord : StandardRecord
	{
		// Token: 0x0600114F RID: 4431 RVA: 0x0003FF6D File Offset: 0x0003E16D
		public SeriesIndexRecord()
		{
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0003FF75 File Offset: 0x0003E175
		public SeriesIndexRecord(RecordInputStream in1)
		{
			this.field_1_index = in1.ReadShort();
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0003FF8C File Offset: 0x0003E18C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SINDEX]\n");
			stringBuilder.Append("    .index                = ").Append("0x").Append(HexDump.ToHex(this.Index)).Append(" (").Append(this.Index).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SINDEX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0004000E File Offset: 0x0003E20E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_index);
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0004001C File Offset: 0x0003E21C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x0004001F File Offset: 0x0003E21F
		public override short Sid
		{
			get
			{
				return 4197;
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00040028 File Offset: 0x0003E228
		public override object Clone()
		{
			return new SeriesIndexRecord
			{
				field_1_index = this.field_1_index
			};
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x00040048 File Offset: 0x0003E248
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x00040050 File Offset: 0x0003E250
		public short Index
		{
			get
			{
				return this.field_1_index;
			}
			set
			{
				this.field_1_index = value;
			}
		}

		// Token: 0x04000A00 RID: 2560
		public const short sid = 4197;

		// Token: 0x04000A01 RID: 2561
		private short field_1_index;
	}
}
