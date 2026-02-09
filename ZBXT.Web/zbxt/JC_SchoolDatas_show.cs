using System;
using System.Web.UI;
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
	// Token: 0x02000005 RID: 5
	public class JC_SchoolDatas_show : Page
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000043B0 File Offset: 0x000025B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				int columnId;
				if (int.TryParse(base.Request.QueryString["id"], out columnId))
				{
					this.btnEdit.Visible = false;
					this.InitData(columnId);
					return;
				}
				if (this.ac.modelAreaUser.IsSchool > 0)
				{
					this.modelSchool = this.bllSchool.GetModel(this.ac.modelAreaUser.ColumnID);
					if (this.modelSchool == null || this.modelSchool.EduTypeCode == "")
					{
						MessageBox.Show(this, "请前往学校管理-学校详细信息,选择学校办学类型");
						return;
					}
					if (",211,228,3,345,".Contains("," + this.modelSchool.EduTypeCode + ","))
					{
						this.pnlS.Visible = true;
					}
					if (",31,311,321,3,345,341,".Contains("," + this.modelSchool.EduTypeCode + ","))
					{
						this.pnlM.Visible = true;
					}
					this.InitData(this.ac.modelAreaUser.ColumnID);
					return;
				}
				else
				{
					MessageBox.Show(this, "您没有权限");
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000044E4 File Offset: 0x000026E4
		private void InitData(int ColumnId)
		{
			this.modelArea = this.bllArea.GetModel(ColumnId);
			if (this.modelArea == null || this.modelArea.IsSchool == 0)
			{
				return;
			}
			this.lblMTitle.Text = (this.lblSTitle.Text = this.modelArea.AreaName);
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
				this.pnlM.Visible = true;
			}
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
				this.pnlS.Visible = true;
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000053CE File Offset: 0x000035CE
		protected override void OnLoadComplete(EventArgs e)
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000053D0 File Offset: 0x000035D0
		protected void btnEdit_Click(object sender, EventArgs e)
		{
			string url = string.Format("/zbxt/JC_SchoolDatas_edit.aspx?ctlid=btnEdit&MenuId={0}", base.Request.QueryString["MenuId"]);
			base.Response.Redirect(url);
		}

		// Token: 0x0400006F RID: 111
		private ZBXT.BLL.JC_SchoolInfos_Extend bllExtent = new ZBXT.BLL.JC_SchoolInfos_Extend();

		// Token: 0x04000070 RID: 112
		private ZBXT.Model.JC_SchoolInfos_Extend modelExtentM = new ZBXT.Model.JC_SchoolInfos_Extend();

		// Token: 0x04000071 RID: 113
		private ZBXT.Model.JC_SchoolInfos_Extend modelExtentS = new ZBXT.Model.JC_SchoolInfos_Extend();

		// Token: 0x04000072 RID: 114
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000073 RID: 115
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000074 RID: 116
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04000075 RID: 117
		private YunEdu.Model.JC_SchoolInfos modelSchool = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x04000076 RID: 118
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000077 RID: 119
		protected HtmlForm form1;

		// Token: 0x04000078 RID: 120
		protected Panel pnlS;

		// Token: 0x04000079 RID: 121
		protected Literal lblSTitle;

		// Token: 0x0400007A RID: 122
		protected Label txtSGradeNum;

		// Token: 0x0400007B RID: 123
		protected Label txtSClassNum;

		// Token: 0x0400007C RID: 124
		protected Label txtSStuNum;

		// Token: 0x0400007D RID: 125
		protected Label txtSTeaNum;

		// Token: 0x0400007E RID: 126
		protected Label txtSGraduationNum;

		// Token: 0x0400007F RID: 127
		protected Label txtSEnrolStuNum;

		// Token: 0x04000080 RID: 128
		protected Label txtSTotalArea;

		// Token: 0x04000081 RID: 129
		protected Label txtSBuildArea;

		// Token: 0x04000082 RID: 130
		protected Label txtSSportArea;

		// Token: 0x04000083 RID: 131
		protected Label txtSLifeArea;

		// Token: 0x04000084 RID: 132
		protected Label txtSWorkArea;

		// Token: 0x04000085 RID: 133
		protected Label txtSCanteenArea;

		// Token: 0x04000086 RID: 134
		protected Label txtSAssistArea;

		// Token: 0x04000087 RID: 135
		protected Label txtSClassRoomNum;

		// Token: 0x04000088 RID: 136
		protected Label txtSClassRoomArea;

		// Token: 0x04000089 RID: 137
		protected Label txtSFunctionNum;

		// Token: 0x0400008A RID: 138
		protected Label txtSFunctionArea;

		// Token: 0x0400008B RID: 139
		protected Label txtSMediaRoomNum;

		// Token: 0x0400008C RID: 140
		protected Label txtSBookNum;

		// Token: 0x0400008D RID: 141
		protected Label txtSDeviceNum;

		// Token: 0x0400008E RID: 142
		protected Label txtSPCNum;

		// Token: 0x0400008F RID: 143
		protected Label txtSCollegeTeaNum;

		// Token: 0x04000090 RID: 144
		protected Label txtSProTeaNum;

		// Token: 0x04000091 RID: 145
		protected Label txtSSeniorTeaNum;

		// Token: 0x04000092 RID: 146
		protected Label txtSTaskTeaNum;

		// Token: 0x04000093 RID: 147
		protected Label txtSArtTeaNum;

		// Token: 0x04000094 RID: 148
		protected Label txtSHeathyStuNum;

		// Token: 0x04000095 RID: 149
		protected Panel pnlM;

		// Token: 0x04000096 RID: 150
		protected Literal lblMTitle;

		// Token: 0x04000097 RID: 151
		protected Label txtMGradeNum;

		// Token: 0x04000098 RID: 152
		protected Label txtMClassNum;

		// Token: 0x04000099 RID: 153
		protected Label txtMStuNum;

		// Token: 0x0400009A RID: 154
		protected Label txtMTeaNum;

		// Token: 0x0400009B RID: 155
		protected Label txtMGraduationNum;

		// Token: 0x0400009C RID: 156
		protected Label txtMEnrolStuNum;

		// Token: 0x0400009D RID: 157
		protected Label txtMTotalArea;

		// Token: 0x0400009E RID: 158
		protected Label txtMBuildArea;

		// Token: 0x0400009F RID: 159
		protected Label txtMSportArea;

		// Token: 0x040000A0 RID: 160
		protected Label txtMLifeArea;

		// Token: 0x040000A1 RID: 161
		protected Label txtMWorkArea;

		// Token: 0x040000A2 RID: 162
		protected Label txtMCanteenArea;

		// Token: 0x040000A3 RID: 163
		protected Label txtMAssistArea;

		// Token: 0x040000A4 RID: 164
		protected Label txtMClassRoomNum;

		// Token: 0x040000A5 RID: 165
		protected Label txtMClassRoomArea;

		// Token: 0x040000A6 RID: 166
		protected Label txtMFunctionNum;

		// Token: 0x040000A7 RID: 167
		protected Label txtMFunctionArea;

		// Token: 0x040000A8 RID: 168
		protected Label txtMMediaRoomNum;

		// Token: 0x040000A9 RID: 169
		protected Label txtMBookNum;

		// Token: 0x040000AA RID: 170
		protected Label txtMDeviceNum;

		// Token: 0x040000AB RID: 171
		protected Label txtMPCNum;

		// Token: 0x040000AC RID: 172
		protected Label txtMCollegeTeaNum;

		// Token: 0x040000AD RID: 173
		protected Label txtMProTeaNum;

		// Token: 0x040000AE RID: 174
		protected Label txtMSeniorTeaNum;

		// Token: 0x040000AF RID: 175
		protected Label txtMTaskTeaNum;

		// Token: 0x040000B0 RID: 176
		protected Label txtMArtTeaNum;

		// Token: 0x040000B1 RID: 177
		protected Label txtMHeathyStuNum;

		// Token: 0x040000B2 RID: 178
		protected Button btnEdit;
	}
}
