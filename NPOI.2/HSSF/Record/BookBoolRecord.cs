using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000D6 RID: 214
	public class BookBoolRecord : Record
	{
		// Token: 0x060006F3 RID: 1779 RVA: 0x00010150 File Offset: 0x0000E350
		public BookBoolRecord()
		{
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00010158 File Offset: 0x0000E358
		public BookBoolRecord(RecordInputStream in1)
		{
			this.field_1_save_link_values = in1.ReadShort();
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0001016C File Offset: 0x0000E36C
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00010174 File Offset: 0x0000E374
		public short SaveLinkValues
		{
			get
			{
				return this.field_1_save_link_values;
			}
			set
			{
				this.field_1_save_link_values = value;
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00010180 File Offset: 0x0000E380
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOOKBOOL]\n");
			stringBuilder.Append("    .savelinkvalues  = ").Append(StringUtil.ToHexString(this.SaveLinkValues)).Append("\n");
			stringBuilder.Append("[/BOOKBOOL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000101D7 File Offset: 0x0000E3D7
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 218);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_save_link_values);
			return this.RecordSize;
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00010204 File Offset: 0x0000E404
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x00010207 File Offset: 0x0000E407
		public override short Sid
		{
			get
			{
				return 218;
			}
		}

		// Token: 0x04000319 RID: 793
		public const short sid = 218;

		// Token: 0x0400031A RID: 794
		private short field_1_save_link_values;
	}
}
