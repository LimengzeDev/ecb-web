using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200046B RID: 1131
	public class SingleValueVector : ValueVector
	{
		// Token: 0x06002950 RID: 10576 RVA: 0x00085E32 File Offset: 0x00084032
		public SingleValueVector(ValueEval value)
		{
			this._value = value;
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x00085E41 File Offset: 0x00084041
		public ValueEval GetItem(int index)
		{
			if (index != 0)
			{
				throw new ArgumentException("Invalid index (" + index + ") only zero is allowed");
			}
			return this._value;
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06002952 RID: 10578 RVA: 0x00085E67 File Offset: 0x00084067
		public int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x040013A6 RID: 5030
		private ValueEval _value;
	}
}
