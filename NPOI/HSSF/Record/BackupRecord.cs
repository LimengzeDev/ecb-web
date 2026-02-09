using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B5 RID: 437
	public class BackupRecord : StandardRecord
	{
		// Token: 0x06000E8D RID: 3725 RVA: 0x00038E89 File Offset: 0x00037089
		public BackupRecord()
		{
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00038E91 File Offset: 0x00037091
		public BackupRecord(RecordInputStream in1)
		{
			this.field_1_backup = in1.ReadShort();
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00038EA5 File Offset: 0x000370A5
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x00038EAD File Offset: 0x000370AD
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

		// Token: 0x06000E91 RID: 3729 RVA: 0x00038EB8 File Offset: 0x000370B8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BACKUP]\n");
			stringBuilder.Append("    .backup          = ").Append(StringUtil.ToHexString(this.Backup)).Append("\n");
			stringBuilder.Append("[/BACKUP]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00038F0F File Offset: 0x0003710F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Backup);
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00038F1D File Offset: 0x0003711D
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00038F20 File Offset: 0x00037120
		public override short Sid
		{
			get
			{
				return 64;
			}
		}

		// Token: 0x0400088F RID: 2191
		public const short sid = 64;

		// Token: 0x04000890 RID: 2192
		private short field_1_backup;
	}
}
