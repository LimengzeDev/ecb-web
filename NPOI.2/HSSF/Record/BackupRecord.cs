using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000311 RID: 785
	public class BackupRecord : Record
	{
		// Token: 0x06001D0B RID: 7435 RVA: 0x00052D47 File Offset: 0x00050F47
		public BackupRecord()
		{
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x00052D4F File Offset: 0x00050F4F
		public BackupRecord(RecordInputStream in1)
		{
			this.field_1_backup = in1.ReadShort();
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x00052D63 File Offset: 0x00050F63
		// (set) Token: 0x06001D0E RID: 7438 RVA: 0x00052D6B File Offset: 0x00050F6B
		public short Backup
		{
			get
			{
				return this.field_1_backup;
			}
			set
			{
				this.field_1_backup = value;
			}
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x00052D74 File Offset: 0x00050F74
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BACKUP]\n");
			stringBuilder.Append("    .backup          = ").Append(StringUtil.ToHexString(this.Backup)).Append("\n");
			stringBuilder.Append("[/BACKUP]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x00052DCB File Offset: 0x00050FCB
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 64);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Backup);
			return this.RecordSize;
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x00052DF5 File Offset: 0x00050FF5
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x00052DF8 File Offset: 0x00050FF8
		public override short Sid
		{
			get
			{
				return 64;
			}
		}

		// Token: 0x04000DDA RID: 3546
		public const short sid = 64;

		// Token: 0x04000DDB RID: 3547
		private short field_1_backup;
	}
}
