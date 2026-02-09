using System;
using System.Linq;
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
	// Token: 0x02000055 RID: 85
	public class JC_Examineverify_Org : AdminCommonJC
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00020E8C File Offset: 0x0001F08C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(3.ToString()) && !base.IsPostBack)
			{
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

		// Token: 0x060001F3 RID: 499 RVA: 0x00020F7C File Offset: 0x0001F17C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("IsEnabledEdit=0 and IsOrg=1 and ColumnID=" + base.modelAreaUser.ColumnID);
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
			if (!string.IsNullOrEmpty(this.txtTName.Text.Trim()))
			{
				stringBuilder.Append(" and TName like'%" + DataSecurity.FilteSQLStrAll(this.txtTName.Text.Trim()) + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000210A8 File Offset: 0x0001F2A8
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

		// Token: 0x060001F5 RID: 501 RVA: 0x000211B4 File Offset: 0x0001F3B4
		protected void ddlIsPass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000211BC File Offset: 0x0001F3BC
		protected void ddlSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000211C4 File Offset: 0x0001F3C4
		protected void ddlSubjectHeader_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000211CC File Offset: 0x0001F3CC
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000211D4 File Offset: 0x0001F3D4
		protected void ddlTGTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000211DC File Offset: 0x0001F3DC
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

		// Token: 0x060001FB RID: 507 RVA: 0x00021458 File Offset: 0x0001F658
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

		// Token: 0x060001FC RID: 508 RVA: 0x000216E0 File Offset: 0x0001F8E0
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

		// Token: 0x060001FD RID: 509 RVA: 0x0002185C File Offset: 0x0001FA5C
		protected void btnSel_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00021864 File Offset: 0x0001FA64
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

		// Token: 0x060001FF RID: 511 RVA: 0x00021A44 File Offset: 0x0001FC44
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00021A4C File Offset: 0x0001FC4C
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

		// Token: 0x06000201 RID: 513 RVA: 0x00021AFC File Offset: 0x0001FCFC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0400037C RID: 892
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400037D RID: 893
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400037E RID: 894
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400037F RID: 895
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000380 RID: 896
		protected HtmlForm form1;

		// Token: 0x04000381 RID: 897
		protected Panel pnlAdminTop;

		// Token: 0x04000382 RID: 898
		protected DropDownList ddlIsPass;

		// Token: 0x04000383 RID: 899
		protected DropDownList ddlSubjectHeader;

		// Token: 0x04000384 RID: 900
		protected DropDownList ddlEliteTeacher;

		// Token: 0x04000385 RID: 901
		protected DropDownList ddlTGTeacher;

		// Token: 0x04000386 RID: 902
		protected TextBox txtTName;

		// Token: 0x04000387 RID: 903
		protected Button btnSearch;

		// Token: 0x04000388 RID: 904
		protected GridView gvData;

		// Token: 0x04000389 RID: 905
		protected AspNetPager AspNetPager1;

		// Token: 0x0400038A RID: 906
		protected HtmlInputCheckBox chkAll1;

		// Token: 0x0400038B RID: 907
		protected Button btnSH;

		// Token: 0x0400038C RID: 908
		protected Button btnSHAll;

		// Token: 0x0400038D RID: 909
		protected Button btnXiuGai;

		// Token: 0x0400038E RID: 910
		protected Button btnCancelSH;

		// Token: 0x0400038F RID: 911
		protected DropDownList Xg_TGTeacher;

		// Token: 0x04000390 RID: 912
		protected HiddenField hidValue;
	}
}
