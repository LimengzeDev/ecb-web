using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B2 RID: 178
	internal static class DynamicUtils
	{
		// Token: 0x060008DD RID: 2269 RVA: 0x00020CC4 File Offset: 0x0001EEC4
		public static bool TryGetMember(this IDynamicMetaObjectProvider dynamicProvider, string name, out object value)
		{
			ValidationUtils.ArgumentNotNull(dynamicProvider, "dynamicProvider");
			GetMemberBinder innerBinder = (GetMemberBinder)DynamicUtils.BinderWrapper.GetMember(name, typeof(DynamicUtils));
			CallSite<Func<CallSite, object, object>> callSite = CallSite<Func<CallSite, object, object>>.Create(new DynamicUtils.NoThrowGetBinderMember(innerBinder));
			object obj = callSite.Target(callSite, dynamicProvider);
			if (!object.ReferenceEquals(obj, DynamicUtils.NoThrowExpressionVisitor.ErrorResult))
			{
				value = obj;
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00020D24 File Offset: 0x0001EF24
		public static bool TrySetMember(this IDynamicMetaObjectProvider dynamicProvider, string name, object value)
		{
			ValidationUtils.ArgumentNotNull(dynamicProvider, "dynamicProvider");
			SetMemberBinder innerBinder = (SetMemberBinder)DynamicUtils.BinderWrapper.SetMember(name, typeof(DynamicUtils));
			CallSite<Func<CallSite, object, object, object>> callSite = CallSite<Func<CallSite, object, object, object>>.Create(new DynamicUtils.NoThrowSetBinderMember(innerBinder));
			object objA = callSite.Target(callSite, dynamicProvider, value);
			return !object.ReferenceEquals(objA, DynamicUtils.NoThrowExpressionVisitor.ErrorResult);
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00020D7C File Offset: 0x0001EF7C
		public static IEnumerable<string> GetDynamicMemberNames(this IDynamicMetaObjectProvider dynamicProvider)
		{
			DynamicMetaObject metaObject = dynamicProvider.GetMetaObject(Expression.Constant(dynamicProvider));
			return metaObject.GetDynamicMemberNames();
		}

		// Token: 0x020000B3 RID: 179
		internal static class BinderWrapper
		{
			// Token: 0x060008E0 RID: 2272 RVA: 0x00020D9C File Offset: 0x0001EF9C
			private static void Init()
			{
				if (!DynamicUtils.BinderWrapper._init)
				{
					Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", false);
					if (type == null)
					{
						throw new InvalidOperationException("Could not resolve type '{0}'. You may need to add a reference to Microsoft.CSharp.dll to work with dynamic types.".FormatWith(CultureInfo.InvariantCulture, "Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"));
					}
					int[] values = new int[1];
					DynamicUtils.BinderWrapper._getCSharpArgumentInfoArray = DynamicUtils.BinderWrapper.CreateSharpArgumentInfoArray(values);
					DynamicUtils.BinderWrapper._setCSharpArgumentInfoArray = DynamicUtils.BinderWrapper.CreateSharpArgumentInfoArray(new int[]
					{
						0,
						3
					});
					DynamicUtils.BinderWrapper.CreateMemberCalls();
					DynamicUtils.BinderWrapper._init = true;
				}
			}

			// Token: 0x060008E1 RID: 2273 RVA: 0x00020E14 File Offset: 0x0001F014
			private static object CreateSharpArgumentInfoArray(params int[] values)
			{
				Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfoFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				Array array = Array.CreateInstance(type, values.Length);
				for (int i = 0; i < values.Length; i++)
				{
					MethodInfo method = type.GetMethod("Create", BindingFlags.Static | BindingFlags.Public, null, new Type[]
					{
						type2,
						typeof(string)
					}, null);
					MethodBase methodBase = method;
					object obj = null;
					object[] array2 = new object[2];
					array2[0] = 0;
					object value = methodBase.Invoke(obj, array2);
					array.SetValue(value, i);
				}
				return array;
			}

			// Token: 0x060008E2 RID: 2274 RVA: 0x00020EA8 File Offset: 0x0001F0A8
			private static void CreateMemberCalls()
			{
				Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpBinderFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				Type type3 = Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				Type type4 = typeof(IEnumerable<>).MakeGenericType(new Type[]
				{
					type
				});
				MethodInfo method = type3.GetMethod("GetMember", BindingFlags.Static | BindingFlags.Public, null, new Type[]
				{
					type2,
					typeof(string),
					typeof(Type),
					type4
				}, null);
				DynamicUtils.BinderWrapper._getMemberCall = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method);
				MethodInfo method2 = type3.GetMethod("SetMember", BindingFlags.Static | BindingFlags.Public, null, new Type[]
				{
					type2,
					typeof(string),
					typeof(Type),
					type4
				}, null);
				DynamicUtils.BinderWrapper._setMemberCall = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method2);
			}

			// Token: 0x060008E3 RID: 2275 RVA: 0x00020F9C File Offset: 0x0001F19C
			public static CallSiteBinder GetMember(string name, Type context)
			{
				DynamicUtils.BinderWrapper.Init();
				return (CallSiteBinder)DynamicUtils.BinderWrapper._getMemberCall(null, new object[]
				{
					0,
					name,
					context,
					DynamicUtils.BinderWrapper._getCSharpArgumentInfoArray
				});
			}

			// Token: 0x060008E4 RID: 2276 RVA: 0x00020FE0 File Offset: 0x0001F1E0
			public static CallSiteBinder SetMember(string name, Type context)
			{
				DynamicUtils.BinderWrapper.Init();
				return (CallSiteBinder)DynamicUtils.BinderWrapper._setMemberCall(null, new object[]
				{
					0,
					name,
					context,
					DynamicUtils.BinderWrapper._setCSharpArgumentInfoArray
				});
			}

			// Token: 0x040002DA RID: 730
			public const string CSharpAssemblyName = "Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x040002DB RID: 731
			private const string BinderTypeName = "Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x040002DC RID: 732
			private const string CSharpArgumentInfoTypeName = "Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x040002DD RID: 733
			private const string CSharpArgumentInfoFlagsTypeName = "Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfoFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x040002DE RID: 734
			private const string CSharpBinderFlagsTypeName = "Microsoft.CSharp.RuntimeBinder.CSharpBinderFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x040002DF RID: 735
			private static object _getCSharpArgumentInfoArray;

			// Token: 0x040002E0 RID: 736
			private static object _setCSharpArgumentInfoArray;

			// Token: 0x040002E1 RID: 737
			private static MethodCall<object, object> _getMemberCall;

			// Token: 0x040002E2 RID: 738
			private static MethodCall<object, object> _setMemberCall;

			// Token: 0x040002E3 RID: 739
			private static bool _init;
		}

		// Token: 0x020000B4 RID: 180
		internal class NoThrowGetBinderMember : GetMemberBinder
		{
			// Token: 0x060008E5 RID: 2277 RVA: 0x00021023 File Offset: 0x0001F223
			public NoThrowGetBinderMember(GetMemberBinder innerBinder) : base(innerBinder.Name, innerBinder.IgnoreCase)
			{
				this._innerBinder = innerBinder;
			}

			// Token: 0x060008E6 RID: 2278 RVA: 0x00021040 File Offset: 0x0001F240
			public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
			{
				DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, new DynamicMetaObject[0]);
				DynamicUtils.NoThrowExpressionVisitor noThrowExpressionVisitor = new DynamicUtils.NoThrowExpressionVisitor();
				Expression expression = noThrowExpressionVisitor.Visit(dynamicMetaObject.Expression);
				return new DynamicMetaObject(expression, dynamicMetaObject.Restrictions);
			}

			// Token: 0x040002E4 RID: 740
			private readonly GetMemberBinder _innerBinder;
		}

		// Token: 0x020000B5 RID: 181
		internal class NoThrowSetBinderMember : SetMemberBinder
		{
			// Token: 0x060008E7 RID: 2279 RVA: 0x00021081 File Offset: 0x0001F281
			public NoThrowSetBinderMember(SetMemberBinder innerBinder) : base(innerBinder.Name, innerBinder.IgnoreCase)
			{
				this._innerBinder = innerBinder;
			}

			// Token: 0x060008E8 RID: 2280 RVA: 0x0002109C File Offset: 0x0001F29C
			public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
			{
				DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, new DynamicMetaObject[]
				{
					value
				});
				DynamicUtils.NoThrowExpressionVisitor noThrowExpressionVisitor = new DynamicUtils.NoThrowExpressionVisitor();
				Expression expression = noThrowExpressionVisitor.Visit(dynamicMetaObject.Expression);
				return new DynamicMetaObject(expression, dynamicMetaObject.Restrictions);
			}

			// Token: 0x040002E5 RID: 741
			private readonly SetMemberBinder _innerBinder;
		}

		// Token: 0x020000B6 RID: 182
		internal class NoThrowExpressionVisitor : ExpressionVisitor
		{
			// Token: 0x060008E9 RID: 2281 RVA: 0x000210E6 File Offset: 0x0001F2E6
			protected override Expression VisitConditional(ConditionalExpression node)
			{
				if (node.IfFalse.NodeType == ExpressionType.Throw)
				{
					return Expression.Condition(node.Test, node.IfTrue, Expression.Constant(DynamicUtils.NoThrowExpressionVisitor.ErrorResult));
				}
				return base.VisitConditional(node);
			}

			// Token: 0x040002E6 RID: 742
			internal static readonly object ErrorResult = new object();
		}
	}
}
