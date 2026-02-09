using System;
using System.Reflection;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x02000094 RID: 148
	internal static class ReflectionUtil
	{
		// Token: 0x06000AEF RID: 2799 RVA: 0x00019CF4 File Offset: 0x00017EF4
		public static Func<T, object> CreateUpcastDelegate<T>(MethodInfo method)
		{
			MethodInfo method2 = typeof(ReflectionUtil).GetMethod("CreateUpcastDelegateImpl");
			MethodInfo methodInfo = method2.MakeGenericMethod(new Type[]
			{
				typeof(T),
				method.ReturnType
			});
			return (Func<T, object>)methodInfo.Invoke(null, new object[]
			{
				method
			});
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00019D70 File Offset: 0x00017F70
		public static Func<TSource, object> CreateUpcastDelegateImpl<TSource, TResult>(MethodInfo method)
		{
			Func<TSource, TResult> getter = (Func<TSource, TResult>)Delegate.CreateDelegate(typeof(Func<TSource, TResult>), null, method);
			return (TSource source) => getter(source);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00019DAC File Offset: 0x00017FAC
		public static Action<T, object> CreateDowncastDelegate<T>(MethodInfo method)
		{
			MethodInfo method2 = typeof(ReflectionUtil).GetMethod("CreateDowncastDelegateImpl");
			MethodInfo methodInfo = method2.MakeGenericMethod(new Type[]
			{
				typeof(T),
				method.GetParameters()[0].ParameterType
			});
			return (Action<T, object>)methodInfo.Invoke(null, new object[]
			{
				method
			});
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00019E30 File Offset: 0x00018030
		public static Action<TSource, object> CreateDowncastDelegateImpl<TSource, TParam>(MethodInfo method)
		{
			Action<TSource, TParam> call = (Action<TSource, TParam>)Delegate.CreateDelegate(typeof(Action<TSource, TParam>), null, method);
			return delegate(TSource source, object parameter)
			{
				call(source, (TParam)((object)parameter));
			};
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00019E6C File Offset: 0x0001806C
		public static Action<T, object> CreateDowncastDelegateIgnoringReturn<T>(MethodInfo method)
		{
			MethodInfo method2 = typeof(ReflectionUtil).GetMethod("CreateDowncastDelegateIgnoringReturnImpl");
			MethodInfo methodInfo = method2.MakeGenericMethod(new Type[]
			{
				typeof(T),
				method.GetParameters()[0].ParameterType,
				method.ReturnType
			});
			return (Action<T, object>)methodInfo.Invoke(null, new object[]
			{
				method
			});
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00019EF8 File Offset: 0x000180F8
		public static Action<TSource, object> CreateDowncastDelegateIgnoringReturnImpl<TSource, TParam, TReturn>(MethodInfo method)
		{
			Func<TSource, TParam, TReturn> call = (Func<TSource, TParam, TReturn>)Delegate.CreateDelegate(typeof(Func<TSource, TParam, TReturn>), null, method);
			return delegate(TSource source, object parameter)
			{
				call(source, (TParam)((object)parameter));
			};
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00019F34 File Offset: 0x00018134
		public static Func<IBuilder> CreateStaticUpcastDelegate(MethodInfo method)
		{
			MethodInfo method2 = typeof(ReflectionUtil).GetMethod("CreateStaticUpcastDelegateImpl");
			MethodInfo methodInfo = method2.MakeGenericMethod(new Type[]
			{
				method.ReturnType
			});
			return (Func<IBuilder>)methodInfo.Invoke(null, new object[]
			{
				method
			});
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00019FA8 File Offset: 0x000181A8
		public static Func<IBuilder> CreateStaticUpcastDelegateImpl<T>(MethodInfo method)
		{
			Func<T> call = (Func<T>)Delegate.CreateDelegate(typeof(Func<T>), null, method);
			return () => (IBuilder)((object)call());
		}
	}
}
