using System;
using System.Collections;
using System.Reflection;

namespace XueYun.Common
{
	// Token: 0x02000022 RID: 34
	[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
	public class EnumDescription : Attribute
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00007310 File Offset: 0x00005510
		public EnumDescription(string enumDisplayText) : this(enumDisplayText, 5)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000731D File Offset: 0x0000551D
		public EnumDescription(string enumDisplayText, int enumRank)
		{
			this.enumDisplayText = enumDisplayText;
			this.enumRank = enumRank;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00007338 File Offset: 0x00005538
		public static string GetEnumText(Type enumType)
		{
			EnumDescription[] array = (EnumDescription[])enumType.GetCustomAttributes(typeof(EnumDescription), false);
			string empty;
			if (array.Length != 1)
			{
				empty = string.Empty;
			}
			else
			{
				empty = array[0].EnumDisplayText;
			}
			return empty;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000737C File Offset: 0x0000557C
		public static string GetFieldText(object enumValue)
		{
			EnumDescription[] fieldTexts = EnumDescription.GetFieldTexts(enumValue.GetType(), EnumDescription.SortType.Default);
			foreach (EnumDescription enumDescription in fieldTexts)
			{
				if (enumDescription.fieldIno.Name == enumValue.ToString())
				{
					return enumDescription.EnumDisplayText;
				}
			}
			return string.Empty;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000073EC File Offset: 0x000055EC
		public static string GetDescription(Enum value)
		{
			if (value == null)
			{
				throw new ArgumentException("value");
			}
			string text = value.ToString();
			FieldInfo field = value.GetType().GetField(text);
			EnumDescription[] array = (EnumDescription[])field.GetCustomAttributes(typeof(EnumDescription), false);
			if (array != null && array.Length > 0)
			{
				text = array[0].EnumDisplayText;
			}
			return text;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00007464 File Offset: 0x00005664
		public static EnumDescription[] GetFieldTexts(Type enumType)
		{
			return EnumDescription.GetFieldTexts(enumType, EnumDescription.SortType.Default);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00007480 File Offset: 0x00005680
		public static EnumDescription[] GetFieldTexts(Type enumType, EnumDescription.SortType sortType)
		{
			if (!EnumDescription.cachedEnum.Contains(enumType.FullName))
			{
				FieldInfo[] fields = enumType.GetFields();
				ArrayList arrayList = new ArrayList();
				foreach (FieldInfo fieldInfo in fields)
				{
					object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(EnumDescription), false);
					if (customAttributes.Length == 1)
					{
						((EnumDescription)customAttributes[0]).fieldIno = fieldInfo;
						arrayList.Add(customAttributes[0]);
					}
				}
				EnumDescription.cachedEnum.Add(enumType.FullName, (EnumDescription[])arrayList.ToArray(typeof(EnumDescription)));
			}
			EnumDescription[] array2 = (EnumDescription[])EnumDescription.cachedEnum[enumType.FullName];
			if (array2.Length <= 0)
			{
				throw new NotSupportedException("枚举类型[" + enumType.Name + "]未定义属性EnumValueDescription");
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (sortType == EnumDescription.SortType.Default)
				{
					return array2;
				}
				for (int k = j; k < array2.Length; k++)
				{
					bool flag = false;
					switch (sortType)
					{
					case EnumDescription.SortType.DisplayText:
						if (string.Compare(array2[j].EnumDisplayText, array2[k].EnumDisplayText) > 0)
						{
							flag = true;
						}
						break;
					case EnumDescription.SortType.Rank:
						if (array2[j].EnumRank > array2[k].EnumRank)
						{
							flag = true;
						}
						break;
					}
					if (flag)
					{
						EnumDescription enumDescription = array2[j];
						array2[j] = array2[k];
						array2[k] = enumDescription;
					}
				}
			}
			return array2;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00007668 File Offset: 0x00005868
		public string EnumDisplayText
		{
			get
			{
				return this.enumDisplayText;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00007680 File Offset: 0x00005880
		public int EnumRank
		{
			get
			{
				return this.enumRank;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00007698 File Offset: 0x00005898
		public int EnumValue
		{
			get
			{
				return (int)this.fieldIno.GetValue(null);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000076BC File Offset: 0x000058BC
		public string FieldName
		{
			get
			{
				return this.fieldIno.Name;
			}
		}

		// Token: 0x04000084 RID: 132
		private static Hashtable cachedEnum = new Hashtable();

		// Token: 0x04000085 RID: 133
		private string enumDisplayText;

		// Token: 0x04000086 RID: 134
		private int enumRank;

		// Token: 0x04000087 RID: 135
		private FieldInfo fieldIno;

		// Token: 0x02000023 RID: 35
		public enum SortType
		{
			// Token: 0x04000089 RID: 137
			Default,
			// Token: 0x0400008A RID: 138
			DisplayText,
			// Token: 0x0400008B RID: 139
			Rank
		}
	}
}
