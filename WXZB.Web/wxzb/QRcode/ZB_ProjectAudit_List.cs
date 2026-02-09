using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000019 RID: 25
	public class ZB_ProjectAudit_List : AdminCommonJC
	{
		// Token: 0x0600006F RID: 111 RVA: 0x000089C4 File Offset: 0x00006BC4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(3.ToString()))
			{
				throw new Exception("只有县区级以上角色拥有权限！");
			}
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindPage();
				this.Bind();
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00008A1C File Offset: 0x00006C1C
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ZB_Project");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("*");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, " ApplyTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00008AD0 File Offset: 0x00006CD0
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1");
			stringBuilder.AppendFormat(" AND ColumnId  = '{0}'", base.modelAreaUser.ColumnID.ToString());
			stringBuilder.AppendFormat(" and IsSubmit=1", new object[0]);
			if (this.txtSelect.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and ( ProjectNo Like '%{0}%' or ProjectName LIKE '%{0}%' )", DataSecurity.FilteSQLStrAll(this.txtSelect.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008B70 File Offset: 0x00006D70
		protected void BindPage()
		{
			this.ddlPageSize.Items.Add(new ListItem("10", "10"));
			this.ddlPageSize.Items.Add(new ListItem("25", "25"));
			this.ddlPageSize.Items.Add(new ListItem("50", "50"));
			this.ddlPageSize.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00008C00 File Offset: 0x00006E00
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Project = this.bll_Project.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Project != null)
				{
					Label label = e.Row.FindControl("lblApplyCompanyId") as Label;
					this.model_Membership = this.bll_Membership.GetModelByCache(this.model_Project.ApplyCompanyId);
					if (this.model_Membership != null)
					{
						label.Text = this.model_Membership.CName;
					}
					Label label2 = e.Row.FindControl("lblApplyTime") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.ApplyTime.ToString()))
					{
						label2.Text = string.Format("{0:yyyy-MM-dd}", this.model_Project.ApplyTime);
					}
					Label label3 = e.Row.FindControl("lblBidDate") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.BidDate.ToString()))
					{
						label3.Text = string.Format("{0:yyyy-MM-dd}", this.model_Project.BidDate);
					}
					Label label4 = e.Row.FindControl("lblDeliveryMethod") as Label;
					string text = this.model_Project.DeliveryMethod;
					if (text != null)
					{
						if (!(text == "0"))
						{
							if (text == "1")
							{
								label4.Text = "县级";
							}
						}
						else
						{
							label4.Text = "学校";
						}
					}
					Label label5 = e.Row.FindControl("lblFundingSourceId") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.FundingSourceId))
					{
						this.model_Funding_Souces = this.bll_Funding_Souces.GetModelByDictValue(Convert.ToInt32(this.model_Project.FundingSourceId), base.modelAreaUser.ColumnID);
						if (this.model_Funding_Souces != null)
						{
							label5.Text = this.model_Funding_Souces.DictText;
						}
					}
					Label label6 = e.Row.FindControl("lblPledgePeriodBegin") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.PledgePeriodBegin.ToString()))
					{
						label6.Text = string.Format("{0:yyyy-MM-dd}", this.model_Project.PledgePeriodBegin);
					}
					Label label7 = e.Row.FindControl("lblPledgePeriodEnd") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.PledgePeriodEnd.ToString()))
					{
						label7.Text = string.Format("{0:yyyy-MM-dd}", this.model_Project.PledgePeriodEnd);
					}
					Label label8 = e.Row.FindControl("lblDownPaymentDay") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.DownPaymentDay.ToString()))
					{
						label8.Text = string.Format("{0:yyyy-MM-dd}", this.model_Project.DownPaymentDay);
					}
					Label label9 = e.Row.FindControl("lblCheckStatus") as Label;
					text = this.model_Project.CheckStatus;
					if (text != null)
					{
						if (!(text == "0"))
						{
							if (!(text == "1"))
							{
								if (text == "2")
								{
									label9.Text = "不通过";
									label9.Style.Add("color", "red");
								}
							}
							else
							{
								label9.Text = "通过";
								label9.Style.Add("color", "green");
							}
						}
						else
						{
							label9.Text = "待审核";
							label9.Style.Add("color", "gray");
						}
					}
					Label label10 = e.Row.FindControl("lblCheckUserId") as Label;
					this.model_Membership = this.bll_Membership.GetModelByCache(this.model_Project.CheckUserId);
					if (this.model_Membership != null)
					{
						label10.Text = this.model_Membership.CName;
					}
					Label label11 = e.Row.FindControl("lblCheckTime") as Label;
					if (!string.IsNullOrEmpty(this.model_Project.CheckTime.ToString()))
					{
						label11.Text = string.Format("{0:yyyy-MM-dd}", this.model_Project.CheckTime);
					}
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000910C File Offset: 0x0000730C
		protected void btnAct_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num++;
						Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.model_Project = this.bll_Project.GetModel(id);
						if (this.model_Project != null)
						{
							this.model_Project.CheckStatus = "1";
							this.model_Project.CheckTime = new DateTime?(DateTime.Now);
							this.model_Project.CheckUserId = new Guid(base.UserId);
							this.model_Project.CheckComment = (string.IsNullOrEmpty(this.TextBoxAct.Text) ? "" : this.TextBoxAct.Text);
							string wlstatus = string.Empty;
							if (this.model_Project.DeliveryMethod == 1.ToString())
							{
								wlstatus = 1.ToString();
							}
							else if (this.model_Project.DeliveryMethod == 0.ToString())
							{
								wlstatus = 2.ToString();
							}
							else
							{
								wlstatus = 1.ToString();
							}
							this.bll_Project.CheckProject(this.model_Project, wlstatus);
						}
					}
				}
			}
			if (num == 0)
			{
				foreach (object obj2 in this.gvInfo.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj2;
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_Project = this.bll_Project.GetModel(id);
					if (this.model_Project != null)
					{
						this.model_Project.CheckStatus = "1";
						this.model_Project.CheckTime = new DateTime?(DateTime.Now);
						this.model_Project.CheckUserId = new Guid(base.UserId);
						this.model_Project.CheckComment = (string.IsNullOrEmpty(this.TextBoxAct.Text) ? "" : this.TextBoxAct.Text);
						string wlstatus = string.Empty;
						if (this.model_Project.DeliveryMethod == 1.ToString())
						{
							wlstatus = 1.ToString();
						}
						else if (this.model_Project.DeliveryMethod == 0.ToString())
						{
							wlstatus = 2.ToString();
						}
						else
						{
							wlstatus = 1.ToString();
						}
						this.bll_Project.CheckProject(this.model_Project, wlstatus);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000094EC File Offset: 0x000076EC
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num++;
						Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.model_Project = this.bll_Project.GetModel(id);
						if (this.model_Project != null)
						{
							this.model_Project.CheckStatus = "2";
							this.model_Project.CheckTime = new DateTime?(DateTime.Now);
							this.model_Project.CheckUserId = new Guid(base.UserId);
							this.model_Project.CheckComment = this.TextBoxBack.Text;
							if (this.bll_Project.Update(this.model_Project))
							{
							}
						}
					}
				}
			}
			if (num == 0)
			{
				foreach (object obj2 in this.gvInfo.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj2;
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_Project = this.bll_Project.GetModel(id);
					if (this.model_Project != null)
					{
						this.model_Project.CheckStatus = "2";
						this.model_Project.CheckTime = new DateTime?(DateTime.Now);
						this.model_Project.CheckUserId = new Guid(base.UserId);
						this.model_Project.CheckComment = this.TextBoxBack.Text;
						if (this.bll_Project.Update(this.model_Project))
						{
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000097AC File Offset: 0x000079AC
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000097B6 File Offset: 0x000079B6
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000097C0 File Offset: 0x000079C0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040000EC RID: 236
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x040000ED RID: 237
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x040000EE RID: 238
		private YunEdu.BLL.UserInfos bll_UserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000EF RID: 239
		private YunEdu.Model.UserInfos model_Userinfos = new YunEdu.Model.UserInfos();

		// Token: 0x040000F0 RID: 240
		private WXZB.BLL.ZB_Funding_Sources bll_Funding_Souces = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x040000F1 RID: 241
		private WXZB.Model.ZB_Funding_Sources model_Funding_Souces = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x040000F2 RID: 242
		private YunEdu.Model.aspnet_Membership model_Membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040000F3 RID: 243
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040000F4 RID: 244
		protected HtmlForm form1;

		// Token: 0x040000F5 RID: 245
		protected Panel pnlSelect;

		// Token: 0x040000F6 RID: 246
		protected Label lblPageSize;

		// Token: 0x040000F7 RID: 247
		protected DropDownList ddlPageSize;

		// Token: 0x040000F8 RID: 248
		protected TextBox txtSelect;

		// Token: 0x040000F9 RID: 249
		protected Button btnSelect;

		// Token: 0x040000FA RID: 250
		protected GridView gvInfo;

		// Token: 0x040000FB RID: 251
		protected AspNetPager AspNetPager1;

		// Token: 0x040000FC RID: 252
		protected TextBox TextBoxAct;

		// Token: 0x040000FD RID: 253
		protected Button btnAct;

		// Token: 0x040000FE RID: 254
		protected TextBox TextBoxBack;

		// Token: 0x040000FF RID: 255
		protected Button Button1;
	}
}
