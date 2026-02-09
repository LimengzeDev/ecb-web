using System;

namespace ECB.API.Common
{
	// Token: 0x02000006 RID: 6
	public class CommonEnums
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002120 File Offset: 0x00000320
		public static string GetGoodRepairStatus_Description(string Value)
		{
			CommonEnums.GoodRepairStatus goodRepairStatus = (CommonEnums.GoodRepairStatus)Enum.Parse(typeof(CommonEnums.GoodRepairStatus), Value);
			return EnumDescription.GetDescription(goodRepairStatus);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002154 File Offset: 0x00000354
		public static string Getoperationstatu(string Value)
		{
			CommonEnums.operation_statu operation_statu = (CommonEnums.operation_statu)Enum.Parse(typeof(CommonEnums.operation_statu), Value);
			return EnumDescription.GetDescription(operation_statu);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
		public static string GetStatusCode(string Value)
		{
			CommonEnums.StatusCode statusCode = (CommonEnums.StatusCode)Enum.Parse(typeof(CommonEnums.StatusCode), Value);
			return EnumDescription.GetDescription(statusCode);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021BC File Offset: 0x000003BC
		public static string GetPurchaseStatus(string Value)
		{
			CommonEnums.purchase_StatusCode purchase_StatusCode = (CommonEnums.purchase_StatusCode)Enum.Parse(typeof(CommonEnums.purchase_StatusCode), Value);
			return EnumDescription.GetDescription(purchase_StatusCode);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021F0 File Offset: 0x000003F0
		public static string Getoperationpurchasestatu(string Value)
		{
			CommonEnums.operation_purchase_status operation_purchase_status = (CommonEnums.operation_purchase_status)Enum.Parse(typeof(CommonEnums.operation_purchase_status), Value);
			return EnumDescription.GetDescription(operation_purchase_status);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002224 File Offset: 0x00000424
		public static string Getecb_StatusCode(string Value)
		{
			CommonEnums.ecb_StatusCode ecb_StatusCode = (CommonEnums.ecb_StatusCode)Enum.Parse(typeof(CommonEnums.ecb_StatusCode), Value);
			return EnumDescription.GetDescription(ecb_StatusCode);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002258 File Offset: 0x00000458
		public static string Getkq_Status(string Value)
		{
			CommonEnums.kq_Status kq_Status = (CommonEnums.kq_Status)Enum.Parse(typeof(CommonEnums.kq_Status), Value);
			return EnumDescription.GetDescription(kq_Status);
		}

		// Token: 0x02000007 RID: 7
		public enum AdminRoleLevel
		{
			// Token: 0x0400001D RID: 29
			[EnumDescription("全局角色")]
			NormalAdmin,
			// Token: 0x0400001E RID: 30
			[EnumDescription("省级管理员")]
			ProvinceAdmin,
			// Token: 0x0400001F RID: 31
			[EnumDescription("市级管理员")]
			CityAdmin,
			// Token: 0x04000020 RID: 32
			[EnumDescription("县级管理员")]
			CountyAdmin,
			// Token: 0x04000021 RID: 33
			[EnumDescription("校级管理员")]
			SchoolAdmin,
			// Token: 0x04000022 RID: 34
			[EnumDescription("教师级别")]
			Teacher = 6,
			// Token: 0x04000023 RID: 35
			[EnumDescription("学生级别")]
			Students,
			// Token: 0x04000024 RID: 36
			[EnumDescription("家长级别")]
			Parents,
			// Token: 0x04000025 RID: 37
			[EnumDescription("其它角色")]
			Other
		}

		// Token: 0x02000008 RID: 8
		public enum ItemType
		{
			// Token: 0x04000027 RID: 39
			[EnumDescription("问答题")]
			Question = 1,
			// Token: 0x04000028 RID: 40
			[EnumDescription("单选题")]
			Radio,
			// Token: 0x04000029 RID: 41
			[EnumDescription("不定项")]
			Check,
			// Token: 0x0400002A RID: 42
			[EnumDescription("投票单选题")]
			RadioVote,
			// Token: 0x0400002B RID: 43
			[EnumDescription("投票多选题")]
			CheckVote
		}

		// Token: 0x02000009 RID: 9
		public enum Status
		{
			// Token: 0x0400002D RID: 45
			[EnumDescription("未开始")]
			Not_At_The = 1,
			// Token: 0x0400002E RID: 46
			[EnumDescription("暂停")]
			Suspended,
			// Token: 0x0400002F RID: 47
			[EnumDescription("正常")]
			Normal,
			// Token: 0x04000030 RID: 48
			[EnumDescription("结束")]
			Over
		}

		// Token: 0x0200000A RID: 10
		public enum SortType
		{
			// Token: 0x04000032 RID: 50
			[EnumDescription("升序")]
			sx,
			// Token: 0x04000033 RID: 51
			[EnumDescription("降序")]
			jx
		}

		// Token: 0x0200000B RID: 11
		public enum nwrzItemType
		{
			// Token: 0x04000035 RID: 53
			[EnumDescription("人数")]
			Population,
			// Token: 0x04000036 RID: 54
			[EnumDescription("分数")]
			Grades,
			// Token: 0x04000037 RID: 55
			[EnumDescription("其他")]
			Other
		}

		// Token: 0x0200000C RID: 12
		[EnumDescription("保修状态")]
		public enum GoodRepairStatus
		{
			// Token: 0x04000039 RID: 57
			[EnumDescription("已拒绝")]
			reject = -1,
			// Token: 0x0400003A RID: 58
			[EnumDescription("审核中")]
			toaudit,
			// Token: 0x0400003B RID: 59
			[EnumDescription("申请报修中")]
			toapply,
			// Token: 0x0400003C RID: 60
			[EnumDescription("维修结束")]
			maintained,
			// Token: 0x0400003D RID: 61
			[EnumDescription("出库中")]
			todelivery,
			// Token: 0x0400003E RID: 62
			[EnumDescription("流程结束")]
			end = 9
		}

		// Token: 0x0200000D RID: 13
		[EnumDescription("申购审核状态")]
		public enum purchase_StatusCode
		{
			// Token: 0x04000040 RID: 64
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x04000041 RID: 65
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x04000042 RID: 66
			[EnumDescription("待采购")]
			ToPurchase,
			// Token: 0x04000043 RID: 67
			[EnumDescription("已入库")]
			InStock,
			// Token: 0x04000044 RID: 68
			[EnumDescription("撤回")]
			Retract,
			// Token: 0x04000045 RID: 69
			[EnumDescription("采购中")]
			Purchase,
			// Token: 0x04000046 RID: 70
			[EnumDescription("采购待审核")]
			waitPurchase,
			// Token: 0x04000047 RID: 71
			[EnumDescription("采购驳回")]
			PurchaseReject,
			// Token: 0x04000048 RID: 72
			[EnumDescription("废弃")]
			Abandon = 0
		}

		// Token: 0x0200000E RID: 14
		public enum StatusCode
		{
			// Token: 0x0400004A RID: 74
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x0400004B RID: 75
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x0400004C RID: 76
			[EnumDescription("待发放")]
			ToIssue,
			// Token: 0x0400004D RID: 77
			[EnumDescription("待领取")]
			ToDraw,
			// Token: 0x0400004E RID: 78
			[EnumDescription("已领取")]
			DrawDown,
			// Token: 0x0400004F RID: 79
			[EnumDescription("撤回")]
			Retract,
			// Token: 0x04000050 RID: 80
			[EnumDescription("废弃")]
			Abandon = 9
		}

		// Token: 0x0200000F RID: 15
		[EnumDescription("审批流程类型")]
		public enum TypeCode
		{
			// Token: 0x04000052 RID: 82
			[EnumDescription("申领流程")]
			apply = 1,
			// Token: 0x04000053 RID: 83
			[EnumDescription("申购流程")]
			purchase,
			// Token: 0x04000054 RID: 84
			[EnumDescription("采购流程")]
			procurement
		}

		// Token: 0x02000010 RID: 16
		public enum operation_statu
		{
			// Token: 0x04000056 RID: 86
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x04000057 RID: 87
			[EnumDescription("待审核")]
			waitAudit,
			// Token: 0x04000058 RID: 88
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x04000059 RID: 89
			[EnumDescription("驳回")]
			back,
			// Token: 0x0400005A RID: 90
			[EnumDescription("废弃")]
			discard,
			// Token: 0x0400005B RID: 91
			[EnumDescription("待发放")]
			tosend,
			// Token: 0x0400005C RID: 92
			[EnumDescription("已发放")]
			sended,
			// Token: 0x0400005D RID: 93
			[EnumDescription("待领取")]
			torecive,
			// Token: 0x0400005E RID: 94
			[EnumDescription("领取")]
			recive,
			// Token: 0x0400005F RID: 95
			[EnumDescription("撤回")]
			Retract
		}

		// Token: 0x02000011 RID: 17
		public enum operation_purchase_status
		{
			// Token: 0x04000061 RID: 97
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x04000062 RID: 98
			[EnumDescription("待审核")]
			waitAudit,
			// Token: 0x04000063 RID: 99
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x04000064 RID: 100
			[EnumDescription("驳回")]
			back,
			// Token: 0x04000065 RID: 101
			[EnumDescription("废弃")]
			discard,
			// Token: 0x04000066 RID: 102
			[EnumDescription("待采购")]
			ToPurchase,
			// Token: 0x04000067 RID: 103
			[EnumDescription("已入库")]
			InStock,
			// Token: 0x04000068 RID: 104
			[EnumDescription("采购提交")]
			PurchaseSummit = 11,
			// Token: 0x04000069 RID: 105
			[EnumDescription("采购中")]
			Purchase = 10,
			// Token: 0x0400006A RID: 106
			[EnumDescription("审核通过")]
			AuditPurchase = 9,
			// Token: 0x0400006B RID: 107
			[EnumDescription("撤回")]
			Retract = 8,
			// Token: 0x0400006C RID: 108
			[EnumDescription("采购驳回")]
			PurchaseReject = 12
		}

		// Token: 0x02000012 RID: 18
		public enum ecb_StatusCode
		{
			// Token: 0x0400006E RID: 110
			[EnumDescription("紧急通知")]
			Warning = 1,
			// Token: 0x0400006F RID: 111
			[EnumDescription("访客模式")]
			Welcome,
			// Token: 0x04000070 RID: 112
			[EnumDescription("考试模式")]
			Exam,
			// Token: 0x04000071 RID: 113
			[EnumDescription("上课模式")]
			InClass,
			// Token: 0x04000072 RID: 114
			[EnumDescription("放学模式")]
			OffSchool,
			// Token: 0x04000073 RID: 115
			[EnumDescription("课间模式")]
			OffClass,
			// Token: 0x04000074 RID: 116
			[EnumDescription("离线")]
			OffLine = -1
		}

		// Token: 0x02000013 RID: 19
		public enum kq_Status
		{
			// Token: 0x04000076 RID: 118
			[EnumDescription("正常")]
			Normal = 1,
			// Token: 0x04000077 RID: 119
			[EnumDescription("迟到")]
			late,
			// Token: 0x04000078 RID: 120
			[EnumDescription("缺席")]
			absent,
			// Token: 0x04000079 RID: 121
			[EnumDescription("请假")]
			leave
		}
	}
}
