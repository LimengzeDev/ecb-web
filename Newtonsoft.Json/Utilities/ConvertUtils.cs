using System;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000C5 RID: 197
	internal static class ConvertUtils
	{
		// Token: 0x0600093E RID: 2366 RVA: 0x00022283 File Offset: 0x00020483
		public static TypeCode GetTypeCode(this IConvertible convertible)
		{
			return convertible.GetTypeCode();
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002228B File Offset: 0x0002048B
		public static TypeCode GetTypeCode(object o)
		{
			return System.Convert.GetTypeCode(o);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00022293 File Offset: 0x00020493
		public static TypeCode GetTypeCode(Type t)
		{
			return Type.GetTypeCode(t);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002229B File Offset: 0x0002049B
		public static IConvertible ToConvertible(object o)
		{
			return o as IConvertible;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000222A3 File Offset: 0x000204A3
		public static bool IsConvertible(object o)
		{
			return o is IConvertible;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000222AE File Offset: 0x000204AE
		public static bool IsConvertible(Type t)
		{
			return typeof(IConvertible).IsAssignableFrom(t);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000222C0 File Offset: 0x000204C0
		public static TimeSpan ParseTimeSpan(string input)
		{
			return TimeSpan.Parse(input, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00022300 File Offset: 0x00020500
		private static Func<object, object> CreateCastConverter(ConvertUtils.TypeConvertKey t)
		{
			MethodInfo method = t.TargetType.GetMethod("op_Implicit", new Type[]
			{
				t.InitialType
			});
			if (method == null)
			{
				method = t.TargetType.GetMethod("op_Explicit", new Type[]
				{
					t.InitialType
				});
			}
			if (method == null)
			{
				return null;
			}
			MethodCall<object, object> call = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method);
			return (object o) => call(null, new object[]
			{
				o
			});
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002238C File Offset: 0x0002058C
		public static object Convert(object initialValue, CultureInfo culture, Type targetType)
		{
			if (initialValue == null)
			{
				throw new ArgumentNullException("initialValue");
			}
			if (ReflectionUtils.IsNullableType(targetType))
			{
				targetType = Nullable.GetUnderlyingType(targetType);
			}
			Type type = initialValue.GetType();
			if (targetType == type)
			{
				return initialValue;
			}
			if (ConvertUtils.IsConvertible(initialValue) && ConvertUtils.IsConvertible(targetType))
			{
				if (targetType.IsEnum())
				{
					if (initialValue is string)
					{
						return Enum.Parse(targetType, initialValue.ToString(), true);
					}
					if (ConvertUtils.IsInteger(initialValue))
					{
						return Enum.ToObject(targetType, initialValue);
					}
				}
				return System.Convert.ChangeType(initialValue, targetType, culture);
			}
			if (initialValue is string && typeof(Type).IsAssignableFrom(targetType))
			{
				return Type.GetType((string)initialValue, true);
			}
			if (targetType.IsInterface() || targetType.IsGenericTypeDefinition() || targetType.IsAbstract())
			{
				throw new ArgumentException("Target type {0} is not a value type or a non-abstract class.".FormatWith(CultureInfo.InvariantCulture, targetType), "targetType");
			}
			if (initialValue is DateTime && targetType == typeof(DateTimeOffset))
			{
				return new DateTimeOffset((DateTime)initialValue);
			}
			if (initialValue is string)
			{
				if (targetType == typeof(Guid))
				{
					return new Guid((string)initialValue);
				}
				if (targetType == typeof(Uri))
				{
					return new Uri((string)initialValue, UriKind.RelativeOrAbsolute);
				}
				if (targetType == typeof(TimeSpan))
				{
					return ConvertUtils.ParseTimeSpan((string)initialValue);
				}
			}
			TypeConverter converter = ConvertUtils.GetConverter(type);
			if (converter != null && converter.CanConvertTo(targetType))
			{
				return converter.ConvertTo(null, culture, initialValue, targetType);
			}
			TypeConverter converter2 = ConvertUtils.GetConverter(targetType);
			if (converter2 != null && converter2.CanConvertFrom(type))
			{
				return converter2.ConvertFrom(null, culture, initialValue);
			}
			if (initialValue == DBNull.Value)
			{
				if (ReflectionUtils.IsNullable(targetType))
				{
					return ConvertUtils.EnsureTypeAssignable(null, type, targetType);
				}
				throw new Exception("Can not convert null {0} into non-nullable {1}.".FormatWith(CultureInfo.InvariantCulture, type, targetType));
			}
			else
			{
				if (initialValue is INullable)
				{
					return ConvertUtils.EnsureTypeAssignable(ConvertUtils.ToValue((INullable)initialValue), type, targetType);
				}
				throw new InvalidOperationException("Can not convert from {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, type, targetType));
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x000225A0 File Offset: 0x000207A0
		public static bool TryConvert(object initialValue, CultureInfo culture, Type targetType, out object convertedValue)
		{
			bool result;
			try
			{
				convertedValue = ConvertUtils.Convert(initialValue, culture, targetType);
				result = true;
			}
			catch
			{
				convertedValue = null;
				result = false;
			}
			return result;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x000225D4 File Offset: 0x000207D4
		public static object ConvertOrCast(object initialValue, CultureInfo culture, Type targetType)
		{
			if (targetType == typeof(object))
			{
				return initialValue;
			}
			if (initialValue == null && ReflectionUtils.IsNullable(targetType))
			{
				return null;
			}
			object result;
			if (ConvertUtils.TryConvert(initialValue, culture, targetType, out result))
			{
				return result;
			}
			return ConvertUtils.EnsureTypeAssignable(initialValue, ReflectionUtils.GetObjectType(initialValue), targetType);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00022620 File Offset: 0x00020820
		private static object EnsureTypeAssignable(object value, Type initialType, Type targetType)
		{
			Type type = (value != null) ? value.GetType() : null;
			if (value != null)
			{
				if (targetType.IsAssignableFrom(type))
				{
					return value;
				}
				Func<object, object> func = ConvertUtils.CastConverters.Get(new ConvertUtils.TypeConvertKey(type, targetType));
				if (func != null)
				{
					return func(value);
				}
			}
			else if (ReflectionUtils.IsNullable(targetType))
			{
				return null;
			}
			throw new ArgumentException("Could not cast or convert from {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, (initialType != null) ? initialType.ToString() : "{null}", targetType));
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002269C File Offset: 0x0002089C
		public static object ToValue(INullable nullableValue)
		{
			if (nullableValue == null)
			{
				return null;
			}
			if (nullableValue is SqlInt32)
			{
				return ConvertUtils.ToValue((SqlInt32)nullableValue);
			}
			if (nullableValue is SqlInt64)
			{
				return ConvertUtils.ToValue((SqlInt64)nullableValue);
			}
			if (nullableValue is SqlBoolean)
			{
				return ConvertUtils.ToValue((SqlBoolean)nullableValue);
			}
			if (nullableValue is SqlString)
			{
				return ConvertUtils.ToValue((SqlString)nullableValue);
			}
			if (nullableValue is SqlDateTime)
			{
				return ConvertUtils.ToValue((SqlDateTime)nullableValue);
			}
			throw new ArgumentException("Unsupported INullable type: {0}".FormatWith(CultureInfo.InvariantCulture, nullableValue.GetType()));
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00022745 File Offset: 0x00020945
		internal static TypeConverter GetConverter(Type t)
		{
			return JsonTypeReflector.GetTypeConverter(t);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00022750 File Offset: 0x00020950
		public static bool IsInteger(object value)
		{
			switch (ConvertUtils.GetTypeCode(value))
			{
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x04000302 RID: 770
		private static readonly ThreadSafeStore<ConvertUtils.TypeConvertKey, Func<object, object>> CastConverters = new ThreadSafeStore<ConvertUtils.TypeConvertKey, Func<object, object>>(new Func<ConvertUtils.TypeConvertKey, Func<object, object>>(ConvertUtils.CreateCastConverter));

		// Token: 0x020000C6 RID: 198
		internal struct TypeConvertKey : IEquatable<ConvertUtils.TypeConvertKey>
		{
			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x0600094E RID: 2382 RVA: 0x000227A9 File Offset: 0x000209A9
			public Type InitialType
			{
				get
				{
					return this._initialType;
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x0600094F RID: 2383 RVA: 0x000227B1 File Offset: 0x000209B1
			public Type TargetType
			{
				get
				{
					return this._targetType;
				}
			}

			// Token: 0x06000950 RID: 2384 RVA: 0x000227B9 File Offset: 0x000209B9
			public TypeConvertKey(Type initialType, Type targetType)
			{
				this._initialType = initialType;
				this._targetType = targetType;
			}

			// Token: 0x06000951 RID: 2385 RVA: 0x000227C9 File Offset: 0x000209C9
			public override int GetHashCode()
			{
				return this._initialType.GetHashCode() ^ this._targetType.GetHashCode();
			}

			// Token: 0x06000952 RID: 2386 RVA: 0x000227E2 File Offset: 0x000209E2
			public override bool Equals(object obj)
			{
				return obj is ConvertUtils.TypeConvertKey && this.Equals((ConvertUtils.TypeConvertKey)obj);
			}

			// Token: 0x06000953 RID: 2387 RVA: 0x000227FA File Offset: 0x000209FA
			public bool Equals(ConvertUtils.TypeConvertKey other)
			{
				return this._initialType == other._initialType && this._targetType == other._targetType;
			}

			// Token: 0x04000303 RID: 771
			private readonly Type _initialType;

			// Token: 0x04000304 RID: 772
			private readonly Type _targetType;
		}
	}
}
