using System;
using System.ComponentModel;
using System.Reflection;

namespace Ionic
{
	// Token: 0x02000017 RID: 23
	internal sealed class EnumUtil
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00005060 File Offset: 0x00003260
		private EnumUtil()
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005068 File Offset: 0x00003268
		internal static string GetDescription(Enum value)
		{
			FieldInfo field = value.GetType().GetField(value.ToString());
			DescriptionAttribute[] array = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);
			if (array.Length > 0)
			{
				return array[0].Description;
			}
			return value.ToString();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000050BC File Offset: 0x000032BC
		internal static object Parse(Type enumType, string stringRepresentation)
		{
			return EnumUtil.Parse(enumType, stringRepresentation, false);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000050C8 File Offset: 0x000032C8
		internal static object Parse(Type enumType, string stringRepresentation, bool ignoreCase)
		{
			if (ignoreCase)
			{
				stringRepresentation = stringRepresentation.ToLower();
			}
			foreach (object obj in Enum.GetValues(enumType))
			{
				Enum @enum = (Enum)obj;
				string text = EnumUtil.GetDescription(@enum);
				if (ignoreCase)
				{
					text = text.ToLower();
				}
				if (text == stringRepresentation)
				{
					return @enum;
				}
			}
			return Enum.Parse(enumType, stringRepresentation, ignoreCase);
		}
	}
}
