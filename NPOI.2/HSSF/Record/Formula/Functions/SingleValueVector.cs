using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000217 RID: 535
	public class SingleValueVector : ValueVector
	{
		// Token: 0x06001323 RID: 4899 RVA: 0x00031A6A File Offset: 0x0002FC6A
		public SingleValueVector(ValueEval value)
		{
			this._value = value;
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x00031A79 File Offset: 0x0002FC79
		public ValueEval GetItem(int index)
		{
			if (index != 0)
			{
				throw new ArgumentException("Invalid index (" + index + ") only zero is allowed");
			}
			return this._value;
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00031A9F File Offset: 0x0002FC9F
		public int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x04000877 RID: 2167
		private ValueEval _value;
	}
}
