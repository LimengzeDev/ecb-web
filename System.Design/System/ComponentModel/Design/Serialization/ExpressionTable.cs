using System;
using System.CodeDom;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x020001E2 RID: 482
	internal sealed class ExpressionTable
	{
		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00067CF0 File Offset: 0x00065EF0
		private Hashtable Expressions
		{
			get
			{
				if (this._expressions == null)
				{
					this._expressions = new Hashtable(new ExpressionTable.ReferenceComparer());
				}
				return this._expressions;
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00067D10 File Offset: 0x00065F10
		internal void SetExpression(object value, CodeExpression expression, bool isPreset)
		{
			this.Expressions[value] = new ExpressionTable.ExpressionInfo(expression, isPreset);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00067D28 File Offset: 0x00065F28
		internal CodeExpression GetExpression(object value)
		{
			CodeExpression result = null;
			ExpressionTable.ExpressionInfo expressionInfo = this.Expressions[value] as ExpressionTable.ExpressionInfo;
			if (expressionInfo != null)
			{
				result = expressionInfo.Expression;
			}
			return result;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00067D54 File Offset: 0x00065F54
		internal bool ContainsPresetExpression(object value)
		{
			ExpressionTable.ExpressionInfo expressionInfo = this.Expressions[value] as ExpressionTable.ExpressionInfo;
			return expressionInfo != null && expressionInfo.IsPreset;
		}

		// Token: 0x040009F8 RID: 2552
		private Hashtable _expressions;

		// Token: 0x020004A8 RID: 1192
		private class ExpressionInfo
		{
			// Token: 0x06002BB0 RID: 11184 RVA: 0x00104ADC File Offset: 0x00102CDC
			internal ExpressionInfo(CodeExpression expression, bool isPreset)
			{
				this._expression = expression;
				this._isPreset = isPreset;
			}

			// Token: 0x1700093B RID: 2363
			// (get) Token: 0x06002BB1 RID: 11185 RVA: 0x00104AF2 File Offset: 0x00102CF2
			internal CodeExpression Expression
			{
				get
				{
					return this._expression;
				}
			}

			// Token: 0x1700093C RID: 2364
			// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x00104AFA File Offset: 0x00102CFA
			internal bool IsPreset
			{
				get
				{
					return this._isPreset;
				}
			}

			// Token: 0x04001E52 RID: 7762
			private CodeExpression _expression;

			// Token: 0x04001E53 RID: 7763
			private bool _isPreset;
		}

		// Token: 0x020004A9 RID: 1193
		private class ReferenceComparer : IEqualityComparer
		{
			// Token: 0x06002BB3 RID: 11187 RVA: 0x000EBF8F File Offset: 0x000EA18F
			bool IEqualityComparer.Equals(object x, object y)
			{
				return x == y;
			}

			// Token: 0x06002BB4 RID: 11188 RVA: 0x000B8FC7 File Offset: 0x000B71C7
			int IEqualityComparer.GetHashCode(object x)
			{
				if (x != null)
				{
					return x.GetHashCode();
				}
				return 0;
			}
		}
	}
}
