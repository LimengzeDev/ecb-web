using System;

namespace ECB.API.Common
{
	// Token: 0x02000016 RID: 22
	public class CommonEnums
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00006B1C File Offset: 0x00004D1C
		public static string GetGoodRepairStatus_Description(string Value)
		{
			CommonEnums.GoodRepairStatus goodRepairStatus = (CommonEnums.GoodRepairStatus)Enum.Parse(typeof(CommonEnums.GoodRepairStatus), Value);
			return EnumDescription.GetDescription(goodRepairStatus);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006B50 File Offset: 0x00004D50
		public static string Getoperationstatu(string Value)
		{
			CommonEnums.operation_statu operation_statu = (CommonEnums.operation_statu)Enum.Parse(typeof(CommonEnums.operation_statu), Value);
			return EnumDescription.GetDescription(operation_statu);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006B84 File Offset: 0x00004D84
		public static string GetStatusCode(string Value)
		{
			CommonEnums.StatusCode statusCode = (CommonEnums.StatusCode)Enum.Parse(typeof(CommonEnums.StatusCode), Value);
			return EnumDescription.GetDescription(statusCode);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00006BB8 File Offset: 0x00004DB8
		public static string GetPurchaseStatus(string Value)
		{
			CommonEnums.purchase_StatusCode purchase_StatusCode = (CommonEnums.purchase_StatusCode)Enum.Parse(typeof(CommonEnums.purchase_StatusCode), Value);
			return EnumDescription.GetDescription(purchase_StatusCode);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006BEC File Offset: 0x00004DEC
		public static string Getoperationpurchasestatu(string Value)
		{
			CommonEnums.operation_purchase_status operation_purchase_status = (CommonEnums.operation_purchase_status)Enum.Parse(typeof(CommonEnums.operation_purchase_status), Value);
			return EnumDescription.GetDescription(operation_purchase_status);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006C20 File Offset: 0x00004E20
		public static string Getecb_StatusCode(string Value)
		{
			CommonEnums.ecb_StatusCode ecb_StatusCode = (CommonEnums.ecb_StatusCode)Enum.Parse(typeof(CommonEnums.ecb_StatusCode), Value);
			return EnumDescription.GetDescription(ecb_StatusCode);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006C54 File Offset: 0x00004E54
		public static string Getkq_Status(string Value)
		{
			CommonEnums.kq_Status kq_Status = (CommonEnums.kq_Status)Enum.Parse(typeof(CommonEnums.kq_Status), Value);
			return EnumDescription.GetDescription(kq_Status);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006C88 File Offset: 0x00004E88
		public static string Getecb_BrandType(string Value)
		{
			CommonEnums.ecb_BrandType ecb_BrandType = (CommonEnums.ecb_BrandType)Enum.Parse(typeof(CommonEnums.ecb_BrandType), Value);
			return EnumDescription.GetDescription(ecb_BrandType);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006CBC File Offset: 0x00004EBC
		public static string Getecb_ScoreType(string Value)
		{
			CommonEnums.ecb_ScoreType ecb_ScoreType = (CommonEnums.ecb_ScoreType)Enum.Parse(typeof(CommonEnums.ecb_ScoreType), Value);
			return EnumDescription.GetDescription(ecb_ScoreType);
		}

		// Token: 0x02000033 RID: 51
		public enum AdminRoleLevel
		{
			// Token: 0x040000EB RID: 235
			[EnumDescription("全局角色")]
			NormalAdmin,
			// Token: 0x040000EC RID: 236
			[EnumDescription("省级管理员")]
			ProvinceAdmin,
			// Token: 0x040000ED RID: 237
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x040000EE RID: 238
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x040000EF RID: 239
			[EnumDescription("校级管理员")]
			SchoolAdmin,
			// Token: 0x040000F0 RID: 240
			[EnumDescription("教师级别")]
			Teacher = 6,
			// Token: 0x040000F1 RID: 241
			[EnumDescription("学生级别")]
			Students,
			// Token: 0x040000F2 RID: 242
			[EnumDescription("家长级别")]
			Parents,
			// Token: 0x040000F3 RID: 243
			[EnumDescription("其它角色")]
			Other
		}

		// Token: 0x02000034 RID: 52
		public enum ItemType
		{
			// Token: 0x040000F5 RID: 245
			[EnumDescription("问答题")]
			Question = 1,
			// Token: 0x040000F6 RID: 246
			[EnumDescription("单选题")]
			Radio,
			// Token: 0x040000F7 RID: 247
			[EnumDescription("不定项")]
			Check,
			// Token: 0x040000F8 RID: 248
			[EnumDescription("投票单选题")]
			RadioVote,
			// Token: 0x040000F9 RID: 249
			[EnumDescription("投票多选题")]
			CheckVote
		}

		// Token: 0x02000035 RID: 53
		public enum Status
		{
			// Token: 0x040000FB RID: 251
			[EnumDescription("未开始")]
			Not_At_The = 1,
			// Token: 0x040000FC RID: 252
			[EnumDescription("暂停")]
			Suspended,
			// Token: 0x040000FD RID: 253
			[EnumDescription("正常")]
			Normal,
			// Token: 0x040000FE RID: 254
			[EnumDescription("结束")]
			Over
		}

		// Token: 0x02000036 RID: 54
		public enum SortType
		{
			// Token: 0x04000100 RID: 256
			[EnumDescription("升序")]
			sx,
			// Token: 0x04000101 RID: 257
			[EnumDescription("降序")]
			jx
		}

		// Token: 0x02000037 RID: 55
		public enum nwrzItemType
		{
			// Token: 0x04000103 RID: 259
			[EnumDescription("人数")]
			Population,
			// Token: 0x04000104 RID: 260
			[EnumDescription("分数")]
			Grades,
			// Token: 0x04000105 RID: 261
			[EnumDescription("其他")]
			Other
		}

		// Token: 0x02000038 RID: 56
		[EnumDescription("保修状态")]
		public enum GoodRepairStatus
		{
			// Token: 0x04000107 RID: 263
			[EnumDescription("已拒绝")]
			reject = -1,
			// Token: 0x04000108 RID: 264
			[EnumDescription("审核中")]
			toaudit,
			// Token: 0x04000109 RID: 265
			[EnumDescription("申请报修中")]
			toapply,
			// Token: 0x0400010A RID: 266
			[EnumDescription("维修结束")]
			maintained,
			// Token: 0x0400010B RID: 267
			[EnumDescription("出库中")]
			todelivery,
			// Token: 0x0400010C RID: 268
			[EnumDescription("流程结束")]
			end = 9
		}

		// Token: 0x02000039 RID: 57
		[EnumDescription("申购审核状态")]
		public enum purchase_StatusCode
		{
			// Token: 0x0400010E RID: 270
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x0400010F RID: 271
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x04000110 RID: 272
			[EnumDescription("待采购")]
			ToPurchase,
			// Token: 0x04000111 RID: 273
			[EnumDescription("已入库")]
			InStock,
			// Token: 0x04000112 RID: 274
			[EnumDescription("撤回")]
			Retract,
			// Token: 0x04000113 RID: 275
			[EnumDescription("采购中")]
			Purchase,
			// Token: 0x04000114 RID: 276
			[EnumDescription("采购待审核")]
			waitPurchase,
			// Token: 0x04000115 RID: 277
			[EnumDescription("采购驳回")]
			PurchaseReject,
			// Token: 0x04000116 RID: 278
			[EnumDescription("废弃")]
			Abandon = 0
		}

		// Token: 0x0200003A RID: 58
		public enum StatusCode
		{
			// Token: 0x04000118 RID: 280
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x04000119 RID: 281
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x0400011A RID: 282
			[EnumDescription("待发放")]
			ToIssue,
			// Token: 0x0400011B RID: 283
			[EnumDescription("待领取")]
			ToDraw,
			// Token: 0x0400011C RID: 284
			[EnumDescription("已领取")]
			DrawDown,
			// Token: 0x0400011D RID: 285
			[EnumDescription("撤回")]
			Retract,
			// Token: 0x0400011E RID: 286
			[EnumDescription("废弃")]
			Abandon = 9
		}

		// Token: 0x0200003B RID: 59
		[EnumDescription("审批流程类型")]
		public enum TypeCode
		{
			// Token: 0x04000120 RID: 288
			[EnumDescription("申领流程")]
			apply = 1,
			// Token: 0x04000121 RID: 289
			[EnumDescription("申购流程")]
			purchase,
			// Token: 0x04000122 RID: 290
			[EnumDescription("采购流程")]
			procurement
		}

		// Token: 0x0200003C RID: 60
		public enum operation_statu
		{
			// Token: 0x04000124 RID: 292
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x04000125 RID: 293
			[EnumDescription("待审核")]
			waitAudit,
			// Token: 0x04000126 RID: 294
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x04000127 RID: 295
			[EnumDescription("驳回")]
			back,
			// Token: 0x04000128 RID: 296
			[EnumDescription("废弃")]
			discard,
			// Token: 0x04000129 RID: 297
			[EnumDescription("待发放")]
			tosend,
			// Token: 0x0400012A RID: 298
			[EnumDescription("已发放")]
			sended,
			// Token: 0x0400012B RID: 299
			[EnumDescription("待领取")]
			torecive,
			// Token: 0x0400012C RID: 300
			[EnumDescription("领取")]
			recive,
			// Token: 0x0400012D RID: 301
			[EnumDescription("撤回")]
			Retract
		}

		// Token: 0x0200003D RID: 61
		public enum operation_purchase_status
		{
			// Token: 0x0400012F RID: 303
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x04000130 RID: 304
			[EnumDescription("待审核")]
			waitAudit,
			// Token: 0x04000131 RID: 305
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x04000132 RID: 306
			[EnumDescription("驳回")]
			back,
			// Token: 0x04000133 RID: 307
			[EnumDescription("废弃")]
			discard,
			// Token: 0x04000134 RID: 308
			[EnumDescription("待采购")]
			ToPurchase,
			// Token: 0x04000135 RID: 309
			[EnumDescription("已入库")]
			InStock,
			// Token: 0x04000136 RID: 310
			[EnumDescription("采购提交")]
			PurchaseSummit = 11,
			// Token: 0x04000137 RID: 311
			[EnumDescription("采购中")]
			Purchase = 10,
			// Token: 0x04000138 RID: 312
			[EnumDescription("审核通过")]
			AuditPurchase = 9,
			// Token: 0x04000139 RID: 313
			[EnumDescription("撤回")]
			Retract = 8,
			// Token: 0x0400013A RID: 314
			[EnumDescription("采购驳回")]
			PurchaseReject = 12
		}

		// Token: 0x0200003E RID: 62
		public enum ecb_StatusCode
		{
			// Token: 0x0400013C RID: 316
			[EnumDescription("紧急通知")]
			Warning = 1,
			// Token: 0x0400013D RID: 317
			[EnumDescription("访客模式")]
			Welcome,
			// Token: 0x0400013E RID: 318
			[EnumDescription("考试模式")]
			Exam,
			// Token: 0x0400013F RID: 319
			[EnumDescription("上课模式")]
			InClass,
			// Token: 0x04000140 RID: 320
			[EnumDescription("放学模式")]
			OffSchool,
			// Token: 0x04000141 RID: 321
			[EnumDescription("课间模式")]
			OffClass,
			// Token: 0x04000142 RID: 322
			[EnumDescription("校宣模式")]
			SchoolSpread,
			// Token: 0x04000143 RID: 323
			[EnumDescription("离线")]
			OffLine = -1
		}

		// Token: 0x0200003F RID: 63
		public enum kq_Status
		{
			// Token: 0x04000145 RID: 325
			[EnumDescription("正常")]
			Normal = 1,
			// Token: 0x04000146 RID: 326
			[EnumDescription("迟到")]
			late,
			// Token: 0x04000147 RID: 327
			[EnumDescription("缺席")]
			absent,
			// Token: 0x04000148 RID: 328
			[EnumDescription("请假")]
			leave
		}

		// Token: 0x02000040 RID: 64
		public enum ecb_BrandType
		{
			// Token: 0x0400014A RID: 330
			[EnumDescription("班牌")]
			ClassBrand = 1,
			// Token: 0x0400014B RID: 331
			[EnumDescription("功能室")]
			Function,
			// Token: 0x0400014C RID: 332
			[EnumDescription("楼牌")]
			LouPai,
			// Token: 0x0400014D RID: 333
			[EnumDescription("看板")]
			KanBan,
			// Token: 0x0400014E RID: 334
			[EnumDescription("门卫牌")]
			MenWei
		}

		// Token: 0x02000041 RID: 65
		public enum ecb_ScoreType
		{
			// Token: 0x04000150 RID: 336
			[EnumDescription("风采")]
			Activity = 1,
			// Token: 0x04000151 RID: 337
			[EnumDescription("荣誉")]
			Honors,
			// Token: 0x04000152 RID: 338
			[EnumDescription("作品")]
			Works,
			// Token: 0x04000153 RID: 339
			[EnumDescription("表扬")]
			Praise
		}

		// Token: 0x02000042 RID: 66
		public enum AttendStage
		{
			// Token: 0x04000155 RID: 341
			[EnumDescription("上午")]
			morning = 1,
			// Token: 0x04000156 RID: 342
			[EnumDescription("下午")]
			afternoon,
			// Token: 0x04000157 RID: 343
			[EnumDescription("晚上")]
			evening
		}

		// Token: 0x02000043 RID: 67
		public enum AttendanceType
		{
			// Token: 0x04000159 RID: 345
			[EnumDescription("进")]
			IN = 1,
			// Token: 0x0400015A RID: 346
			[EnumDescription("出")]
			OUT
		}

		// Token: 0x02000044 RID: 68
		public enum UserType
		{
			// Token: 0x0400015C RID: 348
			[EnumDescription("总务维修员")]
			ZWrepair = 11,
			// Token: 0x0400015D RID: 349
			[EnumDescription("总务审核员")]
			ZWaudit,
			// Token: 0x0400015E RID: 350
			[EnumDescription("电教维修员")]
			DJrepair = 21,
			// Token: 0x0400015F RID: 351
			[EnumDescription("电教审核员")]
			DJaudit
		}
	}
}
