using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace OA.Common
{
	// Token: 0x02000002 RID: 2
	public class CodeTable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void BindDropDownList(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "EnumValue";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x02000003 RID: 3
		public enum ActionType
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("增加")]
			Add = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("编辑")]
			Edit,
			// Token: 0x04000004 RID: 4
			[EnumDescription("查看")]
			View,
			// Token: 0x04000005 RID: 5
			[EnumDescription("删除")]
			Delete,
			// Token: 0x04000006 RID: 6
			[EnumDescription("审核")]
			Audit
		}

		// Token: 0x02000004 RID: 4
		public enum ModuleType
		{
			// Token: 0x04000008 RID: 8
			[EnumDescription("管理后台菜单")]
			SystemMenu = 1,
			// Token: 0x04000009 RID: 9
			[EnumDescription("县区引导菜单")]
			WelcomeMenu,
			// Token: 0x0400000A RID: 10
			[EnumDescription("数字校园引导菜单")]
			WelcomeSchoolMenu
		}

		// Token: 0x02000005 RID: 5
		public enum AdminRoleLevel
		{
			// Token: 0x0400000C RID: 12
			[EnumDescription("普通管理员")]
			NormalAdmin,
			// Token: 0x0400000D RID: 13
			[EnumDescription("省级管理员")]
			ProvinceAdmin,
			// Token: 0x0400000E RID: 14
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x0400000F RID: 15
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x04000010 RID: 16
			[EnumDescription("校级管理员")]
			SchoolAdmin,
			// Token: 0x04000011 RID: 17
			[EnumDescription("教师级别")]
			Teacher = 6,
			// Token: 0x04000012 RID: 18
			[EnumDescription("学生级别")]
			Students,
			// Token: 0x04000013 RID: 19
			[EnumDescription("家长级别")]
			Parents,
			// Token: 0x04000014 RID: 20
			[EnumDescription("其它角色")]
			Other
		}

		// Token: 0x02000006 RID: 6
		public enum MessageType
		{
			// Token: 0x04000016 RID: 22
			[EnumDescription("教师生日")]
			jiaoshi_shengri = 1,
			// Token: 0x04000017 RID: 23
			[EnumDescription("公文信息")]
			gong_wen,
			// Token: 0x04000018 RID: 24
			[EnumDescription("邮件信息")]
			you_jian,
			// Token: 0x04000019 RID: 25
			[EnumDescription("考试信息")]
			kao_shi,
			// Token: 0x0400001A RID: 26
			[EnumDescription("作业信息")]
			zuo_ye,
			// Token: 0x0400001B RID: 27
			[EnumDescription("报修信息")]
			bao_xiu,
			// Token: 0x0400001C RID: 28
			[EnumDescription("请假信息")]
			qing_jia,
			// Token: 0x0400001D RID: 29
			[EnumDescription("公告通知")]
			gonggao_tongzhi,
			// Token: 0x0400001E RID: 30
			[EnumDescription("报销信息")]
			bao_xiao,
			// Token: 0x0400001F RID: 31
			[EnumDescription("借款信息")]
			jie_kuan,
			// Token: 0x04000020 RID: 32
			[EnumDescription("预支信息")]
			yu_zhi,
			// Token: 0x04000021 RID: 33
			[EnumDescription("学期评语")]
			xueqi_pingyu,
			// Token: 0x04000022 RID: 34
			[EnumDescription("学生评价")]
			xuesheng_pingjia,
			// Token: 0x04000023 RID: 35
			[EnumDescription("学生成长记录")]
			xuesheng_chengzhang,
			// Token: 0x04000024 RID: 36
			[EnumDescription("班务日志")]
			banwu_rizhi,
			// Token: 0x04000025 RID: 37
			[EnumDescription("工资信息")]
			gong_zi
		}

		// Token: 0x02000007 RID: 7
		public enum MessageLevel
		{
			// Token: 0x04000027 RID: 39
			[EnumDescription("普通")]
			Normal = 1,
			// Token: 0x04000028 RID: 40
			[EnumDescription("紧急")]
			Fast,
			// Token: 0x04000029 RID: 41
			[EnumDescription("非常紧急")]
			VeryFast
		}

		// Token: 0x02000008 RID: 8
		public enum SendType
		{
			// Token: 0x0400002B RID: 43
			[EnumDescription("单用户")]
			SingleUser = 1,
			// Token: 0x0400002C RID: 44
			[EnumDescription("多用户")]
			MultiUser,
			// Token: 0x0400002D RID: 45
			[EnumDescription("某一角色用户")]
			RoleUser,
			// Token: 0x0400002E RID: 46
			[EnumDescription("所有用户")]
			AllUser
		}

		// Token: 0x02000009 RID: 9
		public class GroupTypeEnum
		{
			// Token: 0x06000003 RID: 3 RVA: 0x00002084 File Offset: 0x00000284
			public static bool IsCheckToType(string userType, string groupType)
			{
				if (groupType.Equals("0"))
				{
					return true;
				}
				if (groupType.Equals("-1"))
				{
					return false;
				}
				for (int i = 0; i < userType.Split(new char[]
				{
					','
				}).Length; i++)
				{
					string value = userType.Split(new char[]
					{
						','
					})[i];
					if (!string.IsNullOrWhiteSpace(value) && groupType.Contains(value))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06000004 RID: 4 RVA: 0x000020FC File Offset: 0x000002FC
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
						Enum @enum = (Enum)Enum.Parse(typeof(CodeTable), text2);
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

			// Token: 0x06000005 RID: 5 RVA: 0x000021EC File Offset: 0x000003EC
			public static string GetEnumDescriptionOfStudent(string enumValue)
			{
				if (enumValue.Equals("0") || enumValue.Equals("-1"))
				{
					return "<font color=#666>未确定类型</font>";
				}
				string text = "";
				foreach (string text2 in enumValue.Split(new char[]
				{
					','
				}))
				{
					if (text2 != "")
					{
						Enum @enum = (Enum)Enum.Parse(typeof(CodeTable), text2);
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

			// Token: 0x06000006 RID: 6 RVA: 0x000022D8 File Offset: 0x000004D8
			public static string GetEnumDescriptionWithHref(string enumValue)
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
						Enum @enum = (Enum)Enum.Parse(typeof(CodeTable), text2);
						string text3 = @enum.ToString();
						FieldInfo field = @enum.GetType().GetField(text3);
						object[] customAttributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
						if (customAttributes == null || customAttributes.Length == 0)
						{
							text = text + text3 + ",";
						}
						DescriptionAttribute descriptionAttribute = (DescriptionAttribute)customAttributes[0];
						string text4 = text;
						text = string.Concat(new string[]
						{
							text4,
							"<a href=\"/course/guopei.aspx?type=",
							text2,
							"\" target=\"_blank\">",
							descriptionAttribute.Description,
							"</a> "
						});
					}
				}
				return text;
			}

			// Token: 0x06000007 RID: 7 RVA: 0x000023FC File Offset: 0x000005FC
			public static string GetEnumDescriptionWithCheck(string enumValue, string groupType, int chkTrainType)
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
				bool flag = false;
				for (int i = 0; i < enumValue.Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text2 = enumValue.Split(new char[]
					{
						','
					})[i];
					if (text2 != "")
					{
						for (int j = 0; j < groupType.Split(new char[]
						{
							','
						}).Length; j++)
						{
							string text3 = groupType.Split(new char[]
							{
								','
							})[j];
							if (text3 != "" && text3.Equals(text2))
							{
								text = text + text3 + ",";
								if (text3.Equals(chkTrainType.ToString()))
								{
									flag = true;
								}
							}
						}
					}
				}
				if (!flag && chkTrainType > 0)
				{
					text += chkTrainType;
				}
				string text4 = "";
				foreach (string text5 in text.Split(new char[]
				{
					','
				}))
				{
					if (text5 != "")
					{
						Enum @enum = (Enum)Enum.Parse(typeof(CodeTable), text5);
						string text6 = @enum.ToString();
						FieldInfo field = @enum.GetType().GetField(text6);
						object[] customAttributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
						if (customAttributes == null || customAttributes.Length == 0)
						{
							text4 = text4 + text6 + ",";
						}
						DescriptionAttribute descriptionAttribute = (DescriptionAttribute)customAttributes[0];
						string text7 = text4;
						text4 = string.Concat(new string[]
						{
							text7,
							"<div class=\"checkbuttonNo panelcheck\" rel=\"",
							text5,
							"\"><div class=\"checktext\">",
							descriptionAttribute.Description,
							"</div><div class=\"triangleNo\"></div></div>"
						});
					}
				}
				return text4;
			}

			// Token: 0x06000008 RID: 8 RVA: 0x00002618 File Offset: 0x00000818
			public static List<CodeTable.GroupTypeEnum.EnumItem> GetEnumItems(Type enumType, bool withAll)
			{
				List<CodeTable.GroupTypeEnum.EnumItem> list = new List<CodeTable.GroupTypeEnum.EnumItem>();
				if (!enumType.IsEnum)
				{
					throw new InvalidOperationException();
				}
				if (withAll)
				{
					list.Add(new CodeTable.GroupTypeEnum.EnumItem(0, "All"));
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
						list.Add(new CodeTable.GroupTypeEnum.EnumItem(num, value));
					}
				}
				return list;
			}

			// Token: 0x0200000A RID: 10
			public class EnumItem
			{
				// Token: 0x17000001 RID: 1
				// (get) Token: 0x0600000A RID: 10 RVA: 0x000026FE File Offset: 0x000008FE
				// (set) Token: 0x0600000B RID: 11 RVA: 0x00002706 File Offset: 0x00000906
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
				// (get) Token: 0x0600000C RID: 12 RVA: 0x0000270F File Offset: 0x0000090F
				// (set) Token: 0x0600000D RID: 13 RVA: 0x00002717 File Offset: 0x00000917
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

				// Token: 0x0600000E RID: 14 RVA: 0x00002720 File Offset: 0x00000920
				public EnumItem(object _key, object _value)
				{
					this.m_key = _key;
					this.m_value = _value;
				}

				// Token: 0x0400002F RID: 47
				private object m_key;

				// Token: 0x04000030 RID: 48
				private object m_value;
			}
		}
	}
}
