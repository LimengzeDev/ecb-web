using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBXT.BLL;
using ZBXT.Model;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000004 RID: 4
	public class JC_SchoolDatas_edit : AdminCommonJC
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002A27 File Offset: 0x00000C27
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.modelAreaUser.IsSchool > 0)
				{
					this.InitData(base.modelAreaUser.ColumnID);
					return;
				}
				MessageBox.Show(this, "无权限");
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002A5C File Offset: 0x00000C5C
		private void InitData(int ColumnId)
		{
			this.modelArea = this.bllArea.GetModel(ColumnId);
			this.modelSchool = this.bllSchool.GetModel(base.modelAreaUser.ColumnID);
			if (this.modelArea == null || this.modelSchool == null)
			{
				MessageBox.Show(this, "请先选择学校办学类型");
				return;
			}
			this.lblMTitle.Text = (this.lblSTitle.Text = this.modelArea.AreaName);
			if (",211,228,3,345,".Contains("," + this.modelSchool.EduTypeCode + ","))
			{
				this.pnlS.Visible = true;
				this.btnSave.Visible = true;
				this.modelExtentS = this.bllExtent.GetModel(ColumnId, 2);
				if (this.modelExtentS != null)
				{
					this.txtSGradeNum.Text = ((this.modelExtentS.GradeNum == null) ? "" : this.modelExtentS.GradeNum.ToString());
					this.txtSClassNum.Text = ((this.modelExtentS.ClassNum == null) ? "" : this.modelExtentS.ClassNum.ToString());
					this.txtSTeaNum.Text = ((this.modelExtentS.TeaNum == null) ? "" : this.modelExtentS.TeaNum.ToString());
					this.txtSStuNum.Text = ((this.modelExtentS.StuNum == null) ? "" : this.modelExtentS.StuNum.ToString());
					this.txtSTotalArea.Text = ((this.modelExtentS.TotalArea == null) ? "" : this.modelExtentS.TotalArea.ToString());
					this.txtSBuildArea.Text = ((this.modelExtentS.BuildArea == null) ? "" : this.modelExtentS.BuildArea.ToString());
					this.txtSSportArea.Text = ((this.modelExtentS.SportArea == null) ? "" : this.modelExtentS.SportArea.ToString());
					this.txtSLifeArea.Text = ((this.modelExtentS.LifeArea == null) ? "" : this.modelExtentS.LifeArea.ToString());
					this.txtSWorkArea.Text = ((this.modelExtentS.WorkArea == null) ? "" : this.modelExtentS.WorkArea.ToString());
					this.txtSCanteenArea.Text = ((this.modelExtentS.CanteenArea == null) ? "" : this.modelExtentS.CanteenArea.ToString());
					this.txtSClassRoomNum.Text = ((this.modelExtentS.ClassRoomNum == null) ? "" : this.modelExtentS.ClassRoomNum.ToString());
					this.txtSClassRoomArea.Text = ((this.modelExtentS.ClassRoomArea == null) ? "" : this.modelExtentS.ClassRoomArea.ToString());
					this.txtSFunctionNum.Text = ((this.modelExtentS.FunctionNum == null) ? "" : this.modelExtentS.FunctionNum.ToString());
					this.txtSFunctionArea.Text = ((this.modelExtentS.FunctionArea == null) ? "" : this.modelExtentS.FunctionArea.ToString());
					this.txtSPCNum.Text = ((this.modelExtentS.PCNum == null) ? "" : this.modelExtentS.PCNum.ToString());
					this.txtSBookNum.Text = ((this.modelExtentS.BookNum == null) ? "" : this.modelExtentS.BookNum.ToString());
					this.txtSHeathyStuNum.Text = ((this.modelExtentS.HeathyStuNum == null) ? "" : this.modelExtentS.HeathyStuNum.ToString());
					this.txtSTaskTeaNum.Text = ((this.modelExtentS.TaskTeaNum == null) ? "" : this.modelExtentS.TaskTeaNum.ToString());
					this.txtSCollegeTeaNum.Text = ((this.modelExtentS.CollegeTeaNum == null) ? "" : this.modelExtentS.CollegeTeaNum.ToString());
					this.txtSSeniorTeaNum.Text = ((this.modelExtentS.SeniorTeaNum == null) ? "" : this.modelExtentS.SeniorTeaNum.ToString());
					this.txtSHeathyStuNum.Text = ((this.modelExtentS.HeathyStuNum == null) ? "" : this.modelExtentS.HeathyStuNum.ToString());
					this.txtSDeviceNum.Text = ((this.modelExtentS.DeviceNum == null) ? "" : this.modelExtentS.DeviceNum.ToString());
					this.txtSProTeaNum.Text = ((this.modelExtentS.ProTeaNum == null) ? "" : this.modelExtentS.ProTeaNum.ToString());
					this.txtSArtTeaNum.Text = ((this.modelExtentS.ArtTeaNum == null) ? "" : this.modelExtentS.ArtTeaNum.ToString());
					this.txtSMediaRoomNum.Text = ((this.modelExtentS.MediaRoomNum == null) ? "" : this.modelExtentS.MediaRoomNum.ToString());
					this.txtSGraduationNum.Text = ((this.modelExtentS.GraduationNum == null) ? "" : this.modelExtentS.GraduationNum.ToString());
					this.txtSEnrolStuNum.Text = ((this.modelExtentS.EnrolStuNum == null) ? "" : this.modelExtentS.EnrolStuNum.ToString());
					this.txtSAssistArea.Text = ((this.modelExtentS.AssistArea == null) ? "" : this.modelExtentS.AssistArea.ToString());
				}
			}
			if (",31,311,321,3,345,341,".Contains("," + this.modelSchool.EduTypeCode + ","))
			{
				this.pnlM.Visible = true;
				this.btnSave.Visible = true;
				this.modelExtentM = this.bllExtent.GetModel(ColumnId, 3);
				if (this.modelExtentM != null)
				{
					this.txtMGradeNum.Text = ((this.modelExtentM.GradeNum == null) ? "" : this.modelExtentM.GradeNum.ToString());
					this.txtMClassNum.Text = ((this.modelExtentM.ClassNum == null) ? "" : this.modelExtentM.ClassNum.ToString());
					this.txtMTeaNum.Text = ((this.modelExtentM.TeaNum == null) ? "" : this.modelExtentM.TeaNum.ToString());
					this.txtMStuNum.Text = ((this.modelExtentM.StuNum == null) ? "" : this.modelExtentM.StuNum.ToString());
					this.txtMTotalArea.Text = ((this.modelExtentM.TotalArea == null) ? "" : this.modelExtentM.TotalArea.ToString());
					this.txtMBuildArea.Text = ((this.modelExtentM.BuildArea == null) ? "" : this.modelExtentM.BuildArea.ToString());
					this.txtMSportArea.Text = ((this.modelExtentM.SportArea == null) ? "" : this.modelExtentM.SportArea.ToString());
					this.txtMLifeArea.Text = ((this.modelExtentM.LifeArea == null) ? "" : this.modelExtentM.LifeArea.ToString());
					this.txtMWorkArea.Text = ((this.modelExtentM.WorkArea == null) ? "" : this.modelExtentM.WorkArea.ToString());
					this.txtMCanteenArea.Text = ((this.modelExtentM.CanteenArea == null) ? "" : this.modelExtentM.CanteenArea.ToString());
					this.txtMClassRoomNum.Text = ((this.modelExtentM.ClassRoomNum == null) ? "" : this.modelExtentM.ClassRoomNum.ToString());
					this.txtMClassRoomArea.Text = ((this.modelExtentM.ClassRoomArea == null) ? "" : this.modelExtentM.ClassRoomArea.ToString());
					this.txtMFunctionNum.Text = ((this.modelExtentM.FunctionNum == null) ? "" : this.modelExtentM.FunctionNum.ToString());
					this.txtMFunctionArea.Text = ((this.modelExtentM.FunctionArea == null) ? "" : this.modelExtentM.FunctionArea.ToString());
					this.txtMPCNum.Text = ((this.modelExtentM.PCNum == null) ? "" : this.modelExtentM.PCNum.ToString());
					this.txtMBookNum.Text = ((this.modelExtentM.BookNum == null) ? "" : this.modelExtentM.BookNum.ToString());
					this.txtMHeathyStuNum.Text = ((this.modelExtentM.HeathyStuNum == null) ? "" : this.modelExtentM.HeathyStuNum.ToString());
					this.txtMTaskTeaNum.Text = ((this.modelExtentM.TaskTeaNum == null) ? "" : this.modelExtentM.TaskTeaNum.ToString());
					this.txtMCollegeTeaNum.Text = ((this.modelExtentM.CollegeTeaNum == null) ? "" : this.modelExtentM.CollegeTeaNum.ToString());
					this.txtMSeniorTeaNum.Text = ((this.modelExtentM.SeniorTeaNum == null) ? "" : this.modelExtentM.SeniorTeaNum.ToString());
					this.txtMHeathyStuNum.Text = ((this.modelExtentM.HeathyStuNum == null) ? "" : this.modelExtentM.HeathyStuNum.ToString());
					this.txtMDeviceNum.Text = ((this.modelExtentM.DeviceNum == null) ? "" : this.modelExtentM.DeviceNum.ToString());
					this.txtMProTeaNum.Text = ((this.modelExtentM.ProTeaNum == null) ? "" : this.modelExtentM.ProTeaNum.ToString());
					this.txtMArtTeaNum.Text = ((this.modelExtentM.ArtTeaNum == null) ? "" : this.modelExtentM.ArtTeaNum.ToString());
					this.txtMMediaRoomNum.Text = ((this.modelExtentM.MediaRoomNum == null) ? "" : this.modelExtentM.MediaRoomNum.ToString());
					this.txtMGraduationNum.Text = ((this.modelExtentM.GraduationNum == null) ? "" : this.modelExtentM.GraduationNum.ToString());
					this.txtMEnrolStuNum.Text = ((this.modelExtentM.EnrolStuNum == null) ? "" : this.modelExtentM.EnrolStuNum.ToString());
					this.txtMAssistArea.Text = ((this.modelExtentM.AssistArea == null) ? "" : this.modelExtentM.AssistArea.ToString());
				}
			}
			if (!this.btnSave.Visible)
			{
				MessageBox.Show(this, "无需填写信息,或无学校办学类型");
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000039EC File Offset: 0x00001BEC
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			if (this.hidSdata.Value == "1")
			{
				this.modelExtentS = this.bllExtent.GetModel(base.modelAreaUser.ColumnID, 2);
				if (this.modelExtentS == null)
				{
					this.modelExtentS = new ZBXT.Model.JC_SchoolInfos_Extend();
					this.modelExtentS.ColumnId = base.modelAreaUser.ColumnID;
					this.modelExtentS.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelExtentS.StageType = new int?(2);
				}
				this.modelExtentS.GradeNum = new int?(this.ValidateNum(this.txtSGradeNum.Text));
				this.modelExtentS.ClassNum = new int?(this.ValidateNum(this.txtSClassNum.Text));
				this.modelExtentS.TeaNum = new int?(this.ValidateNum(this.txtSTeaNum.Text));
				this.modelExtentS.StuNum = new int?(this.ValidateNum(this.txtSStuNum.Text));
				this.modelExtentS.TotalArea = new decimal?(this.ValidateNum(this.txtSTotalArea.Text, 1));
				this.modelExtentS.BuildArea = new decimal?(this.ValidateNum(this.txtSBuildArea.Text, 1));
				this.modelExtentS.SportArea = new decimal?(this.ValidateNum(this.txtSSportArea.Text, 1));
				this.modelExtentS.LifeArea = new decimal?(this.ValidateNum(this.txtSLifeArea.Text, 1));
				this.modelExtentS.WorkArea = new decimal?(this.ValidateNum(this.txtSWorkArea.Text, 1));
				this.modelExtentS.CanteenArea = new decimal?(this.ValidateNum(this.txtSCanteenArea.Text, 1));
				this.modelExtentS.ClassRoomNum = new int?(this.ValidateNum(this.txtSClassRoomNum.Text));
				this.modelExtentS.ClassRoomArea = new decimal?(this.ValidateNum(this.txtSClassRoomArea.Text, 1));
				this.modelExtentS.FunctionNum = new int?(this.ValidateNum(this.txtSFunctionNum.Text));
				this.modelExtentS.FunctionArea = new decimal?(this.ValidateNum(this.txtSFunctionArea.Text, 1));
				this.modelExtentS.PCNum = new int?(this.ValidateNum(this.txtSPCNum.Text));
				this.modelExtentS.BookNum = new int?(this.ValidateNum(this.txtSBookNum.Text));
				this.modelExtentS.TaskTeaNum = new int?(this.ValidateNum(this.txtSTaskTeaNum.Text));
				this.modelExtentS.CollegeTeaNum = new int?(this.ValidateNum(this.txtSCollegeTeaNum.Text));
				this.modelExtentS.SeniorTeaNum = new int?(this.ValidateNum(this.txtSSeniorTeaNum.Text));
				this.modelExtentS.HeathyStuNum = new int?(this.ValidateNum(this.txtSHeathyStuNum.Text));
				this.modelExtentS.DeviceNum = new int?(this.ValidateNum(this.txtSDeviceNum.Text));
				this.modelExtentS.ProTeaNum = new int?(this.ValidateNum(this.txtSProTeaNum.Text));
				this.modelExtentS.ArtTeaNum = new int?(this.ValidateNum(this.txtSArtTeaNum.Text));
				this.modelExtentS.MediaRoomNum = new int?(this.ValidateNum(this.txtSMediaRoomNum.Text));
				this.modelExtentS.GraduationNum = new int?(this.ValidateNum(this.txtSGraduationNum.Text));
				this.modelExtentS.EnrolStuNum = new int?(this.ValidateNum(this.txtSEnrolStuNum.Text));
				this.modelExtentS.AssistArea = new decimal?(this.ValidateNum(this.txtSAssistArea.Text, 1));
				if (this.bllExtent.GetModel(base.modelAreaUser.ColumnID, 2) != null)
				{
					if (this.bllExtent.Update(this.modelExtentS))
					{
						flag = true;
					}
				}
				else if (this.bllExtent.Add(this.modelExtentS))
				{
					flag = true;
				}
			}
			else if (this.bllExtent.Delete(base.modelAreaUser.ColumnID, 2))
			{
				flag = true;
			}
			if (this.hidMdata.Value == "1")
			{
				this.modelExtentM = this.bllExtent.GetModel(base.modelAreaUser.ColumnID, 3);
				if (this.modelExtentM == null)
				{
					this.modelExtentM = new ZBXT.Model.JC_SchoolInfos_Extend();
					this.modelExtentM.ColumnId = base.modelAreaUser.ColumnID;
					this.modelExtentM.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelExtentM.StageType = new int?(3);
				}
				this.modelExtentM.GradeNum = new int?(this.ValidateNum(this.txtMGradeNum.Text));
				this.modelExtentM.ClassNum = new int?(this.ValidateNum(this.txtMClassNum.Text));
				this.modelExtentM.TeaNum = new int?(this.ValidateNum(this.txtMTeaNum.Text));
				this.modelExtentM.StuNum = new int?(this.ValidateNum(this.txtMStuNum.Text));
				this.modelExtentM.TotalArea = new decimal?(this.ValidateNum(this.txtMTotalArea.Text, 1));
				this.modelExtentM.BuildArea = new decimal?(this.ValidateNum(this.txtMBuildArea.Text, 1));
				this.modelExtentM.SportArea = new decimal?(this.ValidateNum(this.txtMSportArea.Text, 1));
				this.modelExtentM.LifeArea = new decimal?(this.ValidateNum(this.txtMLifeArea.Text, 1));
				this.modelExtentM.WorkArea = new decimal?(this.ValidateNum(this.txtMWorkArea.Text, 1));
				this.modelExtentM.CanteenArea = new decimal?(this.ValidateNum(this.txtMCanteenArea.Text, 1));
				this.modelExtentM.ClassRoomNum = new int?(this.ValidateNum(this.txtMClassRoomNum.Text));
				this.modelExtentM.ClassRoomArea = new decimal?(this.ValidateNum(this.txtMClassRoomArea.Text, 1));
				this.modelExtentM.FunctionNum = new int?(this.ValidateNum(this.txtMFunctionNum.Text));
				this.modelExtentM.FunctionArea = new decimal?(this.ValidateNum(this.txtMFunctionArea.Text, 1));
				this.modelExtentM.PCNum = new int?(this.ValidateNum(this.txtMPCNum.Text));
				this.modelExtentM.BookNum = new int?(this.ValidateNum(this.txtMBookNum.Text));
				this.modelExtentM.TaskTeaNum = new int?(this.ValidateNum(this.txtMTaskTeaNum.Text));
				this.modelExtentM.CollegeTeaNum = new int?(this.ValidateNum(this.txtMCollegeTeaNum.Text));
				this.modelExtentM.SeniorTeaNum = new int?(this.ValidateNum(this.txtMSeniorTeaNum.Text));
				this.modelExtentM.HeathyStuNum = new int?(this.ValidateNum(this.txtMHeathyStuNum.Text));
				this.modelExtentM.DeviceNum = new int?(this.ValidateNum(this.txtMDeviceNum.Text));
				this.modelExtentM.ProTeaNum = new int?(this.ValidateNum(this.txtMProTeaNum.Text));
				this.modelExtentM.ArtTeaNum = new int?(this.ValidateNum(this.txtMArtTeaNum.Text));
				this.modelExtentM.MediaRoomNum = new int?(this.ValidateNum(this.txtMMediaRoomNum.Text));
				this.modelExtentM.GraduationNum = new int?(this.ValidateNum(this.txtMGraduationNum.Text));
				this.modelExtentM.EnrolStuNum = new int?(this.ValidateNum(this.txtMEnrolStuNum.Text));
				this.modelExtentM.AssistArea = new decimal?(this.ValidateNum(this.txtMAssistArea.Text, 1));
				if (this.bllExtent.GetModel(base.modelAreaUser.ColumnID, 3) != null)
				{
					if (this.bllExtent.Update(this.modelExtentM))
					{
						flag = true;
					}
				}
				else if (this.bllExtent.Add(this.modelExtentM))
				{
					flag = true;
				}
			}
			else if (this.bllExtent.Delete(base.modelAreaUser.ColumnID, 3))
			{
				flag = true;
			}
			if (flag)
			{
				string url = string.Format("/zbxt/JC_SchoolDatas_show.aspx?MenuId={0}", base.Request.QueryString["MenuId"]);
				MessageBox.ShowAndRedirect(this, "操作成功", url);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00004304 File Offset: 0x00002504
		private int ValidateNum(string num)
		{
			int result;
			if (!string.IsNullOrEmpty(num) && int.TryParse(num, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00004328 File Offset: 0x00002528
		private decimal ValidateNum(string num, int type)
		{
			decimal result;
			if (!string.IsNullOrEmpty(num) && decimal.TryParse(num, out result))
			{
				return result;
			}
			return 0m;
		}

		// Token: 0x0400002A RID: 42
		private ZBXT.BLL.JC_SchoolInfos_Extend bllExtent = new ZBXT.BLL.JC_SchoolInfos_Extend();

		// Token: 0x0400002B RID: 43
		private ZBXT.Model.JC_SchoolInfos_Extend modelExtentM = new ZBXT.Model.JC_SchoolInfos_Extend();

		// Token: 0x0400002C RID: 44
		private ZBXT.Model.JC_SchoolInfos_Extend modelExtentS = new ZBXT.Model.JC_SchoolInfos_Extend();

		// Token: 0x0400002D RID: 45
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400002E RID: 46
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400002F RID: 47
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04000030 RID: 48
		private YunEdu.Model.JC_SchoolInfos modelSchool = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x04000031 RID: 49
		protected HtmlForm form1;

		// Token: 0x04000032 RID: 50
		protected Panel pnlS;

		// Token: 0x04000033 RID: 51
		protected Literal lblSTitle;

		// Token: 0x04000034 RID: 52
		protected TextBox txtSGradeNum;

		// Token: 0x04000035 RID: 53
		protected TextBox txtSClassNum;

		// Token: 0x04000036 RID: 54
		protected TextBox txtSStuNum;

		// Token: 0x04000037 RID: 55
		protected TextBox txtSTeaNum;

		// Token: 0x04000038 RID: 56
		protected TextBox txtSGraduationNum;

		// Token: 0x04000039 RID: 57
		protected TextBox txtSEnrolStuNum;

		// Token: 0x0400003A RID: 58
		protected TextBox txtSTotalArea;

		// Token: 0x0400003B RID: 59
		protected TextBox txtSBuildArea;

		// Token: 0x0400003C RID: 60
		protected TextBox txtSSportArea;

		// Token: 0x0400003D RID: 61
		protected TextBox txtSLifeArea;

		// Token: 0x0400003E RID: 62
		protected TextBox txtSWorkArea;

		// Token: 0x0400003F RID: 63
		protected TextBox txtSCanteenArea;

		// Token: 0x04000040 RID: 64
		protected TextBox txtSAssistArea;

		// Token: 0x04000041 RID: 65
		protected TextBox txtSClassRoomNum;

		// Token: 0x04000042 RID: 66
		protected TextBox txtSClassRoomArea;

		// Token: 0x04000043 RID: 67
		protected TextBox txtSFunctionNum;

		// Token: 0x04000044 RID: 68
		protected TextBox txtSFunctionArea;

		// Token: 0x04000045 RID: 69
		protected TextBox txtSMediaRoomNum;

		// Token: 0x04000046 RID: 70
		protected TextBox txtSBookNum;

		// Token: 0x04000047 RID: 71
		protected TextBox txtSDeviceNum;

		// Token: 0x04000048 RID: 72
		protected TextBox txtSPCNum;

		// Token: 0x04000049 RID: 73
		protected TextBox txtSCollegeTeaNum;

		// Token: 0x0400004A RID: 74
		protected TextBox txtSProTeaNum;

		// Token: 0x0400004B RID: 75
		protected TextBox txtSSeniorTeaNum;

		// Token: 0x0400004C RID: 76
		protected TextBox txtSTaskTeaNum;

		// Token: 0x0400004D RID: 77
		protected TextBox txtSArtTeaNum;

		// Token: 0x0400004E RID: 78
		protected TextBox txtSHeathyStuNum;

		// Token: 0x0400004F RID: 79
		protected Panel pnlM;

		// Token: 0x04000050 RID: 80
		protected Literal lblMTitle;

		// Token: 0x04000051 RID: 81
		protected TextBox txtMGradeNum;

		// Token: 0x04000052 RID: 82
		protected TextBox txtMClassNum;

		// Token: 0x04000053 RID: 83
		protected TextBox txtMStuNum;

		// Token: 0x04000054 RID: 84
		protected TextBox txtMTeaNum;

		// Token: 0x04000055 RID: 85
		protected TextBox txtMGraduationNum;

		// Token: 0x04000056 RID: 86
		protected TextBox txtMEnrolStuNum;

		// Token: 0x04000057 RID: 87
		protected TextBox txtMTotalArea;

		// Token: 0x04000058 RID: 88
		protected TextBox txtMBuildArea;

		// Token: 0x04000059 RID: 89
		protected TextBox txtMSportArea;

		// Token: 0x0400005A RID: 90
		protected TextBox txtMLifeArea;

		// Token: 0x0400005B RID: 91
		protected TextBox txtMWorkArea;

		// Token: 0x0400005C RID: 92
		protected TextBox txtMCanteenArea;

		// Token: 0x0400005D RID: 93
		protected TextBox txtMAssistArea;

		// Token: 0x0400005E RID: 94
		protected TextBox txtMClassRoomNum;

		// Token: 0x0400005F RID: 95
		protected TextBox txtMClassRoomArea;

		// Token: 0x04000060 RID: 96
		protected TextBox txtMFunctionNum;

		// Token: 0x04000061 RID: 97
		protected TextBox txtMFunctionArea;

		// Token: 0x04000062 RID: 98
		protected TextBox txtMMediaRoomNum;

		// Token: 0x04000063 RID: 99
		protected TextBox txtMBookNum;

		// Token: 0x04000064 RID: 100
		protected TextBox txtMDeviceNum;

		// Token: 0x04000065 RID: 101
		protected TextBox txtMPCNum;

		// Token: 0x04000066 RID: 102
		protected TextBox txtMCollegeTeaNum;

		// Token: 0x04000067 RID: 103
		protected TextBox txtMProTeaNum;

		// Token: 0x04000068 RID: 104
		protected TextBox txtMSeniorTeaNum;

		// Token: 0x04000069 RID: 105
		protected TextBox txtMTaskTeaNum;

		// Token: 0x0400006A RID: 106
		protected TextBox txtMArtTeaNum;

		// Token: 0x0400006B RID: 107
		protected TextBox txtMHeathyStuNum;

		// Token: 0x0400006C RID: 108
		protected HiddenField hidSdata;

		// Token: 0x0400006D RID: 109
		protected HiddenField hidMdata;

		// Token: 0x0400006E RID: 110
		protected Button btnSave;
	}
}
