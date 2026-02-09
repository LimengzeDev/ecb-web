using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F6 RID: 758
	public class MMSRecord : Record
	{
		// Token: 0x06001C1D RID: 7197 RVA: 0x00050355 File Offset: 0x0004E555
		public MMSRecord()
		{
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0005035D File Offset: 0x0004E55D
		public MMSRecord(RecordInputStream in1)
		{
			this.field_1_AddMenuCount = (byte)in1.ReadByte();
			this.field_2_delMenuCount = (byte)in1.ReadByte();
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0005037F File Offset: 0x0004E57F
		public void SetAddMenuCount(byte am)
		{
			this.field_1_AddMenuCount = am;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x00050388 File Offset: 0x0004E588
		public void SetDelMenuCount(byte dm)
		{
			this.field_2_delMenuCount = dm;
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x00050391 File Offset: 0x0004E591
		public byte GetAddMenuCount()
		{
			return this.field_1_AddMenuCount;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x00050399 File Offset: 0x0004E599
		public byte GetDelMenuCount()
		{
			return this.field_2_delMenuCount;
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x000503A4 File Offset: 0x0004E5A4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MMS]\n");
			stringBuilder.Append("    .AddMenu        = ").Append(StringUtil.ToHexString((short)this.GetAddMenuCount())).Append("\n");
			stringBuilder.Append("    .delMenu        = ").Append(StringUtil.ToHexString((short)this.GetDelMenuCount())).Append("\n");
			stringBuilder.Append("[/MMS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x00050421 File Offset: 0x0004E621
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, MMSRecord.sid);
			LittleEndian.PutShort(data, 2 + offset, 2);
			data[4 + offset] = this.GetAddMenuCount();
			data[5 + offset] = this.GetDelMenuCount();
			return this.RecordSize;
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x00050455 File Offset: 0x0004E655
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x00050458 File Offset: 0x0004E658
		public override short Sid
		{
			get
			{
				return MMSRecord.sid;
			}
		}

		// Token: 0x04000D59 RID: 3417
		public static short sid = 193;

		// Token: 0x04000D5A RID: 3418
		private byte field_1_AddMenuCount;

		// Token: 0x04000D5B RID: 3419
		private byte field_2_delMenuCount;
	}
}
