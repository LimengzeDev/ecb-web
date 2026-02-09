using System;
using System.Collections;
using System.Reflection;

namespace ECB.API.Common
{
	// Token: 0x0200001D RID: 29
	[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
	public class EnumDescription : Attribute
	{
		// Token: 0x0600013A RID: 314 RVA: 0x0000A432 File Offset: 0x00008632
		public EnumDescription(string enumDisplayText) : this(enumDisplayText, 5)
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000A43E File Offset: 0x0000863E
		public EnumDescription(string enumDisplayText, int enumRank)
		{
			this.enumDisplayText = enumDisplayText;
			this.enumRank = enumRank;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000A458 File Offset: 0x00008658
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

		// Token: 0x0600013D RID: 317 RVA: 0x0000A4A0 File Offset: 0x000086A0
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

		// Token: 0x0600013E RID: 318 RVA: 0x0000A504 File Offset: 0x00008704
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

		// Token: 0x0600013F RID: 319 RVA: 0x0000A574 File Offset: 0x00008774
		public static EnumDescription[] GetFieldTexts(Type enumType)
		{
			return EnumDescription.GetFieldTexts(enumType, EnumDescription.SortType.Default);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000A590 File Offset: 0x00008790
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000A760 File Offset: 0x00008960
		public string EnumDisplayText
		{
			get
			{
				return this.enumDisplayText;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000A778 File Offset: 0x00008978
		public int EnumRank
		{
			get
			{
				return this.enumRank;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000A790 File Offset: 0x00008990
		public int EnumValue
		{
			get
			{
				return (int)this.fieldIno.GetValue(null);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000A7B4 File Offset: 0x000089B4
		public string FieldName
		{
			get
			{
				return this.fieldIno.Name;
			}
		}

		// Token: 0x04000080 RID: 128
		private static Hashtable cachedEnum = new Hashtable();

		// Token: 0x04000081 RID: 129
		private string enumDisplayText;

		// Token: 0x04000082 RID: 130
		private int enumRank;

		// Token: 0x04000083 RID: 131
		private FieldInfo fieldIno;

		// Token: 0x02000045 RID: 69
		public enum SortType
		{
			// Token: 0x04000161 RID: 353
			Default,
			// Token: 0x04000162 RID: 354
			DisplayText,
			// Token: 0x04000163 RID: 355
			Rank
		}
	}
}
