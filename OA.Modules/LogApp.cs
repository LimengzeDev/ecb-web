using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Web;
using OA.BLL;
using OA.Common;
using OA.Model;

namespace OA.Modules
{
	// Token: 0x02000002 RID: 2
	public class LogApp
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x06000002 RID: 2 RVA: 0x00002168 File Offset: 0x00000368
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

		// Token: 0x06000003 RID: 3 RVA: 0x00002258 File Offset: 0x00000458
		public static string GetEnumText(string enumValue)
		{
			Enum @enum = (Enum)Enum.Parse(typeof(LogApp.LogType), enumValue);
			return @enum.ToString();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002284 File Offset: 0x00000484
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

		// Token: 0x02000003 RID: 3
		public enum LogType
		{
			// Token: 0x04000002 RID: 2
			[Description("用户登录")]
			Login = 1,
			// Token: 0x04000003 RID: 3
			[Description("系统管理")]
			System,
			// Token: 0x04000004 RID: 4
			[Description("办公管理")]
			Office,
			// Token: 0x04000005 RID: 5
			[Description("财务管理")]
			Finance,
			// Token: 0x04000006 RID: 6
			[Description("总务管理")]
			Goods,
			// Token: 0x04000007 RID: 7
			[Description("科研管理")]
			Scientific
		}

		// Token: 0x02000004 RID: 4
		public class EnumItem
		{
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000006 RID: 6 RVA: 0x0000236A File Offset: 0x0000056A
			// (set) Token: 0x06000007 RID: 7 RVA: 0x00002372 File Offset: 0x00000572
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

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000008 RID: 8 RVA: 0x0000237B File Offset: 0x0000057B
			// (set) Token: 0x06000009 RID: 9 RVA: 0x00002383 File Offset: 0x00000583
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

			// Token: 0x0600000A RID: 10 RVA: 0x0000238C File Offset: 0x0000058C
			public EnumItem(object _key, object _value)
			{
				this.m_key = _key;
				this.m_value = _value;
			}

			// Token: 0x04000008 RID: 8
			private object m_key;

			// Token: 0x04000009 RID: 9
			private object m_value;
		}
	}
}
