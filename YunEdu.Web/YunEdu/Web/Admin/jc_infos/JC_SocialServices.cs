using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200017C RID: 380
	public class JC_SocialServices : Page
	{
		// Token: 0x06000ABE RID: 2750 RVA: 0x000E9004 File Offset: 0x000E7204
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack)
			{
				this.BindGvDate();
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x000E9054 File Offset: 0x000E7254
		private void BindGvDate()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlComment, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='76'").Tables[0], string.Empty, "DictText", "DictValue", "请选择", "");
			YunEdu.Model.JC_SocialServices model = new YunEdu.BLL.JC_SocialServices().GetModel(new Guid(this.id));
			if (model != null)
			{
				YunEdu.Model.BM_Areas model2 = new YunEdu.BLL.BM_Areas().GetModel(model.ColumnId.Value);
				this.lblSchool.Text = ((model2 != null) ? model2.AreaName : string.Empty);
				YunEdu.Model.JC_TermInfos model3 = new YunEdu.BLL.JC_TermInfos().GetModel(model.TermId);
				this.lblTerm.Text = ((model3 != null) ? ("[" + model3.SchoolYear + "]" + model3.TermName) : string.Empty);
				YunEdu.Model.JC_ClassInfos model4 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassId);
				this.lblStudent.Text = ((model4 != null) ? model4.ClassName : string.Empty);
				YunEdu.Model.JC_StudentInfos model5 = new YunEdu.BLL.JC_StudentInfos().GetModel(model.StudentId);
				this.lblStudent.Text = ((model5 != null) ? model5.StudentName : string.Empty);
				this.lblSTUDENTCOde.Text = model.StudentCode;
				if (!string.IsNullOrEmpty(model.Project))
				{
					DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=75");
					if (list.Tables[0].Rows.Count > 0)
					{
						for (int i = 0; i < model.Project.Split(new char[]
						{
							','
						}).Length; i++)
						{
							list.Tables[0].DefaultView.RowFilter = "DictValue = '" + model.Project.Split(new char[]
							{
								','
							})[i] + "'";
							if (list.Tables[0].DefaultView.Count > 0)
							{
								HtmlGenericControl htmlGenericControl = this.divPro;
								object innerHtml = htmlGenericControl.InnerHtml;
								htmlGenericControl.InnerHtml = string.Concat(new object[]
								{
									innerHtml,
									list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"],
									"：<b>",
									model.Count.Split(new char[]
									{
										','
									})[i],
									"</b>次<br/>"
								});
							}
						}
					}
				}
				this.ddlComment.SelectedValue = model.Comment;
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000E930C File Offset: 0x000E750C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_SocialServices model = new YunEdu.BLL.JC_SocialServices().GetModel(new Guid(this.id));
			if (!string.IsNullOrEmpty(this.ddlComment.SelectedValue))
			{
				model.Comment = this.ddlComment.SelectedValue;
				new YunEdu.BLL.JC_SocialServices().Update(model);
			}
			MessageBox.ShowAndRedirect(this, "保存成功！", "JC_SocialServices_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001616 RID: 5654
		private string id = string.Empty;

		// Token: 0x04001617 RID: 5655
		protected HtmlForm form1;

		// Token: 0x04001618 RID: 5656
		protected Label lblSchool;

		// Token: 0x04001619 RID: 5657
		protected Label lblTerm;

		// Token: 0x0400161A RID: 5658
		protected Label lblClass;

		// Token: 0x0400161B RID: 5659
		protected Label lblStudent;

		// Token: 0x0400161C RID: 5660
		protected Label lblSTUDENTCOde;

		// Token: 0x0400161D RID: 5661
		protected HtmlGenericControl divPro;

		// Token: 0x0400161E RID: 5662
		protected DropDownList ddlComment;

		// Token: 0x0400161F RID: 5663
		protected Button btnSubmit;
	}
}
