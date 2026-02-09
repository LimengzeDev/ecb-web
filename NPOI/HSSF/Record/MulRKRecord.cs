using System;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200027E RID: 638
	public class MulRKRecord : StandardRecord
	{
		// Token: 0x060017E4 RID: 6116 RVA: 0x000547A3 File Offset: 0x000529A3
		public MulRKRecord()
		{
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000547AB File Offset: 0x000529AB
		public MulRKRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_first_col = in1.ReadShort();
			this.field_3_rks = MulRKRecord.RkRec.ParseRKs(in1);
			this.field_4_last_col = in1.ReadShort();
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x000547E3 File Offset: 0x000529E3
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x000547EB File Offset: 0x000529EB
		public short FirstColumn
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x000547F3 File Offset: 0x000529F3
		public short LastColumn
		{
			get
			{
				return this.field_4_last_col;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x000547FB File Offset: 0x000529FB
		public int NumColumns
		{
			get
			{
				return (int)(this.field_4_last_col - this.field_2_first_col + 1);
			}
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0005480C File Offset: 0x00052A0C
		public short GetXFAt(int coffset)
		{
			return this.field_3_rks[coffset].xf;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0005481B File Offset: 0x00052A1B
		public double GetRKNumberAt(int coffset)
		{
			return RKUtil.DecodeNumber(this.field_3_rks[coffset].rk);
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x00054830 File Offset: 0x00052A30
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MULRK]\n");
			stringBuilder.Append("\t.row\t = ").Append(HexDump.ShortToHex(this.Row)).Append("\n");
			stringBuilder.Append(" .firstcol= ").Append(StringUtil.ToHexString(this.FirstColumn)).Append("\n");
			stringBuilder.Append(" .lastcol = ").Append(StringUtil.ToHexString(this.LastColumn)).Append("\n");
			for (int i = 0; i < this.NumColumns; i++)
			{
				stringBuilder.Append(" xf[").Append(i).Append("] = ").Append(StringUtil.ToHexString(this.GetXFAt(i))).Append("\n");
				stringBuilder.Append(" rk[").Append(i).Append("] = ").Append(this.GetRKNumberAt(i)).Append("\n");
			}
			stringBuilder.Append("[/MULRK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x0005494D File Offset: 0x00052B4D
		public override short Sid
		{
			get
			{
				return 189;
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x00054954 File Offset: 0x00052B54
		public override void Serialize(ILittleEndianOutput out1)
		{
			throw new RecordFormatException("Sorry, you can't serialize MulRK in this release");
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x00054960 File Offset: 0x00052B60
		protected override int DataSize
		{
			get
			{
				throw new RecordFormatException("Sorry, you can't serialize MulRK in this release");
			}
		}

		// Token: 0x04000DE5 RID: 3557
		public const short sid = 189;

		// Token: 0x04000DE6 RID: 3558
		private int field_1_row;

		// Token: 0x04000DE7 RID: 3559
		private short field_2_first_col;

		// Token: 0x04000DE8 RID: 3560
		private MulRKRecord.RkRec[] field_3_rks;

		// Token: 0x04000DE9 RID: 3561
		private short field_4_last_col;

		// Token: 0x0200027F RID: 639
		private class RkRec
		{
			// Token: 0x060017F0 RID: 6128 RVA: 0x0005496C File Offset: 0x00052B6C
			private RkRec(RecordInputStream in1)
			{
				this.xf = in1.ReadShort();
				this.rk = in1.ReadInt();
			}

			// Token: 0x060017F1 RID: 6129 RVA: 0x0005498C File Offset: 0x00052B8C
			public static MulRKRecord.RkRec[] ParseRKs(RecordInputStream in1)
			{
				int num = (in1.Remaining - 2) / 6;
				MulRKRecord.RkRec[] array = new MulRKRecord.RkRec[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = new MulRKRecord.RkRec(in1);
				}
				return array;
			}

			// Token: 0x04000DEA RID: 3562
			public const int ENCODED_SIZE = 6;

			// Token: 0x04000DEB RID: 3563
			public short xf;

			// Token: 0x04000DEC RID: 3564
			public int rk;
		}
	}
}
