using System;
using YunEdu.Common;

namespace WXZB.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public string GetWXState_Description(string WXState_Value)
		{
			CommonEnum.WXState wxstate = (CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), WXState_Value);
			return EnumDescription.GetDescription(wxstate);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002084 File Offset: 0x00000284
		public static string GetQRCodeNo(int length = 8)
		{
			Random random = new Random();
			string[] array = new string[]
			{
				"A",
				"B",
				"C",
				"D",
				"E",
				"F",
				"G",
				"H",
				"I",
				"J",
				"K",
				"L",
				"M",
				"N",
				"O",
				"P",
				"Q",
				"R",
				"S",
				"T",
				"U",
				"V",
				"W",
				"X",
				"Y",
				"Z",
				"a",
				"b",
				"c",
				"d",
				"e",
				"f",
				"g",
				"h",
				"i",
				"j",
				"k",
				"l",
				"m",
				"n",
				"o",
				"p",
				"q",
				"r",
				"s",
				"t",
				"u",
				"v",
				"w",
				"x",
				"y",
				"z",
				"0",
				"1",
				"2",
				"3",
				"4",
				"5",
				"6",
				"7",
				"8",
				"9"
			};
			string text = string.Empty;
			for (int i = 0; i < length; i++)
			{
				text += array[random.Next(array.Length)];
			}
			if (GetRecordByPageOrder.GetCount("ZB_DeviceInfo", "QRCodeNo collate Chinese_PRC_CS_AS = '" + text + "'", null) > 0)
			{
				text = CommonEnum.GetQRCodeNo(8);
			}
			return text;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000236C File Offset: 0x0000056C
		public static string GetQRcodeDirectory(string columnPath, string orderNo)
		{
			return string.Format("/userfiles/QRCode/{0}/{1}/{2}/", columnPath.Replace("|", "/"), DateTime.Now.ToString("yyyy/MM"), orderNo);
		}

		// Token: 0x02000003 RID: 3
		public enum DeviceState
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("正常使用")]
			Normal,
			// Token: 0x04000003 RID: 3
			[EnumDescription("停用中 ")]
			Stop,
			// Token: 0x04000004 RID: 4
			[EnumDescription("维修中 ")]
			Maintain,
			// Token: 0x04000005 RID: 5
			[EnumDescription("已修复 ")]
			HasMaintain,
			// Token: 0x04000006 RID: 6
			[EnumDescription("报废 ")]
			BaoFei,
			// Token: 0x04000007 RID: 7
			[EnumDescription("申请报废中")]
			CheckBaoFei
		}

		// Token: 0x02000004 RID: 4
		public enum WXState
		{
			// Token: 0x04000009 RID: 9
			[EnumDescription("等待学校响应")]
			wait_school_response = 1,
			// Token: 0x0400000A RID: 10
			[EnumDescription("学校维修中")]
			school_maintenance,
			// Token: 0x0400000B RID: 11
			[EnumDescription("待验收")]
			wait_Accept,
			// Token: 0x0400000C RID: 12
			[EnumDescription("维修完成")]
			maintenance_finish,
			// Token: 0x0400000D RID: 13
			[EnumDescription("验收未通过")]
			nopass_Accept,
			// Token: 0x0400000E RID: 14
			[EnumDescription("等待企业响应")]
			wait_company_response,
			// Token: 0x0400000F RID: 15
			[EnumDescription("学校待审批")]
			wait_approve,
			// Token: 0x04000010 RID: 16
			[EnumDescription("学校审批未通过")]
			no_approve = 9,
			// Token: 0x04000011 RID: 17
			[EnumDescription("企业维修中")]
			company_maintenance,
			// Token: 0x04000012 RID: 18
			[EnumDescription("企业退回")]
			company_backRespond,
			// Token: 0x04000013 RID: 19
			[EnumDescription("县级待审批")]
			wait_county_response,
			// Token: 0x04000014 RID: 20
			[EnumDescription("县级审批未通过")]
			no_county_approve
		}

		// Token: 0x02000005 RID: 5
		public enum MaintenanceType
		{
			// Token: 0x04000016 RID: 22
			[EnumDescription("本校维修")]
			SubmitSchool,
			// Token: 0x04000017 RID: 23
			[EnumDescription("转报公司")]
			SubmitCompany,
			// Token: 0x04000018 RID: 24
			[EnumDescription("转报县区")]
			SubmitCounty
		}

		// Token: 0x02000006 RID: 6
		public enum JSState
		{
			// Token: 0x0400001A RID: 26
			[EnumDescription("待申请")]
			wait_application = 1,
			// Token: 0x0400001B RID: 27
			[EnumDescription("待审核")]
			wait_examine,
			// Token: 0x0400001C RID: 28
			[EnumDescription("待结算")]
			wait_settle,
			// Token: 0x0400001D RID: 29
			[EnumDescription("已结算")]
			settled,
			// Token: 0x0400001E RID: 30
			[EnumDescription("审核未通过")]
			no_examine
		}

		// Token: 0x02000007 RID: 7
		public enum CostType
		{
			// Token: 0x04000020 RID: 32
			[EnumDescription("服务费")]
			server = 1,
			// Token: 0x04000021 RID: 33
			[EnumDescription("配件费")]
			parts,
			// Token: 0x04000022 RID: 34
			[EnumDescription("上门费")]
			visit
		}

		// Token: 0x02000008 RID: 8
		public enum WLStatus
		{
			// Token: 0x04000024 RID: 36
			[EnumDescription("待审核")]
			wait_examine,
			// Token: 0x04000025 RID: 37
			[EnumDescription("待分配")]
			wait_allocation,
			// Token: 0x04000026 RID: 38
			[EnumDescription("待入库")]
			wait_storage,
			// Token: 0x04000027 RID: 39
			[EnumDescription("已入库")]
			already_storage
		}

		// Token: 0x02000009 RID: 9
		public enum DeliveryMethod
		{
			// Token: 0x04000029 RID: 41
			[EnumDescription("学校")]
			school,
			// Token: 0x0400002A RID: 42
			[EnumDescription("县级")]
			county
		}

		// Token: 0x0200000A RID: 10
		public enum CheckStatus
		{
			// Token: 0x0400002C RID: 44
			[EnumDescription("待审核")]
			wait_examine,
			// Token: 0x0400002D RID: 45
			[EnumDescription("审核通过")]
			wexamine_pass,
			// Token: 0x0400002E RID: 46
			[EnumDescription("审核不通过")]
			wexamine_no_pass
		}

		// Token: 0x0200000B RID: 11
		public enum OrderStatus
		{
			// Token: 0x04000030 RID: 48
			[EnumDescription("申请中")]
			apply_for,
			// Token: 0x04000031 RID: 49
			[EnumDescription("已支付")]
			pay,
			// Token: 0x04000032 RID: 50
			[EnumDescription("已受理")]
			accept,
			// Token: 0x04000033 RID: 51
			[EnumDescription("配送中")]
			distribution,
			// Token: 0x04000034 RID: 52
			[EnumDescription("已签收")]
			sign_for,
			// Token: 0x04000035 RID: 53
			[EnumDescription("已取消")]
			abolish
		}
	}
}
