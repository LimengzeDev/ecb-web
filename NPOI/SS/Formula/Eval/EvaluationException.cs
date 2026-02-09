using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003DF RID: 991
	[Serializable]
	public class EvaluationException : Exception
	{
		// Token: 0x06002724 RID: 10020 RVA: 0x0007D522 File Offset: 0x0007B722
		public EvaluationException(ErrorEval errorEval)
		{
			this._errorEval = errorEval;
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x0007D531 File Offset: 0x0007B731
		public static EvaluationException InvalidValue()
		{
			return new EvaluationException(ErrorEval.VALUE_INVALID);
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x0007D53D File Offset: 0x0007B73D
		public static EvaluationException InvalidRef()
		{
			return new EvaluationException(ErrorEval.REF_INVALID);
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0007D549 File Offset: 0x0007B749
		public static EvaluationException NumberError()
		{
			return new EvaluationException(ErrorEval.NUM_ERROR);
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x0007D555 File Offset: 0x0007B755
		public ErrorEval GetErrorEval()
		{
			return this._errorEval;
		}

		// Token: 0x040012EB RID: 4843
		private ErrorEval _errorEval;
	}
}
