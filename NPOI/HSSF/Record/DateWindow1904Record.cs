using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000246 RID: 582
	public class DateWindow1904Record : StandardRecord
	{
		// Token: 0x060014E6 RID: 5350 RVA: 0x0004C8DC File Offset: 0x0004AADC
		public DateWindow1904Record()
		{
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x0004C8E4 File Offset: 0x0004AAE4
		public DateWindow1904Record(RecordInputStream in1)
		{
			this.field_1_window = in1.ReadShort();
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x0004C8F8 File Offset: 0x0004AAF8
		// (set) Token: 0x060014E9 RID: 5353 RVA: 0x0004C900 File Offset: 0x0004AB00
		public short Windowing
		{
			get
			{
				return this.field_1_window;
			}
			set
			{
				this.field_1_window = value;
			}
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x0004C90C File Offset: 0x0004AB0C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[1904]\n");
			stringBuilder.Append("    .is1904          = ").Append(StringUtil.ToHexString(this.Windowing)).Append("\n");
			stringBuilder.Append("[/1904]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x0004C963 File Offset: 0x0004AB63
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Windowing);
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0004C971 File Offset: 0x0004AB71
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x0004C974 File Offset: 0x0004AB74
		public override short Sid
		{
			get
			{
				return 34;
			}
		}

		// Token: 0x04000BB3 RID: 2995
		public const short sid = 34;

		// Token: 0x04000BB4 RID: 2996
		private short field_1_window;
	}
}
