using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200048D RID: 1165
	public class ObjectDataSourceSelectingEventArgs : ObjectDataSourceMethodEventArgs
	{
		// Token: 0x060039B1 RID: 14769 RVA: 0x000BABF1 File Offset: 0x000B8DF1
		public ObjectDataSourceSelectingEventArgs(IOrderedDictionary inputParameters, DataSourceSelectArguments arguments, bool executingSelectCount) : base(inputParameters)
		{
			this._arguments = arguments;
			this._executingSelectCount = executingSelectCount;
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060039B2 RID: 14770 RVA: 0x000BAC08 File Offset: 0x000B8E08
		public DataSourceSelectArguments Arguments
		{
			get
			{
				return this._arguments;
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060039B3 RID: 14771 RVA: 0x000BAC10 File Offset: 0x000B8E10
		public bool ExecutingSelectCount
		{
			get
			{
				return this._executingSelectCount;
			}
		}

		// Token: 0x040022BA RID: 8890
		private DataSourceSelectArguments _arguments;

		// Token: 0x040022BB RID: 8891
		private bool _executingSelectCount;
	}
}
