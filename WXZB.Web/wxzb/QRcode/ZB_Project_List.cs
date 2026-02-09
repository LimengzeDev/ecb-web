using System;
using System.Data;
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
	// Token: 0x0200001F RID: 31
	public class ZB_Project_List : AdminCommonJC
	{
		// Token: 0x060000AB RID: 171 RVA: 0x0000E5D4 File Offset: 0x0000C7D4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindPage();
				this.Bind();
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000E604 File Offset: 0x0000C804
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

		// Token: 0x060000AD RID: 173 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 and  ApplyCompanyId='" + base.UserId + "'");
			if (this.txtSelect.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',ProjectNo)>0 or  charindex('{0}',ProjectName)>0)", DataSecurity.FilteSQLStrAll(this.txtSelect.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000E738 File Offset: 0x0000C938
		protected void BindPage()
		{
			this.ddlPageSize.Items.Add(new ListItem("10", "10"));
			this.ddlPageSize.Items.Add(new ListItem("25", "25"));
			this.ddlPageSize.Items.Add(new ListItem("50", "50"));
			this.ddlPageSize.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000E7C6 File Offset: 0x0000C9C6
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000E7D0 File Offset: 0x0000C9D0
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000E7DC File Offset: 0x0000C9DC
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
					HyperLink hyperLink = e.Row.FindControl("btnEdit") as HyperLink;
					HyperLink hyperLink2 = e.Row.FindControl("btnList") as HyperLink;
					HyperLink hyperLink3 = e.Row.FindControl("btnCheck") as HyperLink;
					text = this.model_Project.CheckStatus;
					if (text != null)
					{
						if (!(text == "0"))
						{
							if (!(text == "1"))
							{
								if (text == "2")
								{
									label9.Text = "审核不通过";
									hyperLink3.Visible = true;
									label9.Style.Add("color", "#c00");
								}
							}
							else
							{
								label9.Text = "审核通过";
								hyperLink3.Visible = true;
								hyperLink.Visible = (hyperLink2.Visible = false);
								label9.Style.Add("color", "#096");
							}
						}
						else if (this.model_Project.IsSubmit)
						{
							label9.Text = "待审核";
							label9.Style.Add("color", "#f93");
						}
						else
						{
							label9.Text = "未提交";
							label9.Style.Add("color", "#ccc");
						}
					}
					Label label10 = e.Row.FindControl("lblCheckUserId") as Label;
					this.model_Membership = this.bll_Membership.GetModel(this.model_Project.CheckUserId);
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

		// Token: 0x060000B2 RID: 178 RVA: 0x0000ED96 File Offset: 0x0000CF96
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000EDA0 File Offset: 0x0000CFA0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.model_Project = this.bll_Project.GetModel(id);
						if (this.model_Project.CheckStatus == 0.ToString())
						{
							this.bll_Project.Delete(id);
						}
						else
						{
							Label label = this.lbl_msg;
							label.Text = label.Text + "项目：" + this.model_Project.ProjectName + "审核未通过 或 已通过<br/>";
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000EEEC File Offset: 0x0000D0EC
		protected void btnSub_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.model_Project = this.bll_Project.GetModel(id);
						if (!this.model_Project.IsSubmit)
						{
							this.model_Project.IsSubmit = true;
							if (this.bll_Project.Update(this.model_Project))
							{
								Label label = this.lbl_msg;
								label.Text = label.Text + "项目：" + this.model_Project.ProjectName + " 提交审核成功！<br/>";
							}
						}
						else
						{
							Label label2 = this.lbl_msg;
							label2.Text = label2.Text + "项目：" + this.model_Project.ProjectName + " 已提交审核！<br/>";
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x04000190 RID: 400
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x04000191 RID: 401
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x04000192 RID: 402
		private YunEdu.BLL.UserInfos bll_UserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000193 RID: 403
		private YunEdu.Model.UserInfos model_Userinfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000194 RID: 404
		private WXZB.BLL.ZB_Funding_Sources bll_Funding_Souces = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x04000195 RID: 405
		private WXZB.Model.ZB_Funding_Sources model_Funding_Souces = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x04000196 RID: 406
		private YunEdu.Model.aspnet_Membership model_Membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000197 RID: 407
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000198 RID: 408
		protected HtmlForm form1;

		// Token: 0x04000199 RID: 409
		protected Panel pnlSelect;

		// Token: 0x0400019A RID: 410
		protected Label lblPageSize;

		// Token: 0x0400019B RID: 411
		protected DropDownList ddlPageSize;

		// Token: 0x0400019C RID: 412
		protected TextBox txtSelect;

		// Token: 0x0400019D RID: 413
		protected Button btnSelect;

		// Token: 0x0400019E RID: 414
		protected Button btnDel;

		// Token: 0x0400019F RID: 415
		protected Button btnSub;

		// Token: 0x040001A0 RID: 416
		protected GridView gvInfo;

		// Token: 0x040001A1 RID: 417
		protected AspNetPager AspNetPager1;

		// Token: 0x040001A2 RID: 418
		protected Label lbl_msg;
	}
}
