using System;

namespace System.Web.Compilation
{
	// Token: 0x0200083C RID: 2108
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class ExpressionPrefixAttribute : Attribute
	{
		// Token: 0x06006494 RID: 25748 RVA: 0x00160685 File Offset: 0x0015E885
		public ExpressionPrefixAttribute(string expressionPrefix)
		{
			if (string.IsNullOrEmpty(expressionPrefix))
			{
				throw new ArgumentNullException("expressionPrefix");
			}
			this._expressionPrefix = expressionPrefix;
		}

		// Token: 0x17001C52 RID: 7250
		// (get) Token: 0x06006495 RID: 25749 RVA: 0x001606A7 File Offset: 0x0015E8A7
		public string ExpressionPrefix
		{
			get
			{
				return this._expressionPrefix;
			}
		}

		// Token: 0x040033E3 RID: 13283
		private string _expressionPrefix;
	}
}
