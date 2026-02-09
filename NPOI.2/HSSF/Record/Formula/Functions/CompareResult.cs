using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000266 RID: 614
	public class CompareResult
	{
		// Token: 0x06001658 RID: 5720 RVA: 0x0003CC20 File Offset: 0x0003AE20
		private CompareResult(bool IsTypeMismatch, int simpleCompareResult)
		{
			if (IsTypeMismatch)
			{
				this._isTypeMismatch = true;
				this._isLessThan = false;
				this._isEqual = false;
				this._isGreaterThan = false;
				return;
			}
			this._isTypeMismatch = false;
			this._isLessThan = (simpleCompareResult < 0);
			this._isEqual = (simpleCompareResult == 0);
			this._isGreaterThan = (simpleCompareResult > 0);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x0003CC78 File Offset: 0x0003AE78
		public static CompareResult ValueOf(int simpleCompareResult)
		{
			if (simpleCompareResult < 0)
			{
				return CompareResult.LESS_THAN;
			}
			if (simpleCompareResult > 0)
			{
				return CompareResult.GREATER_THAN;
			}
			return CompareResult.EQUAL;
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x0003CC93 File Offset: 0x0003AE93
		public bool IsTypeMismatch
		{
			get
			{
				return this._isTypeMismatch;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x0003CC9B File Offset: 0x0003AE9B
		public bool IsLessThan
		{
			get
			{
				return this._isLessThan;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x0003CCA3 File Offset: 0x0003AEA3
		public bool IsEqual
		{
			get
			{
				return this._isEqual;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600165D RID: 5725 RVA: 0x0003CCAB File Offset: 0x0003AEAB
		public bool IsGreaterThan
		{
			get
			{
				return this._isGreaterThan;
			}
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x0003CCB4 File Offset: 0x0003AEB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x0003CD04 File Offset: 0x0003AF04
		private string FormatAsString
		{
			get
			{
				if (this._isTypeMismatch)
				{
					return "TYPE_MISMATCH";
				}
				if (this._isLessThan)
				{
					return "LESS_THAN";
				}
				if (this._isEqual)
				{
					return "EQUAL";
				}
				if (this._isGreaterThan)
				{
					return "GREATER_THAN";
				}
				return "error";
			}
		}

		// Token: 0x040009E5 RID: 2533
		private bool _isTypeMismatch;

		// Token: 0x040009E6 RID: 2534
		private bool _isLessThan;

		// Token: 0x040009E7 RID: 2535
		private bool _isEqual;

		// Token: 0x040009E8 RID: 2536
		private bool _isGreaterThan;

		// Token: 0x040009E9 RID: 2537
		public static CompareResult TYPE_MISMATCH = new CompareResult(true, 0);

		// Token: 0x040009EA RID: 2538
		public static CompareResult LESS_THAN = new CompareResult(false, -1);

		// Token: 0x040009EB RID: 2539
		public static CompareResult EQUAL = new CompareResult(false, 0);

		// Token: 0x040009EC RID: 2540
		public static CompareResult GREATER_THAN = new CompareResult(false, 1);
	}
}
