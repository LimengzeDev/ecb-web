using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000132 RID: 306
	public class JC_Examineverify_country : AdminCommonJC
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x000B6E04 File Offset: 0x000B5004
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(3.ToString()) && !base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.InitData();
				if (base.Request.QueryString["type"] != null)
				{
					if (base.Request.QueryString["type"] == "SH")
					{
						this.SH();
						return;
					}
					if (base.Request.QueryString["type"] == "SHAll")
					{
						this.SHAll();
						return;
					}
					if (base.Request.QueryString["type"] == "Cancel")
					{
						this.CancelSH();
						return;
					}
					if (base.Request.QueryString["type"] == "XiuGai")
					{
						this.XiuGai();
					}
				}
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x000B6F0C File Offset: 0x000B510C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("IsOrg=0 and IsEnabledEdit=0 and IsPassSchool=1");
			stringBuilder.Append(" and IsPassCounty=" + this.ddlIsPass.SelectedValue);
			if (!string.IsNullOrEmpty(this.ddlSubjectHeader.SelectedValue))
			{
				stringBuilder.Append(" and SubjectHeader like '%" + this.ddlSubjectHeader.SelectedValue + "%'");
			}
			if (!string.IsNullOrEmpty(this.ddlEliteTeacher.SelectedValue))
			{
				stringBuilder.Append(" and EliteTeacher like '%" + this.ddlEliteTeacher.SelectedValue + "%'");
			}
			if (!string.IsNullOrEmpty(this.ddlTGTeacher.SelectedValue))
			{
				stringBuilder.Append(" and TGTeacher=" + this.ddlTGTeacher.SelectedValue);
			}
			stringBuilder.Append(" and ColumnPath like '" + this.Area_Basic.CurrentColumnPath + "%'");
			if (!string.IsNullOrEmpty(this.txtTName.Text.Trim()))
			{
				stringBuilder.Append(" and TName like'%" + DataSecurity.FilteSQLStrAll(this.txtTName.Text.Trim()) + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x000B7044 File Offset: 0x000B5244
		private void InitData()
		{
			try
			{
				if (this.ddlIsPass.SelectedValue == "1")
				{
					this.btnSH.Visible = false;
					this.btnSHAll.Visible = false;
					this.btnCancelSH.Visible = true;
					this.btnXiuGai.Visible = false;
				}
				else
				{
					this.btnSH.Visible = true;
					this.btnSHAll.Visible = true;
					this.btnCancelSH.Visible = false;
					this.btnXiuGai.Visible = true;
				}
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserInfos", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("UserInfos", "UserId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "UserNo desc", null);
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000B7150 File Offset: 0x000B5350
		protected void ddlIsPass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000B7158 File Offset: 0x000B5358
		protected void ddlSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000B7160 File Offset: 0x000B5360
		protected void ddlSubjectHeader_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000B7168 File Offset: 0x000B5368
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000B7170 File Offset: 0x000B5370
		protected void ddlTGTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x000B7178 File Offset: 0x000B5378
		protected void SH()
		{
			try
			{
				string text = base.Request.QueryString["isPass"];
				string text2 = base.Request.QueryString["comments"];
				string strWhere = base.Request.QueryString["where"];
				DateTime now = DateTime.Now;
				string modifyFields;
				string text3;
				if (text == "1")
				{
					modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCounty=",
						text,
						",CountyPassBy='",
						base.UserId,
						"',CountyPassTime='",
						now,
						"',CountyPassComments='",
						text2,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
					text3 = string.Concat(new object[]
					{
						" IsPassSchool=",
						text,
						",SchoolPassBy='",
						base.UserId,
						"',SchoolPassTime='",
						now,
						"',SchoolPassComments='",
						text2,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text3, strWhere, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "批量",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text3,
					UserID = new Guid(base.UserId),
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

		// Token: 0x06000854 RID: 2132 RVA: 0x000B73F4 File Offset: 0x000B55F4
		protected void SHAll()
		{
			try
			{
				string text = base.Request.QueryString["isPass"];
				string text2 = base.Request.QueryString["noPassReason"];
				string text3 = base.Request.QueryString["comments"];
				DateTime now = DateTime.Now;
				string where = this.GetWhere();
				string modifyFields;
				string text4;
				if (text == "1")
				{
					modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditBy;LastEditDate";
					text4 = string.Concat(new object[]
					{
						" IsPassCounty=",
						text,
						",CountyPassBy='",
						base.UserId,
						"',CountyPassTime='",
						now,
						"',CountyPassComments='",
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
				this.InitData();
				base.Response.Write("审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000B767C File Offset: 0x000B587C
		protected void CancelSH()
		{
			try
			{
				DateTime now = DateTime.Now;
				string str = base.Request.QueryString["where"];
				string modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditDate;LastEditBy";
				string text = string.Concat(new object[]
				{
					"IsPassCounty=0,CountyPassBy='00000000-0000-0000-0000-000000000000',CountyPassTime='",
					now,
					"',CountyPassComments='不通过', LastEditBy='",
					base.UserId,
					"',LastEditDate='",
					now,
					"' "
				});
				GetRecordByPageOrder.Update("UserInfos", text, str + " and IsPassCity=0", null);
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

		// Token: 0x06000856 RID: 2134 RVA: 0x000B77F8 File Offset: 0x000B59F8
		protected void btnSel_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x000B7800 File Offset: 0x000B5A00
		private void XiuGai()
		{
			try
			{
				string userId = base.UserId;
				DateTime now = DateTime.Now;
				string str = base.Request.QueryString["where"];
				string text = base.Request.QueryString["subjectHeader"];
				string text2 = base.Request.QueryString["eliteTeacher"];
				string text3 = base.Request.QueryString["TGTeacher"];
				string modifyFields = "SubjectHeader;EliteTeacher;TGTeacher;LastEditDate;LastEditBy";
				string text4 = string.Concat(new object[]
				{
					"SubjectHeader='",
					text,
					"',EliteTeacher='",
					text2,
					"',TGTeacher=",
					text3,
					", LastEditBy='",
					userId,
					"',LastEditDate='",
					now,
					"' "
				});
				GetRecordByPageOrder.Update("UserInfos", text4, str + " and IsPassCity=0", null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "修改信息",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text4,
					UserID = new Guid(userId),
					Module = "修改信息",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write("修改成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x000B79E0 File Offset: 0x000B5BE0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x000B79E8 File Offset: 0x000B5BE8
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				try
				{
					if (this.gvData.EditIndex == -1)
					{
						Label label = (Label)e.Row.FindControl("Label5");
						label.Text = this.bllArea.GetList(" ColumnPath='" + label.Text + "'").Tables[0].Rows[0]["AreaName"].ToString();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(this, ex.Message);
				}
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x000B7A98 File Offset: 0x000B5C98
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x04000FB2 RID: 4018
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000FB3 RID: 4019
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000FB4 RID: 4020
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000FB5 RID: 4021
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000FB6 RID: 4022
		protected HtmlForm form1;

		// Token: 0x04000FB7 RID: 4023
		protected Panel pnlAdminTop;

		// Token: 0x04000FB8 RID: 4024
		protected Area_Basic Area_Basic;

		// Token: 0x04000FB9 RID: 4025
		protected DropDownList ddlIsPass;

		// Token: 0x04000FBA RID: 4026
		protected DropDownList ddlSubjectHeader;

		// Token: 0x04000FBB RID: 4027
		protected DropDownList ddlEliteTeacher;

		// Token: 0x04000FBC RID: 4028
		protected DropDownList ddlTGTeacher;

		// Token: 0x04000FBD RID: 4029
		protected TextBox txtTName;

		// Token: 0x04000FBE RID: 4030
		protected Button btnSearch;

		// Token: 0x04000FBF RID: 4031
		protected GridView gvData;

		// Token: 0x04000FC0 RID: 4032
		protected AspNetPager AspNetPager1;

		// Token: 0x04000FC1 RID: 4033
		protected HtmlInputCheckBox chkAll1;

		// Token: 0x04000FC2 RID: 4034
		protected Button btnSH;

		// Token: 0x04000FC3 RID: 4035
		protected Button btnSHAll;

		// Token: 0x04000FC4 RID: 4036
		protected Button btnXiuGai;

		// Token: 0x04000FC5 RID: 4037
		protected Button btnCancelSH;

		// Token: 0x04000FC6 RID: 4038
		protected DropDownList Xg_TGTeacher;

		// Token: 0x04000FC7 RID: 4039
		protected HiddenField hidValue;
	}
}
