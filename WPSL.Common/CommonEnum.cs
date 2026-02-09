using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace WPSL.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void DropDownList(DropDownList ddlListObject, Type obj)
		{
			ddlListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlListObject.DataValueField = "EnumValue";
			ddlListObject.DataTextField = "EnumDisplayText";
			ddlListObject.DataBind();
			ddlListObject.Items.Insert(0, new ListItem("==请选择==", ""));
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		public static void RadioButtonList(RadioButtonList RadioButtonListObject, Type obj)
		{
			RadioButtonListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			RadioButtonListObject.DataValueField = "EnumValue";
			RadioButtonListObject.DataTextField = "EnumDisplayText";
			RadioButtonListObject.DataBind();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020CC File Offset: 0x000002CC
		public static string GetStatusCode(string Value)
		{
			CommonEnum.StatusCode statusCode = (CommonEnum.StatusCode)Enum.Parse(typeof(CommonEnum.StatusCode), Value);
			return EnumDescription.GetDescription(statusCode);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020FC File Offset: 0x000002FC
		public static string GetPurchaseStatus(string Value)
		{
			CommonEnum.purchase_StatusCode purchase_StatusCode = (CommonEnum.purchase_StatusCode)Enum.Parse(typeof(CommonEnum.purchase_StatusCode), Value);
			return EnumDescription.GetDescription(purchase_StatusCode);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000212C File Offset: 0x0000032C
		public static string GetApplyStatus(string Value)
		{
			CommonEnum.operation_statu operation_statu = (CommonEnum.operation_statu)Enum.Parse(typeof(CommonEnum.operation_statu), Value);
			return EnumDescription.GetDescription(operation_statu);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000215C File Offset: 0x0000035C
		public static string GetCheckResult(string Value)
		{
			CommonEnum.CheckResult checkResult = (CommonEnum.CheckResult)Enum.Parse(typeof(CommonEnum.CheckResult), Value);
			return EnumDescription.GetDescription(checkResult);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000218C File Offset: 0x0000038C
		public static string Getoperationstatu(string Value)
		{
			CommonEnum.operation_statu operation_statu = (CommonEnum.operation_statu)Enum.Parse(typeof(CommonEnum.operation_statu), Value);
			return EnumDescription.GetDescription(operation_statu);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021BC File Offset: 0x000003BC
		public static string Getoperationpurchasestatu(string Value)
		{
			CommonEnum.operation_purchase_status operation_purchase_status = (CommonEnum.operation_purchase_status)Enum.Parse(typeof(CommonEnum.operation_purchase_status), Value);
			return EnumDescription.GetDescription(operation_purchase_status);
		}

		// Token: 0x02000003 RID: 3
		[EnumDescription("审批流程类型")]
		public enum TypeCode
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("申领流程")]
			apply = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("申购流程")]
			purchase,
			// Token: 0x04000004 RID: 4
			[EnumDescription("采购流程")]
			procurement
		}

		// Token: 0x02000004 RID: 4
		[EnumDescription("审批结果")]
		public enum CheckResult
		{
			// Token: 0x04000006 RID: 6
			[EnumDescription("通过")]
			pass = 1,
			// Token: 0x04000007 RID: 7
			[EnumDescription("驳回")]
			reject = 0,
			// Token: 0x04000008 RID: 8
			[EnumDescription("废弃")]
			Abandon = 2
		}

		// Token: 0x02000005 RID: 5
		public enum operation_statu
		{
			// Token: 0x0400000A RID: 10
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x0400000B RID: 11
			[EnumDescription("待审核")]
			waitAudit,
			// Token: 0x0400000C RID: 12
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x0400000D RID: 13
			[EnumDescription("驳回")]
			back,
			// Token: 0x0400000E RID: 14
			[EnumDescription("废弃")]
			discard,
			// Token: 0x0400000F RID: 15
			[EnumDescription("待发放")]
			tosend,
			// Token: 0x04000010 RID: 16
			[EnumDescription("已发放")]
			sended,
			// Token: 0x04000011 RID: 17
			[EnumDescription("待领取")]
			torecive,
			// Token: 0x04000012 RID: 18
			[EnumDescription("领取")]
			recive,
			// Token: 0x04000013 RID: 19
			[EnumDescription("撤回")]
			Retract
		}

		// Token: 0x02000006 RID: 6
		public enum operation_purchase_status
		{
			// Token: 0x04000015 RID: 21
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x04000016 RID: 22
			[EnumDescription("待审核")]
			waitAudit,
			// Token: 0x04000017 RID: 23
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x04000018 RID: 24
			[EnumDescription("驳回")]
			back,
			// Token: 0x04000019 RID: 25
			[EnumDescription("废弃")]
			discard,
			// Token: 0x0400001A RID: 26
			[EnumDescription("待采购")]
			ToPurchase,
			// Token: 0x0400001B RID: 27
			[EnumDescription("已入库")]
			InStock,
			// Token: 0x0400001C RID: 28
			[EnumDescription("采购提交")]
			PurchaseSummit = 11,
			// Token: 0x0400001D RID: 29
			[EnumDescription("采购中")]
			Purchase = 10,
			// Token: 0x0400001E RID: 30
			[EnumDescription("审核通过")]
			AuditPurchase = 9,
			// Token: 0x0400001F RID: 31
			[EnumDescription("撤回")]
			Retract = 8,
			// Token: 0x04000020 RID: 32
			[EnumDescription("采购驳回")]
			PurchaseReject = 12
		}

		// Token: 0x02000007 RID: 7
		public enum StatusCode
		{
			// Token: 0x04000022 RID: 34
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x04000023 RID: 35
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x04000024 RID: 36
			[EnumDescription("待发放")]
			ToIssue,
			// Token: 0x04000025 RID: 37
			[EnumDescription("待领取")]
			ToDraw,
			// Token: 0x04000026 RID: 38
			[EnumDescription("已领取")]
			DrawDown,
			// Token: 0x04000027 RID: 39
			[EnumDescription("撤回")]
			Retract,
			// Token: 0x04000028 RID: 40
			[EnumDescription("废弃")]
			Abandon = 9
		}

		// Token: 0x02000008 RID: 8
		[EnumDescription("申购审核状态")]
		public enum purchase_StatusCode
		{
			// Token: 0x0400002A RID: 42
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x0400002B RID: 43
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x0400002C RID: 44
			[EnumDescription("待采购")]
			ToPurchase,
			// Token: 0x0400002D RID: 45
			[EnumDescription("已入库")]
			InStock,
			// Token: 0x0400002E RID: 46
			[EnumDescription("撤回")]
			Retract,
			// Token: 0x0400002F RID: 47
			[EnumDescription("采购中")]
			Purchase,
			// Token: 0x04000030 RID: 48
			[EnumDescription("采购待审核")]
			waitPurchase,
			// Token: 0x04000031 RID: 49
			[EnumDescription("采购驳回")]
			PurchaseReject,
			// Token: 0x04000032 RID: 50
			[EnumDescription("废弃")]
			Abandon = 0
		}
	}
}
