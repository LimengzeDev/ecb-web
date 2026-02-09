using System;
using System.Collections;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200029A RID: 666
	public class MulRKRecord : Record
	{
		// Token: 0x060017F6 RID: 6134 RVA: 0x0004338C File Offset: 0x0004158C
		public MulRKRecord()
		{
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x00043394 File Offset: 0x00041594
		public MulRKRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_first_col = in1.ReadShort();
			this.field_3_rks = this.ParseRKs(in1);
			this.field_4_last_col = in1.ReadShort();
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x000433CD File Offset: 0x000415CD
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060017F9 RID: 6137 RVA: 0x000433D5 File Offset: 0x000415D5
		public short FirstColumn
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x000433DD File Offset: 0x000415DD
		public short LastColumn
		{
			get
			{
				return this.field_4_last_col;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060017FB RID: 6139 RVA: 0x000433E5 File Offset: 0x000415E5
		public int NumColumns
		{
			get
			{
				return (int)(this.field_4_last_col - this.field_2_first_col + 1);
			}
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x000433F6 File Offset: 0x000415F6
		public short GetXFAt(int coffset)
		{
			return ((RkRec)this.field_3_rks[coffset]).xf;
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x0004340E File Offset: 0x0004160E
		public double GetRKNumberAt(int coffset)
		{
			return RKUtil.DecodeNumber(((RkRec)this.field_3_rks[coffset]).rk);
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x0004342C File Offset: 0x0004162C
		private ArrayList ParseRKs(RecordInputStream in1)
		{
			ArrayList arrayList = new ArrayList();
			while (in1.Remaining - 2 > 0)
			{
				arrayList.Add(new RkRec
				{
					xf = in1.ReadShort(),
					rk = in1.ReadInt()
				});
			}
			return arrayList;
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x00043474 File Offset: 0x00041674
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MULRK]\n");
			stringBuilder.Append("firstcol  = ").Append(StringUtil.ToHexString(this.FirstColumn)).Append("\n");
			stringBuilder.Append(" lastcol  = ").Append(StringUtil.ToHexString(this.LastColumn)).Append("\n");
			for (int i = 0; i < this.NumColumns; i++)
			{
				stringBuilder.Append("xf").Append(i).Append("        = ").Append(StringUtil.ToHexString(this.GetXFAt(i))).Append("\n");
				stringBuilder.Append("rk").Append(i).Append("        = ").Append(this.GetRKNumberAt(i)).Append("\n");
			}
			stringBuilder.Append("[/MULRK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0004356B File Offset: 0x0004176B
		public override short Sid
		{
			get
			{
				return 189;
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x00043572 File Offset: 0x00041772
		public override int Serialize(int offset, byte[] data)
		{
			throw new RecordFormatException("Sorry, you can't Serialize a MulRK in this release");
		}

		// Token: 0x04000B6C RID: 2924
		public const short sid = 189;

		// Token: 0x04000B6D RID: 2925
		private int field_1_row;

		// Token: 0x04000B6E RID: 2926
		private short field_2_first_col;

		// Token: 0x04000B6F RID: 2927
		private ArrayList field_3_rks;

		// Token: 0x04000B70 RID: 2928
		private short field_4_last_col;
	}
}
