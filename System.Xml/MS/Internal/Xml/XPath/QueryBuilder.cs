using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000034 RID: 52
	internal sealed class QueryBuilder
	{
		// Token: 0x06000184 RID: 388 RVA: 0x00006062 File Offset: 0x00004262
		private void Reset()
		{
			this.parseDepth = 0;
			this.needContext = false;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006074 File Offset: 0x00004274
		private Query ProcessAxis(Axis root, QueryBuilder.Flags flags, out QueryBuilder.Props props)
		{
			if (root.Prefix.Length > 0)
			{
				this.needContext = true;
			}
			this.firstInput = null;
			Query query;
			Query query2;
			if (root.Input != null)
			{
				QueryBuilder.Flags flags2 = QueryBuilder.Flags.None;
				if ((flags & QueryBuilder.Flags.PosFilter) == QueryBuilder.Flags.None)
				{
					Axis axis = root.Input as Axis;
					if (axis != null && root.TypeOfAxis == Axis.AxisType.Child && axis.TypeOfAxis == Axis.AxisType.DescendantOrSelf && axis.NodeType == XPathNodeType.All)
					{
						Query qyParent;
						if (axis.Input != null)
						{
							qyParent = this.ProcessNode(axis.Input, QueryBuilder.Flags.SmartDesc, out props);
						}
						else
						{
							qyParent = new ContextQuery();
							props = QueryBuilder.Props.None;
						}
						query = new DescendantQuery(qyParent, root.Name, root.Prefix, root.NodeType, false, axis.AbbrAxis);
						if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
						{
							query = new DocumentOrderQuery(query);
						}
						props |= QueryBuilder.Props.NonFlat;
						return query;
					}
					if (root.TypeOfAxis == Axis.AxisType.Descendant || root.TypeOfAxis == Axis.AxisType.DescendantOrSelf)
					{
						flags2 |= QueryBuilder.Flags.SmartDesc;
					}
				}
				query2 = this.ProcessNode(root.Input, flags2, out props);
			}
			else
			{
				query2 = new ContextQuery();
				props = QueryBuilder.Props.None;
			}
			switch (root.TypeOfAxis)
			{
			case Axis.AxisType.Ancestor:
				query = new XPathAncestorQuery(query2, root.Name, root.Prefix, root.NodeType, false);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.AncestorOrSelf:
				query = new XPathAncestorQuery(query2, root.Name, root.Prefix, root.NodeType, true);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.Attribute:
				query = new AttributeQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			case Axis.AxisType.Child:
				if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
				{
					query = new CacheChildrenQuery(query2, root.Name, root.Prefix, root.NodeType);
				}
				else
				{
					query = new ChildrenQuery(query2, root.Name, root.Prefix, root.NodeType);
				}
				break;
			case Axis.AxisType.Descendant:
				if ((flags & QueryBuilder.Flags.SmartDesc) != QueryBuilder.Flags.None)
				{
					query = new DescendantOverDescendantQuery(query2, false, root.Name, root.Prefix, root.NodeType, false);
				}
				else
				{
					query = new DescendantQuery(query2, root.Name, root.Prefix, root.NodeType, false, false);
					if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
					{
						query = new DocumentOrderQuery(query);
					}
				}
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.DescendantOrSelf:
				if ((flags & QueryBuilder.Flags.SmartDesc) != QueryBuilder.Flags.None)
				{
					query = new DescendantOverDescendantQuery(query2, true, root.Name, root.Prefix, root.NodeType, root.AbbrAxis);
				}
				else
				{
					query = new DescendantQuery(query2, root.Name, root.Prefix, root.NodeType, true, root.AbbrAxis);
					if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
					{
						query = new DocumentOrderQuery(query);
					}
				}
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.Following:
				query = new FollowingQuery(query2, root.Name, root.Prefix, root.NodeType);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.FollowingSibling:
				query = new FollSiblingQuery(query2, root.Name, root.Prefix, root.NodeType);
				if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
				{
					query = new DocumentOrderQuery(query);
				}
				break;
			case Axis.AxisType.Namespace:
				if ((root.NodeType == XPathNodeType.All || root.NodeType == XPathNodeType.Element || root.NodeType == XPathNodeType.Attribute) && root.Prefix.Length == 0)
				{
					query = new NamespaceQuery(query2, root.Name, root.Prefix, root.NodeType);
				}
				else
				{
					query = new EmptyQuery();
				}
				break;
			case Axis.AxisType.Parent:
				query = new ParentQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			case Axis.AxisType.Preceding:
				query = new PrecedingQuery(query2, root.Name, root.Prefix, root.NodeType);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.PrecedingSibling:
				query = new PreSiblingQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			case Axis.AxisType.Self:
				query = new XPathSelfQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			default:
				throw XPathException.Create("Xp_NotSupported", this.query);
			}
			return query;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006437 File Offset: 0x00004637
		private bool CanBeNumber(Query q)
		{
			return q.StaticType == XPathResultType.Any || q.StaticType == XPathResultType.Number;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006450 File Offset: 0x00004650
		private Query ProcessFilter(Filter root, QueryBuilder.Flags flags, out QueryBuilder.Props props)
		{
			bool flag = (flags & QueryBuilder.Flags.Filter) == QueryBuilder.Flags.None;
			QueryBuilder.Props props2;
			Query query = this.ProcessNode(root.Condition, QueryBuilder.Flags.None, out props2);
			if (this.CanBeNumber(query) || (props2 & (QueryBuilder.Props)6) != QueryBuilder.Props.None)
			{
				props2 |= QueryBuilder.Props.HasPosition;
				flags |= QueryBuilder.Flags.PosFilter;
			}
			flags &= (QueryBuilder.Flags)(-2);
			Query query2 = this.ProcessNode(root.Input, flags | QueryBuilder.Flags.Filter, out props);
			if (root.Input.Type != AstNode.AstType.Filter)
			{
				props &= (QueryBuilder.Props)(-2);
			}
			if ((props2 & QueryBuilder.Props.HasPosition) != QueryBuilder.Props.None)
			{
				props |= QueryBuilder.Props.PosFilter;
			}
			FilterQuery filterQuery = query2 as FilterQuery;
			if (filterQuery != null && (props2 & QueryBuilder.Props.HasPosition) == QueryBuilder.Props.None && filterQuery.Condition.StaticType != XPathResultType.Any)
			{
				Query query3 = filterQuery.Condition;
				if (query3.StaticType == XPathResultType.Number)
				{
					query3 = new LogicalExpr(Operator.Op.EQ, new NodeFunctions(Function.FunctionType.FuncPosition, null), query3);
				}
				query = new BooleanExpr(Operator.Op.AND, query3, query);
				query2 = filterQuery.qyInput;
			}
			if ((props & QueryBuilder.Props.PosFilter) != QueryBuilder.Props.None && query2 is DocumentOrderQuery)
			{
				query2 = ((DocumentOrderQuery)query2).input;
			}
			if (this.firstInput == null)
			{
				this.firstInput = (query2 as BaseAxisQuery);
			}
			bool flag2 = (query2.Properties & QueryProps.Merge) > QueryProps.None;
			bool flag3 = (query2.Properties & QueryProps.Reverse) > QueryProps.None;
			if ((props2 & QueryBuilder.Props.HasPosition) != QueryBuilder.Props.None)
			{
				if (flag3)
				{
					query2 = new ReversePositionQuery(query2);
				}
				else if ((props2 & QueryBuilder.Props.HasLast) != QueryBuilder.Props.None)
				{
					query2 = new ForwardPositionQuery(query2);
				}
			}
			if (flag && this.firstInput != null)
			{
				if (flag2 && (props & QueryBuilder.Props.PosFilter) != QueryBuilder.Props.None)
				{
					query2 = new FilterQuery(query2, query, false);
					Query qyInput = this.firstInput.qyInput;
					if (!(qyInput is ContextQuery))
					{
						this.firstInput.qyInput = new ContextQuery();
						this.firstInput = null;
						return new MergeFilterQuery(qyInput, query2);
					}
					this.firstInput = null;
					return query2;
				}
				else
				{
					this.firstInput = null;
				}
			}
			return new FilterQuery(query2, query, (props2 & QueryBuilder.Props.HasPosition) == QueryBuilder.Props.None);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000065F0 File Offset: 0x000047F0
		private Query ProcessOperator(Operator root, out QueryBuilder.Props props)
		{
			QueryBuilder.Props props2;
			Query query = this.ProcessNode(root.Operand1, QueryBuilder.Flags.None, out props2);
			QueryBuilder.Props props3;
			Query query2 = this.ProcessNode(root.Operand2, QueryBuilder.Flags.None, out props3);
			props = (props2 | props3);
			switch (root.OperatorType)
			{
			case Operator.Op.OR:
			case Operator.Op.AND:
				return new BooleanExpr(root.OperatorType, query, query2);
			case Operator.Op.EQ:
			case Operator.Op.NE:
			case Operator.Op.LT:
			case Operator.Op.LE:
			case Operator.Op.GT:
			case Operator.Op.GE:
				return new LogicalExpr(root.OperatorType, query, query2);
			case Operator.Op.PLUS:
			case Operator.Op.MINUS:
			case Operator.Op.MUL:
			case Operator.Op.DIV:
			case Operator.Op.MOD:
				return new NumericExpr(root.OperatorType, query, query2);
			case Operator.Op.UNION:
				props |= QueryBuilder.Props.NonFlat;
				return new UnionExpr(query, query2);
			default:
				return null;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000066A6 File Offset: 0x000048A6
		private Query ProcessVariable(Variable root)
		{
			this.needContext = true;
			if (!this.allowVar)
			{
				throw XPathException.Create("Xp_InvalidKeyPattern", this.query);
			}
			return new VariableQuery(root.Localname, root.Prefix);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000066DC File Offset: 0x000048DC
		private Query ProcessFunction(Function root, out QueryBuilder.Props props)
		{
			props = QueryBuilder.Props.None;
			switch (root.TypeOfFunction)
			{
			case Function.FunctionType.FuncLast:
			{
				Query result = new NodeFunctions(root.TypeOfFunction, null);
				props |= QueryBuilder.Props.HasLast;
				return result;
			}
			case Function.FunctionType.FuncPosition:
			{
				Query result = new NodeFunctions(root.TypeOfFunction, null);
				props |= QueryBuilder.Props.HasPosition;
				return result;
			}
			case Function.FunctionType.FuncCount:
				return new NodeFunctions(Function.FunctionType.FuncCount, this.ProcessNode((AstNode)root.ArgumentList[0], QueryBuilder.Flags.None, out props));
			case Function.FunctionType.FuncID:
			{
				Query result = new IDQuery(this.ProcessNode((AstNode)root.ArgumentList[0], QueryBuilder.Flags.None, out props));
				props |= QueryBuilder.Props.NonFlat;
				return result;
			}
			case Function.FunctionType.FuncLocalName:
			case Function.FunctionType.FuncNameSpaceUri:
			case Function.FunctionType.FuncName:
				if (root.ArgumentList != null && root.ArgumentList.Count > 0)
				{
					return new NodeFunctions(root.TypeOfFunction, this.ProcessNode((AstNode)root.ArgumentList[0], QueryBuilder.Flags.None, out props));
				}
				return new NodeFunctions(root.TypeOfFunction, null);
			case Function.FunctionType.FuncString:
			case Function.FunctionType.FuncConcat:
			case Function.FunctionType.FuncStartsWith:
			case Function.FunctionType.FuncContains:
			case Function.FunctionType.FuncSubstringBefore:
			case Function.FunctionType.FuncSubstringAfter:
			case Function.FunctionType.FuncSubstring:
			case Function.FunctionType.FuncStringLength:
			case Function.FunctionType.FuncNormalize:
			case Function.FunctionType.FuncTranslate:
				return new StringFunctions(root.TypeOfFunction, this.ProcessArguments(root.ArgumentList, out props));
			case Function.FunctionType.FuncBoolean:
			case Function.FunctionType.FuncNot:
			case Function.FunctionType.FuncLang:
				return new BooleanFunctions(root.TypeOfFunction, this.ProcessNode((AstNode)root.ArgumentList[0], QueryBuilder.Flags.None, out props));
			case Function.FunctionType.FuncNumber:
			case Function.FunctionType.FuncSum:
			case Function.FunctionType.FuncFloor:
			case Function.FunctionType.FuncCeiling:
			case Function.FunctionType.FuncRound:
				if (root.ArgumentList != null && root.ArgumentList.Count > 0)
				{
					return new NumberFunctions(root.TypeOfFunction, this.ProcessNode((AstNode)root.ArgumentList[0], QueryBuilder.Flags.None, out props));
				}
				return new NumberFunctions(Function.FunctionType.FuncNumber, null);
			case Function.FunctionType.FuncTrue:
			case Function.FunctionType.FuncFalse:
				return new BooleanFunctions(root.TypeOfFunction, null);
			case Function.FunctionType.FuncUserDefined:
			{
				this.needContext = true;
				if (!this.allowCurrent && root.Name == "current" && root.Prefix.Length == 0)
				{
					throw XPathException.Create("Xp_CurrentNotAllowed");
				}
				if (!this.allowKey && root.Name == "key" && root.Prefix.Length == 0)
				{
					throw XPathException.Create("Xp_InvalidKeyPattern", this.query);
				}
				Query result = new FunctionQuery(root.Prefix, root.Name, this.ProcessArguments(root.ArgumentList, out props));
				props |= QueryBuilder.Props.NonFlat;
				return result;
			}
			default:
				throw XPathException.Create("Xp_NotSupported", this.query);
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006960 File Offset: 0x00004B60
		private List<Query> ProcessArguments(ArrayList args, out QueryBuilder.Props props)
		{
			int num = (args != null) ? args.Count : 0;
			List<Query> list = new List<Query>(num);
			props = QueryBuilder.Props.None;
			for (int i = 0; i < num; i++)
			{
				QueryBuilder.Props props2;
				list.Add(this.ProcessNode((AstNode)args[i], QueryBuilder.Flags.None, out props2));
				props |= props2;
			}
			return list;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000069B4 File Offset: 0x00004BB4
		private Query ProcessNode(AstNode root, QueryBuilder.Flags flags, out QueryBuilder.Props props)
		{
			int num = this.parseDepth + 1;
			this.parseDepth = num;
			if (num > 1024)
			{
				throw XPathException.Create("Xp_QueryTooComplex");
			}
			Query result = null;
			props = QueryBuilder.Props.None;
			switch (root.Type)
			{
			case AstNode.AstType.Axis:
				result = this.ProcessAxis((Axis)root, flags, out props);
				break;
			case AstNode.AstType.Operator:
				result = this.ProcessOperator((Operator)root, out props);
				break;
			case AstNode.AstType.Filter:
				result = this.ProcessFilter((Filter)root, flags, out props);
				break;
			case AstNode.AstType.ConstantOperand:
				result = new OperandQuery(((Operand)root).OperandValue);
				break;
			case AstNode.AstType.Function:
				result = this.ProcessFunction((Function)root, out props);
				break;
			case AstNode.AstType.Group:
				result = new GroupQuery(this.ProcessNode(((Group)root).GroupNode, QueryBuilder.Flags.None, out props));
				break;
			case AstNode.AstType.Root:
				result = new AbsoluteQuery();
				break;
			case AstNode.AstType.Variable:
				result = this.ProcessVariable((Variable)root);
				break;
			}
			this.parseDepth--;
			return result;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006AB0 File Offset: 0x00004CB0
		private Query Build(AstNode root, string query)
		{
			this.Reset();
			this.query = query;
			QueryBuilder.Props props;
			return this.ProcessNode(root, QueryBuilder.Flags.None, out props);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006AD6 File Offset: 0x00004CD6
		internal Query Build(string query, bool allowVar, bool allowKey)
		{
			this.allowVar = allowVar;
			this.allowKey = allowKey;
			this.allowCurrent = true;
			return this.Build(XPathParser.ParseXPathExpresion(query), query);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006AFC File Offset: 0x00004CFC
		internal Query Build(string query, out bool needContext)
		{
			Query result = this.Build(query, true, true);
			needContext = this.needContext;
			return result;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006B1C File Offset: 0x00004D1C
		internal Query BuildPatternQuery(string query, bool allowVar, bool allowKey)
		{
			this.allowVar = allowVar;
			this.allowKey = allowKey;
			this.allowCurrent = false;
			return this.Build(XPathParser.ParseXPathPattern(query), query);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006B40 File Offset: 0x00004D40
		internal Query BuildPatternQuery(string query, out bool needContext)
		{
			Query result = this.BuildPatternQuery(query, true, true);
			needContext = this.needContext;
			return result;
		}

		// Token: 0x040000B5 RID: 181
		private string query;

		// Token: 0x040000B6 RID: 182
		private bool allowVar;

		// Token: 0x040000B7 RID: 183
		private bool allowKey;

		// Token: 0x040000B8 RID: 184
		private bool allowCurrent;

		// Token: 0x040000B9 RID: 185
		private bool needContext;

		// Token: 0x040000BA RID: 186
		private BaseAxisQuery firstInput;

		// Token: 0x040000BB RID: 187
		private int parseDepth;

		// Token: 0x040000BC RID: 188
		private const int MaxParseDepth = 1024;

		// Token: 0x02000300 RID: 768
		private enum Flags
		{
			// Token: 0x0400140E RID: 5134
			None,
			// Token: 0x0400140F RID: 5135
			SmartDesc,
			// Token: 0x04001410 RID: 5136
			PosFilter,
			// Token: 0x04001411 RID: 5137
			Filter = 4
		}

		// Token: 0x02000301 RID: 769
		private enum Props
		{
			// Token: 0x04001413 RID: 5139
			None,
			// Token: 0x04001414 RID: 5140
			PosFilter,
			// Token: 0x04001415 RID: 5141
			HasPosition,
			// Token: 0x04001416 RID: 5142
			HasLast = 4,
			// Token: 0x04001417 RID: 5143
			NonFlat = 8
		}
	}
}
