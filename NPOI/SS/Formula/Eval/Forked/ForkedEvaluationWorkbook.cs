using System;
using System.Collections.Generic;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Eval.Forked
{
	// Token: 0x020002E8 RID: 744
	internal class ForkedEvaluationWorkbook : IEvaluationWorkbook
	{
		// Token: 0x06001C84 RID: 7300 RVA: 0x00063E89 File Offset: 0x00062089
		public ForkedEvaluationWorkbook(IEvaluationWorkbook master)
		{
			this._masterBook = master;
			this._sharedSheetsByName = new Dictionary<string, ForkedEvaluationSheet>();
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00063EA4 File Offset: 0x000620A4
		public ForkedEvaluationCell GetOrCreateUpdatableCell(string sheetName, int rowIndex, int columnIndex)
		{
			ForkedEvaluationSheet sharedSheet = this.GetSharedSheet(sheetName);
			return sharedSheet.GetOrCreateUpdatableCell(rowIndex, columnIndex);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00063EC4 File Offset: 0x000620C4
		public IEvaluationCell GetEvaluationCell(string sheetName, int rowIndex, int columnIndex)
		{
			ForkedEvaluationSheet sharedSheet = this.GetSharedSheet(sheetName);
			return sharedSheet.GetCell(rowIndex, columnIndex);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00063EE4 File Offset: 0x000620E4
		private ForkedEvaluationSheet GetSharedSheet(string sheetName)
		{
			ForkedEvaluationSheet forkedEvaluationSheet = null;
			if (this._sharedSheetsByName.ContainsKey(sheetName))
			{
				forkedEvaluationSheet = this._sharedSheetsByName[sheetName];
			}
			if (forkedEvaluationSheet == null)
			{
				forkedEvaluationSheet = new ForkedEvaluationSheet(this._masterBook.GetSheet(this._masterBook.GetSheetIndex(sheetName)));
				if (this._sharedSheetsByName.ContainsKey(sheetName))
				{
					this._sharedSheetsByName[sheetName] = forkedEvaluationSheet;
				}
				else
				{
					this._sharedSheetsByName.Add(sheetName, forkedEvaluationSheet);
				}
			}
			return forkedEvaluationSheet;
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00063F5C File Offset: 0x0006215C
		public void CopyUpdatedCells(IWorkbook workbook)
		{
			string[] array = new string[this._sharedSheetsByName.Count];
			this._sharedSheetsByName.Keys.CopyTo(array, 0);
			ForkedEvaluationWorkbook.OrderedSheet[] array2 = new ForkedEvaluationWorkbook.OrderedSheet[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string sheetName = array[i];
				array2[i] = new ForkedEvaluationWorkbook.OrderedSheet(sheetName, this._masterBook.GetSheetIndex(sheetName));
			}
			for (int j = 0; j < array2.Length; j++)
			{
				string sheetName2 = array2[j].GetSheetName();
				ForkedEvaluationSheet forkedEvaluationSheet = this._sharedSheetsByName[sheetName2];
				forkedEvaluationSheet.CopyUpdatedCells(workbook.GetSheet(sheetName2));
			}
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00063FF7 File Offset: 0x000621F7
		public int ConvertFromExternSheetIndex(int externSheetIndex)
		{
			return this._masterBook.ConvertFromExternSheetIndex(externSheetIndex);
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x00064005 File Offset: 0x00062205
		public ExternalSheet GetExternalSheet(int externSheetIndex)
		{
			return this._masterBook.GetExternalSheet(externSheetIndex);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00064013 File Offset: 0x00062213
		public ExternalSheet GetExternalSheet(string firstSheetName, string lastSheetName, int externalWorkbookNumber)
		{
			return this._masterBook.GetExternalSheet(firstSheetName, lastSheetName, externalWorkbookNumber);
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00064023 File Offset: 0x00062223
		public Ptg[] GetFormulaTokens(IEvaluationCell cell)
		{
			if (cell is ForkedEvaluationCell)
			{
				throw new Exception("Updated formulas not supported yet");
			}
			return this._masterBook.GetFormulaTokens(cell);
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00064044 File Offset: 0x00062244
		public IEvaluationName GetName(NamePtg namePtg)
		{
			return this._masterBook.GetName(namePtg);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x00064052 File Offset: 0x00062252
		public IEvaluationName GetName(string name, int sheetIndex)
		{
			return this._masterBook.GetName(name, sheetIndex);
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00064061 File Offset: 0x00062261
		public IEvaluationSheet GetSheet(int sheetIndex)
		{
			return this.GetSharedSheet(this.GetSheetName(sheetIndex));
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x00064070 File Offset: 0x00062270
		public ExternalName GetExternalName(int externSheetIndex, int externNameIndex)
		{
			return this._masterBook.GetExternalName(externSheetIndex, externNameIndex);
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0006407F File Offset: 0x0006227F
		public ExternalName GetExternalName(string nameName, string sheetName, int externalWorkbookNumber)
		{
			return this._masterBook.GetExternalName(nameName, sheetName, externalWorkbookNumber);
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00064090 File Offset: 0x00062290
		public int GetSheetIndex(IEvaluationSheet sheet)
		{
			if (sheet is ForkedEvaluationSheet)
			{
				ForkedEvaluationSheet forkedEvaluationSheet = (ForkedEvaluationSheet)sheet;
				return forkedEvaluationSheet.GetSheetIndex(this._masterBook);
			}
			return this._masterBook.GetSheetIndex(sheet);
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000640C5 File Offset: 0x000622C5
		public int GetSheetIndex(string sheetName)
		{
			return this._masterBook.GetSheetIndex(sheetName);
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000640D3 File Offset: 0x000622D3
		public string GetSheetName(int sheetIndex)
		{
			return this._masterBook.GetSheetName(sheetIndex);
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x000640E1 File Offset: 0x000622E1
		public string ResolveNameXText(NameXPtg ptg)
		{
			return this._masterBook.ResolveNameXText(ptg);
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x000640EF File Offset: 0x000622EF
		public UDFFinder GetUDFFinder()
		{
			return this._masterBook.GetUDFFinder();
		}

		// Token: 0x0400104B RID: 4171
		private IEvaluationWorkbook _masterBook;

		// Token: 0x0400104C RID: 4172
		private Dictionary<string, ForkedEvaluationSheet> _sharedSheetsByName;

		// Token: 0x020002E9 RID: 745
		private class OrderedSheet : IComparable<ForkedEvaluationWorkbook.OrderedSheet>
		{
			// Token: 0x06001C97 RID: 7319 RVA: 0x000640FC File Offset: 0x000622FC
			public OrderedSheet(string sheetName, int index)
			{
				this._sheetName = sheetName;
				this._index = index;
			}

			// Token: 0x06001C98 RID: 7320 RVA: 0x00064112 File Offset: 0x00062312
			public string GetSheetName()
			{
				return this._sheetName;
			}

			// Token: 0x06001C99 RID: 7321 RVA: 0x0006411A File Offset: 0x0006231A
			public int CompareTo(ForkedEvaluationWorkbook.OrderedSheet o)
			{
				return this._index - o._index;
			}

			// Token: 0x0400104D RID: 4173
			private string _sheetName;

			// Token: 0x0400104E RID: 4174
			private int _index;
		}
	}
}
