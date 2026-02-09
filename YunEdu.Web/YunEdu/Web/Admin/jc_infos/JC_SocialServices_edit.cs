using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200017D RID: 381
	public class JC_SocialServices_edit : AdminCommonJC
	{
		// Token: 0x06000AC2 RID: 2754 RVA: 0x000E939C File Offset: 0x000E759C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			if (base.Request.QueryString["ID"] != null)
			{
				Guid.TryParse(base.Request.QueryString["ID"].ToString(), out this._id);
			}
			if (!base.IsPostBack)
			{
				this.DropBind();
				this.Show();
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x000E9444 File Offset: 0x000E7644
		private void DropBind()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlProject, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='75'").Tables[0], string.Empty, "DictText", "DictValue", "请选择项目", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlComment, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='76'").Tables[0], string.Empty, "DictText", "DictValue", "请选择", "");
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x000E94D0 File Offset: 0x000E76D0
		private void Show()
		{
			YunEdu.Model.JC_SocialServices model = new YunEdu.BLL.JC_SocialServices().GetModel(this._id);
			if (model != null)
			{
				this.Area_Class1.CurrentColumnPath = model.ColumnPath;
				this.Area_Class1.ClassId = model.ClassId.ToString();
				this.hidStudentId.Value = model.StudentId.ToString();
				YunEdu.Model.JC_StudentInfos model2 = new YunEdu.BLL.JC_StudentInfos().GetModel(model.StudentId);
				this.txtStudent.Text = model2.StudentName;
				this.ddlComment.SelectedValue = model.Comment;
				this.hidProject.Value = model.Project;
				this.hidCount.Value = model.Count;
			}
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x000E9598 File Offset: 0x000E7798
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_SocialServices jc_SocialServices = new YunEdu.BLL.JC_SocialServices().GetModel(this._id);
			if (jc_SocialServices == null)
			{
				jc_SocialServices = new YunEdu.Model.JC_SocialServices();
			}
			jc_SocialServices.ClassId = new Guid(this.Area_Class1.ClassId);
			jc_SocialServices.GradeId = new Guid(this.Area_Class1.GradeId);
			jc_SocialServices.ColumnPath = this.Area_Class1.CurrentColumnPath;
			jc_SocialServices.ColumnId = this.Area_Class1.CurrentColumnId;
			jc_SocialServices.StudentId = new Guid(this.hidStudentId.Value);
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(jc_SocialServices.StudentId);
			jc_SocialServices.StudentCode = model.StudentCode;
			jc_SocialServices.Comment = this.ddlComment.SelectedValue;
			jc_SocialServices.Project = this.hidProject.Value;
			jc_SocialServices.Count = this.hidCount.Value;
			if (this._id != Guid.Empty)
			{
				jc_SocialServices.ID = this._id;
				new YunEdu.BLL.JC_SocialServices().Update(jc_SocialServices);
			}
			else
			{
				jc_SocialServices.TermId = new Guid(this.Area_Class1.TermId);
				jc_SocialServices.SchoolYear = this.Area_Class1.SchoolYear;
				if (new YunEdu.BLL.JC_SocialServices().GetRecordCount(string.Concat(new object[]
				{
					"TermId='",
					jc_SocialServices.TermId,
					"' and StudentId='",
					jc_SocialServices.StudentId,
					"'"
				})) > 0)
				{
					MessageBox.ShowAndRedirect(this, "添加失败！已存在该学生的社会服务记录", "JC_SocialServices_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
				else
				{
					new YunEdu.BLL.JC_SocialServices().Add(jc_SocialServices);
				}
			}
			MessageBox.ShowAndRedirect(this, "保存成功！", "JC_SocialServices_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001620 RID: 5664
		private Guid _id = Guid.Empty;

		// Token: 0x04001621 RID: 5665
		protected HtmlForm form1;

		// Token: 0x04001622 RID: 5666
		protected Area_Class Area_Class1;

		// Token: 0x04001623 RID: 5667
		protected TextBox txtStudent;

		// Token: 0x04001624 RID: 5668
		protected HtmlAnchor aUser;

		// Token: 0x04001625 RID: 5669
		protected HiddenField hidStudentId;

		// Token: 0x04001626 RID: 5670
		protected DropDownList ddlProject;

		// Token: 0x04001627 RID: 5671
		protected HiddenField hidProject;

		// Token: 0x04001628 RID: 5672
		protected HiddenField hidCount;

		// Token: 0x04001629 RID: 5673
		protected DropDownList ddlComment;

		// Token: 0x0400162A RID: 5674
		protected Button btnSubmit;
	}
}
