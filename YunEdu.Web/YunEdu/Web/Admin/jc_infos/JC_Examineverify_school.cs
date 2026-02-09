using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200014C RID: 332
	public class JC_Examineverify_school : AdminCommonJC
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x000C68D8 File Offset: 0x000C4AD8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["type"] != null)
			{
				if (base.Request.QueryString["type"] == "SH")
				{
					this.SH();
				}
				else if (base.Request.QueryString["type"] == "SHAll")
				{
					this.SHAll();
				}
				else if (base.Request.QueryString["type"] == "Cancel")
				{
					this.CancelSH();
				}
			}
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000C6983 File Offset: 0x000C4B83
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000C698C File Offset: 0x000C4B8C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("IsOrg=0 and (ColumnPath like '{0}' or ColumnPath='{0}')", base.modelAreaUser.ColumnPath));
			if (!string.IsNullOrEmpty(this.ddlIsPost.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("IsEnabledEdit={0}", this.ddlIsPost.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlIsPass.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("IsPassSchool={0}", this.ddlIsPass.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlSubjectHeader.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("SubjectHeader like '%{0}%'", this.ddlSubjectHeader.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlEliteTeacher.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("EliteTeacher like '%{0}%'", this.ddlEliteTeacher.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlTGTeacher.SelectedValue))
			{
				stringBuilder.Append(" and ");
				stringBuilder.AppendFormat("TGTeacher={0}", this.ddlTGTeacher.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000C6ACC File Offset: 0x000C4CCC
		private void BindData()
		{
			try
			{
				if (this.ddlIsPass.SelectedValue == "1")
				{
					this.btnSH.Visible = false;
					this.btnSHAll.Visible = false;
					this.chkAll1.Visible = true;
					this.btnCancelSH.Visible = true;
				}
				else
				{
					this.btnSH.Visible = true;
					this.btnSHAll.Visible = true;
					this.chkAll1.Visible = true;
					this.btnCancelSH.Visible = false;
				}
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserInfos", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("UserInfos", "UserId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "UserNo desc", null);
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x000C6BCC File Offset: 0x000C4DCC
		protected void SH()
		{
			try
			{
				string text = base.Request.Form["isPass"];
				string text2 = base.Request.Form["noPassReason"];
				string text3 = base.Request.Form["comments"];
				string strWhere = base.Request.Form["where"];
				string userId = base.UserId;
				DateTime now = DateTime.Now;
				string modifyFields;
				string text4;
				if (text == "1")
				{
					modifyFields = "IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
					text4 = string.Concat(new object[]
					{
						" IsPassSchool=",
						text,
						",SchoolPassBy='",
						userId,
						"',SchoolPassTime='",
						now,
						"',SchoolPassComments='",
						text3,
						"', LastEditBy='",
						userId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsEnabledEdit;IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
					text4 = string.Concat(new object[]
					{
						" IsEnabledEdit=1,IsPassSchool=",
						text,
						",SchoolPassBy='",
						userId,
						"',SchoolPassTime='",
						now,
						"',SchoolPassComments='",
						text3,
						"', LastEditBy='",
						userId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text4, strWhere, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "批量",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text4,
					UserID = new Guid(userId),
					Module = "信息审核（批量）",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x000C6E50 File Offset: 0x000C5050
		protected void SHAll()
		{
			try
			{
				string text = base.Request.Form["isPass"];
				string text2 = base.Request.Form["noPassReason"];
				string text3 = base.Request.Form["comments"];
				DateTime now = DateTime.Now;
				string where = this.GetWhere();
				string modifyFields;
				string text4;
				if (text == "1")
				{
					modifyFields = "IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
					text4 = string.Concat(new object[]
					{
						" IsPassSchool=",
						text,
						",SchoolPassBy='",
						base.UserId,
						"',SchoolPassTime='",
						now,
						"',SchoolPassComments='",
						text3,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsEnabledEdit;IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
					text4 = string.Concat(new object[]
					{
						" IsEnabledEdit=1,IsPassSchool=",
						text,
						",SchoolPassBy='",
						base.UserId,
						"',SchoolPassTime='",
						now,
						"',SchoolPassComments='",
						text3,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text4, where, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "批量",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text4,
					UserID = new Guid(base.UserId),
					Module = "信息审核（全部）",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x000C70D4 File Offset: 0x000C52D4
		protected void CancelSH()
		{
			try
			{
				DateTime now = DateTime.Now;
				string str = base.Request.Form["where"];
				string modifyFields = "IsEnabledEdit;IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
				string text = string.Concat(new object[]
				{
					" IsEnabledEdit=1,IsPassSchool=0,SchoolPassBy='00000000-0000-0000-0000-000000000000',SchoolPassTime='1753-01-01 00:00:00.000',SchoolPassComments='', LastEditBy='",
					base.UserId,
					"',LastEditDate='",
					now,
					"' "
				});
				GetRecordByPageOrder.Update("UserInfos", text, str + " and IsPassCounty=0", null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "撤回审核",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text,
					UserID = new Guid(base.UserId),
					Module = "撤回审核",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("撤回审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x000C723C File Offset: 0x000C543C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000C7244 File Offset: 0x000C5444
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				try
				{
					if (this.gvData.EditIndex == -1)
					{
						Label label = (Label)e.Row.FindControl("Label5");
						label.Text = this.bllAreas.GetList(" ColumnPath='" + label.Text + "'").Tables[0].Rows[0]["AreaName"].ToString();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(this, ex.Message);
				}
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000C72F4 File Offset: 0x000C54F4
		protected void ddlIsPost_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000C72FC File Offset: 0x000C54FC
		protected void ddlIsPass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000C7304 File Offset: 0x000C5504
		protected void ddlSubjectHeader_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000C730C File Offset: 0x000C550C
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000C7314 File Offset: 0x000C5514
		protected void ddlTGTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000C731C File Offset: 0x000C551C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04001177 RID: 4471
		private YunEdu.BLL.UserInfos bllTeacher = new YunEdu.BLL.UserInfos();

		// Token: 0x04001178 RID: 4472
		private YunEdu.Model.UserInfos modelTeacher = new YunEdu.Model.UserInfos();

		// Token: 0x04001179 RID: 4473
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400117A RID: 4474
		protected HtmlForm form1;

		// Token: 0x0400117B RID: 4475
		protected Panel pnlSearch;

		// Token: 0x0400117C RID: 4476
		protected DropDownList ddlIsPost;

		// Token: 0x0400117D RID: 4477
		protected DropDownList ddlIsPass;

		// Token: 0x0400117E RID: 4478
		protected DropDownList ddlSubjectHeader;

		// Token: 0x0400117F RID: 4479
		protected DropDownList ddlEliteTeacher;

		// Token: 0x04001180 RID: 4480
		protected DropDownList ddlTGTeacher;

		// Token: 0x04001181 RID: 4481
		protected Button btnSearch;

		// Token: 0x04001182 RID: 4482
		protected GridView gvData;

		// Token: 0x04001183 RID: 4483
		protected AspNetPager AspNetPager1;

		// Token: 0x04001184 RID: 4484
		protected Panel pnlButtons;

		// Token: 0x04001185 RID: 4485
		protected HtmlInputCheckBox chkAll1;

		// Token: 0x04001186 RID: 4486
		protected Button btnSH;

		// Token: 0x04001187 RID: 4487
		protected Button btnSHAll;

		// Token: 0x04001188 RID: 4488
		protected Button btnCancelSH;

		// Token: 0x04001189 RID: 4489
		protected HiddenField hidValue;
	}
}
