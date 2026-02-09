using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200027D RID: 637
	public sealed class DataSourceSelectArguments
	{
		// Token: 0x06001E1F RID: 7711 RVA: 0x000611DF File Offset: 0x0005F3DF
		public DataSourceSelectArguments() : this(string.Empty, 0, 0)
		{
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x000611EE File Offset: 0x0005F3EE
		public DataSourceSelectArguments(string sortExpression) : this(sortExpression, 0, 0)
		{
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x000611F9 File Offset: 0x0005F3F9
		public DataSourceSelectArguments(int startRowIndex, int maximumRows) : this(string.Empty, startRowIndex, maximumRows)
		{
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x00061208 File Offset: 0x0005F408
		public DataSourceSelectArguments(string sortExpression, int startRowIndex, int maximumRows)
		{
			this.SortExpression = sortExpression;
			this.StartRowIndex = startRowIndex;
			this.MaximumRows = maximumRows;
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x0006122C File Offset: 0x0005F42C
		public static DataSourceSelectArguments Empty
		{
			get
			{
				return new DataSourceSelectArguments();
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x00061233 File Offset: 0x0005F433
		// (set) Token: 0x06001E25 RID: 7717 RVA: 0x0006123B File Offset: 0x0005F43B
		public int MaximumRows
		{
			get
			{
				return this._maximumRows;
			}
			set
			{
				if (value == 0)
				{
					if (this._startRowIndex == 0)
					{
						this._requestedCapabilities &= ~DataSourceCapabilities.Page;
					}
				}
				else
				{
					this._requestedCapabilities |= DataSourceCapabilities.Page;
				}
				this._maximumRows = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x0006126E File Offset: 0x0005F46E
		// (set) Token: 0x06001E27 RID: 7719 RVA: 0x00061276 File Offset: 0x0005F476
		public bool RetrieveTotalRowCount
		{
			get
			{
				return this._retrieveTotalRowCount;
			}
			set
			{
				if (value)
				{
					this._requestedCapabilities |= DataSourceCapabilities.RetrieveTotalRowCount;
				}
				else
				{
					this._requestedCapabilities &= ~DataSourceCapabilities.RetrieveTotalRowCount;
				}
				this._retrieveTotalRowCount = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x000612A1 File Offset: 0x0005F4A1
		// (set) Token: 0x06001E29 RID: 7721 RVA: 0x000612BC File Offset: 0x0005F4BC
		public string SortExpression
		{
			get
			{
				if (this._sortExpression == null)
				{
					this._sortExpression = string.Empty;
				}
				return this._sortExpression;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._requestedCapabilities &= ~DataSourceCapabilities.Sort;
				}
				else
				{
					this._requestedCapabilities |= DataSourceCapabilities.Sort;
				}
				this._sortExpression = value;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x000612EC File Offset: 0x0005F4EC
		// (set) Token: 0x06001E2B RID: 7723 RVA: 0x000612F4 File Offset: 0x0005F4F4
		public int StartRowIndex
		{
			get
			{
				return this._startRowIndex;
			}
			set
			{
				if (value == 0)
				{
					if (this._maximumRows == 0)
					{
						this._requestedCapabilities &= ~DataSourceCapabilities.Page;
					}
				}
				else
				{
					this._requestedCapabilities |= DataSourceCapabilities.Page;
				}
				this._startRowIndex = value;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x00061327 File Offset: 0x0005F527
		// (set) Token: 0x06001E2D RID: 7725 RVA: 0x0006132F File Offset: 0x0005F52F
		public int TotalRowCount
		{
			get
			{
				return this._totalRowCount;
			}
			set
			{
				this._totalRowCount = value;
			}
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x00061338 File Offset: 0x0005F538
		public void AddSupportedCapabilities(DataSourceCapabilities capabilities)
		{
			this._supportedCapabilities |= capabilities;
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x00061348 File Offset: 0x0005F548
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._maximumRows.GetHashCode(), this._retrieveTotalRowCount.GetHashCode(), this._sortExpression.GetHashCode(), this._startRowIndex.GetHashCode(), this._totalRowCount.GetHashCode());
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x00061388 File Offset: 0x0005F588
		public override bool Equals(object obj)
		{
			DataSourceSelectArguments dataSourceSelectArguments = obj as DataSourceSelectArguments;
			return dataSourceSelectArguments != null && (dataSourceSelectArguments.MaximumRows == this._maximumRows && dataSourceSelectArguments.RetrieveTotalRowCount == this._retrieveTotalRowCount && dataSourceSelectArguments.SortExpression == this._sortExpression && dataSourceSelectArguments.StartRowIndex == this._startRowIndex) && dataSourceSelectArguments.TotalRowCount == this._totalRowCount;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000613F0 File Offset: 0x0005F5F0
		public void RaiseUnsupportedCapabilitiesError(DataSourceView view)
		{
			DataSourceCapabilities dataSourceCapabilities = this._requestedCapabilities & ~this._supportedCapabilities;
			if ((dataSourceCapabilities & DataSourceCapabilities.Sort) != DataSourceCapabilities.None)
			{
				view.RaiseUnsupportedCapabilityError(DataSourceCapabilities.Sort);
			}
			if ((dataSourceCapabilities & DataSourceCapabilities.Page) != DataSourceCapabilities.None)
			{
				view.RaiseUnsupportedCapabilityError(DataSourceCapabilities.Page);
			}
			if ((dataSourceCapabilities & DataSourceCapabilities.RetrieveTotalRowCount) != DataSourceCapabilities.None)
			{
				view.RaiseUnsupportedCapabilityError(DataSourceCapabilities.RetrieveTotalRowCount);
			}
		}

		// Token: 0x04001980 RID: 6528
		private DataSourceCapabilities _requestedCapabilities;

		// Token: 0x04001981 RID: 6529
		private DataSourceCapabilities _supportedCapabilities;

		// Token: 0x04001982 RID: 6530
		private int _maximumRows;

		// Token: 0x04001983 RID: 6531
		private bool _retrieveTotalRowCount;

		// Token: 0x04001984 RID: 6532
		private string _sortExpression;

		// Token: 0x04001985 RID: 6533
		private int _startRowIndex;

		// Token: 0x04001986 RID: 6534
		private int _totalRowCount = -1;
	}
}
