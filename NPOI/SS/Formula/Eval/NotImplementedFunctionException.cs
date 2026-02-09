using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x0200008C RID: 140
	public class NotImplementedFunctionException : NotImplementedException
	{
		// Token: 0x06000367 RID: 871 RVA: 0x0000D561 File Offset: 0x0000B761
		public NotImplementedFunctionException(string functionName) : base(functionName)
		{
			this.functionName = functionName;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000D571 File Offset: 0x0000B771
		public NotImplementedFunctionException(string functionName, NotImplementedException cause) : base(functionName, cause)
		{
			this.functionName = functionName;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000D582 File Offset: 0x0000B782
		public string FunctionName
		{
			get
			{
				return this.functionName;
			}
		}

		// Token: 0x040002FB RID: 763
		private static long serialVersionUID = 1208119411557559057L;

		// Token: 0x040002FC RID: 764
		private string functionName;
	}
}
