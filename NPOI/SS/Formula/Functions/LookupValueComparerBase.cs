using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000465 RID: 1125
	internal abstract class LookupValueComparerBase : LookupValueComparer
	{
		// Token: 0x06002933 RID: 10547 RVA: 0x00085A74 File Offset: 0x00083C74
		protected LookupValueComparerBase(ValueEval targetValue)
		{
			if (targetValue == null)
			{
				throw new Exception("targetValue cannot be null");
			}
			this._targetType = targetValue.GetType();
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x00085A96 File Offset: 0x00083C96
		public CompareResult CompareTo(ValueEval other)
		{
			if (other == null)
			{
				throw new Exception("Compare to value cannot be null");
			}
			if (this._targetType != other.GetType())
			{
				return CompareResult.TypeMismatch;
			}
			return this.CompareSameType(other);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x00085AC8 File Offset: 0x00083CC8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.GetValueAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002936 RID: 10550
		protected abstract CompareResult CompareSameType(ValueEval other);

		// Token: 0x06002937 RID: 10551
		protected abstract string GetValueAsString();

		// Token: 0x04001395 RID: 5013
		private Type _targetType;
	}
}
