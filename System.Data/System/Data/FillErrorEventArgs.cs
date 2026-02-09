using System;

namespace System.Data
{
	// Token: 0x020000E2 RID: 226
	public class FillErrorEventArgs : EventArgs
	{
		// Token: 0x06000F18 RID: 3864 RVA: 0x0007A4B4 File Offset: 0x000798B4
		public FillErrorEventArgs(DataTable dataTable, object[] values)
		{
			this.dataTable = dataTable;
			this.values = values;
			if (this.values == null)
			{
				this.values = new object[0];
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0007A4EC File Offset: 0x000798EC
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x0007A500 File Offset: 0x00079900
		public bool Continue
		{
			get
			{
				return this.continueFlag;
			}
			set
			{
				this.continueFlag = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0007A514 File Offset: 0x00079914
		public DataTable DataTable
		{
			get
			{
				return this.dataTable;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0007A528 File Offset: 0x00079928
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x0007A53C File Offset: 0x0007993C
		public Exception Errors
		{
			get
			{
				return this.errors;
			}
			set
			{
				this.errors = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0007A550 File Offset: 0x00079950
		public object[] Values
		{
			get
			{
				object[] array = new object[this.values.Length];
				for (int i = 0; i < this.values.Length; i++)
				{
					array[i] = this.values[i];
				}
				return array;
			}
		}

		// Token: 0x04000474 RID: 1140
		private bool continueFlag;

		// Token: 0x04000475 RID: 1141
		private DataTable dataTable;

		// Token: 0x04000476 RID: 1142
		private Exception errors;

		// Token: 0x04000477 RID: 1143
		private object[] values;
	}
}
