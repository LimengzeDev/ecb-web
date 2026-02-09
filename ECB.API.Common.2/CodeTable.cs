using System;
using System.Web.UI.WebControls;

namespace ECB.API.Common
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

		// Token: 0x06000002 RID: 2 RVA: 0x0000207F File Offset: 0x0000027F
		public static void BindDropDownListFieldName(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "FieldName";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020B0 File Offset: 0x000002B0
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

		// Token: 0x04000001 RID: 1
		public const string EncryptKeyNormal = "taozhi";

		// Token: 0x04000002 RID: 2
		public const string EncryptKeyNormal2 = "taozhi63";

		// Token: 0x04000003 RID: 3
		public const string EncryptKeyPwd = "t@oZh1#888~";

		// Token: 0x04000004 RID: 4
		public const string EncryptKeySys = "Xue@Yun%66";

		// Token: 0x02000003 RID: 3
		public enum AdminRoleLevel
		{
			// Token: 0x04000006 RID: 6
			[EnumDescription("全局角色")]
			NormalAdmin,
			// Token: 0x04000007 RID: 7
			[EnumDescription("省级管理员")]
			ProvinceAdmin,
			// Token: 0x04000008 RID: 8
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x04000009 RID: 9
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x0400000A RID: 10
			[EnumDescription("校级管理员")]
			SchoolAdmin,
			// Token: 0x0400000B RID: 11
			[EnumDescription("教师级别")]
			Teacher = 6,
			// Token: 0x0400000C RID: 12
			[EnumDescription("学生级别")]
			Students,
			// Token: 0x0400000D RID: 13
			[EnumDescription("家长级别")]
			Parents,
			// Token: 0x0400000E RID: 14
			[EnumDescription("其它角色")]
			Other
		}

		// Token: 0x02000004 RID: 4
		public enum ModuleType
		{
			// Token: 0x04000010 RID: 16
			[EnumDescription("子系统")]
			AppMenu,
			// Token: 0x04000011 RID: 17
			[EnumDescription("管理后台菜单")]
			SystemMenu,
			// Token: 0x04000012 RID: 18
			[EnumDescription("县区引导菜单")]
			WelcomeMenu,
			// Token: 0x04000013 RID: 19
			[EnumDescription("智慧校园引导菜单")]
			WelcomeSchoolMenu,
			// Token: 0x04000014 RID: 20
			[EnumDescription("移动app菜单")]
			MobileAppMenu
		}

		// Token: 0x02000005 RID: 5
		public enum FileType
		{
			// Token: 0x04000016 RID: 22
			[EnumDescription("images")]
			images = 1,
			// Token: 0x04000017 RID: 23
			[EnumDescription("flashs")]
			flashs,
			// Token: 0x04000018 RID: 24
			[EnumDescription("files")]
			files,
			// Token: 0x04000019 RID: 25
			[EnumDescription("videos")]
			videos,
			// Token: 0x0400001A RID: 26
			[EnumDescription("audios")]
			audios,
			// Token: 0x0400001B RID: 27
			[EnumDescription("others")]
			others
		}
	}
}
