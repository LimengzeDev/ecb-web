using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x020001B0 RID: 432
	public class AutoFilterInfoRecord : StandardRecord
	{
		// Token: 0x06000E6E RID: 3694 RVA: 0x00038A4D File Offset: 0x00036C4D
		public AutoFilterInfoRecord()
		{
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00038A55 File Offset: 0x00036C55
		public AutoFilterInfoRecord(RecordInputStream in1)
		{
			this.field_1_cEntries = in1.ReadShort();
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00038A69 File Offset: 0x00036C69
		public override short Sid
		{
			get
			{
				return 157;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00038A70 File Offset: 0x00036C70
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00038A73 File Offset: 0x00036C73
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x00038A7B File Offset: 0x00036C7B
		public short NumEntries
		{
			get
			{
				return this.field_1_cEntries;
			}
			set
			{
				this.field_1_cEntries = value;
			}
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00038A84 File Offset: 0x00036C84
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AUTOFILTERINFO]\n");
			stringBuilder.Append("    .numEntries          = ").Append(this.field_1_cEntries).Append("\n");
			stringBuilder.Append("[/AUTOFILTERINFO]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00038AD6 File Offset: 0x00036CD6
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_cEntries);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00038AE4 File Offset: 0x00036CE4
		public override object Clone()
		{
			return new AutoFilterInfoRecord
			{
				field_1_cEntries = this.field_1_cEntries
			};
		}

		// Token: 0x0400086E RID: 2158
		public const short sid = 157;

		// Token: 0x0400086F RID: 2159
		private short field_1_cEntries;
	}
}
