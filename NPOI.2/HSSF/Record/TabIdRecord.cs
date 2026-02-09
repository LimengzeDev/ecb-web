using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FE RID: 254
	public class TabIdRecord : Record
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x00015B1F File Offset: 0x00013D1F
		public TabIdRecord()
		{
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00015B28 File Offset: 0x00013D28
		public TabIdRecord(RecordInputStream in1)
		{
			this.field_1_tabids = new short[in1.Remaining / 2];
			for (int i = 0; i < this.field_1_tabids.Length; i++)
			{
				this.field_1_tabids[i] = in1.ReadShort();
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00015B6F File Offset: 0x00013D6F
		public void SetTabIdArray(short[] array)
		{
			this.field_1_tabids = array;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00015B78 File Offset: 0x00013D78
		public short[] GetTabIdArray()
		{
			return this.field_1_tabids;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00015B80 File Offset: 0x00013D80
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TABID]\n");
			stringBuilder.Append("    .elements        = ").Append(this.field_1_tabids.Length).Append("\n");
			for (int i = 0; i < this.field_1_tabids.Length; i++)
			{
				stringBuilder.Append("    .element_" + i + "       = ").Append(this.field_1_tabids[i]).Append("\n");
			}
			stringBuilder.Append("[/TABID]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00015C1C File Offset: 0x00013E1C
		public override int Serialize(int offset, byte[] data)
		{
			short[] tabIdArray = this.GetTabIdArray();
			short num = (short)(tabIdArray.Length * 2);
			int num2 = 4;
			LittleEndian.PutShort(data, offset, 317);
			LittleEndian.PutShort(data, 2 + offset, num);
			for (int i = 0; i < (int)(num / 2); i++)
			{
				LittleEndian.PutShort(data, num2 + offset, tabIdArray[i]);
				num2 += 2;
			}
			return this.RecordSize;
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x00015C73 File Offset: 0x00013E73
		public override int RecordSize
		{
			get
			{
				return 4 + this.GetTabIdArray().Length * 2;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00015C81 File Offset: 0x00013E81
		public override short Sid
		{
			get
			{
				return 317;
			}
		}

		// Token: 0x040003C1 RID: 961
		public const short sid = 317;

		// Token: 0x040003C2 RID: 962
		public short[] field_1_tabids;
	}
}
