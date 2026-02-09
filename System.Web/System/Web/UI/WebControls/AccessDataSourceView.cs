using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200036F RID: 879
	public class AccessDataSourceView : SqlDataSourceView
	{
		// Token: 0x0600288A RID: 10378 RVA: 0x00082EF9 File Offset: 0x000810F9
		public AccessDataSourceView(AccessDataSource owner, string name, HttpContext context) : base(owner, name, context)
		{
			this._owner = owner;
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x00082F0B File Offset: 0x0008110B
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			if (string.IsNullOrEmpty(this._owner.DataFile))
			{
				throw new InvalidOperationException(SR.GetString("AccessDataSourceView_SelectRequiresDataFile", new object[]
				{
					this._owner.ID
				}));
			}
			return base.ExecuteSelect(arguments);
		}

		// Token: 0x04001DFD RID: 7677
		private AccessDataSource _owner;
	}
}
