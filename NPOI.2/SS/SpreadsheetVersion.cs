using System;
using NPOI.SS.Util;

namespace NPOI.SS
{
	// Token: 0x020001CA RID: 458
	public class SpreadsheetVersion
	{
		// Token: 0x0600114D RID: 4429 RVA: 0x0002E231 File Offset: 0x0002C431
		private SpreadsheetVersion(int maxRows, int maxColumns, int maxFunctionArgs, int maxCondFormats, int maxText)
		{
			this._maxRows = maxRows;
			this._maxColumns = maxColumns;
			this._maxFunctionArgs = maxFunctionArgs;
			this._maxCondFormats = maxCondFormats;
			this._maxTextLength = maxText;
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x0002E25E File Offset: 0x0002C45E
		public int MaxRows
		{
			get
			{
				return this._maxRows;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0002E266 File Offset: 0x0002C466
		public int LastRowIndex
		{
			get
			{
				return this._maxRows - 1;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0002E270 File Offset: 0x0002C470
		public int MaxColumns
		{
			get
			{
				return this._maxColumns;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0002E278 File Offset: 0x0002C478
		public int LastColumnIndex
		{
			get
			{
				return this._maxColumns - 1;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x0002E282 File Offset: 0x0002C482
		public int MaxFunctionArgs
		{
			get
			{
				return this._maxFunctionArgs;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0002E28A File Offset: 0x0002C48A
		public int MaxConditionalFormats
		{
			get
			{
				return this._maxCondFormats;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x0002E292 File Offset: 0x0002C492
		public string LastColumnName
		{
			get
			{
				return CellReference.ConvertNumToColString(this.LastColumnIndex);
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0002E29F File Offset: 0x0002C49F
		public int MaxTextLength
		{
			get
			{
				return this._maxTextLength;
			}
		}

		// Token: 0x0400077B RID: 1915
		public static SpreadsheetVersion EXCEL97 = new SpreadsheetVersion(65536, 256, 30, 3, 32767);

		// Token: 0x0400077C RID: 1916
		public static SpreadsheetVersion EXCEL2007 = new SpreadsheetVersion(1048576, 16384, 255, int.MaxValue, int.MaxValue);

		// Token: 0x0400077D RID: 1917
		private int _maxRows;

		// Token: 0x0400077E RID: 1918
		private int _maxColumns;

		// Token: 0x0400077F RID: 1919
		private int _maxFunctionArgs;

		// Token: 0x04000780 RID: 1920
		private int _maxCondFormats;

		// Token: 0x04000781 RID: 1921
		private int _maxTextLength;
	}
}
