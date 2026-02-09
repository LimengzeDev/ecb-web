using System;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x0200024D RID: 589
	public class BoundPropertyEntry : PropertyEntry
	{
		// Token: 0x06001B19 RID: 6937 RVA: 0x00055117 File Offset: 0x00053317
		internal BoundPropertyEntry()
		{
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0005511F File Offset: 0x0005331F
		// (set) Token: 0x06001B1B RID: 6939 RVA: 0x00055127 File Offset: 0x00053327
		public string ControlID
		{
			get
			{
				return this._controlID;
			}
			set
			{
				this._controlID = value;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x00055130 File Offset: 0x00053330
		// (set) Token: 0x06001B1D RID: 6941 RVA: 0x00055138 File Offset: 0x00053338
		public Type ControlType
		{
			get
			{
				return this._controlType;
			}
			set
			{
				this._controlType = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x00055141 File Offset: 0x00053341
		// (set) Token: 0x06001B1F RID: 6943 RVA: 0x00055149 File Offset: 0x00053349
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

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x00055152 File Offset: 0x00053352
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x0005515A File Offset: 0x0005335A
		public ExpressionBuilder ExpressionBuilder
		{
			get
			{
				return this._expressionBuilder;
			}
			set
			{
				this._expressionBuilder = value;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x00055163 File Offset: 0x00053363
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x0005516B File Offset: 0x0005336B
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

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x00055174 File Offset: 0x00053374
		// (set) Token: 0x06001B25 RID: 6949 RVA: 0x0005517C File Offset: 0x0005337C
		public string FieldName
		{
			get
			{
				return this._fieldName;
			}
			set
			{
				this._fieldName = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x00055185 File Offset: 0x00053385
		// (set) Token: 0x06001B27 RID: 6951 RVA: 0x0005518D File Offset: 0x0005338D
		public string FormatString
		{
			get
			{
				return this._formatString;
			}
			set
			{
				this._formatString = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x00055196 File Offset: 0x00053396
		internal bool IsDataBindingEntry
		{
			get
			{
				return string.IsNullOrEmpty(this.ExpressionPrefix);
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000551A3 File Offset: 0x000533A3
		// (set) Token: 0x06001B2A RID: 6954 RVA: 0x000551AB File Offset: 0x000533AB
		internal int Column { get; set; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x000551B4 File Offset: 0x000533B4
		// (set) Token: 0x06001B2C RID: 6956 RVA: 0x000551BC File Offset: 0x000533BC
		internal int Line { get; set; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000551C5 File Offset: 0x000533C5
		// (set) Token: 0x06001B2E RID: 6958 RVA: 0x000551CD File Offset: 0x000533CD
		public bool Generated
		{
			get
			{
				return this._generated;
			}
			set
			{
				this._generated = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x000551D6 File Offset: 0x000533D6
		// (set) Token: 0x06001B30 RID: 6960 RVA: 0x000551DE File Offset: 0x000533DE
		public object ParsedExpressionData
		{
			get
			{
				return this._parsedExpressionData;
			}
			set
			{
				this._parsedExpressionData = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x000551E7 File Offset: 0x000533E7
		// (set) Token: 0x06001B32 RID: 6962 RVA: 0x000551EF File Offset: 0x000533EF
		public bool ReadOnlyProperty
		{
			get
			{
				return this._readOnlyProperty;
			}
			set
			{
				this._readOnlyProperty = value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x000551F8 File Offset: 0x000533F8
		// (set) Token: 0x06001B34 RID: 6964 RVA: 0x00055200 File Offset: 0x00053400
		public bool TwoWayBound
		{
			get
			{
				return this._twoWayBound;
			}
			set
			{
				this._twoWayBound = value;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x00055209 File Offset: 0x00053409
		// (set) Token: 0x06001B36 RID: 6966 RVA: 0x00055211 File Offset: 0x00053411
		public bool UseSetAttribute
		{
			get
			{
				return this._useSetAttribute;
			}
			set
			{
				this._useSetAttribute = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0005521A File Offset: 0x0005341A
		// (set) Token: 0x06001B38 RID: 6968 RVA: 0x00055222 File Offset: 0x00053422
		public bool IsEncoded { get; set; }

		// Token: 0x06001B39 RID: 6969 RVA: 0x0005522B File Offset: 0x0005342B
		internal void ParseExpression(ExpressionBuilderContext context)
		{
			if (this.Expression == null || this.ExpressionPrefix == null || this.ExpressionBuilder == null)
			{
				return;
			}
			this._parsedExpressionData = this.ExpressionBuilder.ParseExpression(this.Expression, base.Type, context);
		}

		// Token: 0x0400187F RID: 6271
		private string _expression;

		// Token: 0x04001880 RID: 6272
		private ExpressionBuilder _expressionBuilder;

		// Token: 0x04001881 RID: 6273
		private string _expressionPrefix;

		// Token: 0x04001882 RID: 6274
		private bool _useSetAttribute;

		// Token: 0x04001883 RID: 6275
		private object _parsedExpressionData;

		// Token: 0x04001884 RID: 6276
		private bool _generated;

		// Token: 0x04001885 RID: 6277
		private string _fieldName;

		// Token: 0x04001886 RID: 6278
		private string _formatString;

		// Token: 0x04001887 RID: 6279
		private string _controlID;

		// Token: 0x04001888 RID: 6280
		private Type _controlType;

		// Token: 0x04001889 RID: 6281
		private bool _readOnlyProperty;

		// Token: 0x0400188A RID: 6282
		private bool _twoWayBound;
	}
}
