using System;
using System.Linq.Expressions;

namespace System.Web.Util
{
	// Token: 0x020001D7 RID: 471
	internal sealed class OrderingMethodFinder : ExpressionVisitor
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x00049E9B File Offset: 0x0004809B
		// (set) Token: 0x06001793 RID: 6035 RVA: 0x00049EA3 File Offset: 0x000480A3
		private bool OrderingMethodFound { get; set; }

		// Token: 0x06001794 RID: 6036 RVA: 0x00049EAC File Offset: 0x000480AC
		protected override Expression VisitMethodCall(MethodCallExpression node)
		{
			if (this.isTopLevelMethodCall && QueryableUtility.IsOrderingMethod(node))
			{
				this.OrderingMethodFound = true;
			}
			this.isTopLevelMethodCall = false;
			Expression result = base.VisitMethodCall(node);
			this.isTopLevelMethodCall = true;
			return result;
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00049EE8 File Offset: 0x000480E8
		internal static bool OrderMethodExists(Expression expression)
		{
			OrderingMethodFinder orderingMethodFinder = new OrderingMethodFinder();
			orderingMethodFinder.OrderingMethodFound = false;
			orderingMethodFinder.Visit(expression);
			return orderingMethodFinder.OrderingMethodFound;
		}

		// Token: 0x0400171A RID: 5914
		private bool isTopLevelMethodCall = true;
	}
}
