using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000303 RID: 771
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class SupportsEventValidationAttribute : Attribute
	{
		// Token: 0x060023BC RID: 9148 RVA: 0x000744FC File Offset: 0x000726FC
		internal static bool SupportsEventValidation(Type type)
		{
			object obj = SupportsEventValidationAttribute._typesSupportsEventValidation[type];
			if (obj != null)
			{
				return (bool)obj;
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(SupportsEventValidationAttribute), false);
			bool flag = customAttributes != null && customAttributes.Length != 0;
			SupportsEventValidationAttribute._typesSupportsEventValidation[type] = flag;
			return flag;
		}

		// Token: 0x04001CC6 RID: 7366
		private static Hashtable _typesSupportsEventValidation = Hashtable.Synchronized(new Hashtable());
	}
}
