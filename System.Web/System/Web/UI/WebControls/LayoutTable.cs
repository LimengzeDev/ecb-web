using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044E RID: 1102
	[SupportsEventValidation]
	internal sealed class LayoutTable : Table
	{
		// Token: 0x06003536 RID: 13622 RVA: 0x000AC738 File Offset: 0x000AA938
		public LayoutTable(int rows, int columns, Page page)
		{
			if (rows <= 0)
			{
				throw new ArgumentOutOfRangeException("rows");
			}
			if (columns <= 0)
			{
				throw new ArgumentOutOfRangeException("columns");
			}
			if (page != null)
			{
				this.Page = page;
			}
			for (int i = 0; i < rows; i++)
			{
				TableRow tableRow = new TableRow();
				this.Rows.Add(tableRow);
				for (int j = 0; j < columns; j++)
				{
					TableCell cell = new LayoutTableCell();
					tableRow.Cells.Add(cell);
				}
			}
		}

		// Token: 0x17000F76 RID: 3958
		public TableCell this[int row, int column]
		{
			get
			{
				return this.Rows[row].Cells[column];
			}
		}
	}
}
