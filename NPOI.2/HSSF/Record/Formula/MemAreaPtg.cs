using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000024 RID: 36
	public class MemAreaPtg : OperandPtg
	{
		// Token: 0x06000140 RID: 320 RVA: 0x0000460F File Offset: 0x0000280F
		public MemAreaPtg(int subexLen)
		{
			this.field_1_reserved = 0;
			this.field_2_subex_len = subexLen;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00004625 File Offset: 0x00002825
		public MemAreaPtg(LittleEndianInput in1)
		{
			this.field_1_reserved = in1.ReadInt();
			this.field_2_subex_len = (int)in1.ReadShort();
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00004645 File Offset: 0x00002845
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0000464D File Offset: 0x0000284D
		public int Reserved
		{
			get
			{
				return this.field_1_reserved;
			}
			set
			{
				this.field_1_reserved = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00004656 File Offset: 0x00002856
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0000465E File Offset: 0x0000285E
		public int LenRefSubexpression
		{
			get
			{
				return this.field_2_subex_len;
			}
			set
			{
				this.field_2_subex_len = value;
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00004667 File Offset: 0x00002867
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(38 + base.PtgClass));
			out1.WriteInt(this.field_1_reserved);
			out1.WriteShort(this.field_2_subex_len);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00004690 File Offset: 0x00002890
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 38 + base.PtgClass;
			LittleEndian.PutInt(array, offset + 1, this.field_1_reserved);
			LittleEndian.PutShort(array, offset + 5, (short)this.field_2_subex_len);
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000046BE File Offset: 0x000028BE
		public override int Size
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000046C1 File Offset: 0x000028C1
		public override string ToFormulaString()
		{
			return "";
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000046C8 File Offset: 0x000028C8
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000046CC File Offset: 0x000028CC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [len=");
			stringBuilder.Append(this.field_2_subex_len);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040000BE RID: 190
		public const short sid = 38;

		// Token: 0x040000BF RID: 191
		private const int SIZE = 7;

		// Token: 0x040000C0 RID: 192
		private int field_1_reserved;

		// Token: 0x040000C1 RID: 193
		private int field_2_subex_len;
	}
}
