using System;
using System.ComponentModel;
using System.Reflection;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002F3 RID: 755
	internal sealed class PropertyMapper
	{
		// Token: 0x06002305 RID: 8965 RVA: 0x000031C1 File Offset: 0x000013C1
		private PropertyMapper()
		{
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x00071F64 File Offset: 0x00070164
		internal static MemberInfo GetMemberInfo(Type ctrlType, string name, out string nameForCodeGen)
		{
			Type type = ctrlType;
			PropertyInfo propertyInfo = null;
			FieldInfo fieldInfo = null;
			string text = PropertyMapper.MapNameToPropertyName(name);
			nameForCodeGen = null;
			int i = 0;
			while (i < text.Length)
			{
				int num = text.IndexOf('.', i);
				string text2;
				if (num < 0)
				{
					text2 = text.Substring(i);
					i = text.Length;
				}
				else
				{
					text2 = text.Substring(i, num - i);
					i = num + 1;
				}
				BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
				try
				{
					propertyInfo = TargetFrameworkUtil.GetProperty(type, text2, bindingFlags, null, null, false);
				}
				catch (AmbiguousMatchException)
				{
					bindingFlags |= BindingFlags.DeclaredOnly;
					propertyInfo = TargetFrameworkUtil.GetProperty(type, text2, bindingFlags, null, null, false);
				}
				if (propertyInfo == null)
				{
					fieldInfo = TargetFrameworkUtil.GetField(type, text2, bindingFlags);
					if (fieldInfo == null)
					{
						nameForCodeGen = null;
						break;
					}
				}
				text2 = null;
				if (propertyInfo != null)
				{
					type = propertyInfo.PropertyType;
					text2 = propertyInfo.Name;
				}
				else
				{
					type = fieldInfo.FieldType;
					text2 = fieldInfo.Name;
				}
				if (!PropertyMapper.IsTypeCLSCompliant(type))
				{
					throw new HttpException(SR.GetString("Property_Not_ClsCompliant", new object[]
					{
						name,
						ctrlType.FullName,
						type.FullName
					}));
				}
				if (text2 != null)
				{
					if (nameForCodeGen == null)
					{
						nameForCodeGen = text2;
					}
					else
					{
						nameForCodeGen = nameForCodeGen + "." + text2;
					}
				}
			}
			if (propertyInfo != null)
			{
				return propertyInfo;
			}
			return fieldInfo;
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000720BC File Offset: 0x000702BC
		private static bool IsTypeCLSCompliant(Type type)
		{
			return !(type == typeof(sbyte)) && !(type == typeof(TypedReference)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(UIntPtr));
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x00072138 File Offset: 0x00070338
		internal static string MapNameToPropertyName(string attrName)
		{
			return attrName.Replace('-', '.');
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00072144 File Offset: 0x00070344
		internal static object LocatePropertyObject(object obj, string mappedName, out string propertyName, bool inDesigner)
		{
			object obj2 = obj;
			Type type = obj.GetType();
			propertyName = null;
			int i = 0;
			while (i < mappedName.Length)
			{
				int num = mappedName.IndexOf('.', i);
				if (num < 0)
				{
					break;
				}
				propertyName = mappedName.Substring(i, num - i);
				i = num + 1;
				obj2 = FastPropertyAccessor.GetProperty(obj2, propertyName, inDesigner);
				if (obj2 == null)
				{
					return null;
				}
			}
			if (i > 0)
			{
				propertyName = mappedName.Substring(i);
			}
			else
			{
				propertyName = mappedName;
			}
			return obj2;
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000721AC File Offset: 0x000703AC
		internal static PropertyDescriptor GetMappedPropertyDescriptor(object obj, string mappedName, out object childObject, out string propertyName, bool inDesigner)
		{
			childObject = PropertyMapper.LocatePropertyObject(obj, mappedName, out propertyName, inDesigner);
			if (childObject == null)
			{
				return null;
			}
			PropertyDescriptorCollection properties = TargetFrameworkUtil.GetProperties(childObject);
			return properties[propertyName];
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x000721DC File Offset: 0x000703DC
		internal static void SetMappedPropertyValue(object obj, string mappedName, object value, bool inDesigner)
		{
			string propName;
			object obj2 = PropertyMapper.LocatePropertyObject(obj, mappedName, out propName, inDesigner);
			if (obj2 == null)
			{
				return;
			}
			FastPropertyAccessor.SetProperty(obj2, propName, value, inDesigner);
		}

		// Token: 0x04001C95 RID: 7317
		private const char PERSIST_CHAR = '-';

		// Token: 0x04001C96 RID: 7318
		private const char OM_CHAR = '.';

		// Token: 0x04001C97 RID: 7319
		private const string STR_OM_CHAR = ".";
	}
}
