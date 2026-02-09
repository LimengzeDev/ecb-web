using System;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000286 RID: 646
	public sealed class ExpressionBinding
	{
		// Token: 0x06001E75 RID: 7797 RVA: 0x00061C16 File Offset: 0x0005FE16
		public ExpressionBinding(string propertyName, Type propertyType, string expressionPrefix, string expression) : this(propertyName, propertyType, expressionPrefix, expression, false, null)
		{
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x00061C25 File Offset: 0x0005FE25
		internal ExpressionBinding(string propertyName, Type propertyType, string expressionPrefix, string expression, bool generated, object parsedExpressionData)
		{
			this._propertyName = propertyName;
			this._propertyType = propertyType;
			this._expression = expression;
			this._expressionPrefix = expressionPrefix;
			this._generated = generated;
			this._parsedExpressionData = parsedExpressionData;
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x00061C5A File Offset: 0x0005FE5A
		// (set) Token: 0x06001E78 RID: 7800 RVA: 0x00061C62 File Offset: 0x0005FE62
		public string Expression
		{
			get
			{
				return this._expression;
			}
			set
			{
				this._expression = value;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001E79 RID: 7801 RVA: 0x00061C6B File Offset: 0x0005FE6B
		// (set) Token: 0x06001E7A RID: 7802 RVA: 0x00061C73 File Offset: 0x0005FE73
		public string ExpressionPrefix
		{
			get
			{
				return this._expressionPrefix;
			}
			set
			{
				this._expressionPrefix = value;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x00061C7C File Offset: 0x0005FE7C
		public bool Generated
		{
			get
			{
				return this._generated;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x00061C84 File Offset: 0x0005FE84
		public object ParsedExpressionData
		{
			get
			{
				return this._parsedExpressionData;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x00061C8C File Offset: 0x0005FE8C
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x00061C94 File Offset: 0x0005FE94
		public Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x00061C9C File Offset: 0x0005FE9C
		public override int GetHashCode()
		{
			return this._propertyName.ToLower(CultureInfo.InvariantCulture).GetHashCode();
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x00061CB4 File Offset: 0x0005FEB4
		public override bool Equals(object obj)
		{
			if (obj != null && obj is ExpressionBinding)
			{
				ExpressionBinding expressionBinding = (ExpressionBinding)obj;
				return StringUtil.EqualsIgnoreCase(this._propertyName, expressionBinding.PropertyName);
			}
			return false;
		}

		// Token: 0x04001994 RID: 6548
		private string _propertyName;

		// Token: 0x04001995 RID: 6549
		private Type _propertyType;

		// Token: 0x04001996 RID: 6550
		private string _expression;

		// Token: 0x04001997 RID: 6551
		private string _expressionPrefix;

		// Token: 0x04001998 RID: 6552
		private bool _generated;

		// Token: 0x04001999 RID: 6553
		private object _parsedExpressionData;
	}
}
