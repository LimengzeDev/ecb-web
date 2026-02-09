using System;
using System.Collections;
using System.Text;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200023A RID: 570
	internal class EvaluationCycleDetector
	{
		// Token: 0x060014DB RID: 5339 RVA: 0x000384CB File Offset: 0x000366CB
		public EvaluationCycleDetector()
		{
			this._evaluationFrames = new ArrayList();
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x000384E0 File Offset: 0x000366E0
		public bool StartEvaluate(HSSFWorkbook workbook, HSSFSheet sheet, int srcRowNum, int srcColNum)
		{
			EvaluationCycleDetector.CellEvaluationFrame value = new EvaluationCycleDetector.CellEvaluationFrame(workbook, sheet, srcRowNum, srcColNum);
			if (this._evaluationFrames.Contains(value))
			{
				return false;
			}
			this._evaluationFrames.Add(value);
			return true;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x00038518 File Offset: 0x00036718
		public void EndEvaluate(HSSFWorkbook workbook, HSSFSheet sheet, int srcRowNum, int srcColNum)
		{
			int num = this._evaluationFrames.Count;
			if (num < 1)
			{
				throw new InvalidOperationException("Call to endEvaluate without matching call to startEvaluate");
			}
			num--;
			EvaluationCycleDetector.CellEvaluationFrame cellEvaluationFrame = (EvaluationCycleDetector.CellEvaluationFrame)this._evaluationFrames[num];
			EvaluationCycleDetector.CellEvaluationFrame cellEvaluationFrame2 = new EvaluationCycleDetector.CellEvaluationFrame(workbook, sheet, srcRowNum, srcColNum);
			if (!cellEvaluationFrame2.Equals(cellEvaluationFrame))
			{
				throw new Exception(string.Concat(new string[]
				{
					"Wrong cell specified. Corresponding startEvaluate() call was for cell {",
					cellEvaluationFrame.FormatAsString(),
					"} this endEvaluate() call Is for cell {",
					cellEvaluationFrame2.FormatAsString(),
					"}"
				}));
			}
			this._evaluationFrames.Remove(num);
		}

		// Token: 0x0400093B RID: 2363
		private IList _evaluationFrames;

		// Token: 0x0200023B RID: 571
		private class CellEvaluationFrame
		{
			// Token: 0x060014DE RID: 5342 RVA: 0x000385B8 File Offset: 0x000367B8
			public CellEvaluationFrame(HSSFWorkbook workbook, HSSFSheet sheet, int srcRowNum, int srcColNum)
			{
				if (workbook == null)
				{
					throw new ArgumentException("workbook must not be null");
				}
				if (sheet == null)
				{
					throw new ArgumentException("sheet must not be null");
				}
				this._workbook = workbook;
				this._sheet = sheet;
				this._srcRowNum = srcRowNum;
				this._srcColNum = srcColNum;
			}

			// Token: 0x060014DF RID: 5343 RVA: 0x00038604 File Offset: 0x00036804
			public override bool Equals(object obj)
			{
				EvaluationCycleDetector.CellEvaluationFrame cellEvaluationFrame = (EvaluationCycleDetector.CellEvaluationFrame)obj;
				return this._workbook == cellEvaluationFrame._workbook && this._sheet == cellEvaluationFrame._sheet && this._srcRowNum == cellEvaluationFrame._srcRowNum && this._srcColNum == cellEvaluationFrame._srcColNum;
			}

			// Token: 0x060014E0 RID: 5344 RVA: 0x0003865C File Offset: 0x0003685C
			public string FormatAsString()
			{
				return string.Concat(new object[]
				{
					"R=",
					this._srcRowNum,
					" C=",
					this._srcColNum,
					" ShIx=",
					this._workbook.GetSheetIndex(this._sheet)
				});
			}

			// Token: 0x060014E1 RID: 5345 RVA: 0x000386C4 File Offset: 0x000368C4
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this.FormatAsString());
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x0400093C RID: 2364
			private HSSFWorkbook _workbook;

			// Token: 0x0400093D RID: 2365
			private HSSFSheet _sheet;

			// Token: 0x0400093E RID: 2366
			private int _srcRowNum;

			// Token: 0x0400093F RID: 2367
			private int _srcColNum;
		}
	}
}
