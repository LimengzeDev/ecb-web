using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.Admin.KYKT
{
	// Token: 0x02000072 RID: 114
	public class KYKT_Project_list : AdminCommonJC
	{
		// Token: 0x06000297 RID: 663 RVA: 0x00034A8C File Offset: 0x00032C8C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!base.RoleLevel.Contains(4.ToString()))
				{
					this.hidIsAdmin.Value = "false";
					this.div_btn.Visible = false;
				}
				else
				{
					this.hidIsAdmin.Value = "true";
				}
				this.Bind();
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00034AEC File Offset: 0x00032CEC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "OA_KYXM_Project a  ";
			string showField = "a.*";
			string orderField = " a.CreateTime desc";
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00034B76 File Offset: 0x00032D76
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00034B7E File Offset: 0x00032D7E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00034B86 File Offset: 0x00032D86
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00034B90 File Offset: 0x00032D90
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && !string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
			{
				Guid guid = new Guid(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString());
				this.model_Project = this.bll_Project.GetModel(guid);
				Label label = (Label)e.Row.FindControl("lblName");
				label.Text = ((this.model_Project.ProjectName.Length > 8) ? (this.model_Project.ProjectName.Substring(0, 8) + "...") : this.model_Project.ProjectName);
				Label label2 = (Label)e.Row.FindControl("lblScience");
				label2.Text = ((new YunEdu.BLL.aspnet_Users().GetCName(this.model_Project.ScienceMaster) != null) ? new YunEdu.BLL.aspnet_Users().GetCName(this.model_Project.ScienceMaster) : "暂无");
				Label label3 = (Label)e.Row.FindControl("lblMaster");
				label3.Text = ((new YunEdu.BLL.aspnet_Users().GetCName(this.model_Project.MasterUser) != null) ? new YunEdu.BLL.aspnet_Users().GetCName(this.model_Project.MasterUser) : "暂无");
				Label label4 = (Label)e.Row.FindControl("lblMember");
				string memberName = this.GetMemberName(guid);
				label4.ToolTip = memberName;
				label4.Text = ((memberName.Length > 20) ? (memberName.Substring(0, 15) + "...") : memberName);
				Label label5 = (Label)e.Row.FindControl("lblStartTime");
				Label label6 = (Label)e.Row.FindControl("lblEndTime");
				label5.Text = Convert.ToDateTime(this.bll_Project.GetModel(guid).StartTime.ToString()).ToLongDateString();
				label6.Text = Convert.ToDateTime(this.bll_Project.GetModel(guid).EndTime.ToString()).AddDays(-1.0).ToLongDateString();
				Label label7 = (Label)e.Row.FindControl("lblState");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnChangeState");
				linkButton.Visible = false;
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnChangeFin");
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				if (this.model_Project.ProjectState == 0)
				{
					label7.Text = "未开始";
					label7.Attributes.Add("color", "gray");
				}
				else if (this.model_Project.ProjectState == 3)
				{
					label7.Text = "超期";
					label7.Attributes.Add("color", "red");
					linkButton.Text = "延期";
					linkButton.Visible = true;
				}
				else if (this.model_Project.ProjectState == 4)
				{
					label7.Text = "结项";
					label7.Attributes.Add("color", "green");
					linkButton2.Visible = false;
				}
				else if (this.model_Project.ProjectState == 1)
				{
					label7.Text = "进行中";
				}
				else if (this.model_Project.ProjectState == 2)
				{
					label7.Text = "延期";
					linkButton.Text = "超期";
					linkButton.Visible = true;
				}
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hypEdit");
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("btnDelete");
				if (!base.RoleLevel.Contains(4.ToString()))
				{
					hyperLink.Visible = false;
					linkButton3.Visible = false;
				}
				LinkButton linkButton4 = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton4.CommandArgument = e.Row.RowIndex.ToString();
				if (!this.CheckLevel(guid))
				{
					linkButton.Visible = false;
					linkButton4.Visible = false;
					hyperLink.Visible = false;
					linkButton2.Visible = false;
				}
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000350B0 File Offset: 0x000332B0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_Project.DeleteAllTable(new Guid(g)))
				{
					this.Bind();
				}
			}
			if (e.CommandName == "btnChangeState")
			{
				int index2 = Convert.ToInt32(e.CommandArgument);
				string g2 = this.gvInfo.DataKeys[index2][0].ToString();
				this.model_Project = this.bll_Project.GetModel(new Guid(g2));
				if (this.model_Project.ProjectState == 3)
				{
					this.model_Project.ProjectState = new int?(2);
					if (this.bll_Project.Update(this.model_Project))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('课题延期成功!'); ColseWindow();</script>");
					}
				}
				else if (this.model_Project.ProjectState == 2)
				{
					this.model_Project.ProjectState = new int?(3);
					if (this.bll_Project.Update(this.model_Project))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('课题恢复超期!'); ColseWindow();</script>");
					}
				}
			}
			if (e.CommandName == "btnChangeFin")
			{
				int index3 = Convert.ToInt32(e.CommandArgument);
				string g3 = this.gvInfo.DataKeys[index3][0].ToString();
				this.model_Project = this.bll_Project.GetModel(new Guid(g3));
				this.model_Project.ProjectState = new int?(4);
				if (this.bll_Project.Update(this.model_Project))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('课题已完成!'); ColseWindow();</script>");
				}
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000352C4 File Offset: 0x000334C4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			stringBuilder.Append(" AND (( id IN (SELECT id FROM dbo.OA_KYXM_Project WHERE MasterUser = '" + base.UserId.ToString() + "') ");
			stringBuilder.Append(" or id IN (SELECT id FROM dbo.OA_KYXM_Project WHERE ScienceMaster = '" + base.UserId.ToString() + "') ");
			stringBuilder.Append("             or id IN   (SELECT ProjectID FROM dbo.OA_KYXM_Member WHERE userid ='" + base.UserId.ToString() + "') )  or");
			stringBuilder.Append(" creator='" + base.UserId.ToString() + "')");
			if (!string.IsNullOrEmpty(this.ddlState.SelectedValue))
			{
				stringBuilder.Append("AND  ProjectState = '" + this.ddlState.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.Append(" AND a.ProjectName LIKE '%" + this.txtSearch.Text + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000353D4 File Offset: 0x000335D4
		private string GetMemberName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bll_member.GetList("ProjectID = '" + id + "'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid guid = default(Guid);
					string text = dataRow["UserID"].ToString();
					if (Guid.TryParse(text, out guid))
					{
						stringBuilder.Append(new YunEdu.BLL.aspnet_Users().GetCName(new Guid(text)) + "，");
					}
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				return stringBuilder.ToString();
			}
			return "暂无";
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000354D4 File Offset: 0x000336D4
		private bool CheckLevel(Guid str_id)
		{
			bool result = false;
			int count = this.bll_Project.GetList(string.Concat(new string[]
			{
				"Id = '",
				str_id.ToString(),
				"' AND ( ScienceMaster = '",
				base.UserId,
				"' or MasterUser = '",
				base.UserId,
				"' OR Creator = '",
				base.UserId,
				"')"
			})).Tables[0].Rows.Count;
			if (count > 0)
			{
				result = true;
			}
			else if (this.CheckAdmin(str_id))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0003557C File Offset: 0x0003377C
		private bool CheckAdmin(Guid str_id)
		{
			bool result = false;
			this.model_Project = this.bll_Project.GetModel(str_id);
			string[] array = this.model_Project.ColumnPath.Split("|".ToCharArray());
			if (array.Length == 4 && base.RoleLevel.Contains(4.ToString()) && !base.RoleLevel.Contains(3.ToString()))
			{
				result = true;
			}
			if (array.Length == 3 && base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(2.ToString()))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x040005BD RID: 1469
		private OA.BLL.OA_KYXM_Project bll_Project = new OA.BLL.OA_KYXM_Project();

		// Token: 0x040005BE RID: 1470
		private OA.Model.OA_KYXM_Project model_Project = new OA.Model.OA_KYXM_Project();

		// Token: 0x040005BF RID: 1471
		private OA.BLL.OA_KYXM_Member bll_member = new OA.BLL.OA_KYXM_Member();

		// Token: 0x040005C0 RID: 1472
		protected HtmlForm form1;

		// Token: 0x040005C1 RID: 1473
		protected HtmlGenericControl container;

		// Token: 0x040005C2 RID: 1474
		protected Panel PnlAdminTop;

		// Token: 0x040005C3 RID: 1475
		protected Label Label3;

		// Token: 0x040005C4 RID: 1476
		protected DropDownList ddlPageSize;

		// Token: 0x040005C5 RID: 1477
		protected Label Label1;

		// Token: 0x040005C6 RID: 1478
		protected DropDownList ddlState;

		// Token: 0x040005C7 RID: 1479
		protected TextBox txtSearch;

		// Token: 0x040005C8 RID: 1480
		protected Button btnSearch;

		// Token: 0x040005C9 RID: 1481
		protected GridView gvInfo;

		// Token: 0x040005CA RID: 1482
		protected AspNetPager AspNetPager1;

		// Token: 0x040005CB RID: 1483
		protected HtmlGenericControl div_btn;

		// Token: 0x040005CC RID: 1484
		protected HiddenField hidIsAdmin;
	}
}
