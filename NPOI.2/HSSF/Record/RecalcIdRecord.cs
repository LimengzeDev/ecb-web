using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000327 RID: 807
	public class RecalcIdRecord : Record
	{
		// Token: 0x06001DE0 RID: 7648 RVA: 0x00055CD9 File Offset: 0x00053ED9
		public RecalcIdRecord()
		{
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00055CE8 File Offset: 0x00053EE8
		public RecalcIdRecord(RecordInputStream in1)
		{
			this.field_1_recalcids = new short[in1.Remaining / 2];
			for (int i = 0; i < this.field_1_recalcids.Length; i++)
			{
				this.field_1_recalcids[i] = in1.ReadShort();
			}
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00055D36 File Offset: 0x00053F36
		public void SetRecalcIdArray(short[] array)
		{
			this.field_1_recalcids = array;
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00055D3F File Offset: 0x00053F3F
		public short[] GetRecalcIdArray()
		{
			return this.field_1_recalcids;
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x00055D47 File Offset: 0x00053F47
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x00055D4F File Offset: 0x00053F4F
		public bool IsNeeded
		{
			get
			{
				return this.isNeeded;
			}
			set
			{
				this.isNeeded = value;
			}
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00055D58 File Offset: 0x00053F58
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[RECALCID]\n");
			stringBuilder.Append("    .elements        = ").Append(this.field_1_recalcids.Length).Append("\n");
			for (int i = 0; i < this.field_1_recalcids.Length; i++)
			{
				stringBuilder.Append("    .element_" + i + "       = ").Append(this.field_1_recalcids[i]).Append("\n");
			}
			stringBuilder.Append("[/RECALCID]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00055DF4 File Offset: 0x00053FF4
		public override int Serialize(int offset, byte[] data)
		{
			short[] recalcIdArray = this.GetRecalcIdArray();
			short num = (short)(recalcIdArray.Length * 2);
			int num2 = 4;
			LittleEndian.PutShort(data, offset, 449);
			LittleEndian.PutShort(data, 2 + offset, num);
			for (int i = 0; i < (int)(num / 2); i++)
			{
				LittleEndian.PutShort(data, num2 + offset, recalcIdArray[i]);
				num2 += 2;
			}
			return this.RecordSize;
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x00055E4B File Offset: 0x0005404B
		public override int RecordSize
		{
			get
			{
				return 4 + this.GetRecalcIdArray().Length * 2;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001DE9 RID: 7657 RVA: 0x00055E59 File Offset: 0x00054059
		public override short Sid
		{
			get
			{
				return 449;
			}
		}

		// Token: 0x04000E5B RID: 3675
		public const short sid = 449;

		// Token: 0x04000E5C RID: 3676
		public short[] field_1_recalcids;

		// Token: 0x04000E5D RID: 3677
		private bool isNeeded = true;
	}
}
