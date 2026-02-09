using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Data.SqlTypes;
using System.Design;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace System.Data.Design
{
	// Token: 0x02000218 RID: 536
	internal sealed class CodeGenHelper
	{
		// Token: 0x0600139A RID: 5018 RVA: 0x0000362F File Offset: 0x0000182F
		private CodeGenHelper()
		{
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0006FD90 File Offset: 0x0006DF90
		internal static CodeExpression This()
		{
			return new CodeThisReferenceExpression();
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x0006FD97 File Offset: 0x0006DF97
		internal static CodeExpression Base()
		{
			return new CodeBaseReferenceExpression();
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0006FD9E File Offset: 0x0006DF9E
		internal static CodeExpression Value()
		{
			return new CodePropertySetValueReferenceExpression();
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0006FDA5 File Offset: 0x0006DFA5
		internal static CodeTypeReference Type(string type)
		{
			return new CodeTypeReference(type);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0006FDAD File Offset: 0x0006DFAD
		internal static CodeTypeReference Type(Type type)
		{
			return new CodeTypeReference(type);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0006FDB8 File Offset: 0x0006DFB8
		internal static CodeTypeReference NullableType(Type type)
		{
			return new CodeTypeReference(typeof(Nullable))
			{
				Options = CodeTypeReferenceOptions.GlobalReference,
				TypeArguments = 
				{
					CodeGenHelper.GlobalType(type)
				}
			};
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0006FDEF File Offset: 0x0006DFEF
		internal static CodeTypeReference Type(string type, int rank)
		{
			return new CodeTypeReference(type, rank);
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0006FDF8 File Offset: 0x0006DFF8
		internal static CodeTypeReference GlobalType(Type type)
		{
			return new CodeTypeReference(type.ToString(), CodeTypeReferenceOptions.GlobalReference);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0006FE06 File Offset: 0x0006E006
		internal static CodeTypeReference GlobalType(Type type, int rank)
		{
			return new CodeTypeReference(CodeGenHelper.GlobalType(type), rank);
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0006FE14 File Offset: 0x0006E014
		internal static CodeTypeReference GlobalType(string type)
		{
			return new CodeTypeReference(type, CodeTypeReferenceOptions.GlobalReference);
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0006FE1D File Offset: 0x0006E01D
		internal static CodeTypeReferenceExpression TypeExpr(CodeTypeReference type)
		{
			return new CodeTypeReferenceExpression(type);
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0006FE25 File Offset: 0x0006E025
		internal static CodeTypeReferenceExpression GlobalTypeExpr(Type type)
		{
			return new CodeTypeReferenceExpression(CodeGenHelper.GlobalType(type));
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0006FE32 File Offset: 0x0006E032
		internal static CodeTypeReferenceExpression GlobalTypeExpr(string type)
		{
			return new CodeTypeReferenceExpression(CodeGenHelper.GlobalType(type));
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0006FE3F File Offset: 0x0006E03F
		internal static CodeTypeReference GlobalGenericType(string fullTypeName, Type itemType)
		{
			return CodeGenHelper.GlobalGenericType(fullTypeName, CodeGenHelper.GlobalType(itemType));
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0006FE50 File Offset: 0x0006E050
		internal static CodeTypeReference GlobalGenericType(string fullTypeName, CodeTypeReference itemType)
		{
			return new CodeTypeReference(fullTypeName, new CodeTypeReference[]
			{
				itemType
			})
			{
				Options = CodeTypeReferenceOptions.GlobalReference
			};
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0006FE76 File Offset: 0x0006E076
		internal static CodeExpression Cast(CodeTypeReference type, CodeExpression expr)
		{
			return new CodeCastExpression(type, expr);
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0006FE7F File Offset: 0x0006E07F
		internal static CodeExpression TypeOf(CodeTypeReference type)
		{
			return new CodeTypeOfExpression(type);
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0006FE87 File Offset: 0x0006E087
		internal static CodeExpression Field(CodeExpression exp, string field)
		{
			return new CodeFieldReferenceExpression(exp, field);
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0006FE90 File Offset: 0x0006E090
		internal static CodeExpression ThisField(string field)
		{
			return new CodeFieldReferenceExpression(CodeGenHelper.This(), field);
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0006FE9D File Offset: 0x0006E09D
		internal static CodeExpression Property(CodeExpression exp, string property)
		{
			return new CodePropertyReferenceExpression(exp, property);
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0006FEA6 File Offset: 0x0006E0A6
		internal static CodeExpression ThisProperty(string property)
		{
			return new CodePropertyReferenceExpression(CodeGenHelper.This(), property);
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0006FEB3 File Offset: 0x0006E0B3
		internal static CodeExpression Argument(string argument)
		{
			return new CodeArgumentReferenceExpression(argument);
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0006FEBB File Offset: 0x0006E0BB
		internal static CodeExpression Variable(string variable)
		{
			return new CodeVariableReferenceExpression(variable);
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x0006FEC3 File Offset: 0x0006E0C3
		internal static CodeExpression Event(string eventName)
		{
			return new CodeEventReferenceExpression(CodeGenHelper.This(), eventName);
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0006FED0 File Offset: 0x0006E0D0
		internal static CodeExpression New(CodeTypeReference type, CodeExpression[] parameters)
		{
			return new CodeObjectCreateExpression(type, parameters);
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0006FED9 File Offset: 0x0006E0D9
		internal static CodeExpression NewArray(CodeTypeReference type, int size)
		{
			return new CodeArrayCreateExpression(type, size);
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0006FEE2 File Offset: 0x0006E0E2
		internal static CodeExpression NewArray(CodeTypeReference type, params CodeExpression[] initializers)
		{
			return new CodeArrayCreateExpression(type, initializers);
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0006FEEB File Offset: 0x0006E0EB
		internal static CodeExpression Primitive(object primitive)
		{
			return new CodePrimitiveExpression(primitive);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0006FEF3 File Offset: 0x0006E0F3
		internal static CodeExpression Str(string str)
		{
			return CodeGenHelper.Primitive(str);
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0006FEFB File Offset: 0x0006E0FB
		internal static CodeExpression MethodCall(CodeExpression targetObject, string methodName, CodeExpression[] parameters)
		{
			return new CodeMethodInvokeExpression(targetObject, methodName, parameters);
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x0006FF05 File Offset: 0x0006E105
		internal static CodeStatement MethodCallStm(CodeExpression targetObject, string methodName, CodeExpression[] parameters)
		{
			return CodeGenHelper.Stm(CodeGenHelper.MethodCall(targetObject, methodName, parameters));
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0006FF14 File Offset: 0x0006E114
		internal static CodeExpression MethodCall(CodeExpression targetObject, string methodName)
		{
			return new CodeMethodInvokeExpression(targetObject, methodName, new CodeExpression[0]);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0006FF23 File Offset: 0x0006E123
		internal static CodeStatement MethodCallStm(CodeExpression targetObject, string methodName)
		{
			return CodeGenHelper.Stm(CodeGenHelper.MethodCall(targetObject, methodName));
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0006FF31 File Offset: 0x0006E131
		internal static CodeExpression MethodCall(CodeExpression targetObject, string methodName, CodeExpression par)
		{
			return new CodeMethodInvokeExpression(targetObject, methodName, new CodeExpression[]
			{
				par
			});
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0006FF44 File Offset: 0x0006E144
		internal static CodeStatement MethodCallStm(CodeExpression targetObject, string methodName, CodeExpression par)
		{
			return CodeGenHelper.Stm(CodeGenHelper.MethodCall(targetObject, methodName, par));
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0006FF53 File Offset: 0x0006E153
		internal static CodeExpression DelegateCall(CodeExpression targetObject, CodeExpression par)
		{
			return new CodeDelegateInvokeExpression(targetObject, new CodeExpression[]
			{
				CodeGenHelper.This(),
				par
			});
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0006FF6D File Offset: 0x0006E16D
		internal static CodeExpression Indexer(CodeExpression targetObject, CodeExpression indices)
		{
			return new CodeIndexerExpression(targetObject, new CodeExpression[]
			{
				indices
			});
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0006FF7F File Offset: 0x0006E17F
		internal static CodeExpression ArrayIndexer(CodeExpression targetObject, CodeExpression indices)
		{
			return new CodeArrayIndexerExpression(targetObject, new CodeExpression[]
			{
				indices
			});
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0006FF91 File Offset: 0x0006E191
		internal static CodeExpression ReferenceEquals(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.MethodCall(CodeGenHelper.GlobalTypeExpr(typeof(object)), "ReferenceEquals", new CodeExpression[]
			{
				left,
				right
			});
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0006FFBA File Offset: 0x0006E1BA
		internal static CodeExpression ReferenceNotEquals(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.EQ(CodeGenHelper.ReferenceEquals(left, right), CodeGenHelper.Primitive(false));
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0006FFD3 File Offset: 0x0006E1D3
		internal static CodeBinaryOperatorExpression BinOperator(CodeExpression left, CodeBinaryOperatorType op, CodeExpression right)
		{
			return new CodeBinaryOperatorExpression(left, op, right);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0006FFDD File Offset: 0x0006E1DD
		internal static CodeBinaryOperatorExpression IdNotEQ(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.IdentityInequality, right);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0006FFE7 File Offset: 0x0006E1E7
		internal static CodeBinaryOperatorExpression IdEQ(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.IdentityEquality, right);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0006FFF1 File Offset: 0x0006E1F1
		internal static CodeBinaryOperatorExpression IdIsNull(CodeExpression id)
		{
			return CodeGenHelper.IdEQ(id, CodeGenHelper.Primitive(null));
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0006FFFF File Offset: 0x0006E1FF
		internal static CodeBinaryOperatorExpression IdIsNotNull(CodeExpression id)
		{
			return CodeGenHelper.IdNotEQ(id, CodeGenHelper.Primitive(null));
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0007000D File Offset: 0x0006E20D
		internal static CodeBinaryOperatorExpression EQ(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.ValueEquality, right);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00070017 File Offset: 0x0006E217
		internal static CodeBinaryOperatorExpression NotEQ(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.EQ(CodeGenHelper.EQ(left, right), CodeGenHelper.Primitive(false));
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00070030 File Offset: 0x0006E230
		internal static CodeBinaryOperatorExpression BitwiseAnd(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.BitwiseAnd, right);
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0007003B File Offset: 0x0006E23B
		internal static CodeBinaryOperatorExpression And(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.BooleanAnd, right);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00070046 File Offset: 0x0006E246
		internal static CodeBinaryOperatorExpression Or(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.BooleanOr, right);
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00070051 File Offset: 0x0006E251
		internal static CodeBinaryOperatorExpression Less(CodeExpression left, CodeExpression right)
		{
			return CodeGenHelper.BinOperator(left, CodeBinaryOperatorType.LessThan, right);
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x0007005C File Offset: 0x0006E25C
		internal static CodeStatement Stm(CodeExpression expr)
		{
			return new CodeExpressionStatement(expr);
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00070064 File Offset: 0x0006E264
		internal static CodeStatement Return(CodeExpression expr)
		{
			return new CodeMethodReturnStatement(expr);
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x0007006C File Offset: 0x0006E26C
		internal static CodeStatement Return()
		{
			return new CodeMethodReturnStatement();
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00070073 File Offset: 0x0006E273
		internal static CodeStatement Assign(CodeExpression left, CodeExpression right)
		{
			return new CodeAssignStatement(left, right);
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x0007007C File Offset: 0x0006E27C
		internal static CodeStatement Throw(CodeTypeReference exception, string arg)
		{
			return new CodeThrowExceptionStatement(CodeGenHelper.New(exception, new CodeExpression[]
			{
				CodeGenHelper.Str(arg)
			}));
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00070098 File Offset: 0x0006E298
		internal static CodeStatement Throw(CodeTypeReference exception, string arg, string inner)
		{
			return new CodeThrowExceptionStatement(CodeGenHelper.New(exception, new CodeExpression[]
			{
				CodeGenHelper.Str(arg),
				CodeGenHelper.Variable(inner)
			}));
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x000700BD File Offset: 0x0006E2BD
		internal static CodeStatement Throw(CodeTypeReference exception, string arg, CodeExpression inner)
		{
			return new CodeThrowExceptionStatement(CodeGenHelper.New(exception, new CodeExpression[]
			{
				CodeGenHelper.Str(arg),
				inner
			}));
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000700DD File Offset: 0x0006E2DD
		internal static CodeCommentStatement Comment(string comment, bool docSummary)
		{
			if (docSummary)
			{
				return new CodeCommentStatement("<summary>\r\n" + comment + "\r\n</summary>", docSummary);
			}
			return new CodeCommentStatement(comment);
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x000700FF File Offset: 0x0006E2FF
		internal static CodeStatement If(CodeExpression cond, CodeStatement[] trueStms, CodeStatement[] falseStms)
		{
			return new CodeConditionStatement(cond, trueStms, falseStms);
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00070109 File Offset: 0x0006E309
		internal static CodeStatement If(CodeExpression cond, CodeStatement trueStm, CodeStatement falseStm)
		{
			return new CodeConditionStatement(cond, new CodeStatement[]
			{
				trueStm
			}, new CodeStatement[]
			{
				falseStm
			});
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00070125 File Offset: 0x0006E325
		internal static CodeStatement If(CodeExpression cond, CodeStatement[] trueStms)
		{
			return new CodeConditionStatement(cond, trueStms);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x0007012E File Offset: 0x0006E32E
		internal static CodeStatement If(CodeExpression cond, CodeStatement trueStm)
		{
			return CodeGenHelper.If(cond, new CodeStatement[]
			{
				trueStm
			});
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00070140 File Offset: 0x0006E340
		internal static CodeMemberField FieldDecl(CodeTypeReference type, string name)
		{
			return new CodeMemberField(type, name);
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x0007014C File Offset: 0x0006E34C
		internal static CodeMemberField FieldDecl(CodeTypeReference type, string name, CodeExpression initExpr)
		{
			return new CodeMemberField(type, name)
			{
				InitExpression = initExpr
			};
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0007016C File Offset: 0x0006E36C
		internal static CodeTypeDeclaration Class(string name, bool isPartial, TypeAttributes typeAttributes)
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration(name);
			codeTypeDeclaration.IsPartial = isPartial;
			codeTypeDeclaration.TypeAttributes = typeAttributes;
			if (!codeTypeDeclaration.IsPartial)
			{
				codeTypeDeclaration.CustomAttributes.Add(CodeGenHelper.GeneratedCodeAttributeDecl());
			}
			return codeTypeDeclaration;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x000701A8 File Offset: 0x0006E3A8
		internal static CodeConstructor Constructor(MemberAttributes attributes)
		{
			return new CodeConstructor
			{
				Attributes = attributes,
				CustomAttributes = 
				{
					CodeGenHelper.AttributeDecl(typeof(DebuggerNonUserCodeAttribute).FullName),
					CodeGenHelper.GeneratedCodeAttributeDecl()
				}
			};
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x000701F4 File Offset: 0x0006E3F4
		internal static CodeMemberMethod MethodDecl(CodeTypeReference type, string name, MemberAttributes attributes)
		{
			return new CodeMemberMethod
			{
				ReturnType = type,
				Name = name,
				Attributes = attributes,
				CustomAttributes = 
				{
					CodeGenHelper.AttributeDecl(typeof(DebuggerNonUserCodeAttribute).FullName),
					CodeGenHelper.GeneratedCodeAttributeDecl()
				}
			};
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x00070250 File Offset: 0x0006E450
		internal static CodeMemberProperty PropertyDecl(CodeTypeReference type, string name, MemberAttributes attributes)
		{
			return new CodeMemberProperty
			{
				Type = type,
				Name = name,
				Attributes = attributes,
				CustomAttributes = 
				{
					CodeGenHelper.AttributeDecl(typeof(DebuggerNonUserCodeAttribute).FullName),
					CodeGenHelper.GeneratedCodeAttributeDecl()
				}
			};
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000702AA File Offset: 0x0006E4AA
		internal static CodeStatement VariableDecl(CodeTypeReference type, string name)
		{
			return new CodeVariableDeclarationStatement(type, name);
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x000702B3 File Offset: 0x0006E4B3
		internal static CodeStatement VariableDecl(CodeTypeReference type, string name, CodeExpression initExpr)
		{
			return new CodeVariableDeclarationStatement(type, name, initExpr);
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x000702BD File Offset: 0x0006E4BD
		internal static CodeStatement ForLoop(CodeStatement initStmt, CodeExpression testExpression, CodeStatement incrementStmt, CodeStatement[] statements)
		{
			return new CodeIterationStatement(initStmt, testExpression, incrementStmt, statements);
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x000702C8 File Offset: 0x0006E4C8
		internal static CodeMemberEvent EventDecl(string type, string name)
		{
			return new CodeMemberEvent
			{
				Name = name,
				Type = CodeGenHelper.Type(type),
				Attributes = (MemberAttributes)24578,
				CustomAttributes = 
				{
					CodeGenHelper.GeneratedCodeAttributeDecl()
				}
			};
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0007030B File Offset: 0x0006E50B
		internal static CodeParameterDeclarationExpression ParameterDecl(CodeTypeReference type, string name)
		{
			return new CodeParameterDeclarationExpression(type, name);
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00070314 File Offset: 0x0006E514
		internal static CodeAttributeDeclaration AttributeDecl(string name)
		{
			return new CodeAttributeDeclaration(CodeGenHelper.GlobalType(name));
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00070321 File Offset: 0x0006E521
		internal static CodeAttributeDeclaration AttributeDecl(string name, CodeExpression value)
		{
			return new CodeAttributeDeclaration(CodeGenHelper.GlobalType(name), new CodeAttributeArgument[]
			{
				new CodeAttributeArgument(value)
			});
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0007033D File Offset: 0x0006E53D
		internal static CodeAttributeDeclaration AttributeDecl(string name, CodeExpression value1, CodeExpression value2)
		{
			return new CodeAttributeDeclaration(CodeGenHelper.GlobalType(name), new CodeAttributeArgument[]
			{
				new CodeAttributeArgument(value1),
				new CodeAttributeArgument(value2)
			});
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x00070362 File Offset: 0x0006E562
		internal static CodeAttributeDeclaration GeneratedCodeAttributeDecl()
		{
			return CodeGenHelper.AttributeDecl(typeof(GeneratedCodeAttribute).FullName, CodeGenHelper.Str(typeof(TypedDataSetGenerator).FullName), CodeGenHelper.Str("4.0.0.0"));
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00070396 File Offset: 0x0006E596
		internal static CodeStatement Try(CodeStatement tryStmnt, CodeCatchClause catchClause)
		{
			return new CodeTryCatchFinallyStatement(new CodeStatement[]
			{
				tryStmnt
			}, new CodeCatchClause[]
			{
				catchClause
			});
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x000703B1 File Offset: 0x0006E5B1
		internal static CodeStatement Try(CodeStatement[] tryStmnts, CodeCatchClause[] catchClauses, CodeStatement[] finallyStmnts)
		{
			return new CodeTryCatchFinallyStatement(tryStmnts, catchClauses, finallyStmnts);
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x000703BC File Offset: 0x0006E5BC
		internal static CodeCatchClause Catch(CodeTypeReference type, string name, CodeStatement catchStmnt)
		{
			CodeCatchClause codeCatchClause = new CodeCatchClause();
			codeCatchClause.CatchExceptionType = type;
			codeCatchClause.LocalName = name;
			if (catchStmnt != null)
			{
				codeCatchClause.Statements.Add(catchStmnt);
			}
			return codeCatchClause;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x000703F0 File Offset: 0x0006E5F0
		internal static FieldDirection ParameterDirectionToFieldDirection(ParameterDirection paramDirection)
		{
			switch (paramDirection)
			{
			case ParameterDirection.Input:
				return FieldDirection.In;
			case ParameterDirection.Output:
				return FieldDirection.Out;
			case ParameterDirection.InputOutput:
				return FieldDirection.Ref;
			case ParameterDirection.ReturnValue:
				throw new InternalException("Can't map from ParameterDirection.ReturnValue to FieldDirection.");
			}
			throw new InternalException("Unknown ParameterDirection.");
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00070444 File Offset: 0x0006E644
		internal static CodeExpression GenerateDbNullCheck(CodeExpression returnParam)
		{
			return CodeGenHelper.Or(CodeGenHelper.IdEQ(returnParam, CodeGenHelper.Primitive(null)), CodeGenHelper.IdEQ(CodeGenHelper.MethodCall(returnParam, "GetType"), CodeGenHelper.TypeOf(CodeGenHelper.GlobalType(typeof(DBNull)))));
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0007047C File Offset: 0x0006E67C
		internal static CodeExpression GenerateNullExpression(Type returnType)
		{
			if (CodeGenHelper.IsSqlType(returnType))
			{
				return CodeGenHelper.Field(CodeGenHelper.GlobalTypeExpr(returnType), "Null");
			}
			if (returnType == typeof(object))
			{
				return CodeGenHelper.Field(CodeGenHelper.GlobalTypeExpr(typeof(DBNull)), "Value");
			}
			if (!returnType.IsValueType)
			{
				return CodeGenHelper.Primitive(null);
			}
			return null;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x000704E0 File Offset: 0x0006E6E0
		internal static CodeExpression GenerateConvertExpression(CodeExpression sourceExpression, Type sourceType, Type targetType)
		{
			if (sourceType == targetType)
			{
				return sourceExpression;
			}
			if (CodeGenHelper.IsSqlType(sourceType))
			{
				if (CodeGenHelper.IsSqlType(targetType))
				{
					throw new InternalException("Cannot perform the conversion between 2 SqlTypes.");
				}
				PropertyInfo property = sourceType.GetProperty("Value");
				if (property == null)
				{
					throw new InternalException("Type does not expose a 'Value' property.");
				}
				Type propertyType = property.PropertyType;
				CodeExpression sourceExpression2 = new CodePropertyReferenceExpression(sourceExpression, "Value");
				return CodeGenHelper.GenerateUrtConvertExpression(sourceExpression2, propertyType, targetType);
			}
			else
			{
				if (CodeGenHelper.IsSqlType(targetType))
				{
					PropertyInfo property2 = targetType.GetProperty("Value");
					Type propertyType2 = property2.PropertyType;
					CodeExpression codeExpression = CodeGenHelper.GenerateUrtConvertExpression(sourceExpression, sourceType, propertyType2);
					return new CodeObjectCreateExpression(targetType, new CodeExpression[]
					{
						codeExpression
					});
				}
				return CodeGenHelper.GenerateUrtConvertExpression(sourceExpression, sourceType, targetType);
			}
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00070590 File Offset: 0x0006E790
		internal static string GetTypeName(CodeDomProvider codeProvider, string string1, string string2)
		{
			string typeOutput = codeProvider.GetTypeOutput(CodeGenHelper.Type(typeof(Activator)));
			string str = typeOutput.Replace("System", "").Replace("Activator", "");
			return string1 + str + string2;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x000705DC File Offset: 0x0006E7DC
		internal static bool SupportsMultipleNamespaces(CodeDomProvider codeProvider)
		{
			string text = MemberNameValidator.GenerateIdName("TestNs1", codeProvider, false);
			string text2 = MemberNameValidator.GenerateIdName("TestNs2", codeProvider, false);
			CodeNamespace value = new CodeNamespace(text);
			CodeNamespace value2 = new CodeNamespace(text2);
			CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
			codeCompileUnit.Namespaces.Add(value);
			codeCompileUnit.Namespaces.Add(value2);
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			codeProvider.GenerateCodeFromCompileUnit(codeCompileUnit, stringWriter, new CodeGeneratorOptions());
			string text3 = stringWriter.GetStringBuilder().ToString();
			return text3.Contains(text) && text3.Contains(text2);
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x00070674 File Offset: 0x0006E874
		internal static DSGeneratorProblem GenerateValueExprAndFieldInit(DesignColumn designColumn, object valueObj, object value, string className, string fieldName, out CodeExpression valueExpr, out CodeExpression fieldInit)
		{
			DataColumn dataColumn = designColumn.DataColumn;
			valueExpr = null;
			fieldInit = null;
			if (dataColumn.DataType == typeof(char) || dataColumn.DataType == typeof(string) || dataColumn.DataType == typeof(decimal) || dataColumn.DataType == typeof(bool) || dataColumn.DataType == typeof(float) || dataColumn.DataType == typeof(double) || dataColumn.DataType == typeof(sbyte) || dataColumn.DataType == typeof(byte) || dataColumn.DataType == typeof(short) || dataColumn.DataType == typeof(ushort) || dataColumn.DataType == typeof(int) || dataColumn.DataType == typeof(uint) || dataColumn.DataType == typeof(long) || dataColumn.DataType == typeof(ulong))
			{
				valueExpr = CodeGenHelper.Primitive(valueObj);
			}
			else
			{
				valueExpr = CodeGenHelper.Field(CodeGenHelper.TypeExpr(CodeGenHelper.Type(className)), fieldName);
				if (dataColumn.DataType == typeof(byte[]))
				{
					fieldInit = CodeGenHelper.MethodCall(CodeGenHelper.GlobalTypeExpr(typeof(Convert)), "FromBase64String", CodeGenHelper.Primitive(value));
				}
				else if (dataColumn.DataType == typeof(DateTime))
				{
					fieldInit = CodeGenHelper.MethodCall(CodeGenHelper.GlobalTypeExpr(dataColumn.DataType), "Parse", CodeGenHelper.Primitive(((DateTime)valueObj).ToString("s", DateTimeFormatInfo.InvariantInfo)));
				}
				else if (dataColumn.DataType == typeof(TimeSpan))
				{
					fieldInit = CodeGenHelper.MethodCall(CodeGenHelper.GlobalTypeExpr(dataColumn.DataType), "Parse", CodeGenHelper.Primitive(valueObj.ToString()));
				}
				else
				{
					ConstructorInfo constructor = dataColumn.DataType.GetConstructor(new Type[]
					{
						typeof(string)
					});
					if (constructor == null)
					{
						return new DSGeneratorProblem(SR.GetString("CG_NoCtor1", new object[]
						{
							dataColumn.ColumnName,
							dataColumn.DataType.Name
						}), ProblemSeverity.NonFatalError, designColumn);
					}
					constructor.Invoke(new object[]
					{
						value
					});
					fieldInit = CodeGenHelper.New(CodeGenHelper.GlobalType(dataColumn.DataType), new CodeExpression[]
					{
						CodeGenHelper.Primitive(value)
					});
				}
			}
			return null;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00070968 File Offset: 0x0006EB68
		internal static string GetLanguageExtension(CodeDomProvider codeProvider)
		{
			if (codeProvider == null)
			{
				return string.Empty;
			}
			string text = "." + codeProvider.FileExtension;
			if (text.StartsWith("..", StringComparison.Ordinal))
			{
				text = text.Substring(1);
			}
			return text;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x000709A6 File Offset: 0x0006EBA6
		internal static bool IsGeneratingJSharpCode(CodeDomProvider codeProvider)
		{
			return StringUtil.EqualValue(CodeGenHelper.GetLanguageExtension(codeProvider), ".jsl");
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x000709B8 File Offset: 0x0006EBB8
		private static bool IsSqlType(Type type)
		{
			return type == typeof(SqlBinary) || type == typeof(SqlBoolean) || type == typeof(SqlByte) || type == typeof(SqlDateTime) || type == typeof(SqlDecimal) || type == typeof(SqlDouble) || type == typeof(SqlGuid) || type == typeof(SqlInt16) || type == typeof(SqlInt32) || type == typeof(SqlInt64) || type == typeof(SqlMoney) || type == typeof(SqlSingle) || type == typeof(SqlString);
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x00070AC4 File Offset: 0x0006ECC4
		private static CodeExpression GenerateUrtConvertExpression(CodeExpression sourceExpression, Type sourceUrtType, Type targetUrtType)
		{
			if (sourceUrtType == targetUrtType)
			{
				return sourceExpression;
			}
			if (sourceUrtType == typeof(object))
			{
				return CodeGenHelper.Cast(CodeGenHelper.GlobalType(targetUrtType), sourceExpression);
			}
			if (ConversionHelper.CanConvert(sourceUrtType, targetUrtType))
			{
				return new CodeMethodInvokeExpression(CodeGenHelper.GlobalTypeExpr("System.Convert"), ConversionHelper.GetConversionMethodName(sourceUrtType, targetUrtType), new CodeExpression[]
				{
					sourceExpression
				});
			}
			return new CodeCastExpression(CodeGenHelper.GlobalType(targetUrtType), new CodeMethodInvokeExpression(CodeGenHelper.GlobalTypeExpr("System.Convert"), "ChangeType", new CodeExpression[]
			{
				sourceExpression,
				CodeGenHelper.TypeOf(CodeGenHelper.GlobalType(targetUrtType))
			}));
		}
	}
}
