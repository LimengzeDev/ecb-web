using System;
using System.Web.UI.WebControls;

namespace ECB.API.Common
{
	// Token: 0x02000015 RID: 21
	public class CodeTable
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00006A53 File Offset: 0x00004C53
		public static void BindDropDownList(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "EnumValue";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006A82 File Offset: 0x00004C82
		public static void BindDropDownListFieldName(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "FieldName";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public static string GetDirectory(string columnPath, string userName, CodeTable.FileType fileType)
		{
			return string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
			{
				columnPath.Replace('|', '/'),
				userName,
				fileType,
				DateTime.Now.ToString("yyyy"),
				DateTime.Now.ToString("MM")
			});
		}

		// Token: 0x0400007B RID: 123
		public const string EncryptKeyNormal = "taozhi";

		// Token: 0x0400007C RID: 124
		public const string EncryptKeyNormal2 = "taozhi63";

		// Token: 0x0400007D RID: 125
		public const string EncryptKeyPwd = "t@oZh1#888~";

		// Token: 0x0400007E RID: 126
		public const string EncryptKeySys = "Xue@Yun%66";

		// Token: 0x0200002E RID: 46
		public enum AdminRoleLevel
		{
			// Token: 0x040000BD RID: 189
			[EnumDescription("全局角色")]
			NormalAdmin,
			// Token: 0x040000BE RID: 190
			[EnumDescription("省级管理员")]
			ProvinceAdmin,
			// Token: 0x040000BF RID: 191
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x040000C0 RID: 192
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x040000C1 RID: 193
			[EnumDescription("校级管理员")]
			SchoolAdmin,
			// Token: 0x040000C2 RID: 194
			[EnumDescription("教师级别")]
			Teacher = 6,
			// Token: 0x040000C3 RID: 195
			[EnumDescription("学生级别")]
			Students,
			// Token: 0x040000C4 RID: 196
			[EnumDescription("家长级别")]
			Parents,
			// Token: 0x040000C5 RID: 197
			[EnumDescription("其它角色")]
			Other
		}

		// Token: 0x0200002F RID: 47
		public enum ModuleType
		{
			// Token: 0x040000C7 RID: 199
			[EnumDescription("子系统")]
			AppMenu,
			// Token: 0x040000C8 RID: 200
			[EnumDescription("管理后台菜单")]
			SystemMenu,
			// Token: 0x040000C9 RID: 201
			[EnumDescription("县区引导菜单")]
			WelcomeMenu,
			// Token: 0x040000CA RID: 202
			[EnumDescription("智慧校园引导菜单")]
			WelcomeSchoolMenu,
			// Token: 0x040000CB RID: 203
			[EnumDescription("移动app菜单")]
			MobileAppMenu
		}

		// Token: 0x02000030 RID: 48
		public enum PaymentModule
		{
			// Token: 0x040000CD RID: 205
			[EnumDescription("自定义发送")]
			Free,
			// Token: 0x040000CE RID: 206
			[EnumDescription("作业推送")]
			Homeworks,
			// Token: 0x040000CF RID: 207
			[EnumDescription("公文推送")]
			GongWen,
			// Token: 0x040000D0 RID: 208
			[EnumDescription("邮件推送")]
			Email,
			// Token: 0x040000D1 RID: 209
			[EnumDescription("工资推送")]
			Salary,
			// Token: 0x040000D2 RID: 210
			[EnumDescription("考试成绩推送")]
			Score,
			// Token: 0x040000D3 RID: 211
			[EnumDescription("公告通知")]
			SchoolNotes,
			// Token: 0x040000D4 RID: 212
			[EnumDescription("评语推送")]
			StudentInfos,
			// Token: 0x040000D5 RID: 213
			[EnumDescription("考试安排推送")]
			Test,
			// Token: 0x040000D6 RID: 214
			[EnumDescription("报修推送")]
			Edms,
			// Token: 0x040000D7 RID: 215
			[EnumDescription("请假提醒")]
			Leave,
			// Token: 0x040000D8 RID: 216
			[EnumDescription("班级公告通知")]
			ClassNotes,
			// Token: 0x040000D9 RID: 217
			[EnumDescription("报到通知")]
			Registration,
			// Token: 0x040000DA RID: 218
			[EnumDescription("报到成功通知")]
			SuccessRegistration,
			// Token: 0x040000DB RID: 219
			[EnumDescription("微信功能")]
			WeiXin,
			// Token: 0x040000DC RID: 220
			[EnumDescription("特长生报名通知结果")]
			TCSBMResult
		}

		// Token: 0x02000031 RID: 49
		public enum FileType
		{
			// Token: 0x040000DE RID: 222
			[EnumDescription("images")]
			images = 1,
			// Token: 0x040000DF RID: 223
			[EnumDescription("flashs")]
			flashs,
			// Token: 0x040000E0 RID: 224
			[EnumDescription("files")]
			files,
			// Token: 0x040000E1 RID: 225
			[EnumDescription("videos")]
			videos,
			// Token: 0x040000E2 RID: 226
			[EnumDescription("audios")]
			audios,
			// Token: 0x040000E3 RID: 227
			[EnumDescription("others")]
			others,
			// Token: 0x040000E4 RID: 228
			[EnumDescription("attendance")]
			attendance,
			// Token: 0x040000E5 RID: 229
			[EnumDescription("login")]
			login
		}

		// Token: 0x02000032 RID: 50
		public enum FaceModule
		{
			// Token: 0x040000E7 RID: 231
			[EnumDescription("百度人脸")]
			Baidu = 1,
			// Token: 0x040000E8 RID: 232
			[EnumDescription("海康人脸")]
			HK,
			// Token: 0x040000E9 RID: 233
			[EnumDescription("虹软人脸")]
			Arc
		}
	}
}
