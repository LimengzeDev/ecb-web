using System;
using NPOI.SS.Util;

namespace NPOI.SS
{
	// Token: 0x02000515 RID: 1301
	public class SpreadsheetVersion
	{
		// Token: 0x06002CCD RID: 11469 RVA: 0x0008F93D File Offset: 0x0008DB3D
		private SpreadsheetVersion(string defaultExtension, int maxRows, int maxColumns, int maxFunctionArgs, int maxCondFormats, int maxCellStyles, int maxText)
		{
			this._defaultExtension = defaultExtension;
			this._maxRows = maxRows;
			this._maxColumns = maxColumns;
			this._maxFunctionArgs = maxFunctionArgs;
			this._maxCondFormats = maxCondFormats;
			this._maxCellStyles = maxCellStyles;
			this._maxTextLength = maxText;
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x0008F97A File Offset: 0x0008DB7A
		public string DefaultExtension
		{
			get
			{
				return this._defaultExtension;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06002CCF RID: 11471 RVA: 0x0008F982 File Offset: 0x0008DB82
		public int MaxRows
		{
			get
			{
				return this._maxRows;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002CD0 RID: 11472 RVA: 0x0008F98A File Offset: 0x0008DB8A
		public int LastRowIndex
		{
			get
			{
				return this._maxRows - 1;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002CD1 RID: 11473 RVA: 0x0008F994 File Offset: 0x0008DB94
		public int MaxColumns
		{
			get
			{
				return this._maxColumns;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06002CD2 RID: 11474 RVA: 0x0008F99C File Offset: 0x0008DB9C
		public int LastColumnIndex
		{
			get
			{
				return this._maxColumns - 1;
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002CD3 RID: 11475 RVA: 0x0008F9A6 File Offset: 0x0008DBA6
		public int MaxFunctionArgs
		{
			get
			{
				return this._maxFunctionArgs;
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002CD4 RID: 11476 RVA: 0x0008F9AE File Offset: 0x0008DBAE
		public int MaxConditionalFormats
		{
			get
			{
				return this._maxCondFormats;
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x0008F9B6 File Offset: 0x0008DBB6
		public string LastColumnName
		{
			get
			{
				return CellReference.ConvertNumToColString(this.LastColumnIndex);
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x0008F9C3 File Offset: 0x0008DBC3
		public int MaxCellStyles
		{
			get
			{
				return this._maxCellStyles;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06002CD7 RID: 11479 RVA: 0x0008F9CB File Offset: 0x0008DBCB
		public int MaxTextLength
		{
			get
			{
				return this._maxTextLength;
			}
		}

		// Token: 0x040014E5 RID: 5349
		public static SpreadsheetVersion EXCEL97 = new SpreadsheetVersion("xls", 65536, 256, 30, 3, 4000, 32767);

		// Token: 0x040014E6 RID: 5350
		public static SpreadsheetVersion EXCEL2007 = new SpreadsheetVersion("xlsx", 1048576, 16384, 255, int.MaxValue, 64000, 32767);

		// Token: 0x040014E7 RID: 5351
		private string _defaultExtension;

		// Token: 0x040014E8 RID: 5352
		private int _maxRows;

		// Token: 0x040014E9 RID: 5353
		private int _maxColumns;

		// Token: 0x040014EA RID: 5354
		private int _maxFunctionArgs;

		// Token: 0x040014EB RID: 5355
		private int _maxCondFormats;

		// Token: 0x040014EC RID: 5356
		private int _maxCellStyles;

		// Token: 0x040014ED RID: 5357
		private int _maxTextLength;
	}
}
