using System;
using System.Globalization;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200051A RID: 1306
	public class CellValue
	{
		// Token: 0x06002CE8 RID: 11496 RVA: 0x0008FD2D File Offset: 0x0008DF2D
		private CellValue(CellType cellType, double numberValue, bool boolValue, string textValue, int errorCode)
		{
			this._cellType = cellType;
			this._numberValue = numberValue;
			this._boolValue = boolValue;
			this._textValue = textValue;
			this._errorCode = errorCode;
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x0008FD5A File Offset: 0x0008DF5A
		public CellValue(double numberValue) : this(CellType.Numeric, numberValue, false, null, 0)
		{
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x0008FD67 File Offset: 0x0008DF67
		public static CellValue ValueOf(bool boolValue)
		{
			if (!boolValue)
			{
				return CellValue.FALSE;
			}
			return CellValue.TRUE;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x0008FD77 File Offset: 0x0008DF77
		public CellValue(string stringValue) : this(CellType.String, 0.0, false, stringValue, 0)
		{
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x0008FD8C File Offset: 0x0008DF8C
		public static CellValue GetError(int errorCode)
		{
			return new CellValue(CellType.Error, 0.0, false, null, errorCode);
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x0008FDA0 File Offset: 0x0008DFA0
		public bool BooleanValue
		{
			get
			{
				return this._boolValue;
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x0008FDA8 File Offset: 0x0008DFA8
		public double NumberValue
		{
			get
			{
				return this._numberValue;
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06002CEF RID: 11503 RVA: 0x0008FDB0 File Offset: 0x0008DFB0
		public string StringValue
		{
			get
			{
				return this._textValue;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x0008FDB8 File Offset: 0x0008DFB8
		public CellType CellType
		{
			get
			{
				return this._cellType;
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002CF1 RID: 11505 RVA: 0x0008FDC0 File Offset: 0x0008DFC0
		public sbyte ErrorValue
		{
			get
			{
				return (sbyte)this._errorCode;
			}
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x0008FDCC File Offset: 0x0008DFCC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x0008FE1C File Offset: 0x0008E01C
		public string FormatAsString()
		{
			switch (this._cellType)
			{
			case CellType.Numeric:
				return this._numberValue.ToString(CultureInfo.InvariantCulture);
			case CellType.String:
				return '"' + this._textValue + '"';
			case CellType.Boolean:
				if (!this._boolValue)
				{
					return "FALSE";
				}
				return "TRUE";
			case CellType.Error:
				return ErrorEval.GetText(this._errorCode);
			}
			return "<error unexpected cell type " + this._cellType + ">";
		}

		// Token: 0x04001507 RID: 5383
		public static readonly CellValue TRUE = new CellValue(CellType.Boolean, 0.0, true, null, 0);

		// Token: 0x04001508 RID: 5384
		public static readonly CellValue FALSE = new CellValue(CellType.Boolean, 0.0, false, null, 0);

		// Token: 0x04001509 RID: 5385
		private CellType _cellType;

		// Token: 0x0400150A RID: 5386
		private double _numberValue;

		// Token: 0x0400150B RID: 5387
		private bool _boolValue;

		// Token: 0x0400150C RID: 5388
		private string _textValue;

		// Token: 0x0400150D RID: 5389
		private int _errorCode;
	}
}
