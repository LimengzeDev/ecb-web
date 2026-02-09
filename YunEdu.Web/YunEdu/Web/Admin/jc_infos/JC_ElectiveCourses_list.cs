using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000149 RID: 329
	public class JC_ElectiveCourses_list : AdminCommonJC
	{
		// Token: 0x06000920 RID: 2336 RVA: 0x000C5FDB File Offset: 0x000C41DB
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x000C5FF8 File Offset: 0x000C41F8
		protected void Page_Render(object sender, EventArgs e)
		{
			if (base.modelAreaUser.ColumnDepth <= 3)
			{
				throw new Exception("你没有所属学校");
			}
			GetRecordByPageOrder.BindDropDownList(this.dropGrade, new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0], "", "gradename", "id", "请选择年级", "");
			this.Bind();
			this.OnLoadComplete(e);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x000C6077 File Offset: 0x000C4277
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x000C6080 File Offset: 0x000C4280
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ElectiveCourses LEFT JOIN BM_Areas ON ColumnID = JC_ElectiveCourses.SchoolColumnID", this.GetWhere(), null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_ElectiveCourses LEFT JOIN BM_Areas ON ColumnID = JC_ElectiveCourses.SchoolColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JC_ElectiveCourses.*,areaname", this.GetWhere(), "COLUMNid", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x000C60F0 File Offset: 0x000C42F0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("JC_ElectiveCourses.SchoolColumnID=" + base.modelAreaUser.ColumnID, new object[0]);
			if (!string.IsNullOrEmpty(this.dropGrade.SelectedValue))
			{
				stringBuilder.AppendFormat(" and JC_ElectiveCourses.GradeID like '%{0}%' ", this.dropGrade.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000C615C File Offset: 0x000C435C
		public string GetGradeName(object obj)
		{
			string text = string.Empty;
			if (obj != null)
			{
				for (int i = 0; i < obj.ToString().Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text2 = obj.ToString().Split(new char[]
					{
						','
					})[i];
					if (!string.IsNullOrWhiteSpace(text2))
					{
						YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(text2));
						if (model != null)
						{
							text = text + model.GradeName + " ";
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x000C61E8 File Offset: 0x000C43E8
		public string GetTermName(string termId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(termId))
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(termId));
				if (model != null)
				{
					result = "[" + model.SchoolYear + "]" + model.TermName;
				}
			}
			return result;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x000C6234 File Offset: 0x000C4434
		public string GetTeacherName(object obj)
		{
			string text = string.Empty;
			if (obj != null)
			{
				for (int i = 0; i < obj.ToString().Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text2 = obj.ToString().Split(new char[]
					{
						','
					})[i];
					if (text2 != "")
					{
						YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(text2);
						if (modelByUserNo != null)
						{
							text = text + modelByUserNo.TName + " ";
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000C62BF File Offset: 0x000C44BF
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x000C62C8 File Offset: 0x000C44C8
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Edit")
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_ElectiveCourses_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnEdit&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
			if (e.CommandName == "Show")
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_ElectiveCourses_Show.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnShow&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x000C63E0 File Offset: 0x000C45E0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_ElectiveCourses_edit.aspx?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x000C6438 File Offset: 0x000C4638
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					new YunEdu.BLL.JC_ElectiveCourses().Delete(new Guid(value));
				}
			}
			this.Bind();
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x000C64C6 File Offset: 0x000C46C6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x000C64D0 File Offset: 0x000C46D0
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEvaluate");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Evaluate('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
			}
		}

		// Token: 0x04001155 RID: 4437
		protected HtmlForm form1;

		// Token: 0x04001156 RID: 4438
		protected Panel pnlButtons;

		// Token: 0x04001157 RID: 4439
		protected DropDownList dropGrade;

		// Token: 0x04001158 RID: 4440
		protected Button btnSearch;

		// Token: 0x04001159 RID: 4441
		protected Button btnDel;

		// Token: 0x0400115A RID: 4442
		protected Button btnAdd;

		// Token: 0x0400115B RID: 4443
		protected GridView gvData;

		// Token: 0x0400115C RID: 4444
		protected AspNetPager AspNetPager1;
	}
}
