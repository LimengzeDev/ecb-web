using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A2 RID: 418
	public class UseSelFSRecord : Record
	{
		// Token: 0x0600102D RID: 4141 RVA: 0x0002ABA0 File Offset: 0x00028DA0
		public UseSelFSRecord()
		{
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0002ABA8 File Offset: 0x00028DA8
		public UseSelFSRecord(RecordInputStream in1)
		{
			this.field_1_flag = in1.ReadShort();
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0002ABBC File Offset: 0x00028DBC
		public void SetFlag(short flag)
		{
			this.field_1_flag = flag;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0002ABC5 File Offset: 0x00028DC5
		public short GetFlag()
		{
			return this.field_1_flag;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0002ABD0 File Offset: 0x00028DD0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[USESELFS]\n");
			stringBuilder.Append("    .flag            = ").Append(StringUtil.ToHexString(this.GetFlag())).Append("\n");
			stringBuilder.Append("[/USESELFS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0002AC27 File Offset: 0x00028E27
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, UseSelFSRecord.sid);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.GetFlag());
			return this.RecordSize;
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0002AC54 File Offset: 0x00028E54
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0002AC57 File Offset: 0x00028E57
		public override short Sid
		{
			get
			{
				return UseSelFSRecord.sid;
			}
		}

		// Token: 0x04000700 RID: 1792
		public static short sid = 352;

		// Token: 0x04000701 RID: 1793
		public static short TRUE = 1;

		// Token: 0x04000702 RID: 1794
		public static short FALSE = 0;

		// Token: 0x04000703 RID: 1795
		private short field_1_flag;
	}
}
