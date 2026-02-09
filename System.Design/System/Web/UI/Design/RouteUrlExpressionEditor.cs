using System;
using System.Design;
using System.Web.Compilation;
using System.Web.Routing;

namespace System.Web.UI.Design
{
	// Token: 0x02000065 RID: 101
	public class RouteUrlExpressionEditor : ExpressionEditor
	{
		// Token: 0x06000300 RID: 768 RVA: 0x000103D8 File Offset: 0x0000E5D8
		public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
		{
			string text = null;
			RouteValueDictionary routeValues = new RouteValueDictionary();
			if (RouteUrlExpressionBuilder.TryParseRouteExpression(expression, routeValues, out text))
			{
				return "RouteUrl: " + expression;
			}
			return SR.GetString("RouteUrlExpressionEditor_InvalidExpression");
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001040E File Offset: 0x0000E60E
		public override ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new RouteUrlExpressionEditorSheet(expression, serviceProvider);
		}
	}
}
