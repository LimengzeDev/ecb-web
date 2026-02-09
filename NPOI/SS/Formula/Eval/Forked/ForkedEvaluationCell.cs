using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Eval.Forked
{
	// Token: 0x020002E3 RID: 739
	internal class ForkedEvaluationCell : IEvaluationCell
	{
		// Token: 0x06001C5C RID: 7260 RVA: 0x000639FE File Offset: 0x00061BFE
		public ForkedEvaluationCell(ForkedEvaluationSheet sheet, IEvaluationCell masterCell)
		{
			this._sheet = sheet;
			this._masterCell = masterCell;
			this.SetValue(BlankEval.instance);
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001C5D RID: 7261 RVA: 0x00063A1F File Offset: 0x00061C1F
		public object IdentityKey
		{
			get
			{
				return this._masterCell.IdentityKey;
			}
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00063A2C File Offset: 0x00061C2C
		public void SetValue(ValueEval value)
		{
			Type type = value.GetType();
			if (type == typeof(NumberEval))
			{
				this._cellType = CellType.Numeric;
				this._numberValue = ((NumberEval)value).NumberValue;
				return;
			}
			if (type == typeof(StringEval))
			{
				this._cellType = CellType.String;
				this._stringValue = ((StringEval)value).StringValue;
				return;
			}
			if (type == typeof(BoolEval))
			{
				this._cellType = CellType.Boolean;
				this._boolValue = ((BoolEval)value).BooleanValue;
				return;
			}
			if (type == typeof(ErrorEval))
			{
				this._cellType = CellType.Error;
				this._errorValue = ((ErrorEval)value).ErrorCode;
				return;
			}
			if (type == typeof(BlankEval))
			{
				this._cellType = CellType.Blank;
				return;
			}
			throw new ArgumentException("Unexpected value class (" + type.Name + ")");
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x00063B20 File Offset: 0x00061D20
		public void CopyValue(ICell destCell)
		{
			switch (this._cellType)
			{
			case CellType.Numeric:
				destCell.SetCellValue(this._numberValue);
				return;
			case CellType.String:
				destCell.SetCellValue(this._stringValue);
				return;
			case CellType.Blank:
				destCell.SetCellType(CellType.Blank);
				return;
			case CellType.Boolean:
				destCell.SetCellValue(this._boolValue);
				return;
			case CellType.Error:
				destCell.SetCellErrorValue((byte)this._errorValue);
				return;
			}
			throw new InvalidOperationException("Unexpected data type (" + this._cellType + ")");
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00063BB0 File Offset: 0x00061DB0
		private void CheckCellType(CellType expectedCellType)
		{
			if (this._cellType != expectedCellType)
			{
				throw new Exception("Wrong data type (" + this._cellType + ")");
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x00063BDB File Offset: 0x00061DDB
		public CellType CellType
		{
			get
			{
				return this._cellType;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00063BE3 File Offset: 0x00061DE3
		public bool BooleanCellValue
		{
			get
			{
				this.CheckCellType(CellType.Boolean);
				return this._boolValue;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x00063BF2 File Offset: 0x00061DF2
		public int ErrorCellValue
		{
			get
			{
				this.CheckCellType(CellType.Error);
				return this._errorValue;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00063C01 File Offset: 0x00061E01
		public double NumericCellValue
		{
			get
			{
				this.CheckCellType(CellType.Numeric);
				return this._numberValue;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x00063C10 File Offset: 0x00061E10
		public string StringCellValue
		{
			get
			{
				this.CheckCellType(CellType.String);
				return this._stringValue;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001C66 RID: 7270 RVA: 0x00063C1F File Offset: 0x00061E1F
		public IEvaluationSheet Sheet
		{
			get
			{
				return this._sheet;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001C67 RID: 7271 RVA: 0x00063C27 File Offset: 0x00061E27
		public int RowIndex
		{
			get
			{
				return this._masterCell.RowIndex;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x00063C34 File Offset: 0x00061E34
		public int ColumnIndex
		{
			get
			{
				return this._masterCell.ColumnIndex;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x00063C41 File Offset: 0x00061E41
		public CellType CachedFormulaResultType
		{
			get
			{
				return this._masterCell.CachedFormulaResultType;
			}
		}

		// Token: 0x04001040 RID: 4160
		private IEvaluationSheet _sheet;

		// Token: 0x04001041 RID: 4161
		private IEvaluationCell _masterCell;

		// Token: 0x04001042 RID: 4162
		private bool _boolValue;

		// Token: 0x04001043 RID: 4163
		private CellType _cellType;

		// Token: 0x04001044 RID: 4164
		private int _errorValue;

		// Token: 0x04001045 RID: 4165
		private double _numberValue;

		// Token: 0x04001046 RID: 4166
		private string _stringValue;
	}
}
