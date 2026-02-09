using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000224 RID: 548
	public class SeriesIndexRecord : StandardRecord
	{
		// Token: 0x060013BC RID: 5052 RVA: 0x00033D49 File Offset: 0x00031F49
		public SeriesIndexRecord()
		{
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x00033D51 File Offset: 0x00031F51
		public SeriesIndexRecord(RecordInputStream in1)
		{
			this.field_1_index = in1.ReadShort();
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00033D68 File Offset: 0x00031F68
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SINDEX]\n");
			stringBuilder.Append("    .index                = ").Append("0x").Append(HexDump.ToHex(this.Index)).Append(" (").Append(this.Index).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SINDEX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00033DEA File Offset: 0x00031FEA
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_index);
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00033DF8 File Offset: 0x00031FF8
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x00033DFB File Offset: 0x00031FFB
		public override short Sid
		{
			get
			{
				return SeriesIndexRecord.sid;
			}
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00033E04 File Offset: 0x00032004
		public override object Clone()
		{
			return new SeriesIndexRecord
			{
				field_1_index = this.field_1_index
			};
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00033E24 File Offset: 0x00032024
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x00033E2C File Offset: 0x0003202C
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

		// Token: 0x040008ED RID: 2285
		public static short sid = 4197;

		// Token: 0x040008EE RID: 2286
		private short field_1_index;
	}
}
