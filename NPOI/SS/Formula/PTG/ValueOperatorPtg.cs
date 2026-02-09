using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004D5 RID: 1237
	public abstract class ValueOperatorPtg : OperationPtg
	{
		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x0008B67F File Offset: 0x0008987F
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06002B07 RID: 11015 RVA: 0x0008B682 File Offset: 0x00089882
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x0008B686 File Offset: 0x00089886
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.Sid + base.PtgClass));
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06002B09 RID: 11017
		protected abstract byte Sid { get; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x0008B69B File Offset: 0x0008989B
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x0008B69E File Offset: 0x0008989E
		public override string ToFormulaString()
		{
			throw new NotImplementedException("ToFormulaString(String[] operands) should be used for subclasses of OperationPtgs");
		}
	}
}
