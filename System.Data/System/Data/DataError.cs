using System;

namespace System.Data
{
	// Token: 0x020000AC RID: 172
	internal sealed class DataError
	{
		// Token: 0x06000924 RID: 2340 RVA: 0x0005D414 File Offset: 0x0005C814
		internal DataError()
		{
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0005D434 File Offset: 0x0005C834
		internal DataError(string rowError)
		{
			this.SetText(rowError);
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0005D45C File Offset: 0x0005C85C
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0005D470 File Offset: 0x0005C870
		internal string Text
		{
			get
			{
				return this.rowError;
			}
			set
			{
				this.SetText(value);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0005D484 File Offset: 0x0005C884
		internal bool HasErrors
		{
			get
			{
				return this.rowError.Length != 0 || this.count != 0;
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0005D4AC File Offset: 0x0005C8AC
		internal void SetColumnError(DataColumn column, string error)
		{
			if (error == null || error.Length == 0)
			{
				this.Clear(column);
				return;
			}
			if (this.errorList == null)
			{
				this.errorList = new DataError.ColumnError[1];
			}
			int num = this.IndexOf(column);
			this.errorList[num].column = column;
			this.errorList[num].error = error;
			column.errors++;
			if (num == this.count)
			{
				this.count++;
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0005D534 File Offset: 0x0005C934
		internal string GetColumnError(DataColumn column)
		{
			for (int i = 0; i < this.count; i++)
			{
				if (this.errorList[i].column == column)
				{
					return this.errorList[i].error;
				}
			}
			return string.Empty;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0005D580 File Offset: 0x0005C980
		internal void Clear(DataColumn column)
		{
			if (this.count == 0)
			{
				return;
			}
			for (int i = 0; i < this.count; i++)
			{
				if (this.errorList[i].column == column)
				{
					Array.Copy(this.errorList, i + 1, this.errorList, i, this.count - i - 1);
					this.count--;
					column.errors--;
				}
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0005D5F8 File Offset: 0x0005C9F8
		internal void Clear()
		{
			for (int i = 0; i < this.count; i++)
			{
				this.errorList[i].column.errors--;
			}
			this.count = 0;
			this.rowError = string.Empty;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0005D648 File Offset: 0x0005CA48
		internal DataColumn[] GetColumnsInError()
		{
			DataColumn[] array = new DataColumn[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.errorList[i].column;
			}
			return array;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0005D688 File Offset: 0x0005CA88
		private void SetText(string errorText)
		{
			if (errorText == null)
			{
				errorText = string.Empty;
			}
			this.rowError = errorText;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0005D6A8 File Offset: 0x0005CAA8
		internal int IndexOf(DataColumn column)
		{
			for (int i = 0; i < this.count; i++)
			{
				if (this.errorList[i].column == column)
				{
					return i;
				}
			}
			if (this.count >= this.errorList.Length)
			{
				int num = Math.Min(this.count * 2, column.Table.Columns.Count);
				DataError.ColumnError[] destinationArray = new DataError.ColumnError[num];
				Array.Copy(this.errorList, 0, destinationArray, 0, this.count);
				this.errorList = destinationArray;
			}
			return this.count;
		}

		// Token: 0x04000327 RID: 807
		private string rowError = string.Empty;

		// Token: 0x04000328 RID: 808
		private int count;

		// Token: 0x04000329 RID: 809
		private DataError.ColumnError[] errorList;

		// Token: 0x0400032A RID: 810
		internal const int initialCapacity = 1;

		// Token: 0x02000346 RID: 838
		internal struct ColumnError
		{
			// Token: 0x04001EA5 RID: 7845
			internal DataColumn column;

			// Token: 0x04001EA6 RID: 7846
			internal string error;
		}
	}
}
