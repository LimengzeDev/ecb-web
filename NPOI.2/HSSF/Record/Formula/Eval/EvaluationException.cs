using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000038 RID: 56
	public class EvaluationException : Exception
	{
		// Token: 0x06000193 RID: 403 RVA: 0x00004D89 File Offset: 0x00002F89
		public EvaluationException(ErrorEval errorEval)
		{
			this._errorEval = errorEval;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00004D98 File Offset: 0x00002F98
		public static EvaluationException InvalidValue()
		{
			return new EvaluationException(ErrorEval.VALUE_INVALID);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00004DA4 File Offset: 0x00002FA4
		public static EvaluationException InvalidRef()
		{
			return new EvaluationException(ErrorEval.REF_INVALID);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00004DB0 File Offset: 0x00002FB0
		public static EvaluationException NumberError()
		{
			return new EvaluationException(ErrorEval.NUM_ERROR);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00004DBC File Offset: 0x00002FBC
		public ErrorEval GetErrorEval()
		{
			return this._errorEval;
		}

		// Token: 0x040000D1 RID: 209
		private ErrorEval _errorEval;
	}
}
