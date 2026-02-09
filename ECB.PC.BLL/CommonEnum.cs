using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace ECB.PC.BLL
{
	// Token: 0x02000004 RID: 4
	public class CommonEnum
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00004FE8 File Offset: 0x000031E8
		public static void DropDownList(DropDownList ddlListObject, Type obj)
		{
			ddlListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlListObject.DataValueField = "EnumValue";
			ddlListObject.DataTextField = "EnumDisplayText";
			ddlListObject.DataBind();
			ddlListObject.Items.Insert(0, new ListItem("==请选择==", ""));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005040 File Offset: 0x00003240
		public static string GetAttendanceTypeDescription(string Value)
		{
			CommonEnum.AttendanceType attendanceType = (CommonEnum.AttendanceType)Enum.Parse(typeof(CommonEnum.AttendanceType), Value);
			return EnumDescription.GetDescription(attendanceType);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005074 File Offset: 0x00003274
		public static string Getecb_BrandType(string Value)
		{
			CommonEnum.ecb_BrandType ecb_BrandType = (CommonEnum.ecb_BrandType)Enum.Parse(typeof(CommonEnum.ecb_BrandType), Value);
			return EnumDescription.GetDescription(ecb_BrandType);
		}

		// Token: 0x02000053 RID: 83
		public enum KQStatus
		{
			// Token: 0x04000005 RID: 5
			[EnumDescription("正常")]
			normal = 1,
			// Token: 0x04000006 RID: 6
			[EnumDescription("迟到")]
			late,
			// Token: 0x04000007 RID: 7
			[EnumDescription("缺勤")]
			absence,
			// Token: 0x04000008 RID: 8
			[EnumDescription("请假")]
			leave
		}

		// Token: 0x02000054 RID: 84
		public enum WeekDay
		{
			// Token: 0x0400000A RID: 10
			[EnumDescription("星期一")]
			Monday = 1,
			// Token: 0x0400000B RID: 11
			[EnumDescription("星期二")]
			Tuesday,
			// Token: 0x0400000C RID: 12
			[EnumDescription("星期三")]
			Wednesday,
			// Token: 0x0400000D RID: 13
			[EnumDescription("星期四")]
			Thursday,
			// Token: 0x0400000E RID: 14
			[EnumDescription("星期五")]
			Friday,
			// Token: 0x0400000F RID: 15
			[EnumDescription("星期六")]
			Saturday,
			// Token: 0x04000010 RID: 16
			[EnumDescription("星期天")]
			Sunday
		}

		// Token: 0x02000055 RID: 85
		public enum AttendanceType
		{
			// Token: 0x04000012 RID: 18
			[EnumDescription("进校")]
			inschool = 1,
			// Token: 0x04000013 RID: 19
			[EnumDescription("出校")]
			outschool,
			// Token: 0x04000014 RID: 20
			[EnumDescription("进班")]
			inclass,
			// Token: 0x04000015 RID: 21
			[EnumDescription("出班")]
			outclass,
			// Token: 0x04000016 RID: 22
			[EnumDescription("上车")]
			gotincar,
			// Token: 0x04000017 RID: 23
			[EnumDescription("下车")]
			gotoutcar
		}

		// Token: 0x02000056 RID: 86
		public enum ecb_ScoreType
		{
			// Token: 0x04000019 RID: 25
			[EnumDescription("风采")]
			Activity = 1,
			// Token: 0x0400001A RID: 26
			[EnumDescription("荣誉")]
			Honors,
			// Token: 0x0400001B RID: 27
			[EnumDescription("作品")]
			Works,
			// Token: 0x0400001C RID: 28
			[EnumDescription("表扬")]
			Praise
		}

		// Token: 0x02000057 RID: 87
		public enum ecb_BrandType
		{
			// Token: 0x0400001E RID: 30
			[EnumDescription("班牌")]
			ClassBrand = 1,
			// Token: 0x0400001F RID: 31
			[EnumDescription("功能室")]
			Function,
			// Token: 0x04000020 RID: 32
			[EnumDescription("楼牌")]
			LouPai,
			// Token: 0x04000021 RID: 33
			[EnumDescription("看板")]
			KanBan,
			// Token: 0x04000022 RID: 34
			[EnumDescription("门卫牌")]
			MenWei,
			// Token: 0x04000023 RID: 35
			[EnumDescription("年级")]
			Grade
		}
	}
}
