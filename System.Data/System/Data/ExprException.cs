using System;
using System.Globalization;

namespace System.Data
{
	// Token: 0x020000F3 RID: 243
	internal sealed class ExprException
	{
		// Token: 0x06000FA9 RID: 4009 RVA: 0x0007F8C0 File Offset: 0x0007ECC0
		private ExprException()
		{
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0007F8D4 File Offset: 0x0007ECD4
		private static OverflowException _Overflow(string error)
		{
			OverflowException ex = new OverflowException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0007F8F0 File Offset: 0x0007ECF0
		private static InvalidExpressionException _Expr(string error)
		{
			InvalidExpressionException ex = new InvalidExpressionException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0007F90C File Offset: 0x0007ED0C
		private static SyntaxErrorException _Syntax(string error)
		{
			SyntaxErrorException ex = new SyntaxErrorException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0007F928 File Offset: 0x0007ED28
		private static EvaluateException _Eval(string error)
		{
			EvaluateException ex = new EvaluateException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0007F944 File Offset: 0x0007ED44
		private static EvaluateException _Eval(string error, Exception innerException)
		{
			EvaluateException ex = new EvaluateException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0007F960 File Offset: 0x0007ED60
		public static Exception InvokeArgument()
		{
			return ExceptionBuilder._Argument(Res.GetString("Expr_InvokeArgument"));
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0007F97C File Offset: 0x0007ED7C
		public static Exception NYI(string moreinfo)
		{
			string @string = Res.GetString("Expr_NYI", new object[]
			{
				moreinfo
			});
			return ExprException._Expr(@string);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0007F9A4 File Offset: 0x0007EDA4
		public static Exception MissingOperand(OperatorInfo before)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperand", new object[]
			{
				Operators.ToString(before.op)
			}));
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0007F9D4 File Offset: 0x0007EDD4
		public static Exception MissingOperator(string token)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperand", new object[]
			{
				token
			}));
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0007F9FC File Offset: 0x0007EDFC
		public static Exception TypeMismatch(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_TypeMismatch", new object[]
			{
				expr
			}));
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0007FA24 File Offset: 0x0007EE24
		public static Exception FunctionArgumentOutOfRange(string arg, string func)
		{
			return ExceptionBuilder._ArgumentOutOfRange(arg, Res.GetString("Expr_ArgumentOutofRange", new object[]
			{
				func
			}));
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0007FA4C File Offset: 0x0007EE4C
		public static Exception ExpressionTooComplex()
		{
			return ExprException._Eval(Res.GetString("Expr_ExpressionTooComplex"));
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0007FA68 File Offset: 0x0007EE68
		public static Exception UnboundName(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_UnboundName", new object[]
			{
				name
			}));
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0007FA90 File Offset: 0x0007EE90
		public static Exception InvalidString(string str)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidString", new object[]
			{
				str
			}));
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0007FAB8 File Offset: 0x0007EEB8
		public static Exception UndefinedFunction(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_UndefinedFunction", new object[]
			{
				name
			}));
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0007FAE0 File Offset: 0x0007EEE0
		public static Exception SyntaxError()
		{
			return ExprException._Syntax(Res.GetString("Expr_Syntax"));
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0007FAFC File Offset: 0x0007EEFC
		public static Exception FunctionArgumentCount(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_FunctionArgumentCount", new object[]
			{
				name
			}));
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0007FB24 File Offset: 0x0007EF24
		public static Exception MissingRightParen()
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingRightParen"));
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0007FB40 File Offset: 0x0007EF40
		public static Exception UnknownToken(string token, int position)
		{
			return ExprException._Syntax(Res.GetString("Expr_UnknownToken", new object[]
			{
				token,
				position.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0007FB78 File Offset: 0x0007EF78
		public static Exception UnknownToken(Tokens tokExpected, Tokens tokCurr, int position)
		{
			return ExprException._Syntax(Res.GetString("Expr_UnknownToken1", new object[]
			{
				tokExpected.ToString(),
				tokCurr.ToString(),
				position.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0007FBCC File Offset: 0x0007EFCC
		public static Exception DatatypeConvertion(Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_DatatypeConvertion", new object[]
			{
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0007FC00 File Offset: 0x0007F000
		public static Exception DatavalueConvertion(object value, Type type, Exception innerException)
		{
			return ExprException._Eval(Res.GetString("Expr_DatavalueConvertion", new object[]
			{
				value.ToString(),
				type.ToString()
			}), innerException);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0007FC38 File Offset: 0x0007F038
		public static Exception InvalidName(string name)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidName", new object[]
			{
				name
			}));
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0007FC60 File Offset: 0x0007F060
		public static Exception InvalidDate(string date)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidDate", new object[]
			{
				date
			}));
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0007FC88 File Offset: 0x0007F088
		public static Exception NonConstantArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_NonConstantArgument"));
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0007FCA4 File Offset: 0x0007F0A4
		public static Exception InvalidPattern(string pat)
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidPattern", new object[]
			{
				pat
			}));
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0007FCCC File Offset: 0x0007F0CC
		public static Exception InWithoutParentheses()
		{
			return ExprException._Syntax(Res.GetString("Expr_InWithoutParentheses"));
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0007FCE8 File Offset: 0x0007F0E8
		public static Exception InWithoutList()
		{
			return ExprException._Syntax(Res.GetString("Expr_InWithoutList"));
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0007FD04 File Offset: 0x0007F104
		public static Exception InvalidIsSyntax()
		{
			return ExprException._Syntax(Res.GetString("Expr_IsSyntax"));
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0007FD20 File Offset: 0x0007F120
		public static Exception Overflow(Type type)
		{
			return ExprException._Overflow(Res.GetString("Expr_Overflow", new object[]
			{
				type.Name
			}));
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0007FD4C File Offset: 0x0007F14C
		public static Exception ArgumentType(string function, int arg, Type type)
		{
			return ExprException._Eval(Res.GetString("Expr_ArgumentType", new object[]
			{
				function,
				arg.ToString(CultureInfo.InvariantCulture),
				type.ToString()
			}));
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0007FD8C File Offset: 0x0007F18C
		public static Exception ArgumentTypeInteger(string function, int arg)
		{
			return ExprException._Eval(Res.GetString("Expr_ArgumentTypeInteger", new object[]
			{
				function,
				arg.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0007FDC4 File Offset: 0x0007F1C4
		public static Exception TypeMismatchInBinop(int op, Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_TypeMismatchInBinop", new object[]
			{
				Operators.ToString(op),
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0007FE04 File Offset: 0x0007F204
		public static Exception AmbiguousBinop(int op, Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_AmbiguousBinop", new object[]
			{
				Operators.ToString(op),
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0007FE44 File Offset: 0x0007F244
		public static Exception UnsupportedOperator(int op)
		{
			return ExprException._Eval(Res.GetString("Expr_UnsupportedOperator", new object[]
			{
				Operators.ToString(op)
			}));
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0007FE70 File Offset: 0x0007F270
		public static Exception InvalidNameBracketing(string name)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidNameBracketing", new object[]
			{
				name
			}));
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0007FE98 File Offset: 0x0007F298
		public static Exception MissingOperandBefore(string op)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperandBefore", new object[]
			{
				op
			}));
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0007FEC0 File Offset: 0x0007F2C0
		public static Exception TooManyRightParentheses()
		{
			return ExprException._Syntax(Res.GetString("Expr_TooManyRightParentheses"));
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0007FEDC File Offset: 0x0007F2DC
		public static Exception UnresolvedRelation(string name, string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_UnresolvedRelation", new object[]
			{
				name,
				expr
			}));
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0007FF08 File Offset: 0x0007F308
		internal static EvaluateException BindFailure(string relationName)
		{
			return ExprException._Eval(Res.GetString("Expr_BindFailure", new object[]
			{
				relationName
			}));
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0007FF30 File Offset: 0x0007F330
		public static Exception AggregateArgument()
		{
			return ExprException._Syntax(Res.GetString("Expr_AggregateArgument"));
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0007FF4C File Offset: 0x0007F34C
		public static Exception AggregateUnbound(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_AggregateUnbound", new object[]
			{
				expr
			}));
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0007FF74 File Offset: 0x0007F374
		public static Exception EvalNoContext()
		{
			return ExprException._Eval(Res.GetString("Expr_EvalNoContext"));
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0007FF90 File Offset: 0x0007F390
		public static Exception ExpressionUnbound(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_ExpressionUnbound", new object[]
			{
				expr
			}));
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0007FFB8 File Offset: 0x0007F3B8
		public static Exception ComputeNotAggregate(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_ComputeNotAggregate", new object[]
			{
				expr
			}));
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0007FFE0 File Offset: 0x0007F3E0
		public static Exception FilterConvertion(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_FilterConvertion", new object[]
			{
				expr
			}));
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00080008 File Offset: 0x0007F408
		public static Exception LookupArgument()
		{
			return ExprException._Syntax(Res.GetString("Expr_LookupArgument"));
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x00080024 File Offset: 0x0007F424
		public static Exception InvalidType(string typeName)
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidType", new object[]
			{
				typeName
			}));
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0008004C File Offset: 0x0007F44C
		public static Exception InvalidHoursArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidHoursArgument"));
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00080068 File Offset: 0x0007F468
		public static Exception InvalidMinutesArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidMinutesArgument"));
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00080084 File Offset: 0x0007F484
		public static Exception InvalidTimeZoneRange()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidTimeZoneRange"));
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x000800A0 File Offset: 0x0007F4A0
		public static Exception MismatchKindandTimeSpan()
		{
			return ExprException._Eval(Res.GetString("Expr_MismatchKindandTimeSpan"));
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000800BC File Offset: 0x0007F4BC
		public static Exception UnsupportedDataType(Type type)
		{
			return ExceptionBuilder._Argument(Res.GetString("Expr_UnsupportedType", new object[]
			{
				type.FullName
			}));
		}
	}
}
