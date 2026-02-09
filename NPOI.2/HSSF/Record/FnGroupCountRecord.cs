using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000147 RID: 327
	public class FnGroupCountRecord : Record
	{
		// Token: 0x06000B95 RID: 2965 RVA: 0x0001C0E4 File Offset: 0x0001A2E4
		public FnGroupCountRecord()
		{
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0001C0EC File Offset: 0x0001A2EC
		public FnGroupCountRecord(RecordInputStream in1)
		{
			this.field_1_count = in1.ReadShort();
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0001C100 File Offset: 0x0001A300
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x0001C108 File Offset: 0x0001A308
		public short Count
		{
			get
			{
				return this.field_1_count;
			}
			set
			{
				this.field_1_count = value;
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0001C114 File Offset: 0x0001A314
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FNGROUPCOUNT]\n");
			stringBuilder.Append("    .count            = ").Append(this.Count).Append("\n");
			stringBuilder.Append("[/FNGROUPCOUNT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0001C166 File Offset: 0x0001A366
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 156);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Count);
			return this.RecordSize;
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0001C193 File Offset: 0x0001A393
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x0001C196 File Offset: 0x0001A396
		public override short Sid
		{
			get
			{
				return 156;
			}
		}

		// Token: 0x04000459 RID: 1113
		public const short sid = 156;

		// Token: 0x0400045A RID: 1114
		public static short COUNT = 14;

		// Token: 0x0400045B RID: 1115
		private short field_1_count;
	}
}
