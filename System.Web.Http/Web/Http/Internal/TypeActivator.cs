using System;
using System.Linq.Expressions;

namespace System.Web.Http.Internal
{
	// Token: 0x02000059 RID: 89
	internal static class TypeActivator
	{
		// Token: 0x06000214 RID: 532 RVA: 0x00009368 File Offset: 0x00007568
		public static Func<TBase> Create<TBase>(Type instanceType) where TBase : class
		{
			NewExpression body = Expression.New(instanceType);
			return Expression.Lambda<Func<TBase>>(body, new ParameterExpression[0]).Compile();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000938D File Offset: 0x0000758D
		public static Func<TInstance> Create<TInstance>() where TInstance : class
		{
			return TypeActivator.Create<TInstance>(typeof(TInstance));
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000939E File Offset: 0x0000759E
		public static Func<object> Create(Type instanceType)
		{
			return TypeActivator.Create<object>(instanceType);
		}
	}
}
