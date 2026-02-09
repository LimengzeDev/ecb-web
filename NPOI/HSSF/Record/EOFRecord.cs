using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000253 RID: 595
	public class EOFRecord : StandardRecord
	{
		// Token: 0x06001588 RID: 5512 RVA: 0x0004DCDF File Offset: 0x0004BEDF
		public EOFRecord()
		{
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0004DCE7 File Offset: 0x0004BEE7
		public EOFRecord(RecordInputStream in1)
		{
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0004DCF0 File Offset: 0x0004BEF0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EOF]\n");
			stringBuilder.Append("[/EOF]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0004DD21 File Offset: 0x0004BF21
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x0004DD23 File Offset: 0x0004BF23
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x0004DD26 File Offset: 0x0004BF26
		public override short Sid
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0004DD2C File Offset: 0x0004BF2C
		public override object Clone()
		{
			return new EOFRecord();
		}

		// Token: 0x04000BF4 RID: 3060
		public const short sid = 10;

		// Token: 0x04000BF5 RID: 3061
		public const int ENCODED_SIZE = 4;

		// Token: 0x04000BF6 RID: 3062
		public static readonly EOFRecord instance = new EOFRecord();
	}
}
