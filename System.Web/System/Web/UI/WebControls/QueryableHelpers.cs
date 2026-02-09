using System;
using System.Linq;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A4 RID: 1188
	internal static class QueryableHelpers
	{
		// Token: 0x06003B90 RID: 15248 RVA: 0x000C170C File Offset: 0x000BF90C
		public static IQueryable<T> SortandPageHelper<T>(IQueryable<T> queryable, int? startRowIndex, int? maxRowIndex, string sortExpression) where T : class
		{
			if (queryable == null)
			{
				throw new ArgumentNullException("queryable");
			}
			if (!string.IsNullOrEmpty(sortExpression))
			{
				queryable = queryable.SortBy(sortExpression);
			}
			if (startRowIndex != null && maxRowIndex != null)
			{
				queryable = queryable.Skip(startRowIndex.Value).Take(maxRowIndex.Value);
			}
			return queryable;
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x000C1766 File Offset: 0x000BF966
		public static int CountHelper<T>(IQueryable<T> queryable) where T : class
		{
			if (queryable == null)
			{
				throw new ArgumentNullException("queryable");
			}
			return queryable.Count<T>();
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x000C177C File Offset: 0x000BF97C
		public static bool IsOrderingMethodFound<T>(IQueryable<T> queryable) where T : class
		{
			return OrderingMethodFinder.OrderMethodExists(queryable.Expression);
		}
	}
}
