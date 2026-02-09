using System;
using System.Data;

namespace System.Web.UI.Design
{
	// Token: 0x02000028 RID: 40
	public sealed class DataSetSchema : IDataSourceSchema
	{
		// Token: 0x0600014A RID: 330 RVA: 0x0000C211 File Offset: 0x0000A411
		public DataSetSchema(DataSet dataSet)
		{
			if (dataSet == null)
			{
				throw new ArgumentNullException("dataSet");
			}
			this._dataSet = dataSet;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000C230 File Offset: 0x0000A430
		public IDataSourceViewSchema[] GetViews()
		{
			DataTableCollection tables = this._dataSet.Tables;
			DataSetViewSchema[] array = new DataSetViewSchema[tables.Count];
			for (int i = 0; i < tables.Count; i++)
			{
				array[i] = new DataSetViewSchema(tables[i]);
			}
			return array;
		}

		// Token: 0x04000111 RID: 273
		private DataSet _dataSet;
	}
}
