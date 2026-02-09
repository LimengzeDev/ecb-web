using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000173 RID: 371
	public class MemFuncPtg : OperandPtg
	{
		// Token: 0x06000DF5 RID: 3573 RVA: 0x0002310E File Offset: 0x0002130E
		public MemFuncPtg(LittleEndianInput in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0002311C File Offset: 0x0002131C
		public MemFuncPtg(int subExprLen)
		{
			this.field_1_len_ref_subexpression = subExprLen;
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0002312B File Offset: 0x0002132B
		public override int Size
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0002312E File Offset: 0x0002132E
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(41 + base.PtgClass));
			out1.WriteShort(this.field_1_len_ref_subexpression);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0002314B File Offset: 0x0002134B
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 41;
			LittleEndian.PutUShort(array, offset + 1, this.field_1_len_ref_subexpression);
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00023161 File Offset: 0x00021361
		public override string ToFormulaString()
		{
			return "";
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x00023168 File Offset: 0x00021368
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0002316B File Offset: 0x0002136B
		public int NumberOfOperands
		{
			get
			{
				return this.field_1_len_ref_subexpression;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x00023173 File Offset: 0x00021373
		public int LenRefSubexpression
		{
			get
			{
				return this.field_1_len_ref_subexpression;
			}
		}

		// Token: 0x04000552 RID: 1362
		public const byte sid = 41;

		// Token: 0x04000553 RID: 1363
		private int field_1_len_ref_subexpression;
	}
}
