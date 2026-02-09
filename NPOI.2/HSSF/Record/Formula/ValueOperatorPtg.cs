using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000026 RID: 38
	public abstract class ValueOperatorPtg : OperationPtg
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00004774 File Offset: 0x00002974
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00004777 File Offset: 0x00002977
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000477B File Offset: 0x0000297B
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.Sid + base.PtgClass));
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004790 File Offset: 0x00002990
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = this.Sid;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000155 RID: 341
		protected abstract byte Sid { get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000479B File Offset: 0x0000299B
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000479E File Offset: 0x0000299E
		public override string ToFormulaString()
		{
			throw new NotImplementedException("ToFormulaString(String[] operands) should be used for subclasses of OperationPtgs");
		}
	}
}
