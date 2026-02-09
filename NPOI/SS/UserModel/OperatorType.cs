using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000531 RID: 1329
	public static class OperatorType
	{
		// Token: 0x06002D35 RID: 11573 RVA: 0x0008FEE8 File Offset: 0x0008E0E8
		public static void ValidateSecondArg(int comparisonOperator, string paramValue)
		{
			switch (comparisonOperator)
			{
			case 0:
				if (paramValue == null)
				{
					throw new ArgumentException("expr2 must be supplied for 'between' comparisons");
				}
				break;
			case 1:
				if (paramValue == null)
				{
					throw new ArgumentException("expr2 must be supplied for 'between' comparisons");
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x04001546 RID: 5446
		public const int BETWEEN = 0;

		// Token: 0x04001547 RID: 5447
		public const int NOT_BETWEEN = 1;

		// Token: 0x04001548 RID: 5448
		public const int EQUAL = 2;

		// Token: 0x04001549 RID: 5449
		public const int NOT_EQUAL = 3;

		// Token: 0x0400154A RID: 5450
		public const int GREATER_THAN = 4;

		// Token: 0x0400154B RID: 5451
		public const int LESS_THAN = 5;

		// Token: 0x0400154C RID: 5452
		public const int GREATER_OR_EQUAL = 6;

		// Token: 0x0400154D RID: 5453
		public const int LESS_OR_EQUAL = 7;

		// Token: 0x0400154E RID: 5454
		public const int IGNORED = 0;
	}
}
