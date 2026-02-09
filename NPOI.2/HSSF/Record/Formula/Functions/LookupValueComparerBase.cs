using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000263 RID: 611
	internal abstract class LookupValueComparerBase : LookupValueComparer
	{
		// Token: 0x0600164D RID: 5709 RVA: 0x0003CAD8 File Offset: 0x0003ACD8
		protected LookupValueComparerBase(ValueEval tarGetValue)
		{
			if (tarGetValue == null)
			{
				throw new Exception("tarGetValue cannot be null");
			}
			this._tarGetType = tarGetValue.GetType();
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0003CAFA File Offset: 0x0003ACFA
		public CompareResult CompareTo(ValueEval other)
		{
			if (other == null)
			{
				throw new Exception("Compare to value cannot be null");
			}
			if (this._tarGetType != other.GetType())
			{
				return CompareResult.TYPE_MISMATCH;
			}
			Type tarGetType = this._tarGetType;
			typeof(StringEval);
			return this.CompareSameType(other);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0003CB38 File Offset: 0x0003AD38
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.GetValueAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06001650 RID: 5712
		protected abstract CompareResult CompareSameType(ValueEval other);

		// Token: 0x06001651 RID: 5713
		protected abstract string GetValueAsString();

		// Token: 0x040009E2 RID: 2530
		private Type _tarGetType;
	}
}
