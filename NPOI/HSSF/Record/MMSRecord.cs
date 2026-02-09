using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200027C RID: 636
	public class MMSRecord : StandardRecord
	{
		// Token: 0x060017CC RID: 6092 RVA: 0x0005447C File Offset: 0x0005267C
		public MMSRecord()
		{
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x00054484 File Offset: 0x00052684
		public MMSRecord(RecordInputStream in1)
		{
			if (in1.Remaining == 0)
			{
				return;
			}
			this.field_1_AddMenuCount = (byte)in1.ReadByte();
			this.field_2_delMenuCount = (byte)in1.ReadByte();
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x000544AF File Offset: 0x000526AF
		// (set) Token: 0x060017CF RID: 6095 RVA: 0x000544B7 File Offset: 0x000526B7
		public byte AddMenuCount
		{
			get
			{
				return this.field_1_AddMenuCount;
			}
			set
			{
				this.field_1_AddMenuCount = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x000544C0 File Offset: 0x000526C0
		// (set) Token: 0x060017D1 RID: 6097 RVA: 0x000544C8 File Offset: 0x000526C8
		public byte DelMenuCount
		{
			get
			{
				return this.field_2_delMenuCount;
			}
			set
			{
				this.field_2_delMenuCount = value;
			}
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000544D4 File Offset: 0x000526D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MMS]\n");
			stringBuilder.Append("    .addMenu        = ").Append(StringUtil.ToHexString((short)this.AddMenuCount)).Append("\n");
			stringBuilder.Append("    .delMenu        = ").Append(StringUtil.ToHexString((short)this.DelMenuCount)).Append("\n");
			stringBuilder.Append("[/MMS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00054551 File Offset: 0x00052751
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this.AddMenuCount);
			out1.WriteByte((int)this.DelMenuCount);
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x0005456B File Offset: 0x0005276B
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x0005456E File Offset: 0x0005276E
		public override short Sid
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x04000DDD RID: 3549
		public const short sid = 193;

		// Token: 0x04000DDE RID: 3550
		private byte field_1_AddMenuCount;

		// Token: 0x04000DDF RID: 3551
		private byte field_2_delMenuCount;
	}
}
