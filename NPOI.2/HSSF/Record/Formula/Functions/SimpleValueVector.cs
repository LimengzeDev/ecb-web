using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000086 RID: 134
	public class SimpleValueVector : ValueVector
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x00009CE4 File Offset: 0x00007EE4
		public SimpleValueVector(ValueEval[] values)
		{
			this._values = values;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00009CF3 File Offset: 0x00007EF3
		public ValueEval GetItem(int index)
		{
			return this._values[index];
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00009CFD File Offset: 0x00007EFD
		public int Size
		{
			get
			{
				return this._values.Length;
			}
		}

		// Token: 0x040001D1 RID: 465
		private ValueEval[] _values;
	}
}
