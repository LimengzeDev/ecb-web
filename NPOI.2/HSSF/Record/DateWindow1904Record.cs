using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000332 RID: 818
	public class DateWindow1904Record : Record
	{
		// Token: 0x06001E57 RID: 7767 RVA: 0x000577B0 File Offset: 0x000559B0
		public DateWindow1904Record()
		{
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000577B8 File Offset: 0x000559B8
		public DateWindow1904Record(RecordInputStream in1)
		{
			this.field_1_window = in1.ReadShort();
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x000577CC File Offset: 0x000559CC
		// (set) Token: 0x06001E5A RID: 7770 RVA: 0x000577D4 File Offset: 0x000559D4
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

		// Token: 0x06001E5B RID: 7771 RVA: 0x000577E0 File Offset: 0x000559E0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[1904]\n");
			stringBuilder.Append("    .Is1904          = ").Append(StringUtil.ToHexString(this.Windowing)).Append("\n");
			stringBuilder.Append("[/1904]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00057837 File Offset: 0x00055A37
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 34);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Windowing);
			return this.RecordSize;
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001E5D RID: 7773 RVA: 0x00057861 File Offset: 0x00055A61
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x00057864 File Offset: 0x00055A64
		public override short Sid
		{
			get
			{
				return 34;
			}
		}

		// Token: 0x04000EA1 RID: 3745
		public const short sid = 34;

		// Token: 0x04000EA2 RID: 3746
		private short field_1_window;
	}
}
