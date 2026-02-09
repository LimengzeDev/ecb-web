using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AA RID: 1194
	internal sealed class ReadOnlyDataSource : IDataSource
	{
		// Token: 0x06003BD7 RID: 15319 RVA: 0x000C25D2 File Offset: 0x000C07D2
		public ReadOnlyDataSource(object dataSource, string dataMember)
		{
			this._dataSource = dataSource;
			this._dataMember = dataMember;
		}

		// Token: 0x140000E1 RID: 225
		// (add) Token: 0x06003BD8 RID: 15320 RVA: 0x00003A85 File Offset: 0x00001C85
		// (remove) Token: 0x06003BD9 RID: 15321 RVA: 0x00003A85 File Offset: 0x00001C85
		event EventHandler IDataSource.DataSourceChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x000C25E8 File Offset: 0x000C07E8
		DataSourceView IDataSource.GetView(string viewName)
		{
			IDataSource dataSource = this._dataSource as IDataSource;
			if (dataSource != null)
			{
				return dataSource.GetView(viewName);
			}
			IEnumerable resolvedDataSource = DataSourceHelper.GetResolvedDataSource(this._dataSource, this._dataMember);
			return new ReadOnlyDataSourceView(this, this._dataMember, resolvedDataSource);
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x000C262B File Offset: 0x000C082B
		ICollection IDataSource.GetViewNames()
		{
			return ReadOnlyDataSource.ViewNames;
		}

		// Token: 0x0400234B RID: 9035
		private static string[] ViewNames = new string[0];

		// Token: 0x0400234C RID: 9036
		private string _dataMember;

		// Token: 0x0400234D RID: 9037
		private object _dataSource;
	}
}
