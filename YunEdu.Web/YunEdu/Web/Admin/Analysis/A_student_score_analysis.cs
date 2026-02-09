using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000119 RID: 281
	public class A_student_score_analysis : AdminCommonJC
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x000A3B54 File Offset: 0x000A1D54
		protected void Page_Load(object sender, EventArgs e)
		{
			this._studentId = base.Request.QueryString["studentId"];
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				this.btnBack.Visible = true;
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this._IsStudent = "true";
			}
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			if (!base.IsPostBack)
			{
				this.ddlType.Items.Add(new ListItem("考试成绩", "1"));
				this.ddlType.Items.Add(new ListItem("班级平均分", "2"));
				this.ddlType.Items.Add(new ListItem("班级各科优秀率", "3"));
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.ddlType.Items.Add(new ListItem("各科成绩曲线图", "4"));
					this.ddlType.Items.Add(new ListItem("各科成绩排名", "5"));
				}
				this.ddlType.Items.Add(new ListItem("成绩分档分析", "6"));
				this.ddlType.Items.Add(new ListItem("按总分排序成绩", "7"));
				this.ddlType.Items.Add(new ListItem("各班三率表", "8"));
				this.ddlType.Items.Add(new ListItem("分段统计", "9"));
				DataSet list = this.bllDict.GetList("DictTypeId=48", 0, "DictValue desc");
				this.ddlClassProp.DataSource = list.Tables[0];
				this.ddlClassProp.DataValueField = "DictValue";
				this.ddlClassProp.DataTextField = "DictText";
				this.ddlClassProp.DataBind();
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000A3DAB File Offset: 0x000A1FAB
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000A3DB4 File Offset: 0x000A1FB4
		protected void btnBack_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				base.Response.Redirect(DESEncrypt.Decrypt(this._preUrl));
			}
		}

		// Token: 0x04000E28 RID: 3624
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000E29 RID: 3625
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000E2A RID: 3626
		private YunEdu.Model.JC_StudentInfos modelStudent;

		// Token: 0x04000E2B RID: 3627
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000E2C RID: 3628
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04000E2D RID: 3629
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000E2E RID: 3630
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000E2F RID: 3631
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000E30 RID: 3632
		public string _IsStudent = "false";

		// Token: 0x04000E31 RID: 3633
		public string _studentId = string.Empty;

		// Token: 0x04000E32 RID: 3634
		private string _preUrl = string.Empty;

		// Token: 0x04000E33 RID: 3635
		protected HtmlForm form1;

		// Token: 0x04000E34 RID: 3636
		protected Panel pnlAdminTop;

		// Token: 0x04000E35 RID: 3637
		protected Panel pnlAreaSearch;

		// Token: 0x04000E36 RID: 3638
		protected Area_Class Area_Class1;

		// Token: 0x04000E37 RID: 3639
		protected DropDownList ddlClassProp;

		// Token: 0x04000E38 RID: 3640
		protected DropDownList ddlTest;

		// Token: 0x04000E39 RID: 3641
		protected DropDownList ddlType;

		// Token: 0x04000E3A RID: 3642
		protected Button btnBack;

		// Token: 0x04000E3B RID: 3643
		protected HtmlGenericControl divDocument;
	}
}
