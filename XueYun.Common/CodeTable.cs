using System;
using System.Web.UI.WebControls;

namespace XueYun.Common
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
		public static string GetDirectoryTemp(string columnPath, string userName, CodeTable.FileType fileType)
		{
			return string.Format("/temp/{0}/{1}/{2}/{3}/{4}/", new object[]
			{
				columnPath.Replace('|', '/'),
				userName,
				fileType,
				DateTime.Now.ToString("yyyy"),
				DateTime.Now.ToString("MM")
			});
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002118 File Offset: 0x00000318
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
		public enum Namerule
		{
			// Token: 0x04000006 RID: 6
			[EnumDescription("传统")]
			Normal = 1,
			// Token: 0x04000007 RID: 7
			[EnumDescription("九年制")]
			NineYearScheme
		}

		// Token: 0x02000004 RID: 4
		public enum TermName
		{
			// Token: 0x04000009 RID: 9
			[EnumDescription("第一学期")]
			FirstTerm = 1,
			// Token: 0x0400000A RID: 10
			[EnumDescription("第二学期")]
			SecondTerm
		}

		// Token: 0x02000005 RID: 5
		public enum MessageType
		{
			// Token: 0x0400000C RID: 12
			[EnumDescription("教师生日")]
			jiaoshi_shengri = 1,
			// Token: 0x0400000D RID: 13
			[EnumDescription("公文信息")]
			gong_wen,
			// Token: 0x0400000E RID: 14
			[EnumDescription("邮件信息")]
			you_jian,
			// Token: 0x0400000F RID: 15
			[EnumDescription("考试信息")]
			kao_shi,
			// Token: 0x04000010 RID: 16
			[EnumDescription("作业信息")]
			zuo_ye,
			// Token: 0x04000011 RID: 17
			[EnumDescription("报修信息")]
			bao_xiu,
			// Token: 0x04000012 RID: 18
			[EnumDescription("请假信息")]
			qing_jia,
			// Token: 0x04000013 RID: 19
			[EnumDescription("通知公告")]
			gonggao_tongzhi,
			// Token: 0x04000014 RID: 20
			[EnumDescription("报销信息")]
			bao_xiao,
			// Token: 0x04000015 RID: 21
			[EnumDescription("借款信息")]
			jie_kuan,
			// Token: 0x04000016 RID: 22
			[EnumDescription("预支信息")]
			yu_zhi,
			// Token: 0x04000017 RID: 23
			[EnumDescription("学期评语")]
			xueqi_pingyu,
			// Token: 0x04000018 RID: 24
			[EnumDescription("学生评价")]
			xuesheng_pingjia,
			// Token: 0x04000019 RID: 25
			[EnumDescription("学生成长记录")]
			xuesheng_chengzhang,
			// Token: 0x0400001A RID: 26
			[EnumDescription("班务日志")]
			banwu_rizhi,
			// Token: 0x0400001B RID: 27
			[EnumDescription("工资信息")]
			gong_zi
		}

		// Token: 0x02000006 RID: 6
		public enum MessageLevel
		{
			// Token: 0x0400001D RID: 29
			[EnumDescription("普通")]
			Normal = 1,
			// Token: 0x0400001E RID: 30
			[EnumDescription("紧急")]
			Fast,
			// Token: 0x0400001F RID: 31
			[EnumDescription("非常紧急")]
			VeryFast
		}

		// Token: 0x02000007 RID: 7
		public enum SendType
		{
			// Token: 0x04000021 RID: 33
			[EnumDescription("单用户")]
			SingleUser = 1,
			// Token: 0x04000022 RID: 34
			[EnumDescription("多用户")]
			MultiUser,
			// Token: 0x04000023 RID: 35
			[EnumDescription("某一角色用户")]
			RoleUser,
			// Token: 0x04000024 RID: 36
			[EnumDescription("所有用户")]
			AllUser
		}

		// Token: 0x02000008 RID: 8
		public enum AbnormalType
		{
			// Token: 0x04000026 RID: 38
			[EnumDescription("留级")]
			liu_ji = 1,
			// Token: 0x04000027 RID: 39
			[EnumDescription("跳级")]
			tiao_ji,
			// Token: 0x04000028 RID: 40
			[EnumDescription("试读")]
			shi_du,
			// Token: 0x04000029 RID: 41
			[EnumDescription("休学")]
			xiu_xue,
			// Token: 0x0400002A RID: 42
			[EnumDescription("复学")]
			fu_xue,
			// Token: 0x0400002B RID: 43
			[EnumDescription("停学")]
			ting_xue,
			// Token: 0x0400002C RID: 44
			[EnumDescription("转学（转出）")]
			zhuanxue_zhuanchu,
			// Token: 0x0400002D RID: 45
			[EnumDescription("转学（转入）")]
			zhuanxue_zhuanru,
			// Token: 0x0400002E RID: 46
			[EnumDescription("退学")]
			tui_xue,
			// Token: 0x0400002F RID: 47
			[EnumDescription("辍学")]
			chuo_xue,
			// Token: 0x04000030 RID: 48
			[EnumDescription("正常死亡")]
			zhengchang_siwang,
			// Token: 0x04000031 RID: 49
			[EnumDescription("非正常死亡")]
			feizhengchang_siwang,
			// Token: 0x04000032 RID: 50
			[EnumDescription("借读")]
			jie_du,
			// Token: 0x04000033 RID: 51
			[EnumDescription("借读转正式")]
			jiedu_zhuanzhengshi,
			// Token: 0x04000034 RID: 52
			[EnumDescription("试读转正式")]
			shidu_zhuanzhengshi,
			// Token: 0x04000035 RID: 53
			[EnumDescription("开除学籍")]
			kaichu_xueji
		}

		// Token: 0x02000009 RID: 9
		public enum FileType
		{
			// Token: 0x04000037 RID: 55
			[EnumDescription("images")]
			images = 1,
			// Token: 0x04000038 RID: 56
			[EnumDescription("flashs")]
			flashs,
			// Token: 0x04000039 RID: 57
			[EnumDescription("files")]
			files,
			// Token: 0x0400003A RID: 58
			[EnumDescription("videos")]
			videos,
			// Token: 0x0400003B RID: 59
			[EnumDescription("audios")]
			audios,
			// Token: 0x0400003C RID: 60
			[EnumDescription("others")]
			others
		}

		// Token: 0x0200000A RID: 10
		public enum AttachmentType
		{
			// Token: 0x0400003E RID: 62
			[EnumDescription("教师荣誉获奖附件")]
			TeacherHonor = 1,
			// Token: 0x0400003F RID: 63
			[EnumDescription("教师科研获奖附件")]
			TeacherResearch,
			// Token: 0x04000040 RID: 64
			[EnumDescription("学校荣誉附件")]
			SchoolHonor,
			// Token: 0x04000041 RID: 65
			[EnumDescription("学生荣誉附件")]
			StudentHonor
		}

		// Token: 0x0200000B RID: 11
		public enum ActionType
		{
			// Token: 0x04000043 RID: 67
			[EnumDescription("增加")]
			Add = 1,
			// Token: 0x04000044 RID: 68
			[EnumDescription("编辑")]
			Edit,
			// Token: 0x04000045 RID: 69
			[EnumDescription("查看")]
			View,
			// Token: 0x04000046 RID: 70
			[EnumDescription("删除")]
			Delete,
			// Token: 0x04000047 RID: 71
			[EnumDescription("审核")]
			Audit
		}

		// Token: 0x0200000C RID: 12
		public enum ModuleType
		{
			// Token: 0x04000049 RID: 73
			[EnumDescription("管理后台菜单")]
			SystemMenu = 1,
			// Token: 0x0400004A RID: 74
			[EnumDescription("县区引导菜单")]
			WelcomeMenu,
			// Token: 0x0400004B RID: 75
			[EnumDescription("智慧校园引导菜单")]
			WelcomeSchoolMenu
		}

		// Token: 0x0200000D RID: 13
		public enum AdminRoleLevel
		{
			// Token: 0x0400004D RID: 77
			[EnumDescription("省级管理员")]
			ProvinceAdmin = 1,
			// Token: 0x0400004E RID: 78
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x0400004F RID: 79
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x04000050 RID: 80
			[EnumDescription("校级管理员")]
			SchoolAdmin = 5
		}

		// Token: 0x0200000E RID: 14
		public enum PaymentModule
		{
			// Token: 0x04000052 RID: 82
			[EnumDescription("自定义发送")]
			Free,
			// Token: 0x04000053 RID: 83
			[EnumDescription("作业推送")]
			Homeworks,
			// Token: 0x04000054 RID: 84
			[EnumDescription("公文推送")]
			GongWen,
			// Token: 0x04000055 RID: 85
			[EnumDescription("邮件推送")]
			Email,
			// Token: 0x04000056 RID: 86
			[EnumDescription("工资推送")]
			Salary,
			// Token: 0x04000057 RID: 87
			[EnumDescription("考试成绩推送")]
			Score,
			// Token: 0x04000058 RID: 88
			[EnumDescription("公告通知")]
			SchoolNotes,
			// Token: 0x04000059 RID: 89
			[EnumDescription("评语推送")]
			StudentInfos,
			// Token: 0x0400005A RID: 90
			[EnumDescription("考试安排推送")]
			Test,
			// Token: 0x0400005B RID: 91
			[EnumDescription("报修推送")]
			Edms,
			// Token: 0x0400005C RID: 92
			[EnumDescription("请假提醒")]
			Leave,
			// Token: 0x0400005D RID: 93
			[EnumDescription("班级公告通知")]
			ClassNotes,
			// Token: 0x0400005E RID: 94
			[EnumDescription("报到通知")]
			Registration,
			// Token: 0x0400005F RID: 95
			[EnumDescription("报到成功通知")]
			SuccessRegistration,
			// Token: 0x04000060 RID: 96
			[EnumDescription("微信功能")]
			WeiXin,
			// Token: 0x04000061 RID: 97
			[EnumDescription("特长生报名通知结果")]
			TCSBMResult
		}

		// Token: 0x0200000F RID: 15
		public enum OrdersStatus
		{
			// Token: 0x04000063 RID: 99
			[EnumDescription("下单")]
			Orders,
			// Token: 0x04000064 RID: 100
			[EnumDescription("结束订单")]
			End,
			// Token: 0x04000065 RID: 101
			[EnumDescription("取消订单")]
			Cancel,
			// Token: 0x04000066 RID: 102
			[EnumDescription("超时")]
			Overtime = 9
		}

		// Token: 0x02000010 RID: 16
		public enum PayType
		{
			// Token: 0x04000068 RID: 104
			[EnumDescription("支付宝")]
			Alipay = 1,
			// Token: 0x04000069 RID: 105
			[EnumDescription("微信支付")]
			Wxpay
		}

		// Token: 0x02000011 RID: 17
		public enum RtDataType
		{
			// Token: 0x0400006B RID: 107
			[EnumDescription("Int")]
			Int = 1,
			// Token: 0x0400006C RID: 108
			[EnumDescription("Decimal")]
			Decimal,
			// Token: 0x0400006D RID: 109
			[EnumDescription("Nvarchar")]
			Nvarchar,
			// Token: 0x0400006E RID: 110
			[EnumDescription("Date")]
			Date,
			// Token: 0x0400006F RID: 111
			[EnumDescription("DateTime")]
			DateTime,
			// Token: 0x04000070 RID: 112
			[EnumDescription("Uniuniqueidentifier")]
			Uniuniqueidentifier,
			// Token: 0x04000071 RID: 113
			[EnumDescription("bit")]
			bit
		}

		// Token: 0x02000012 RID: 18
		public enum RtParamDisplayType
		{
			// Token: 0x04000073 RID: 115
			[EnumDescription("TextBox")]
			TextBox = 1,
			// Token: 0x04000074 RID: 116
			[EnumDescription("DropDownList")]
			DropDownList,
			// Token: 0x04000075 RID: 117
			[EnumDescription("DatePicker")]
			DatePicker
		}
	}
}
