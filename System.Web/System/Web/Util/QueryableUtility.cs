using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Web.Util
{
	// Token: 0x020001DB RID: 475
	internal static class QueryableUtility
	{
		// Token: 0x060017A2 RID: 6050 RVA: 0x0004A148 File Offset: 0x00048348
		private static MethodInfo GetQueryableMethod(Expression expression)
		{
			if (expression.NodeType == ExpressionType.Call)
			{
				MethodCallExpression methodCallExpression = (MethodCallExpression)expression;
				if (methodCallExpression.Method.IsStatic && methodCallExpression.Method.DeclaringType == typeof(Queryable))
				{
					return methodCallExpression.Method.GetGenericMethodDefinition();
				}
			}
			return null;
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x0004A19C File Offset: 0x0004839C
		public static bool IsQueryableMethod(Expression expression, string method)
		{
			return (from m in QueryableUtility._methods
			where m.Name == method
			select m).Contains(QueryableUtility.GetQueryableMethod(expression));
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0004A1D8 File Offset: 0x000483D8
		public static bool IsOrderingMethod(Expression expression)
		{
			return QueryableUtility._orderMethods.Any((string method) => QueryableUtility.IsQueryableMethod(expression, method));
		}

		// Token: 0x0400171F RID: 5919
		private static readonly string[] _orderMethods = new string[]
		{
			"OrderBy",
			"ThenBy",
			"OrderByDescending",
			"ThenByDescending"
		};

		// Token: 0x04001720 RID: 5920
		private static readonly MethodInfo[] _methods = typeof(Queryable).GetMethods(BindingFlags.Static | BindingFlags.Public);
	}
}
