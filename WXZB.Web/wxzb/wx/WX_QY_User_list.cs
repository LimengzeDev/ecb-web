using System;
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

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200004A RID: 74
	public class WX_QY_User_list : AdminCommonJC
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x0001DE00 File Offset: 0x0001C000
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleList.Contains("QyAdmin"))
			{
				base.CheckIsHistory(false);
				this.modelCompany = this.bllCompany.GetModelByUserId(new Guid(base.UserId));
				if (this.modelCompany != null)
				{
					this.CompanyId = this.modelCompany.Id;
				}
				if (!base.IsPostBack)
				{
					this.Bind();
				}
				return;
			}
			throw new Exception("当前用户非企业管理员");
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0001DE8C File Offset: 0x0001C08C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvInfo.Columns[0].Visible = this.btnUserDel.Visible;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0001DEBC File Offset: 0x0001C0BC
		private void Bind()
		{
			this.AspNetPager1.RecordCount = new WXZB.BLL.ZB_QY_User().GetRecordCount(this.GetWhere().ToString());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_QY_User ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere().ToString(), "CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0001DF3C File Offset: 0x0001C13C
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("CompanyId='" + this.CompanyId + "' ");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				string selectedValue = this.ddlType.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (!(selectedValue == "3"))
							{
								if (selectedValue == "4")
								{
									stringBuilder.AppendFormat(" AND CHARINDEX('{0}',Email)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
								}
							}
							else
							{
								stringBuilder.AppendFormat(" AND CHARINDEX('{0}',Phone)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" AND CHARINDEX('{0}',QQ)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" AND CHARINDEX('{0}',CName)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001E064 File Offset: 0x0001C264
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0001E06E File Offset: 0x0001C26E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0001E078 File Offset: 0x0001C278
		protected void btnUserDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					new WXZB.BLL.ZB_QY_User().Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					new aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][1].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x040003EF RID: 1007
		private WXZB.BLL.ZB_Companiess bllCompany = new WXZB.BLL.ZB_Companiess();

		// Token: 0x040003F0 RID: 1008
		private WXZB.Model.ZB_Companiess modelCompany = new WXZB.Model.ZB_Companiess();

		// Token: 0x040003F1 RID: 1009
		private Guid CompanyId = Guid.Empty;

		// Token: 0x040003F2 RID: 1010
		protected HtmlForm form1;

		// Token: 0x040003F3 RID: 1011
		protected Panel pnlSelect;

		// Token: 0x040003F4 RID: 1012
		protected DropDownList ddlType;

		// Token: 0x040003F5 RID: 1013
		protected TextBox txtKeywords;

		// Token: 0x040003F6 RID: 1014
		protected Button btnSearch;

		// Token: 0x040003F7 RID: 1015
		protected Button btnUserDel;

		// Token: 0x040003F8 RID: 1016
		protected GridView gvInfo;

		// Token: 0x040003F9 RID: 1017
		protected AspNetPager AspNetPager1;
	}
}
