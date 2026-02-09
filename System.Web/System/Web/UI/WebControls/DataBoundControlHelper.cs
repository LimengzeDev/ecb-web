using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Web.Compilation;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003AD RID: 941
	internal static class DataBoundControlHelper
	{
		// Token: 0x06002D8B RID: 11659 RVA: 0x00094DC0 File Offset: 0x00092FC0
		public static Control FindControl(Control control, string controlID)
		{
			Control control2 = control;
			Control control3 = null;
			if (control == control.Page)
			{
				return control.FindControl(controlID);
			}
			while (control3 == null && control2 != control.Page)
			{
				control2 = control2.NamingContainer;
				if (control2 == null)
				{
					throw new HttpException(SR.GetString("DataBoundControlHelper_NoNamingContainer", new object[]
					{
						control.GetType().Name,
						control.ID
					}));
				}
				control3 = control2.FindControl(controlID);
			}
			return control3;
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x00094E30 File Offset: 0x00093030
		public static bool CompareStringArrays(string[] stringA, string[] stringB)
		{
			if (stringA == null && stringB == null)
			{
				return true;
			}
			if (stringA == null || stringB == null)
			{
				return false;
			}
			if (stringA.Length != stringB.Length)
			{
				return false;
			}
			for (int i = 0; i < stringA.Length; i++)
			{
				if (!string.Equals(stringA[i], stringB[i], StringComparison.Ordinal))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x00094E78 File Offset: 0x00093078
		internal static bool IsBindableType(Type type, bool enableEnums)
		{
			if (type == null)
			{
				return false;
			}
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType != null)
			{
				type = underlyingType;
			}
			if (type.IsPrimitive || type == typeof(string) || type == typeof(DateTime) || type == typeof(decimal) || type == typeof(Guid) || type == typeof(DateTimeOffset) || type == typeof(TimeSpan))
			{
				return true;
			}
			BindableTypeAttribute bindableTypeAttribute = (BindableTypeAttribute)TypeDescriptor.GetAttributes(type)[typeof(BindableTypeAttribute)];
			if (bindableTypeAttribute != null)
			{
				return bindableTypeAttribute.IsBindable;
			}
			return enableEnums && type.IsEnum;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x00094F4C File Offset: 0x0009314C
		internal static void ExtractValuesFromBindableControls(IOrderedDictionary dictionary, Control container)
		{
			IBindableControl bindableControl = container as IBindableControl;
			if (bindableControl != null)
			{
				bindableControl.ExtractValues(dictionary);
			}
			foreach (object obj in container.Controls)
			{
				Control container2 = (Control)obj;
				DataBoundControlHelper.ExtractValuesFromBindableControls(dictionary, container2);
			}
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x00094FB8 File Offset: 0x000931B8
		internal static void EnableDynamicData(INamingContainer control, string entityTypeName)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (DataBoundControlHelper.s_enableDynamicDataMethod == null)
			{
				Type type = Assembly.Load("System.Web.DynamicData, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35").GetType("System.Web.UI.DataControlExtensions");
				DataBoundControlHelper.s_enableDynamicDataMethod = type.GetMethod("EnableDynamicData", BindingFlags.Static | BindingFlags.Public, null, new Type[]
				{
					typeof(INamingContainer),
					typeof(Type)
				}, null);
			}
			Type type2 = BuildManager.GetType(entityTypeName, false);
			if (type2 != null)
			{
				DataBoundControlHelper.s_enableDynamicDataMethod.Invoke(null, new object[]
				{
					control,
					type2
				});
			}
		}

		// Token: 0x04001F8D RID: 8077
		private static MethodInfo s_enableDynamicDataMethod;
	}
}
