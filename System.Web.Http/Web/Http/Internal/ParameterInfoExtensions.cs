using System;
using System.ComponentModel;
using System.Reflection;

namespace System.Web.Http.Internal
{
	// Token: 0x02000090 RID: 144
	internal static class ParameterInfoExtensions
	{
		// Token: 0x06000310 RID: 784 RVA: 0x0000C956 File Offset: 0x0000AB56
		public static TAttribute[] GetCustomAttributes<TAttribute>(this ParameterInfo parameterInfo, bool inherit) where TAttribute : class
		{
			if (parameterInfo == null)
			{
				throw Error.ArgumentNull("parameterInfo");
			}
			return (TAttribute[])parameterInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C97C File Offset: 0x0000AB7C
		public static bool TryGetDefaultValue(this ParameterInfo parameterInfo, out object value)
		{
			if (parameterInfo == null)
			{
				throw Error.ArgumentNull("parameterInfo");
			}
			object defaultValue = parameterInfo.DefaultValue;
			if (defaultValue != DBNull.Value)
			{
				value = defaultValue;
				return true;
			}
			DefaultValueAttribute[] array = (DefaultValueAttribute[])parameterInfo.GetCustomAttributes(typeof(DefaultValueAttribute), false);
			if (array == null || array.Length == 0)
			{
				value = null;
				return false;
			}
			value = array[0].Value;
			return true;
		}
	}
}
