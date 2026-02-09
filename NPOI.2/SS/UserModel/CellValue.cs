using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000346 RID: 838
	public class CellValue
	{
		// Token: 0x06001F8B RID: 8075 RVA: 0x0005B718 File Offset: 0x00059918
		private CellValue(CellType cellType, double numberValue, bool boolValue, string textValue, int errorCode)
		{
			this._cellType = cellType;
			this._numberValue = numberValue;
			this._boolValue = boolValue;
			this._textValue = textValue;
			this._errorCode = errorCode;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0005B745 File Offset: 0x00059945
		public CellValue(double numberValue) : this(CellType.NUMERIC, numberValue, false, null, 0)
		{
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0005B752 File Offset: 0x00059952
		public static CellValue ValueOf(bool boolValue)
		{
			if (!boolValue)
			{
				return CellValue.FALSE;
			}
			return CellValue.TRUE;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0005B762 File Offset: 0x00059962
		public CellValue(string stringValue) : this(CellType.STRING, 0.0, false, stringValue, 0)
		{
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0005B777 File Offset: 0x00059977
		public static CellValue GetError(int errorCode)
		{
			return new CellValue(CellType.ERROR, 0.0, false, null, errorCode);
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001F90 RID: 8080 RVA: 0x0005B78B File Offset: 0x0005998B
		public bool BooleanValue
		{
			get
			{
				return this._boolValue;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001F91 RID: 8081 RVA: 0x0005B793 File Offset: 0x00059993
		public double NumberValue
		{
			get
			{
				return this._numberValue;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001F92 RID: 8082 RVA: 0x0005B79B File Offset: 0x0005999B
		public string StringValue
		{
			get
			{
				return this._textValue;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001F93 RID: 8083 RVA: 0x0005B7A3 File Offset: 0x000599A3
		public CellType CellType
		{
			get
			{
				return this._cellType;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x0005B7AB File Offset: 0x000599AB
		public byte ErrorValue
		{
			get
			{
				return (byte)this._errorCode;
			}
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x0005B7B4 File Offset: 0x000599B4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x0005B804 File Offset: 0x00059A04
		public string FormatAsString()
		{
			switch (this._cellType)
			{
			case CellType.NUMERIC:
				return this._numberValue.ToString();
			case CellType.STRING:
				return '"' + this._textValue + '"';
			case CellType.BOOLEAN:
				if (!this._boolValue)
				{
					return "FALSE";
				}
				return "TRUE";
			case CellType.ERROR:
				return ErrorEval.GetText(this._errorCode);
			}
			return "<error unexpected cell type " + this._cellType + ">";
		}

		// Token: 0x04000F29 RID: 3881
		public static CellValue TRUE = new CellValue(CellType.BOOLEAN, 0.0, true, null, 0);

		// Token: 0x04000F2A RID: 3882
		public static CellValue FALSE = new CellValue(CellType.BOOLEAN, 0.0, false, null, 0);

		// Token: 0x04000F2B RID: 3883
		private CellType _cellType;

		// Token: 0x04000F2C RID: 3884
		private double _numberValue;

		// Token: 0x04000F2D RID: 3885
		private bool _boolValue;

		// Token: 0x04000F2E RID: 3886
		private string _textValue;

		// Token: 0x04000F2F RID: 3887
		private int _errorCode;
	}
}
