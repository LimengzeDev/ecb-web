using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200038B RID: 907
	public class IterationRecord : Record
	{
		// Token: 0x06002190 RID: 8592 RVA: 0x0006264C File Offset: 0x0006084C
		public IterationRecord()
		{
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x00062654 File Offset: 0x00060854
		public IterationRecord(RecordInputStream in1)
		{
			this.field_1_iteration = in1.ReadShort();
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x00062668 File Offset: 0x00060868
		// (set) Token: 0x06002193 RID: 8595 RVA: 0x00062673 File Offset: 0x00060873
		public bool Iteration
		{
			get
			{
				return this.field_1_iteration == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_iteration = 1;
					return;
				}
				this.field_1_iteration = 0;
			}
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x00062688 File Offset: 0x00060888
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ITERATION]\n");
			stringBuilder.Append("    .iteration      = ").Append(this.Iteration).Append("\n");
			stringBuilder.Append("[/ITERATION]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x000626DA File Offset: 0x000608DA
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 17);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_iteration);
			return this.RecordSize;
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x00062704 File Offset: 0x00060904
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x00062707 File Offset: 0x00060907
		public override short Sid
		{
			get
			{
				return 17;
			}
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x0006270C File Offset: 0x0006090C
		public override object Clone()
		{
			return new IterationRecord
			{
				field_1_iteration = this.field_1_iteration
			};
		}

		// Token: 0x04000FF8 RID: 4088
		public const short sid = 17;

		// Token: 0x04000FF9 RID: 4089
		private short field_1_iteration;
	}
}
