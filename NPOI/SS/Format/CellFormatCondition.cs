using System;
using System.Collections.Generic;
using System.Globalization;

namespace NPOI.SS.Format
{
	// Token: 0x0200021E RID: 542
	public abstract class CellFormatCondition
	{
		// Token: 0x060013F6 RID: 5110 RVA: 0x00049050 File Offset: 0x00047250
		static CellFormatCondition()
		{
			CellFormatCondition.TESTS.Add("<", 0);
			CellFormatCondition.TESTS.Add("<=", 1);
			CellFormatCondition.TESTS.Add(">", 2);
			CellFormatCondition.TESTS.Add(">=", 3);
			CellFormatCondition.TESTS.Add("=", 4);
			CellFormatCondition.TESTS.Add("==", 4);
			CellFormatCondition.TESTS.Add("!=", 5);
			CellFormatCondition.TESTS.Add("<>", 5);
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x000490E8 File Offset: 0x000472E8
		public static CellFormatCondition GetInstance(string opString, string constStr)
		{
			if (!CellFormatCondition.TESTS.ContainsKey(opString))
			{
				throw new ArgumentException("Unknown test: " + opString);
			}
			int num = CellFormatCondition.TESTS[opString];
			double c = double.Parse(constStr, CultureInfo.InvariantCulture);
			switch (num)
			{
			case 0:
				return new CellFormatCondition.LT_CellFormatCondition(c);
			case 1:
				return new CellFormatCondition.LE_CellFormatCondition(c);
			case 2:
				return new CellFormatCondition.GT_CellFormatCondition(c);
			case 3:
				return new CellFormatCondition.GE_CellFormatCondition(c);
			case 4:
				return new CellFormatCondition.EQ_CellFormatCondition(c);
			case 5:
				return new CellFormatCondition.NE_CellFormatCondition(c);
			default:
				throw new ArgumentException(string.Concat(new object[]
				{
					"Cannot create for test number ",
					num,
					"(\"",
					opString,
					"\")"
				}));
			}
		}

		// Token: 0x060013F8 RID: 5112
		public abstract bool Pass(double value);

		// Token: 0x04000B3A RID: 2874
		private const int LT = 0;

		// Token: 0x04000B3B RID: 2875
		private const int LE = 1;

		// Token: 0x04000B3C RID: 2876
		private const int GT = 2;

		// Token: 0x04000B3D RID: 2877
		private const int GE = 3;

		// Token: 0x04000B3E RID: 2878
		private const int EQ = 4;

		// Token: 0x04000B3F RID: 2879
		private const int NE = 5;

		// Token: 0x04000B40 RID: 2880
		private static Dictionary<string, int> TESTS = new Dictionary<string, int>();

		// Token: 0x0200021F RID: 543
		private class LT_CellFormatCondition : CellFormatCondition
		{
			// Token: 0x060013FA RID: 5114 RVA: 0x000491B6 File Offset: 0x000473B6
			public LT_CellFormatCondition(double c)
			{
				this._c = c;
			}

			// Token: 0x060013FB RID: 5115 RVA: 0x000491C5 File Offset: 0x000473C5
			public override bool Pass(double value)
			{
				return value < this._c;
			}

			// Token: 0x04000B41 RID: 2881
			private double _c;
		}

		// Token: 0x02000220 RID: 544
		private class LE_CellFormatCondition : CellFormatCondition
		{
			// Token: 0x060013FC RID: 5116 RVA: 0x000491D0 File Offset: 0x000473D0
			public LE_CellFormatCondition(double c)
			{
				this._c = c;
			}

			// Token: 0x060013FD RID: 5117 RVA: 0x000491DF File Offset: 0x000473DF
			public override bool Pass(double value)
			{
				return value <= this._c;
			}

			// Token: 0x04000B42 RID: 2882
			private double _c;
		}

		// Token: 0x02000221 RID: 545
		private class GT_CellFormatCondition : CellFormatCondition
		{
			// Token: 0x060013FE RID: 5118 RVA: 0x000491ED File Offset: 0x000473ED
			public GT_CellFormatCondition(double c)
			{
				this._c = c;
			}

			// Token: 0x060013FF RID: 5119 RVA: 0x000491FC File Offset: 0x000473FC
			public override bool Pass(double value)
			{
				return value > this._c;
			}

			// Token: 0x04000B43 RID: 2883
			private double _c;
		}

		// Token: 0x02000222 RID: 546
		private class GE_CellFormatCondition : CellFormatCondition
		{
			// Token: 0x06001400 RID: 5120 RVA: 0x00049207 File Offset: 0x00047407
			public GE_CellFormatCondition(double c)
			{
				this._c = c;
			}

			// Token: 0x06001401 RID: 5121 RVA: 0x00049216 File Offset: 0x00047416
			public override bool Pass(double value)
			{
				return value >= this._c;
			}

			// Token: 0x04000B44 RID: 2884
			private double _c;
		}

		// Token: 0x02000223 RID: 547
		private class EQ_CellFormatCondition : CellFormatCondition
		{
			// Token: 0x06001402 RID: 5122 RVA: 0x00049224 File Offset: 0x00047424
			public EQ_CellFormatCondition(double c)
			{
				this._c = c;
			}

			// Token: 0x06001403 RID: 5123 RVA: 0x00049233 File Offset: 0x00047433
			public override bool Pass(double value)
			{
				return value == this._c;
			}

			// Token: 0x04000B45 RID: 2885
			private double _c;
		}

		// Token: 0x02000224 RID: 548
		private class NE_CellFormatCondition : CellFormatCondition
		{
			// Token: 0x06001404 RID: 5124 RVA: 0x0004923E File Offset: 0x0004743E
			public NE_CellFormatCondition(double c)
			{
				this._c = c;
			}

			// Token: 0x06001405 RID: 5125 RVA: 0x0004924D File Offset: 0x0004744D
			public override bool Pass(double value)
			{
				return value != this._c;
			}

			// Token: 0x04000B46 RID: 2886
			private double _c;
		}
	}
}
