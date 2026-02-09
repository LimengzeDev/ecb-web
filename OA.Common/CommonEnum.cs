using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace OA.Common
{
	// Token: 0x0200000B RID: 11
	public class CommonEnum
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002738 File Offset: 0x00000938
		public static void DropDownList(DropDownList DropDownList, Type obj)
		{
			DropDownList.DataSource = EnumDescription.GetFieldTexts(obj);
			DropDownList.DataValueField = "EnumValue";
			DropDownList.DataTextField = "EnumDisplayText";
			DropDownList.DataBind();
			DropDownList.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002788 File Offset: 0x00000988
		public static string GetInsideDescription(string Value)
		{
			CommonEnum.Inside inside = (CommonEnum.Inside)Enum.Parse(typeof(CommonEnum.Inside), Value);
			return EnumDescription.GetDescription(inside);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000027B8 File Offset: 0x000009B8
		public static string GetIssuedDescription(string Value)
		{
			CommonEnum.Issued issued = (CommonEnum.Issued)Enum.Parse(typeof(CommonEnum.Issued), Value);
			return EnumDescription.GetDescription(issued);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000027E8 File Offset: 0x000009E8
		public static string GetInsideoper_Description(string Value)
		{
			CommonEnum.OperationCode_inside operationCode_inside = (CommonEnum.OperationCode_inside)Enum.Parse(typeof(CommonEnum.OperationCode_inside), Value);
			return EnumDescription.GetDescription(operationCode_inside);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002818 File Offset: 0x00000A18
		public static string GetIssuedoper_Description(string Value)
		{
			CommonEnum.OperationCode_issued operationCode_issued = (CommonEnum.OperationCode_issued)Enum.Parse(typeof(CommonEnum.OperationCode_issued), Value);
			return EnumDescription.GetDescription(operationCode_issued);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002848 File Offset: 0x00000A48
		public static string GetGoodRepairStatus_Description(string Value)
		{
			CommonEnum.GoodRepairStatus goodRepairStatus = (CommonEnum.GoodRepairStatus)Enum.Parse(typeof(CommonEnum.GoodRepairStatus), Value);
			return EnumDescription.GetDescription(goodRepairStatus);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002878 File Offset: 0x00000A78
		public static string GetOuterNodeDescription(string Value)
		{
			CommonEnum.OuterNode outerNode = (CommonEnum.OuterNode)Enum.Parse(typeof(CommonEnum.OuterNode), Value);
			return EnumDescription.GetDescription(outerNode);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000028A8 File Offset: 0x00000AA8
		public static string GetApplyStatusDescription(string value)
		{
			CommonEnum.ApplyStatus applyStatus = (CommonEnum.ApplyStatus)Enum.Parse(typeof(CommonEnum.ApplyStatus), value);
			return EnumDescription.GetDescription(applyStatus);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000028D8 File Offset: 0x00000AD8
		public static string GetRulespanDescription(string Rulespan_Value)
		{
			CommonEnum.Ruletag ruletag = (CommonEnum.Ruletag)Enum.Parse(typeof(CommonEnum.Ruletag), Rulespan_Value);
			return EnumDescription.GetDescription(ruletag);
		}

		// Token: 0x0200000C RID: 12
		public enum ApplyStatus
		{
			// Token: 0x04000032 RID: 50
			[EnumDescription("已提交")]
			Submit = 1,
			// Token: 0x04000033 RID: 51
			[EnumDescription("待审批")]
			Wait,
			// Token: 0x04000034 RID: 52
			[EnumDescription("审批中")]
			Process,
			// Token: 0x04000035 RID: 53
			[EnumDescription("审核通过")]
			pass,
			// Token: 0x04000036 RID: 54
			[EnumDescription("驳回")]
			reject,
			// Token: 0x04000037 RID: 55
			[EnumDescription("撤销")]
			annul
		}

		// Token: 0x0200000D RID: 13
		public enum Ruletag
		{
			// Token: 0x04000039 RID: 57
			[EnumDescription("Datespan")]
			Datespan = 1,
			// Token: 0x0400003A RID: 58
			[EnumDescription("Textspan")]
			Textspan,
			// Token: 0x0400003B RID: 59
			[EnumDescription("Addrule")]
			Addrule,
			// Token: 0x0400003C RID: 60
			[EnumDescription("Input")]
			Input
		}

		// Token: 0x0200000E RID: 14
		[EnumDescription("保修状态")]
		public enum GoodRepairStatus
		{
			// Token: 0x0400003E RID: 62
			[EnumDescription("已拒绝")]
			reject = -1,
			// Token: 0x0400003F RID: 63
			[EnumDescription("审核中")]
			toaudit,
			// Token: 0x04000040 RID: 64
			[EnumDescription("申请报修中")]
			toapply,
			// Token: 0x04000041 RID: 65
			[EnumDescription("维修结束")]
			maintained,
			// Token: 0x04000042 RID: 66
			[EnumDescription("出库中")]
			todelivery,
			// Token: 0x04000043 RID: 67
			[EnumDescription("流程结束")]
			end = 9
		}

		// Token: 0x0200000F RID: 15
		[EnumDescription("上传时的文件所属类型")]
		public enum FileType
		{
			// Token: 0x04000045 RID: 69
			[EnumDescription("流转")]
			Inside = 1,
			// Token: 0x04000046 RID: 70
			[EnumDescription("下发")]
			Issued
		}

		// Token: 0x02000010 RID: 16
		[EnumDescription("流转状态")]
		public enum Inside
		{
			// Token: 0x04000048 RID: 72
			[EnumDescription("待审核")]
			ToAudit = 1,
			// Token: 0x04000049 RID: 73
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x0400004A RID: 74
			[EnumDescription("待签发")]
			ToQianFa,
			// Token: 0x0400004B RID: 75
			[EnumDescription("流转中")]
			LiuZhuan,
			// Token: 0x0400004C RID: 76
			[EnumDescription("流转结束")]
			End
		}

		// Token: 0x02000011 RID: 17
		[EnumDescription("下发状态")]
		public enum Issued
		{
			// Token: 0x0400004E RID: 78
			[EnumDescription("公文下发")]
			XiaFa = 1,
			// Token: 0x0400004F RID: 79
			[EnumDescription("待审批")]
			ToAudit,
			// Token: 0x04000050 RID: 80
			[EnumDescription("待办理")]
			ToBanLi,
			// Token: 0x04000051 RID: 81
			[EnumDescription("已办理")]
			YiBanLi
		}

		// Token: 0x02000012 RID: 18
		[EnumDescription("查阅人类型")]
		public enum ViewerType
		{
			// Token: 0x04000053 RID: 83
			[EnumDescription("核稿人")]
			hegaoren = 1,
			// Token: 0x04000054 RID: 84
			[EnumDescription("主送人")]
			zhusongren,
			// Token: 0x04000055 RID: 85
			[EnumDescription("抄送人")]
			chaosongren,
			// Token: 0x04000056 RID: 86
			[EnumDescription("签发人")]
			qianfa,
			// Token: 0x04000057 RID: 87
			[EnumDescription("办公室接收人")]
			bangongshi,
			// Token: 0x04000058 RID: 88
			[EnumDescription("拟办人")]
			nibanren,
			// Token: 0x04000059 RID: 89
			[EnumDescription("领导")]
			lingdao,
			// Token: 0x0400005A RID: 90
			[EnumDescription("批办人")]
			pibanren,
			// Token: 0x0400005B RID: 91
			[EnumDescription("办理人")]
			banliren
		}

		// Token: 0x02000013 RID: 19
		[EnumDescription("内部操作状态")]
		public enum OperationCode_inside
		{
			// Token: 0x0400005D RID: 93
			[EnumDescription("提交")]
			summit = 1,
			// Token: 0x0400005E RID: 94
			[EnumDescription("审核通过")]
			auditpass,
			// Token: 0x0400005F RID: 95
			[EnumDescription("驳回")]
			Reject,
			// Token: 0x04000060 RID: 96
			[EnumDescription("签发")]
			Toqianfa,
			// Token: 0x04000061 RID: 97
			[EnumDescription("流转结束")]
			qianfapass
		}

		// Token: 0x02000014 RID: 20
		[EnumDescription("下发操作状态")]
		public enum OperationCode_issued
		{
			// Token: 0x04000063 RID: 99
			[EnumDescription("下发")]
			issued = 1,
			// Token: 0x04000064 RID: 100
			[EnumDescription("已审批")]
			resevice,
			// Token: 0x04000065 RID: 101
			[EnumDescription("已办理")]
			cleared,
			// Token: 0x04000066 RID: 102
			[EnumDescription("办理情况")]
			banliqingkuang
		}

		// Token: 0x02000015 RID: 21
		[EnumDescription("外部来文流程节点")]
		public enum OuterNode
		{
			// Token: 0x04000068 RID: 104
			[EnumDescription("新建")]
			New,
			// Token: 0x04000069 RID: 105
			[EnumDescription("办公室主任拟办")]
			NiBan,
			// Token: 0x0400006A RID: 106
			[EnumDescription("局长阅示")]
			YueShi,
			// Token: 0x0400006B RID: 107
			[EnumDescription("副局长批办")]
			PiBan,
			// Token: 0x0400006C RID: 108
			[EnumDescription("股室承办")]
			ChengBan,
			// Token: 0x0400006D RID: 109
			[EnumDescription("结束")]
			End,
			// Token: 0x0400006E RID: 110
			[EnumDescription("归档")]
			GuiDang
		}

		// Token: 0x02000016 RID: 22
		[EnumDescription("外部来文查阅人类型")]
		public enum OutViewerType
		{
			// Token: 0x04000070 RID: 112
			[EnumDescription("拟办人")]
			nibanren = 1,
			// Token: 0x04000071 RID: 113
			[EnumDescription("领导")]
			lingdao,
			// Token: 0x04000072 RID: 114
			[EnumDescription("批办人")]
			pibanren,
			// Token: 0x04000073 RID: 115
			[EnumDescription("办理人")]
			banliren
		}
	}
}
