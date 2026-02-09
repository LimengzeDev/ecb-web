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
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000032 RID: 50
	public class WX_BaoFeiReviewed : AdminCommonJC
	{
		// Token: 0x0600011D RID: 285 RVA: 0x000143C8 File Offset: 0x000125C8
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (!base.RoleLevel.Contains(3.ToString()))
				{
					throw new Exception("只有县区级角色拥有审核权限");
				}
				this.Bind();
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0001441C File Offset: 0x0001261C
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join ZB_BrandInfo b on a.ModelId=b.Id  left join ZB_TypeInfo c on a.TypeId = c.Id  ";
			string showField = "a.*,TypeName,BrandName";
			string orderField = "a.IsBfPass, a.CreateTime desc";
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPage.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000144AC File Offset: 0x000126AC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				" a.ColumnPath Like '",
				base.modelAreaUser.ColumnPath,
				"%' and a.DeviceState = '",
				5.ToString(),
				"'"
			}));
			if (Convert.ToInt32(this.ddlState.SelectedValue) == 2)
			{
				stringBuilder.Append(" and a.IsBfPass IS NULL");
			}
			if (Convert.ToInt32(this.ddlState.SelectedValue) == 1)
			{
				stringBuilder.Append(" and a.IsBfPass = 'false'");
			}
			if (!string.IsNullOrEmpty(this.txtName.Text))
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and (a.DeviceName like '%",
					this.txtName.Text,
					"%' or b.BrandName like '%",
					this.txtName.Text,
					"%')"
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000145C8 File Offset: 0x000127C8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
				{
					Guid id = new Guid(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString());
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
					Label label = (Label)e.Row.FindControl("lblStartTime");
					Label label2 = (Label)e.Row.FindControl("lblEndTime");
					label.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).EquipTime.ToString()).ToLongDateString();
					label2.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).GuaranteePeriod.ToString()).ToLongDateString();
					Label label3 = (Label)e.Row.FindControl("lblPath");
					int value = this.modelDeviceInfo.ColumnId.Value;
					label3.Text = this.bllArea.GetModel(value).AreaName;
					Label label4 = (Label)e.Row.FindControl("lblSite");
					int id2 = 0;
					if (!string.IsNullOrEmpty(this.modelDeviceInfo.SiteId.ToString()))
					{
						id2 = this.modelDeviceInfo.SiteId.Value;
					}
					this.modelSiteInfo = this.bllSiteInfo.GetModel(id2);
					if (this.modelSiteInfo == null)
					{
						label4.Text = "";
					}
					else
					{
						string siteName = this.modelSiteInfo.SiteName;
						if (this.modelSiteInfo.ParentID.Value != 0)
						{
							string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
							label4.Text = siteName2 + " " + siteName;
						}
						else
						{
							label4.Text = siteName;
						}
					}
					Label label5 = (Label)e.Row.FindControl("lblState");
					if (this.modelDeviceInfo.IsBfPass == null)
					{
						label5.Text = "待审核";
						label5.Attributes.Add("style", "color:blue");
					}
					if (this.modelDeviceInfo.IsBfPass == false)
					{
						label5.Text = "未通过";
						label5.Attributes.Add("style", "color:red");
					}
					if (this.modelDeviceInfo.IsBfPass == true)
					{
						label5.Text = "通过";
						label5.Attributes.Add("style", "color:green");
					}
				}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0001493F File Offset: 0x00012B3F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00014949 File Offset: 0x00012B49
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000279 RID: 633
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400027A RID: 634
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400027B RID: 635
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400027C RID: 636
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400027D RID: 637
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400027E RID: 638
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x0400027F RID: 639
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000280 RID: 640
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04000281 RID: 641
		protected HtmlForm form1;

		// Token: 0x04000282 RID: 642
		protected Panel pnlSelect;

		// Token: 0x04000283 RID: 643
		protected DropDownList ddlPage;

		// Token: 0x04000284 RID: 644
		protected DropDownList ddlState;

		// Token: 0x04000285 RID: 645
		protected TextBox txtName;

		// Token: 0x04000286 RID: 646
		protected Button btnSearch;

		// Token: 0x04000287 RID: 647
		protected GridView gvInfo;

		// Token: 0x04000288 RID: 648
		protected AspNetPager AspNetPager1;
	}
}
