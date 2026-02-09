using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003FC RID: 1020
	public class EOFRecord : Record
	{
		// Token: 0x060024A6 RID: 9382 RVA: 0x0006EE7A File Offset: 0x0006D07A
		public EOFRecord()
		{
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x0006EE82 File Offset: 0x0006D082
		public EOFRecord(RecordInputStream in1)
		{
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x0006EE8C File Offset: 0x0006D08C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EOF]\n");
			stringBuilder.Append("[/EOF]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x0006EEBD File Offset: 0x0006D0BD
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 10);
			LittleEndian.PutShort(data, 2 + offset, 0);
			return this.RecordSize;
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x060024AA RID: 9386 RVA: 0x0006EED8 File Offset: 0x0006D0D8
		public override int RecordSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x060024AB RID: 9387 RVA: 0x0006EEDB File Offset: 0x0006D0DB
		public override short Sid
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x0006EEE0 File Offset: 0x0006D0E0
		public override object Clone()
		{
			return new EOFRecord();
		}

		// Token: 0x0400122D RID: 4653
		public const short sid = 10;

		// Token: 0x0400122E RID: 4654
		public static int ENCODED_SIZE = 4;

		// Token: 0x0400122F RID: 4655
		public static EOFRecord instance = new EOFRecord();
	}
}
