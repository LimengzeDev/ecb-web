using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000485 RID: 1157
	public class ObjectDataSourceDisposingEventArgs : CancelEventArgs
	{
		// Token: 0x06003998 RID: 14744 RVA: 0x000BAB8C File Offset: 0x000B8D8C
		public ObjectDataSourceDisposingEventArgs(object objectInstance)
		{
			this._objectInstance = objectInstance;
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06003999 RID: 14745 RVA: 0x000BAB9B File Offset: 0x000B8D9B
		public object ObjectInstance
		{
			get
			{
				return this._objectInstance;
			}
		}

		// Token: 0x040022B6 RID: 8886
		private object _objectInstance;
	}
}
