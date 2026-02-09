using System;

namespace System.Web.UI
{
	// Token: 0x020002A3 RID: 675
	public interface IExpressionsAccessor
	{
		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001F8F RID: 8079
		bool HasExpressions { get; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001F90 RID: 8080
		ExpressionBindingCollection Expressions { get; }
	}
}
