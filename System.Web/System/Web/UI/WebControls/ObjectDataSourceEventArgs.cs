using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000487 RID: 1159
	public class ObjectDataSourceEventArgs : EventArgs
	{
		// Token: 0x0600399E RID: 14750 RVA: 0x000BABA3 File Offset: 0x000B8DA3
		public ObjectDataSourceEventArgs(object objectInstance)
		{
			this._objectInstance = objectInstance;
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x0600399F RID: 14751 RVA: 0x000BABB2 File Offset: 0x000B8DB2
		// (set) Token: 0x060039A0 RID: 14752 RVA: 0x000BABBA File Offset: 0x000B8DBA
		public object ObjectInstance
		{
			get
			{
				return this._objectInstance;
			}
			set
			{
				this._objectInstance = value;
			}
		}

		// Token: 0x040022B7 RID: 8887
		private object _objectInstance;
	}
}
