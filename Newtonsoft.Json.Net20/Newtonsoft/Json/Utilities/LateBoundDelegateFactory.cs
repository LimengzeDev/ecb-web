using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000071 RID: 113
	internal static class LateBoundDelegateFactory
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x0001642C File Offset: 0x0001462C
		public static System.Func<T, object> CreateGet<T>(MemberInfo memberInfo)
		{
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			if (propertyInfo != null)
			{
				return LateBoundDelegateFactory.CreateGet<T>(propertyInfo);
			}
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo != null)
			{
				return LateBoundDelegateFactory.CreateGet<T>(fieldInfo);
			}
			throw new Exception("Could not create getter for {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				memberInfo
			}));
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001648C File Offset: 0x0001468C
		private static DynamicMethod CreateDynamicMethod(string name, Type returnType, Type[] parameterTypes, Type owner)
		{
			return (!owner.IsInterface) ? new DynamicMethod(name, returnType, parameterTypes, owner, true) : new DynamicMethod(name, returnType, parameterTypes, null, true);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000164C4 File Offset: 0x000146C4
		public static System.Action<T, object> CreateSet<T>(MemberInfo memberInfo)
		{
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			if (propertyInfo != null)
			{
				return LateBoundDelegateFactory.CreateSet<T>(propertyInfo);
			}
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo != null)
			{
				return LateBoundDelegateFactory.CreateSet<T>(fieldInfo);
			}
			throw new Exception("Could not create setter for {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				memberInfo
			}));
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00016524 File Offset: 0x00014724
		public static MemberHandler<object> CreateMethodHandler(MethodBase method)
		{
			DynamicMethod dynamicMethod = LateBoundDelegateFactory.CreateDynamicMethod(method.ToString(), typeof(object), new Type[]
			{
				typeof(object),
				typeof(object[])
			}, method.DeclaringType);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ParameterInfo[] parameters = method.GetParameters();
			Label label = ilgenerator.DefineLabel();
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.Emit(OpCodes.Ldlen);
			ilgenerator.Emit(OpCodes.Ldc_I4, parameters.Length);
			ilgenerator.Emit(OpCodes.Beq, label);
			ilgenerator.Emit(OpCodes.Newobj, typeof(TargetParameterCountException).GetConstructor(Type.EmptyTypes));
			ilgenerator.Emit(OpCodes.Throw);
			ilgenerator.MarkLabel(label);
			if (!method.IsConstructor)
			{
				ilgenerator.PushInstance(method.DeclaringType);
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				ilgenerator.Emit(OpCodes.Ldarg_1);
				ilgenerator.Emit(OpCodes.Ldc_I4, i);
				ilgenerator.Emit(OpCodes.Ldelem_Ref);
				ilgenerator.UnboxIfNeeded(parameters[i].ParameterType);
			}
			if (method.IsConstructor)
			{
				ilgenerator.Emit(OpCodes.Newobj, (ConstructorInfo)method);
			}
			else if (method.IsFinal || !method.IsVirtual)
			{
				ilgenerator.Emit(OpCodes.Call, (MethodInfo)method);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Callvirt, (MethodInfo)method);
			}
			Type type = method.IsConstructor ? method.DeclaringType : ((MethodInfo)method).ReturnType;
			if (type != typeof(void))
			{
				ilgenerator.BoxIfNeeded(type);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Ldnull);
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (MemberHandler<object>)dynamicMethod.CreateDelegate(typeof(MemberHandler<object>));
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00016720 File Offset: 0x00014920
		public static System.Func<object> CreateDefaultConstructor(Type type)
		{
			DynamicMethod dynamicMethod = LateBoundDelegateFactory.CreateDynamicMethod("Create" + type.FullName, typeof(object), Type.EmptyTypes, type);
			dynamicMethod.InitLocals = true;
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (type.IsValueType)
			{
				ilgenerator.DeclareLocal(type);
				ilgenerator.Emit(OpCodes.Ldloc_0);
				ilgenerator.Emit(OpCodes.Box, type);
			}
			else
			{
				ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
				if (constructor == null)
				{
					throw new Exception("Could not get constructor for {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						type
					}));
				}
				ilgenerator.Emit(OpCodes.Newobj, constructor);
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (System.Func<object>)dynamicMethod.CreateDelegate(typeof(System.Func<object>));
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000167FC File Offset: 0x000149FC
		public static System.Func<T, object> CreateGet<T>(PropertyInfo propertyInfo)
		{
			MethodInfo getMethod = propertyInfo.GetGetMethod(true);
			if (getMethod == null)
			{
				throw new Exception("Property '{0}' does not have a getter.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					propertyInfo.Name
				}));
			}
			DynamicMethod dynamicMethod = LateBoundDelegateFactory.CreateDynamicMethod("Get" + propertyInfo.Name, typeof(T), new Type[]
			{
				typeof(object)
			}, propertyInfo.DeclaringType);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!getMethod.IsStatic)
			{
				ilgenerator.PushInstance(propertyInfo.DeclaringType);
			}
			if (getMethod.IsFinal || !getMethod.IsVirtual)
			{
				ilgenerator.Emit(OpCodes.Call, getMethod);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Callvirt, getMethod);
			}
			ilgenerator.BoxIfNeeded(propertyInfo.PropertyType);
			ilgenerator.Emit(OpCodes.Ret);
			return (System.Func<T, object>)dynamicMethod.CreateDelegate(typeof(System.Func<T, object>));
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00016908 File Offset: 0x00014B08
		private static void PushInstance(this ILGenerator generator, Type type)
		{
			generator.Emit(OpCodes.Ldarg_0);
			if (type.IsValueType)
			{
				generator.Emit(OpCodes.Unbox, type);
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001692C File Offset: 0x00014B2C
		private static void BoxIfNeeded(this ILGenerator generator, Type type)
		{
			if (type.IsValueType)
			{
				generator.Emit(OpCodes.Box, type);
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00016948 File Offset: 0x00014B48
		private static void UnboxIfNeeded(this ILGenerator generator, Type type)
		{
			if (type.IsValueType)
			{
				generator.Emit(OpCodes.Unbox_Any, type);
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00016964 File Offset: 0x00014B64
		public static System.Func<T, object> CreateGet<T>(FieldInfo fieldInfo)
		{
			DynamicMethod dynamicMethod = LateBoundDelegateFactory.CreateDynamicMethod("Get" + fieldInfo.Name, typeof(T), new Type[]
			{
				typeof(object)
			}, fieldInfo.DeclaringType);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!fieldInfo.IsStatic)
			{
				ilgenerator.PushInstance(fieldInfo.DeclaringType);
			}
			ilgenerator.Emit(OpCodes.Ldfld, fieldInfo);
			ilgenerator.BoxIfNeeded(fieldInfo.FieldType);
			ilgenerator.Emit(OpCodes.Ret);
			return (System.Func<T, object>)dynamicMethod.CreateDelegate(typeof(System.Func<T, object>));
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00016A0C File Offset: 0x00014C0C
		public static System.Action<T, object> CreateSet<T>(FieldInfo fieldInfo)
		{
			DynamicMethod dynamicMethod = LateBoundDelegateFactory.CreateDynamicMethod("Set" + fieldInfo.Name, null, new Type[]
			{
				typeof(object),
				typeof(object)
			}, fieldInfo.DeclaringType);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!fieldInfo.IsStatic)
			{
				ilgenerator.PushInstance(fieldInfo.DeclaringType);
			}
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.UnboxIfNeeded(fieldInfo.FieldType);
			ilgenerator.Emit(OpCodes.Stfld, fieldInfo);
			ilgenerator.Emit(OpCodes.Ret);
			return (System.Action<T, object>)dynamicMethod.CreateDelegate(typeof(System.Action<T, object>));
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00016AC8 File Offset: 0x00014CC8
		public static System.Action<T, object> CreateSet<T>(PropertyInfo propertyInfo)
		{
			MethodInfo setMethod = propertyInfo.GetSetMethod(true);
			DynamicMethod dynamicMethod = LateBoundDelegateFactory.CreateDynamicMethod("Set" + propertyInfo.Name, null, new Type[]
			{
				typeof(object),
				typeof(object)
			}, propertyInfo.DeclaringType);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!setMethod.IsStatic)
			{
				ilgenerator.PushInstance(propertyInfo.DeclaringType);
			}
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.UnboxIfNeeded(propertyInfo.PropertyType);
			if (setMethod.IsFinal || !setMethod.IsVirtual)
			{
				ilgenerator.Emit(OpCodes.Call, setMethod);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Callvirt, setMethod);
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (System.Action<T, object>)dynamicMethod.CreateDelegate(typeof(System.Action<T, object>));
		}
	}
}
