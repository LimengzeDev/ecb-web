using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200020D RID: 525
	public class MulBlankRecord : StandardRecord
	{
		// Token: 0x060012D7 RID: 4823 RVA: 0x000310C5 File Offset: 0x0002F2C5
		public MulBlankRecord()
		{
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x000310CD File Offset: 0x0002F2CD
		public MulBlankRecord(int row, int firstCol, short[] xfs)
		{
			this.field_1_row = row;
			this.field_2_first_col = firstCol;
			this.field_3_xfs = xfs;
			this.field_4_last_col = firstCol + xfs.Length - 1;
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000310F7 File Offset: 0x0002F2F7
		public MulBlankRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_first_col = (int)in1.ReadShort();
			this.field_3_xfs = this.ParseXFs(in1);
			this.field_4_last_col = (int)in1.ReadShort();
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x00031130 File Offset: 0x0002F330
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x00031138 File Offset: 0x0002F338
		public int FirstColumn
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x00031140 File Offset: 0x0002F340
		public int LastColumn
		{
			get
			{
				return this.field_4_last_col;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x00031148 File Offset: 0x0002F348
		public int NumColumns
		{
			get
			{
				return this.field_4_last_col - this.field_2_first_col + 1;
			}
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00031159 File Offset: 0x0002F359
		public short GetXFAt(int coffset)
		{
			return this.field_3_xfs[coffset];
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00031164 File Offset: 0x0002F364
		private short[] ParseXFs(RecordInputStream in1)
		{
			short[] array = new short[(in1.Remaining - 2) / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = in1.ReadShort();
			}
			return array;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0003119C File Offset: 0x0002F39C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MULBLANK]\n");
			stringBuilder.Append("row  = ").Append(StringUtil.ToHexString(this.Row)).Append("\n");
			stringBuilder.Append("firstcol  = ").Append(StringUtil.ToHexString(this.FirstColumn)).Append("\n");
			stringBuilder.Append(" lastcol  = ").Append(StringUtil.ToHexString(this.LastColumn)).Append("\n");
			for (int i = 0; i < this.NumColumns; i++)
			{
				stringBuilder.Append("xf").Append(i).Append("        = ").Append(StringUtil.ToHexString(this.GetXFAt(i))).Append("\n");
			}
			stringBuilder.Append("[/MULBLANK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060012E1 RID: 4833 RVA: 0x00031287 File Offset: 0x0002F487
		public override short Sid
		{
			get
			{
				return 190;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0003128E File Offset: 0x0002F48E
		protected override int DataSize
		{
			get
			{
				return 6 + this.field_3_xfs.Length * 2;
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0003129C File Offset: 0x0002F49C
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_row);
			out1.WriteShort(this.field_2_first_col);
			int num = this.field_3_xfs.Length;
			for (int i = 0; i < num; i++)
			{
				out1.WriteShort((int)this.field_3_xfs[i]);
			}
			out1.WriteShort(this.field_4_last_col);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000312F0 File Offset: 0x0002F4F0
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000862 RID: 2146
		public const short sid = 190;

		// Token: 0x04000863 RID: 2147
		private int field_1_row;

		// Token: 0x04000864 RID: 2148
		private int field_2_first_col;

		// Token: 0x04000865 RID: 2149
		private short[] field_3_xfs;

		// Token: 0x04000866 RID: 2150
		private int field_4_last_col;
	}
}
