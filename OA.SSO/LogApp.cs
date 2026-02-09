using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Web;
using OA.BLL;
using OA.Common;
using OA.Model;

namespace OA.SSO
{
	// Token: 0x02000009 RID: 9
	public class LogApp
	{
		// Token: 0x06000074 RID: 116 RVA: 0x000034F4 File Offset: 0x000016F4
		public static void addLogs(string userId, LogApp.LogType module, string text, string beforevalue, string modifiedvalue)
		{
			try
			{
				OA.BLL.OA_UserInfo oa_UserInfo = new OA.BLL.OA_UserInfo();
				OA.Model.OA_UserInfo oa_UserInfo2 = new OA.Model.OA_UserInfo();
				string text2 = userId;
				if (!StringHelper.IsGUID(text2))
				{
					oa_UserInfo2 = oa_UserInfo.GetModelByName(userId);
					text2 = oa_UserInfo2.UserID.ToString();
				}
				Guid userID = new Guid(text2);
				oa_UserInfo2 = oa_UserInfo.GetModel(userID);
				if (oa_UserInfo2 != null)
				{
					OA.BLL.OA_Logs oa_Logs = new OA.BLL.OA_Logs();
					if (oa_Logs.Add(new OA.Model.OA_Logs
					{
						UserID = userID,
						UserName = oa_UserInfo2.UserName,
						CreateTime = new DateTime?(DateTime.Now),
						UserIP = HttpContext.Current.Request.UserHostAddress,
						Summary = text,
						BeforeValue = beforevalue,
						ModifiedValue = modifiedvalue,
						Module = module.ToString()
					}) > 0 && module.Equals(LogApp.LogType.Login))
					{
						oa_UserInfo2.LastLoginTime = new DateTime?(DateTime.Now);
						oa_UserInfo.Update(oa_UserInfo2);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000360C File Offset: 0x0000180C
		public static string GetEnumDescription(string enumValue)
		{
			if (enumValue.Equals("0"))
			{
				return "全部";
			}
			if (enumValue.Equals("-1"))
			{
				return "无";
			}
			string text = "";
			foreach (string text2 in enumValue.Split(new char[]
			{
				','
			}))
			{
				if (text2 != "")
				{
					Enum @enum = (Enum)Enum.Parse(typeof(LogApp.LogType), text2);
					string text3 = @enum.ToString();
					FieldInfo field = @enum.GetType().GetField(text3);
					object[] customAttributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
					if (customAttributes == null || customAttributes.Length == 0)
					{
						text = text + text3 + " ";
					}
					DescriptionAttribute descriptionAttribute = (DescriptionAttribute)customAttributes[0];
					text = text + descriptionAttribute.Description + " ";
				}
			}
			return text;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000036FC File Offset: 0x000018FC
		public static string GetEnumText(string enumValue)
		{
			Enum @enum = (Enum)Enum.Parse(typeof(LogApp.LogType), enumValue);
			return @enum.ToString();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003728 File Offset: 0x00001928
		public static List<LogApp.EnumItem> GetEnumItems(Type enumType, bool withAll)
		{
			List<LogApp.EnumItem> list = new List<LogApp.EnumItem>();
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (withAll)
			{
				list.Add(new LogApp.EnumItem(0, "全部"));
			}
			Type typeFromHandle = typeof(DescriptionAttribute);
			FieldInfo[] fields = enumType.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.FieldType.IsEnum)
				{
					int num = (int)enumType.InvokeMember(fieldInfo.Name, BindingFlags.GetField, null, null, null);
					string value = string.Empty;
					object[] customAttributes = fieldInfo.GetCustomAttributes(typeFromHandle, true);
					if (customAttributes.Length > 0)
					{
						DescriptionAttribute descriptionAttribute = (DescriptionAttribute)customAttributes[0];
						value = descriptionAttribute.Description;
					}
					else
					{
						value = fieldInfo.Name;
					}
					list.Add(new LogApp.EnumItem(num, value));
				}
			}
			return list;
		}

		// Token: 0x0200000A RID: 10
		public enum LogType
		{
			// Token: 0x04000038 RID: 56
			[Description("用户登录")]
			Login = 1,
			// Token: 0x04000039 RID: 57
			[Description("系统管理")]
			System,
			// Token: 0x0400003A RID: 58
			[Description("办公管理")]
			Office,
			// Token: 0x0400003B RID: 59
			[Description("财务管理")]
			Finance,
			// Token: 0x0400003C RID: 60
			[Description("总务管理")]
			Goods,
			// Token: 0x0400003D RID: 61
			[Description("科研管理")]
			Scientific
		}

		// Token: 0x0200000B RID: 11
		public class EnumItem
		{
			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000079 RID: 121 RVA: 0x0000380E File Offset: 0x00001A0E
			// (set) Token: 0x0600007A RID: 122 RVA: 0x00003816 File Offset: 0x00001A16
			public object Key
			{
				get
				{
					return this.m_key;
				}
				set
				{
					this.m_key = value;
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x0600007B RID: 123 RVA: 0x0000381F File Offset: 0x00001A1F
			// (set) Token: 0x0600007C RID: 124 RVA: 0x00003827 File Offset: 0x00001A27
			public object Value
			{
				get
				{
					return this.m_value;
				}
				set
				{
					this.m_value = value;
				}
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00003830 File Offset: 0x00001A30
			public EnumItem(object _key, object _value)
			{
				this.m_key = _key;
				this.m_value = _value;
			}

			// Token: 0x0400003E RID: 62
			private object m_key;

			// Token: 0x0400003F RID: 63
			private object m_value;
		}
	}
}
