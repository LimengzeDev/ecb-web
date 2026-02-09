using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001D3 RID: 467
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal static class ReflectionUtil
	{
		// Token: 0x06001781 RID: 6017 RVA: 0x00049948 File Offset: 0x00047B48
		public static void Reset<T>(T obj) where T : class
		{
			ReflectionUtil.ResetUtil<T>.ResetFn(obj);
		}

		// Token: 0x02000939 RID: 2361
		private static class ResetUtil<T> where T : class
		{
			// Token: 0x06006964 RID: 26980 RVA: 0x001770A4 File Offset: 0x001752A4
			private static Action<T> CreateResetFn()
			{
				Type typeFromHandle = typeof(T);
				DynamicMethod dynamicMethod = ReflectionUtil.ResetUtil<T>.CreateDynamicMethodWithAssert();
				ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
				FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!fieldInfo.IsInitOnly && !fieldInfo.IsDefined(typeof(DoNotResetAttribute)))
					{
						ilgenerator.Emit(OpCodes.Ldarg_0);
						ilgenerator.Emit(OpCodes.Ldflda, fieldInfo);
						ilgenerator.Emit(OpCodes.Initobj, fieldInfo.FieldType);
					}
				}
				ilgenerator.Emit(OpCodes.Ret);
				return (Action<T>)dynamicMethod.CreateDelegate(typeof(Action<T>));
			}

			// Token: 0x06006965 RID: 26981 RVA: 0x00177158 File Offset: 0x00175358
			[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
			private static DynamicMethod CreateDynamicMethodWithAssert()
			{
				Type typeFromHandle = typeof(T);
				return new DynamicMethod("Reset-" + typeFromHandle.Name, typeof(void), new Type[]
				{
					typeFromHandle
				}, typeFromHandle, true);
			}

			// Token: 0x04003799 RID: 14233
			internal static readonly Action<T> ResetFn = ReflectionUtil.ResetUtil<T>.CreateResetFn();
		}
	}
}
