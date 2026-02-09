using System;

namespace System.Windows.Forms
{
	// Token: 0x0200017B RID: 379
	public sealed class GridTablesFactory
	{
		// Token: 0x060014F3 RID: 5363 RVA: 0x000027DB File Offset: 0x000009DB
		private GridTablesFactory()
		{
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0004EF06 File Offset: 0x0004D106
		public static DataGridTableStyle[] CreateGridTables(DataGridTableStyle gridTable, object dataSource, string dataMember, BindingContext bindingManager)
		{
			return new DataGridTableStyle[]
			{
				gridTable
			};
		}
	}
}
