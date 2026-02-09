using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F9 RID: 1273
	public class MemFuncPtg : OperandPtg
	{
		// Token: 0x06002BF3 RID: 11251 RVA: 0x0008D8B1 File Offset: 0x0008BAB1
		public MemFuncPtg(ILittleEndianInput in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x0008D8BF File Offset: 0x0008BABF
		public MemFuncPtg(int subExprLen)
		{
			this.field_1_len_ref_subexpression = subExprLen;
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x0008D8CE File Offset: 0x0008BACE
		public override int Size
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x0008D8D1 File Offset: 0x0008BAD1
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(41 + base.PtgClass));
			out1.WriteShort(this.field_1_len_ref_subexpression);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x0008D8EE File Offset: 0x0008BAEE
		public override string ToFormulaString()
		{
			return "";
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002BF8 RID: 11256 RVA: 0x0008D8F5 File Offset: 0x0008BAF5
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x0008D8F8 File Offset: 0x0008BAF8
		public int NumberOfOperands
		{
			get
			{
				return this.field_1_len_ref_subexpression;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002BFA RID: 11258 RVA: 0x0008D900 File Offset: 0x0008BB00
		public int LenRefSubexpression
		{
			get
			{
				return this.field_1_len_ref_subexpression;
			}
		}

		// Token: 0x0400148A RID: 5258
		public const byte sid = 41;

		// Token: 0x0400148B RID: 5259
		private int field_1_len_ref_subexpression;
	}
}
