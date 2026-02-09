using System;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x0200000B RID: 11
	public class CodeTable
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00005A6A File Offset: 0x00004A6A
		public static void BindDropDownList(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "EnumValue";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005A99 File Offset: 0x00004A99
		public static void BindDropDownListFieldName(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "FieldName";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005AC8 File Offset: 0x00004AC8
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

		// Token: 0x0600005F RID: 95 RVA: 0x00005B30 File Offset: 0x00004B30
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

		// Token: 0x06000060 RID: 96 RVA: 0x00005A6A File Offset: 0x00004A6A
		public static void BindRadioButtonList(RadioButtonList radioListObject, Type obj)
		{
			radioListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			radioListObject.DataValueField = "EnumValue";
			radioListObject.DataTextField = "EnumDisplayText";
			radioListObject.DataBind();
		}

		// Token: 0x04000015 RID: 21
		public const string EncryptKeyNormal = "taozhi";

		// Token: 0x04000016 RID: 22
		public const string EncryptKeyNormal2 = "taozhi63";

		// Token: 0x04000017 RID: 23
		public const string EncryptKeyPwd = "t@oZh1#888~";

		// Token: 0x04000018 RID: 24
		public const string EncryptKeySys = "Xue@Yun%66";

		// Token: 0x02000054 RID: 84
		public enum SysVersion
		{
			// Token: 0x040000BE RID: 190
			[EnumDescription("3.0")]
			Version30 = 1,
			// Token: 0x040000BF RID: 191
			[EnumDescription("4.0")]
			Version40
		}

		// Token: 0x02000055 RID: 85
		public enum Namerule
		{
			// Token: 0x040000C1 RID: 193
			[EnumDescription("传统")]
			Normal = 1,
			// Token: 0x040000C2 RID: 194
			[EnumDescription("九年制")]
			NineYearScheme
		}

		// Token: 0x02000056 RID: 86
		public enum TermName
		{
			// Token: 0x040000C4 RID: 196
			[EnumDescription("第一学期")]
			FirstTerm = 1,
			// Token: 0x040000C5 RID: 197
			[EnumDescription("第二学期")]
			SecondTerm
		}

		// Token: 0x02000057 RID: 87
		public enum MessageType
		{
			// Token: 0x040000C7 RID: 199
			[EnumDescription("教师生日")]
			jiaoshi_shengri = 1,
			// Token: 0x040000C8 RID: 200
			[EnumDescription("公文信息")]
			gong_wen,
			// Token: 0x040000C9 RID: 201
			[EnumDescription("邮件信息")]
			you_jian,
			// Token: 0x040000CA RID: 202
			[EnumDescription("考试信息")]
			kao_shi,
			// Token: 0x040000CB RID: 203
			[EnumDescription("作业信息")]
			zuo_ye,
			// Token: 0x040000CC RID: 204
			[EnumDescription("报修信息")]
			bao_xiu,
			// Token: 0x040000CD RID: 205
			[EnumDescription("请假信息")]
			qing_jia,
			// Token: 0x040000CE RID: 206
			[EnumDescription("通知公告")]
			gonggao_tongzhi,
			// Token: 0x040000CF RID: 207
			[EnumDescription("报销信息")]
			bao_xiao,
			// Token: 0x040000D0 RID: 208
			[EnumDescription("借款信息")]
			jie_kuan,
			// Token: 0x040000D1 RID: 209
			[EnumDescription("预支信息")]
			yu_zhi,
			// Token: 0x040000D2 RID: 210
			[EnumDescription("学期评语")]
			xueqi_pingyu,
			// Token: 0x040000D3 RID: 211
			[EnumDescription("学生评价")]
			xuesheng_pingjia,
			// Token: 0x040000D4 RID: 212
			[EnumDescription("学生成长记录")]
			xuesheng_chengzhang,
			// Token: 0x040000D5 RID: 213
			[EnumDescription("班务日志")]
			banwu_rizhi,
			// Token: 0x040000D6 RID: 214
			[EnumDescription("工资信息")]
			gong_zi
		}

		// Token: 0x02000058 RID: 88
		public enum MessageLevel
		{
			// Token: 0x040000D8 RID: 216
			[EnumDescription("普通")]
			Normal = 1,
			// Token: 0x040000D9 RID: 217
			[EnumDescription("紧急")]
			Fast,
			// Token: 0x040000DA RID: 218
			[EnumDescription("非常紧急")]
			VeryFast
		}

		// Token: 0x02000059 RID: 89
		public enum SendType
		{
			// Token: 0x040000DC RID: 220
			[EnumDescription("单用户")]
			SingleUser = 1,
			// Token: 0x040000DD RID: 221
			[EnumDescription("多用户")]
			MultiUser,
			// Token: 0x040000DE RID: 222
			[EnumDescription("某一角色用户")]
			RoleUser,
			// Token: 0x040000DF RID: 223
			[EnumDescription("所有用户")]
			AllUser
		}

		// Token: 0x0200005A RID: 90
		public enum AbnormalType
		{
			// Token: 0x040000E1 RID: 225
			[EnumDescription("留级")]
			liu_ji = 1,
			// Token: 0x040000E2 RID: 226
			[EnumDescription("跳级")]
			tiao_ji,
			// Token: 0x040000E3 RID: 227
			[EnumDescription("试读")]
			shi_du,
			// Token: 0x040000E4 RID: 228
			[EnumDescription("休学")]
			xiu_xue,
			// Token: 0x040000E5 RID: 229
			[EnumDescription("复学")]
			fu_xue,
			// Token: 0x040000E6 RID: 230
			[EnumDescription("停学")]
			ting_xue,
			// Token: 0x040000E7 RID: 231
			[EnumDescription("转学（转出）")]
			zhuanxue_zhuanchu,
			// Token: 0x040000E8 RID: 232
			[EnumDescription("转学（转入）")]
			zhuanxue_zhuanru,
			// Token: 0x040000E9 RID: 233
			[EnumDescription("退学")]
			tui_xue,
			// Token: 0x040000EA RID: 234
			[EnumDescription("辍学")]
			chuo_xue,
			// Token: 0x040000EB RID: 235
			[EnumDescription("正常死亡")]
			zhengchang_siwang,
			// Token: 0x040000EC RID: 236
			[EnumDescription("非正常死亡")]
			feizhengchang_siwang,
			// Token: 0x040000ED RID: 237
			[EnumDescription("借读")]
			jie_du,
			// Token: 0x040000EE RID: 238
			[EnumDescription("借读转正式")]
			jiedu_zhuanzhengshi,
			// Token: 0x040000EF RID: 239
			[EnumDescription("试读转正式")]
			shidu_zhuanzhengshi,
			// Token: 0x040000F0 RID: 240
			[EnumDescription("开除学籍")]
			kaichu_xueji
		}

		// Token: 0x0200005B RID: 91
		public enum FileType
		{
			// Token: 0x040000F2 RID: 242
			[EnumDescription("images")]
			images = 1,
			// Token: 0x040000F3 RID: 243
			[EnumDescription("flashs")]
			flashs,
			// Token: 0x040000F4 RID: 244
			[EnumDescription("files")]
			files,
			// Token: 0x040000F5 RID: 245
			[EnumDescription("videos")]
			videos,
			// Token: 0x040000F6 RID: 246
			[EnumDescription("audios")]
			audios,
			// Token: 0x040000F7 RID: 247
			[EnumDescription("others")]
			others
		}

		// Token: 0x0200005C RID: 92
		public enum AttachmentType
		{
			// Token: 0x040000F9 RID: 249
			[EnumDescription("教师荣誉获奖附件")]
			TeacherHonor = 1,
			// Token: 0x040000FA RID: 250
			[EnumDescription("教师科研获奖附件")]
			TeacherResearch,
			// Token: 0x040000FB RID: 251
			[EnumDescription("学校荣誉附件")]
			SchoolHonor,
			// Token: 0x040000FC RID: 252
			[EnumDescription("学生荣誉附件")]
			StudentHonor
		}

		// Token: 0x0200005D RID: 93
		public enum ActionType
		{
			// Token: 0x040000FE RID: 254
			[EnumDescription("增加")]
			Add = 1,
			// Token: 0x040000FF RID: 255
			[EnumDescription("编辑")]
			Edit,
			// Token: 0x04000100 RID: 256
			[EnumDescription("查看")]
			View,
			// Token: 0x04000101 RID: 257
			[EnumDescription("删除")]
			Delete,
			// Token: 0x04000102 RID: 258
			[EnumDescription("审核")]
			Audit
		}

		// Token: 0x0200005E RID: 94
		public enum ModuleType
		{
			// Token: 0x04000104 RID: 260
			[EnumDescription("子系统")]
			AppMenu,
			// Token: 0x04000105 RID: 261
			[EnumDescription("管理后台菜单")]
			SystemMenu,
			// Token: 0x04000106 RID: 262
			[EnumDescription("县区引导菜单")]
			WelcomeMenu,
			// Token: 0x04000107 RID: 263
			[EnumDescription("智慧校园引导菜单")]
			WelcomeSchoolMenu
		}

		// Token: 0x0200005F RID: 95
		public enum AdminRoleLevel
		{
			// Token: 0x04000109 RID: 265
			[EnumDescription("全局角色")]
			NormalAdmin,
			// Token: 0x0400010A RID: 266
			[EnumDescription("省级管理员")]
			ProvinceAdmin,
			// Token: 0x0400010B RID: 267
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x0400010C RID: 268
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x0400010D RID: 269
			[EnumDescription("校级管理员")]
			SchoolAdmin,
			// Token: 0x0400010E RID: 270
			[EnumDescription("教师级别")]
			Teacher = 6,
			// Token: 0x0400010F RID: 271
			[EnumDescription("学生级别")]
			Students,
			// Token: 0x04000110 RID: 272
			[EnumDescription("家长级别")]
			Parents,
			// Token: 0x04000111 RID: 273
			[EnumDescription("其它角色")]
			Other
		}

		// Token: 0x02000060 RID: 96
		public enum PaymentModule
		{
			// Token: 0x04000113 RID: 275
			[EnumDescription("自定义发送")]
			Free,
			// Token: 0x04000114 RID: 276
			[EnumDescription("作业推送")]
			Homeworks,
			// Token: 0x04000115 RID: 277
			[EnumDescription("公文推送")]
			GongWen,
			// Token: 0x04000116 RID: 278
			[EnumDescription("邮件推送")]
			Email,
			// Token: 0x04000117 RID: 279
			[EnumDescription("工资推送")]
			Salary,
			// Token: 0x04000118 RID: 280
			[EnumDescription("考试成绩推送")]
			Score,
			// Token: 0x04000119 RID: 281
			[EnumDescription("公告通知")]
			SchoolNotes,
			// Token: 0x0400011A RID: 282
			[EnumDescription("评语推送")]
			StudentInfos,
			// Token: 0x0400011B RID: 283
			[EnumDescription("考试安排推送")]
			Test,
			// Token: 0x0400011C RID: 284
			[EnumDescription("报修推送")]
			Edms,
			// Token: 0x0400011D RID: 285
			[EnumDescription("请假提醒")]
			Leave,
			// Token: 0x0400011E RID: 286
			[EnumDescription("班级公告通知")]
			ClassNotes,
			// Token: 0x0400011F RID: 287
			[EnumDescription("报到通知")]
			Registration,
			// Token: 0x04000120 RID: 288
			[EnumDescription("报到成功通知")]
			SuccessRegistration,
			// Token: 0x04000121 RID: 289
			[EnumDescription("微信功能")]
			WeiXin,
			// Token: 0x04000122 RID: 290
			[EnumDescription("特长生报名通知结果")]
			TCSBMResult
		}

		// Token: 0x02000061 RID: 97
		public enum OrdersStatus
		{
			// Token: 0x04000124 RID: 292
			[EnumDescription("下单")]
			Orders,
			// Token: 0x04000125 RID: 293
			[EnumDescription("结束订单")]
			End,
			// Token: 0x04000126 RID: 294
			[EnumDescription("取消订单")]
			Cancel,
			// Token: 0x04000127 RID: 295
			[EnumDescription("超时")]
			Overtime = 9
		}

		// Token: 0x02000062 RID: 98
		public enum PayType
		{
			// Token: 0x04000129 RID: 297
			[EnumDescription("支付宝")]
			Alipay = 1,
			// Token: 0x0400012A RID: 298
			[EnumDescription("微信支付")]
			Wxpay
		}

		// Token: 0x02000063 RID: 99
		public enum RtDataType
		{
			// Token: 0x0400012C RID: 300
			[EnumDescription("Int")]
			Int = 1,
			// Token: 0x0400012D RID: 301
			[EnumDescription("Decimal")]
			Decimal,
			// Token: 0x0400012E RID: 302
			[EnumDescription("Nvarchar")]
			Nvarchar,
			// Token: 0x0400012F RID: 303
			[EnumDescription("Date")]
			Date,
			// Token: 0x04000130 RID: 304
			[EnumDescription("DateTime")]
			DateTime,
			// Token: 0x04000131 RID: 305
			[EnumDescription("Uniuniqueidentifier")]
			Uniuniqueidentifier,
			// Token: 0x04000132 RID: 306
			[EnumDescription("bit")]
			bit
		}

		// Token: 0x02000064 RID: 100
		public enum RtParamDisplayType
		{
			// Token: 0x04000134 RID: 308
			[EnumDescription("TextBox")]
			TextBox = 1,
			// Token: 0x04000135 RID: 309
			[EnumDescription("DropDownList")]
			DropDownList,
			// Token: 0x04000136 RID: 310
			[EnumDescription("DatePicker")]
			DatePicker
		}

		// Token: 0x02000065 RID: 101
		public enum TeaLeaves
		{
			// Token: 0x04000138 RID: 312
			[EnumDescription("等待教研组审批")]
			WaitGroup = 1,
			// Token: 0x04000139 RID: 313
			[EnumDescription("教研组长审批未通过")]
			NoPassGroup,
			// Token: 0x0400013A RID: 314
			[EnumDescription("等待校办审批")]
			WaitHead,
			// Token: 0x0400013B RID: 315
			[EnumDescription("校办审批未通过")]
			NoPassHead,
			// Token: 0x0400013C RID: 316
			[EnumDescription("等待校长审批")]
			WaitMaster,
			// Token: 0x0400013D RID: 317
			[EnumDescription("校长审批未通过")]
			NoPassMaster,
			// Token: 0x0400013E RID: 318
			[EnumDescription("已批准请假")]
			IsOk,
			// Token: 0x0400013F RID: 319
			[EnumDescription("申请销假中")]
			WaitBack,
			// Token: 0x04000140 RID: 320
			[EnumDescription("销假完成")]
			BackOver
		}

		// Token: 0x02000066 RID: 102
		public enum FaceModule
		{
			// Token: 0x04000142 RID: 322
			[EnumDescription("百度人脸")]
			Baidu = 1,
			// Token: 0x04000143 RID: 323
			[EnumDescription("海康人脸")]
			HK,
			// Token: 0x04000144 RID: 324
			[EnumDescription("虹软人脸")]
			Arc
		}
	}
}
