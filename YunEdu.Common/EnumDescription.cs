using System;
using System.Collections;
using System.Reflection;

namespace YunEdu.Common
{
	// Token: 0x02000013 RID: 19
	[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
	public class EnumDescription : Attribute
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00007350 File Offset: 0x00006350
		public EnumDescription(string enumDisplayText) : this(enumDisplayText, 5)
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000735C File Offset: 0x0000635C
		public EnumDescription(string enumDisplayText, int enumRank)
		{
			this.enumDisplayText = enumDisplayText;
			this.enumRank = enumRank;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00007374 File Offset: 0x00006374
		public static string GetEnumText(Type enumType)
		{
			EnumDescription[] array = (EnumDescription[])enumType.GetCustomAttributes(typeof(EnumDescription), false);
			bool flag = array.Length != 1;
			string empty;
			if (flag)
			{
				empty = string.Empty;
			}
			else
			{
				empty = array[0].EnumDisplayText;
			}
			return empty;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000073BC File Offset: 0x000063BC
		public static string GetFieldText(object enumValue)
		{
			EnumDescription[] fieldTexts = EnumDescription.GetFieldTexts(enumValue.GetType(), EnumDescription.SortType.Default);
			foreach (EnumDescription enumDescription in fieldTexts)
			{
				bool flag = enumDescription.fieldIno.Name == enumValue.ToString();
				if (flag)
				{
					return enumDescription.EnumDisplayText;
				}
			}
			return string.Empty;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00007420 File Offset: 0x00006420
		public static string GetDescription(Enum value)
		{
			bool flag = value == null;
			if (flag)
			{
				throw new ArgumentException("value");
			}
			string text = value.ToString();
			FieldInfo field = value.GetType().GetField(text);
			EnumDescription[] array = (EnumDescription[])field.GetCustomAttributes(typeof(EnumDescription), false);
			bool flag2 = array != null && array.Length != 0;
			if (flag2)
			{
				text = array[0].EnumDisplayText;
			}
			return text;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00007490 File Offset: 0x00006490
		public static EnumDescription[] GetFieldTexts(Type enumType)
		{
			return EnumDescription.GetFieldTexts(enumType, EnumDescription.SortType.Default);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000074AC File Offset: 0x000064AC
		public static EnumDescription[] GetFieldTexts(Type enumType, EnumDescription.SortType sortType)
		{
			bool flag = !EnumDescription.cachedEnum.Contains(enumType.FullName);
			if (flag)
			{
				FieldInfo[] fields = enumType.GetFields();
				ArrayList arrayList = new ArrayList();
				foreach (FieldInfo fieldInfo in fields)
				{
					object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(EnumDescription), false);
					bool flag2 = customAttributes.Length == 1;
					if (flag2)
					{
						((EnumDescription)customAttributes[0]).fieldIno = fieldInfo;
						arrayList.Add(customAttributes[0]);
					}
				}
				EnumDescription.cachedEnum.Add(enumType.FullName, (EnumDescription[])arrayList.ToArray(typeof(EnumDescription)));
			}
			EnumDescription[] array2 = (EnumDescription[])EnumDescription.cachedEnum[enumType.FullName];
			bool flag3 = array2.Length == 0;
			if (flag3)
			{
				throw new NotSupportedException("枚举类型[" + enumType.Name + "]未定义属性EnumValueDescription");
			}
			for (int j = 0; j < array2.Length; j++)
			{
				bool flag4 = sortType == EnumDescription.SortType.Default;
				if (flag4)
				{
					return array2;
				}
				for (int k = j; k < array2.Length; k++)
				{
					bool flag5 = false;
					if (sortType != EnumDescription.SortType.DisplayText)
					{
						if (sortType == EnumDescription.SortType.Rank)
						{
							bool flag6 = array2[j].EnumRank > array2[k].EnumRank;
							if (flag6)
							{
								flag5 = true;
							}
						}
					}
					else
					{
						bool flag7 = string.Compare(array2[j].EnumDisplayText, array2[k].EnumDisplayText) > 0;
						if (flag7)
						{
							flag5 = true;
						}
					}
					bool flag8 = flag5;
					if (flag8)
					{
						EnumDescription enumDescription = array2[j];
						array2[j] = array2[k];
						array2[k] = enumDescription;
					}
				}
			}
			return array2;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00007680 File Offset: 0x00006680
		public string EnumDisplayText
		{
			get
			{
				return this.enumDisplayText;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00007698 File Offset: 0x00006698
		public int EnumRank
		{
			get
			{
				return this.enumRank;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000076B0 File Offset: 0x000066B0
		public int EnumValue
		{
			get
			{
				return (int)this.fieldIno.GetValue(null);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000076D4 File Offset: 0x000066D4
		public string FieldName
		{
			get
			{
				return this.fieldIno.Name;
			}
		}

		// Token: 0x0400001B RID: 27
		private static Hashtable cachedEnum = new Hashtable();

		// Token: 0x0400001C RID: 28
		private string enumDisplayText;

		// Token: 0x0400001D RID: 29
		private int enumRank;

		// Token: 0x0400001E RID: 30
		private FieldInfo fieldIno;

		// Token: 0x02000067 RID: 103
		public enum SortType
		{
			// Token: 0x04000146 RID: 326
			Default,
			// Token: 0x04000147 RID: 327
			DisplayText,
			// Token: 0x04000148 RID: 328
			Rank
		}
	}
}
