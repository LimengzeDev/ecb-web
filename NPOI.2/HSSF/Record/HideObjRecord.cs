using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000020 RID: 32
	public class HideObjRecord : Record
	{
		// Token: 0x06000117 RID: 279 RVA: 0x00003EC9 File Offset: 0x000020C9
		public HideObjRecord()
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00003ED1 File Offset: 0x000020D1
		public HideObjRecord(RecordInputStream in1)
		{
			this.field_1_hide_obj = in1.ReadShort();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00003EE5 File Offset: 0x000020E5
		public void SetHideObj(short hide)
		{
			this.field_1_hide_obj = hide;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00003EEE File Offset: 0x000020EE
		public short GetHideObj()
		{
			return this.field_1_hide_obj;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00003EF8 File Offset: 0x000020F8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HIDEOBJ]\n");
			stringBuilder.Append("    .hideobj         = ").Append(StringUtil.ToHexString(this.GetHideObj())).Append("\n");
			stringBuilder.Append("[/HIDEOBJ]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00003F4F File Offset: 0x0000214F
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 141);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.GetHideObj());
			return this.RecordSize;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00003F7C File Offset: 0x0000217C
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00003F7F File Offset: 0x0000217F
		public override short Sid
		{
			get
			{
				return 141;
			}
		}

		// Token: 0x040000B1 RID: 177
		public const short sid = 141;

		// Token: 0x040000B2 RID: 178
		public static short HIDE_ALL = 2;

		// Token: 0x040000B3 RID: 179
		public static short SHOW_PLACEHOLDERS = 1;

		// Token: 0x040000B4 RID: 180
		public static short SHOW_ALL = 0;

		// Token: 0x040000B5 RID: 181
		private short field_1_hide_obj;
	}
}
