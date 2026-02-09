using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000178 RID: 376
	internal sealed class DataGridState : ICloneable
	{
		// Token: 0x0600141B RID: 5147 RVA: 0x0004CB55 File Offset: 0x0004AD55
		public DataGridState()
		{
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0004CB69 File Offset: 0x0004AD69
		public DataGridState(DataGrid dataGrid)
		{
			this.PushState(dataGrid);
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0004CB84 File Offset: 0x0004AD84
		internal AccessibleObject ParentRowAccessibleObject
		{
			get
			{
				if (this.parentRowAccessibleObject == null)
				{
					this.parentRowAccessibleObject = new DataGridState.DataGridStateParentRowAccessibleObject(this);
				}
				return this.parentRowAccessibleObject;
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0004CBA0 File Offset: 0x0004ADA0
		public object Clone()
		{
			return new DataGridState
			{
				DataGridRows = this.DataGridRows,
				DataSource = this.DataSource,
				DataMember = this.DataMember,
				FirstVisibleRow = this.FirstVisibleRow,
				FirstVisibleCol = this.FirstVisibleCol,
				CurrentRow = this.CurrentRow,
				CurrentCol = this.CurrentCol,
				GridColumnStyles = this.GridColumnStyles,
				ListManager = this.ListManager,
				DataGrid = this.DataGrid
			};
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0004CC2C File Offset: 0x0004AE2C
		public void PushState(DataGrid dataGrid)
		{
			this.DataSource = dataGrid.DataSource;
			this.DataMember = dataGrid.DataMember;
			this.DataGrid = dataGrid;
			this.DataGridRows = dataGrid.DataGridRows;
			this.DataGridRowsLength = dataGrid.DataGridRowsLength;
			this.FirstVisibleRow = dataGrid.firstVisibleRow;
			this.FirstVisibleCol = dataGrid.firstVisibleCol;
			this.CurrentRow = dataGrid.currentRow;
			this.GridColumnStyles = new GridColumnStylesCollection(dataGrid.myGridTable);
			this.GridColumnStyles.Clear();
			foreach (object obj in dataGrid.myGridTable.GridColumnStyles)
			{
				DataGridColumnStyle column = (DataGridColumnStyle)obj;
				this.GridColumnStyles.Add(column);
			}
			this.ListManager = dataGrid.ListManager;
			this.ListManager.ItemChanged += this.DataSource_Changed;
			this.ListManager.MetaDataChanged += this.DataSource_MetaDataChanged;
			this.CurrentCol = dataGrid.currentCol;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0004CD50 File Offset: 0x0004AF50
		public void RemoveChangeNotification()
		{
			this.ListManager.ItemChanged -= this.DataSource_Changed;
			this.ListManager.MetaDataChanged -= this.DataSource_MetaDataChanged;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x0004CD80 File Offset: 0x0004AF80
		public void PullState(DataGrid dataGrid, bool createColumn)
		{
			dataGrid.Set_ListManager(this.DataSource, this.DataMember, true, createColumn);
			dataGrid.firstVisibleRow = this.FirstVisibleRow;
			dataGrid.firstVisibleCol = this.FirstVisibleCol;
			dataGrid.currentRow = this.CurrentRow;
			dataGrid.currentCol = this.CurrentCol;
			dataGrid.SetDataGridRows(this.DataGridRows, this.DataGridRowsLength);
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0004CDE3 File Offset: 0x0004AFE3
		private void DataSource_Changed(object sender, ItemChangedEventArgs e)
		{
			if (this.DataGrid != null && this.ListManager.Position == e.Index)
			{
				this.DataGrid.InvalidateParentRows();
				return;
			}
			if (this.DataGrid != null)
			{
				this.DataGrid.ParentRowsDataChanged();
			}
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x0004CE1F File Offset: 0x0004B01F
		private void DataSource_MetaDataChanged(object sender, EventArgs e)
		{
			if (this.DataGrid != null)
			{
				this.DataGrid.ParentRowsDataChanged();
			}
		}

		// Token: 0x040009D0 RID: 2512
		public object DataSource;

		// Token: 0x040009D1 RID: 2513
		public string DataMember;

		// Token: 0x040009D2 RID: 2514
		public CurrencyManager ListManager;

		// Token: 0x040009D3 RID: 2515
		public DataGridRow[] DataGridRows = new DataGridRow[0];

		// Token: 0x040009D4 RID: 2516
		public DataGrid DataGrid;

		// Token: 0x040009D5 RID: 2517
		public int DataGridRowsLength;

		// Token: 0x040009D6 RID: 2518
		public GridColumnStylesCollection GridColumnStyles;

		// Token: 0x040009D7 RID: 2519
		public int FirstVisibleRow;

		// Token: 0x040009D8 RID: 2520
		public int FirstVisibleCol;

		// Token: 0x040009D9 RID: 2521
		public int CurrentRow;

		// Token: 0x040009DA RID: 2522
		public int CurrentCol;

		// Token: 0x040009DB RID: 2523
		public DataGridRow LinkingRow;

		// Token: 0x040009DC RID: 2524
		private AccessibleObject parentRowAccessibleObject;

		// Token: 0x02000598 RID: 1432
		[ComVisible(true)]
		internal class DataGridStateParentRowAccessibleObject : AccessibleObject
		{
			// Token: 0x0600585C RID: 22620 RVA: 0x00173BB8 File Offset: 0x00171DB8
			public DataGridStateParentRowAccessibleObject(DataGridState owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001531 RID: 5425
			// (get) Token: 0x0600585D RID: 22621 RVA: 0x00173BC8 File Offset: 0x00171DC8
			public override Rectangle Bounds
			{
				get
				{
					DataGridParentRows dataGridParentRows = ((DataGridParentRows.DataGridParentRowsAccessibleObject)this.Parent).Owner;
					DataGrid dataGrid = this.owner.LinkingRow.DataGrid;
					Rectangle boundsForDataGridStateAccesibility = dataGridParentRows.GetBoundsForDataGridStateAccesibility(this.owner);
					boundsForDataGridStateAccesibility.Y += dataGrid.ParentRowsBounds.Y;
					return dataGrid.RectangleToScreen(boundsForDataGridStateAccesibility);
				}
			}

			// Token: 0x17001532 RID: 5426
			// (get) Token: 0x0600585E RID: 22622 RVA: 0x00173C27 File Offset: 0x00171E27
			public override string Name
			{
				get
				{
					return SR.GetString("AccDGParentRow");
				}
			}

			// Token: 0x17001533 RID: 5427
			// (get) Token: 0x0600585F RID: 22623 RVA: 0x00173C33 File Offset: 0x00171E33
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.owner.LinkingRow.DataGrid.ParentRowsAccessibleObject;
				}
			}

			// Token: 0x17001534 RID: 5428
			// (get) Token: 0x06005860 RID: 22624 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ListItem;
				}
			}

			// Token: 0x17001535 RID: 5429
			// (get) Token: 0x06005861 RID: 22625 RVA: 0x00173C4C File Offset: 0x00171E4C
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					CurrencyManager currencyManager = (CurrencyManager)this.owner.LinkingRow.DataGrid.BindingContext[this.owner.DataSource, this.owner.DataMember];
					stringBuilder.Append(this.owner.ListManager.GetListName());
					stringBuilder.Append(": ");
					bool flag = false;
					foreach (object obj in this.owner.GridColumnStyles)
					{
						DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)obj;
						if (flag)
						{
							stringBuilder.Append(", ");
						}
						string headerText = dataGridColumnStyle.HeaderText;
						string value = dataGridColumnStyle.PropertyDescriptor.Converter.ConvertToString(dataGridColumnStyle.PropertyDescriptor.GetValue(currencyManager.Current));
						stringBuilder.Append(headerText);
						stringBuilder.Append(": ");
						stringBuilder.Append(value);
						flag = true;
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x06005862 RID: 22626 RVA: 0x00173D6C File Offset: 0x00171F6C
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navdir)
			{
				DataGridParentRows.DataGridParentRowsAccessibleObject dataGridParentRowsAccessibleObject = (DataGridParentRows.DataGridParentRowsAccessibleObject)this.Parent;
				switch (navdir)
				{
				case AccessibleNavigation.Up:
				case AccessibleNavigation.Left:
				case AccessibleNavigation.Previous:
					return dataGridParentRowsAccessibleObject.GetPrev(this);
				case AccessibleNavigation.Down:
				case AccessibleNavigation.Right:
				case AccessibleNavigation.Next:
					return dataGridParentRowsAccessibleObject.GetNext(this);
				default:
					return null;
				}
			}

			// Token: 0x040038AC RID: 14508
			private DataGridState owner;
		}
	}
}
