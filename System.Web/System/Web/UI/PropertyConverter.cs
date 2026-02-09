using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x020002F1 RID: 753
	public static class PropertyConverter
	{
		// Token: 0x060022F3 RID: 8947 RVA: 0x00071CC8 File Offset: 0x0006FEC8
		public static object EnumFromString(Type enumType, string value)
		{
			object result;
			try
			{
				result = Enum.Parse(enumType, value, true);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x00071CF8 File Offset: 0x0006FEF8
		public static string EnumToString(Type enumType, object enumValue)
		{
			string text = Enum.Format(enumType, enumValue, "G");
			return text.Replace('_', '-');
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x00071D1C File Offset: 0x0006FF1C
		public static object ObjectFromString(Type objType, MemberInfo propertyInfo, string value)
		{
			if (value == null)
			{
				return null;
			}
			if (objType.Equals(typeof(bool)) && value.Length == 0)
			{
				return null;
			}
			bool flag = true;
			object obj = null;
			try
			{
				if (objType.IsEnum)
				{
					flag = false;
					obj = PropertyConverter.EnumFromString(objType, value);
				}
				else if (objType.Equals(typeof(string)))
				{
					flag = false;
					obj = value;
				}
				else
				{
					PropertyDescriptor propertyDescriptor = null;
					if (propertyInfo != null)
					{
						propertyDescriptor = TypeDescriptor.GetProperties(propertyInfo.ReflectedType)[propertyInfo.Name];
					}
					if (propertyDescriptor != null)
					{
						TypeConverter converter = propertyDescriptor.Converter;
						if (converter != null && converter.CanConvertFrom(typeof(string)))
						{
							flag = false;
							obj = converter.ConvertFromInvariantString(value);
						}
					}
				}
			}
			catch
			{
			}
			if (flag)
			{
				MethodInfo method = objType.GetMethod("Parse", PropertyConverter.s_parseMethodTypesWithSOP);
				if (method != null)
				{
					object[] parameters = new object[]
					{
						value,
						CultureInfo.InvariantCulture
					};
					try
					{
						obj = Util.InvokeMethod(method, null, parameters);
						goto IL_11F;
					}
					catch
					{
						goto IL_11F;
					}
				}
				method = objType.GetMethod("Parse", PropertyConverter.s_parseMethodTypes);
				if (method != null)
				{
					object[] parameters2 = new object[]
					{
						value
					};
					try
					{
						obj = Util.InvokeMethod(method, null, parameters2);
					}
					catch
					{
					}
				}
			}
			IL_11F:
			if (obj == null)
			{
				throw new HttpException(SR.GetString("Type_not_creatable_from_string", new object[]
				{
					objType.FullName,
					value,
					propertyInfo.Name
				}));
			}
			return obj;
		}

		// Token: 0x04001C8D RID: 7309
		private static readonly Type[] s_parseMethodTypes = new Type[]
		{
			typeof(string)
		};

		// Token: 0x04001C8E RID: 7310
		private static readonly Type[] s_parseMethodTypesWithSOP = new Type[]
		{
			typeof(string),
			typeof(IServiceProvider)
		};
	}
}
