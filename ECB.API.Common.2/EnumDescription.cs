using System;
using System.Collections;
using System.Reflection;

namespace ECB.API.Common
{
	// Token: 0x0200001F RID: 31
	[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
	public class EnumDescription : Attribute
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00006884 File Offset: 0x00004A84
		public EnumDescription(string enumDisplayText) : this(enumDisplayText, 5)
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00006891 File Offset: 0x00004A91
		public EnumDescription(string enumDisplayText, int enumRank)
		{
			this.enumDisplayText = enumDisplayText;
			this.enumRank = enumRank;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000068AC File Offset: 0x00004AAC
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

		// Token: 0x060000A7 RID: 167 RVA: 0x000068F0 File Offset: 0x00004AF0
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

		// Token: 0x060000A8 RID: 168 RVA: 0x00006960 File Offset: 0x00004B60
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

		// Token: 0x060000A9 RID: 169 RVA: 0x000069D8 File Offset: 0x00004BD8
		public static EnumDescription[] GetFieldTexts(Type enumType)
		{
			return EnumDescription.GetFieldTexts(enumType, EnumDescription.SortType.Default);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000069F4 File Offset: 0x00004BF4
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
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00006BDC File Offset: 0x00004DDC
		public string EnumDisplayText
		{
			get
			{
				return this.enumDisplayText;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00006BF4 File Offset: 0x00004DF4
		public int EnumRank
		{
			get
			{
				return this.enumRank;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00006C0C File Offset: 0x00004E0C
		public int EnumValue
		{
			get
			{
				return (int)this.fieldIno.GetValue(null);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00006C30 File Offset: 0x00004E30
		public string FieldName
		{
			get
			{
				return this.fieldIno.Name;
			}
		}

		// Token: 0x0400007C RID: 124
		private static Hashtable cachedEnum = new Hashtable();

		// Token: 0x0400007D RID: 125
		private string enumDisplayText;

		// Token: 0x0400007E RID: 126
		private int enumRank;

		// Token: 0x0400007F RID: 127
		private FieldInfo fieldIno;

		// Token: 0x02000020 RID: 32
		public enum SortType
		{
			// Token: 0x04000081 RID: 129
			Default,
			// Token: 0x04000082 RID: 130
			DisplayText,
			// Token: 0x04000083 RID: 131
			Rank
		}
	}
}
