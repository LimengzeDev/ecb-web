using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000DD RID: 221
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class DataViewSetting
	{
		// Token: 0x06000EEB RID: 3819 RVA: 0x00079E44 File Offset: 0x00079244
		internal DataViewSetting()
		{
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00079E78 File Offset: 0x00079278
		internal DataViewSetting(string sort, string rowFilter, DataViewRowState rowStateFilter)
		{
			this.sort = sort;
			this.rowFilter = rowFilter;
			this.rowStateFilter = rowStateFilter;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00079EC0 File Offset: 0x000792C0
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00079ED4 File Offset: 0x000792D4
		public bool ApplyDefaultSort
		{
			get
			{
				return this.applyDefaultSort;
			}
			set
			{
				if (this.applyDefaultSort != value)
				{
					this.applyDefaultSort = value;
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x00079EF4 File Offset: 0x000792F4
		[Browsable(false)]
		public DataViewManager DataViewManager
		{
			get
			{
				return this.dataViewManager;
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00079F08 File Offset: 0x00079308
		internal void SetDataViewManager(DataViewManager dataViewManager)
		{
			if (this.dataViewManager != dataViewManager)
			{
				DataViewManager dataViewManager2 = this.dataViewManager;
				this.dataViewManager = dataViewManager;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00079F2C File Offset: 0x0007932C
		[Browsable(false)]
		public DataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00079F40 File Offset: 0x00079340
		internal void SetDataTable(DataTable table)
		{
			if (this.table != table)
			{
				DataTable dataTable = this.table;
				this.table = table;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00079F64 File Offset: 0x00079364
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x00079F78 File Offset: 0x00079378
		public string RowFilter
		{
			get
			{
				return this.rowFilter;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.rowFilter != value)
				{
					this.rowFilter = value;
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00079FA4 File Offset: 0x000793A4
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x00079FB8 File Offset: 0x000793B8
		public DataViewRowState RowStateFilter
		{
			get
			{
				return this.rowStateFilter;
			}
			set
			{
				if (this.rowStateFilter != value)
				{
					this.rowStateFilter = value;
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00079FD8 File Offset: 0x000793D8
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x00079FEC File Offset: 0x000793EC
		public string Sort
		{
			get
			{
				return this.sort;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.sort != value)
				{
					this.sort = value;
				}
			}
		}

		// Token: 0x0400044D RID: 1101
		private DataViewManager dataViewManager;

		// Token: 0x0400044E RID: 1102
		private DataTable table;

		// Token: 0x0400044F RID: 1103
		private string sort = "";

		// Token: 0x04000450 RID: 1104
		private string rowFilter = "";

		// Token: 0x04000451 RID: 1105
		private DataViewRowState rowStateFilter = DataViewRowState.CurrentRows;

		// Token: 0x04000452 RID: 1106
		private bool applyDefaultSort;
	}
}
