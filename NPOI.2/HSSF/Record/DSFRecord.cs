using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B1 RID: 433
	public class DSFRecord : Record
	{
		// Token: 0x0600108C RID: 4236 RVA: 0x0002C0CD File Offset: 0x0002A2CD
		public DSFRecord()
		{
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0002C0D5 File Offset: 0x0002A2D5
		public DSFRecord(RecordInputStream in1)
		{
			this.field_1_dsf = in1.ReadShort();
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0002C0E9 File Offset: 0x0002A2E9
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x0002C0F1 File Offset: 0x0002A2F1
		public short Dsf
		{
			get
			{
				return this.field_1_dsf;
			}
			set
			{
				this.field_1_dsf = value;
			}
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0002C0FC File Offset: 0x0002A2FC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DSF]\n");
			stringBuilder.Append("    .IsDSF           = ").Append(StringUtil.ToHexString(this.Dsf)).Append("\n");
			stringBuilder.Append("[/DSF]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x0002C153 File Offset: 0x0002A353
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 353);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Dsf);
			return this.RecordSize;
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0002C180 File Offset: 0x0002A380
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0002C183 File Offset: 0x0002A383
		public override short Sid
		{
			get
			{
				return 353;
			}
		}

		// Token: 0x04000731 RID: 1841
		public const short sid = 353;

		// Token: 0x04000732 RID: 1842
		private short field_1_dsf;
	}
}
