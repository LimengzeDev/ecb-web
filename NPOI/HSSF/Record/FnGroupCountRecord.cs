using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000262 RID: 610
	public class FnGroupCountRecord : StandardRecord
	{
		// Token: 0x06001686 RID: 5766 RVA: 0x00050EB8 File Offset: 0x0004F0B8
		public FnGroupCountRecord()
		{
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00050EC0 File Offset: 0x0004F0C0
		public FnGroupCountRecord(RecordInputStream in1)
		{
			this.field_1_count = in1.ReadShort();
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x00050ED4 File Offset: 0x0004F0D4
		// (set) Token: 0x06001689 RID: 5769 RVA: 0x00050EDC File Offset: 0x0004F0DC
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

		// Token: 0x0600168A RID: 5770 RVA: 0x00050EE8 File Offset: 0x0004F0E8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FNGROUPCOUNT]\n");
			stringBuilder.Append("    .count            = ").Append(this.Count).Append("\n");
			stringBuilder.Append("[/FNGROUPCOUNT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00050F3A File Offset: 0x0004F13A
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Count);
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x00050F48 File Offset: 0x0004F148
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x00050F4B File Offset: 0x0004F14B
		public override short Sid
		{
			get
			{
				return 156;
			}
		}

		// Token: 0x04000D5E RID: 3422
		public const short sid = 156;

		// Token: 0x04000D5F RID: 3423
		public const short COUNT = 14;

		// Token: 0x04000D60 RID: 3424
		private short field_1_count;
	}
}
