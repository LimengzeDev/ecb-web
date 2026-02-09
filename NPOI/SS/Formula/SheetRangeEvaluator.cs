using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020000D6 RID: 214
	public class SheetRangeEvaluator : ISheetRange
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x000128BC File Offset: 0x00010ABC
		public SheetRangeEvaluator(int firstSheetIndex, int lastSheetIndex, SheetRefEvaluator[] sheetEvaluators)
		{
			if (firstSheetIndex < 0)
			{
				throw new ArgumentException("Invalid firstSheetIndex: " + firstSheetIndex + ".");
			}
			if (lastSheetIndex < firstSheetIndex)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid lastSheetIndex: ",
					lastSheetIndex,
					" for firstSheetIndex: ",
					firstSheetIndex,
					"."
				}));
			}
			this._firstSheetIndex = firstSheetIndex;
			this._lastSheetIndex = lastSheetIndex;
			this._sheetEvaluators = sheetEvaluators;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00012944 File Offset: 0x00010B44
		public SheetRangeEvaluator(int onlySheetIndex, SheetRefEvaluator sheetEvaluator) : this(onlySheetIndex, onlySheetIndex, new SheetRefEvaluator[]
		{
			sheetEvaluator
		})
		{
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00012968 File Offset: 0x00010B68
		public SheetRefEvaluator GetSheetEvaluator(int sheetIndex)
		{
			if (sheetIndex < this._firstSheetIndex || sheetIndex > this._lastSheetIndex)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid SheetIndex: ",
					sheetIndex,
					" - Outside range ",
					this._firstSheetIndex,
					" : ",
					this._lastSheetIndex
				}));
			}
			return this._sheetEvaluators[sheetIndex - this._firstSheetIndex];
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x000129E6 File Offset: 0x00010BE6
		public int FirstSheetIndex
		{
			get
			{
				return this._firstSheetIndex;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000129EE File Offset: 0x00010BEE
		public int LastSheetIndex
		{
			get
			{
				return this._lastSheetIndex;
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000129F6 File Offset: 0x00010BF6
		public string GetSheetName(int sheetIndex)
		{
			return this.GetSheetEvaluator(sheetIndex).SheetName;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00012A04 File Offset: 0x00010C04
		public string SheetNameRange
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.GetSheetName(this._firstSheetIndex));
				if (this._firstSheetIndex != this._lastSheetIndex)
				{
					stringBuilder.Append(':');
					stringBuilder.Append(this.GetSheetName(this._lastSheetIndex));
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00012A5A File Offset: 0x00010C5A
		public ValueEval GetEvalForCell(int sheetIndex, int rowIndex, int columnIndex)
		{
			return this.GetSheetEvaluator(sheetIndex).GetEvalForCell(rowIndex, columnIndex);
		}

		// Token: 0x0400039E RID: 926
		private int _firstSheetIndex;

		// Token: 0x0400039F RID: 927
		private int _lastSheetIndex;

		// Token: 0x040003A0 RID: 928
		private SheetRefEvaluator[] _sheetEvaluators;
	}
}
