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
	// Token: 0x02000131 RID: 305
	public class JC_Examineverify_city : AdminCommonJC
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x000B5C74 File Offset: 0x000B3E74
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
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

		// Token: 0x0600083A RID: 2106 RVA: 0x000B5D54 File Offset: 0x000B3F54
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择学校", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择附属学校", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x000B6208 File Offset: 0x000B4408
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("IsOrg=0 and IsEnabledEdit=0 and IsPassSchool=1 and IsPassCounty=1");
			stringBuilder.Append(" and IsPassCity=" + this.ddlIsPass.SelectedValue);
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
			string s = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				s = this.hidChildSchool.Value;
			}
			else
			{
				s = this.hidSchoolId.Value;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			if (this.modelArea != null && this.modelArea.ColumnPath != null)
			{
				stringBuilder.Append(" and ColumnPath like '" + this.modelArea.ColumnPath + "%'");
			}
			if (!string.IsNullOrEmpty(this.txtTeacherName.Text.Trim()))
			{
				stringBuilder.Append(" and TName like '%" + this.txtTeacherName.Text + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x000B6394 File Offset: 0x000B4594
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

		// Token: 0x0600083D RID: 2109 RVA: 0x000B64A0 File Offset: 0x000B46A0
		protected void ddlIsPass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000B64A8 File Offset: 0x000B46A8
		protected void ddlCounty_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x000B64B0 File Offset: 0x000B46B0
		protected void ddlSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000B64B8 File Offset: 0x000B46B8
		protected void ddlSubjectHeader_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000B64C0 File Offset: 0x000B46C0
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000B64C8 File Offset: 0x000B46C8
		protected void ddlTGTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000B64D0 File Offset: 0x000B46D0
		protected void SH()
		{
			try
			{
				string text = base.Request.QueryString["comments"];
				string text2 = base.Request.QueryString["isPass"];
				string strWhere = base.Request.QueryString["where"];
				DateTime now = DateTime.Now;
				string modifyFields;
				string text3;
				if (text2 == "1")
				{
					modifyFields = "IsPassCity;CityPassBy;CitylPassTime;CityPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCity=",
						text2,
						",CityPassBy='",
						base.UserId,
						"',CitylPassTime='",
						now,
						"',CityPassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCounty=",
						text2,
						",CountyPassBy='",
						base.UserId,
						"',CountyPassTime='",
						now,
						"',CountyPassComments='",
						text,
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
				this.InitData();
				base.Response.Write("审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x000B6754 File Offset: 0x000B4954
		protected void SHAll()
		{
			try
			{
				string text = base.Request.QueryString["comments"];
				string text2 = base.Request.QueryString["isPass"];
				DateTime now = DateTime.Now;
				string where = this.GetWhere();
				string modifyFields;
				string text3;
				if (text2 == "1")
				{
					modifyFields = "IsPassCity;CityPassBy;CitylPassTime;CityPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCity=",
						text2,
						",CityPassBy='",
						base.UserId,
						"',CitylPassTime='",
						now,
						"',CityPassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				else
				{
					modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditBy;LastEditDate";
					text3 = string.Concat(new object[]
					{
						" IsPassCounty=",
						text2,
						",CountyPassBy='",
						base.UserId,
						"',CountyPassTime='",
						now,
						"',CountyPassComments='",
						text,
						"', LastEditBy='",
						base.UserId,
						"',LastEditDate='",
						now,
						"' "
					});
				}
				GetRecordByPageOrder.Update("UserInfos", text3, where, null);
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
					Module = "信息审核（全部）",
					UserIP = base.Request.UserHostAddress
				});
				this.InitData();
				base.Response.Write("批量审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x000B69C8 File Offset: 0x000B4BC8
		protected void CancelSH()
		{
			try
			{
				DateTime now = DateTime.Now;
				string str = base.Request.QueryString["where"];
				string modifyFields = "IsPassCity;CitylPassTime;CityPassBy;CityPassComments;LastEditDate;LastEditBy";
				string text = string.Concat(new object[]
				{
					"IsPassCity=0,CitylPassTime='1753-01-01 00:00:00.000',CityPassBy='00000000-0000-0000-0000-000000000000',CityPassComments='', LastEditBy='",
					base.UserId,
					"',LastEditDate='",
					now,
					"' "
				});
				GetRecordByPageOrder.Update("UserInfos", text, str + " and IsPassProvince=0", null);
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
				base.Response.Write("取消审核成功！");
			}
			catch (Exception ex)
			{
				base.Response.Write(ex.Message);
			}
			base.Response.End();
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000B6B30 File Offset: 0x000B4D30
		private void XiuGai()
		{
			try
			{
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
					base.UserId,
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
					UserID = new Guid(base.UserId),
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

		// Token: 0x06000847 RID: 2119 RVA: 0x000B6D10 File Offset: 0x000B4F10
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x000B6D18 File Offset: 0x000B4F18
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

		// Token: 0x06000849 RID: 2121 RVA: 0x000B6DC8 File Offset: 0x000B4FC8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x04000F95 RID: 3989
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000F96 RID: 3990
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000F97 RID: 3991
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000F98 RID: 3992
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000F99 RID: 3993
		protected HtmlForm form1;

		// Token: 0x04000F9A RID: 3994
		protected Panel pnlAdminTop;

		// Token: 0x04000F9B RID: 3995
		protected Panel pnlArea;

		// Token: 0x04000F9C RID: 3996
		protected Panel pnlSchool;

		// Token: 0x04000F9D RID: 3997
		protected DropDownList S1;

		// Token: 0x04000F9E RID: 3998
		protected DropDownList S2;

		// Token: 0x04000F9F RID: 3999
		protected DropDownList S3;

		// Token: 0x04000FA0 RID: 4000
		protected DropDownList ddlChildSchool;

		// Token: 0x04000FA1 RID: 4001
		protected DropDownList ddlIsPass;

		// Token: 0x04000FA2 RID: 4002
		protected DropDownList ddlSubjectHeader;

		// Token: 0x04000FA3 RID: 4003
		protected DropDownList ddlEliteTeacher;

		// Token: 0x04000FA4 RID: 4004
		protected DropDownList ddlTGTeacher;

		// Token: 0x04000FA5 RID: 4005
		protected TextBox txtTeacherName;

		// Token: 0x04000FA6 RID: 4006
		protected Button btnSearch;

		// Token: 0x04000FA7 RID: 4007
		protected GridView gvData;

		// Token: 0x04000FA8 RID: 4008
		protected AspNetPager AspNetPager1;

		// Token: 0x04000FA9 RID: 4009
		protected HtmlInputCheckBox chkAll1;

		// Token: 0x04000FAA RID: 4010
		protected Button btnSH;

		// Token: 0x04000FAB RID: 4011
		protected Button btnSHAll;

		// Token: 0x04000FAC RID: 4012
		protected Button btnXiuGai;

		// Token: 0x04000FAD RID: 4013
		protected Button btnCancelSH;

		// Token: 0x04000FAE RID: 4014
		protected DropDownList Xg_TGTeacher;

		// Token: 0x04000FAF RID: 4015
		protected HiddenField hidSchoolId;

		// Token: 0x04000FB0 RID: 4016
		protected HiddenField hidChildSchool;

		// Token: 0x04000FB1 RID: 4017
		protected HiddenField hidValue;
	}
}
