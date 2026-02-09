using System;
using System.Text;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000468 RID: 1128
	public class CompareResult
	{
		// Token: 0x0600293E RID: 10558 RVA: 0x00085C08 File Offset: 0x00083E08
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

		// Token: 0x0600293F RID: 10559 RVA: 0x00085C60 File Offset: 0x00083E60
		public static CompareResult ValueOf(int simpleCompareResult)
		{
			if (simpleCompareResult < 0)
			{
				return CompareResult.LessThan;
			}
			if (simpleCompareResult > 0)
			{
				return CompareResult.GreaterThan;
			}
			return CompareResult.Equal;
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x00085C7B File Offset: 0x00083E7B
		public static CompareResult ValueOf(bool matches)
		{
			if (matches)
			{
				return CompareResult.Equal;
			}
			return CompareResult.LessThan;
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06002941 RID: 10561 RVA: 0x00085C8B File Offset: 0x00083E8B
		public bool IsTypeMismatch
		{
			get
			{
				return this._isTypeMismatch;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06002942 RID: 10562 RVA: 0x00085C93 File Offset: 0x00083E93
		public bool IsLessThan
		{
			get
			{
				return this._isLessThan;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x00085C9B File Offset: 0x00083E9B
		public bool IsEqual
		{
			get
			{
				return this._isEqual;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002944 RID: 10564 RVA: 0x00085CA3 File Offset: 0x00083EA3
		public bool IsGreaterThan
		{
			get
			{
				return this._isGreaterThan;
			}
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x00085CAC File Offset: 0x00083EAC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x00085CFC File Offset: 0x00083EFC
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

		// Token: 0x0400139B RID: 5019
		private bool _isTypeMismatch;

		// Token: 0x0400139C RID: 5020
		private bool _isLessThan;

		// Token: 0x0400139D RID: 5021
		private bool _isEqual;

		// Token: 0x0400139E RID: 5022
		private bool _isGreaterThan;

		// Token: 0x0400139F RID: 5023
		public static readonly CompareResult TypeMismatch = new CompareResult(true, 0);

		// Token: 0x040013A0 RID: 5024
		public static readonly CompareResult LessThan = new CompareResult(false, -1);

		// Token: 0x040013A1 RID: 5025
		public static readonly CompareResult Equal = new CompareResult(false, 0);

		// Token: 0x040013A2 RID: 5026
		public static readonly CompareResult GreaterThan = new CompareResult(false, 1);
	}
}
