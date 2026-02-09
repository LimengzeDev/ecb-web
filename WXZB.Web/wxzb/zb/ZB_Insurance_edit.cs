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

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200006A RID: 106
	public class ZB_Insurance_edit : AdminCommonJC
	{
		// Token: 0x06000271 RID: 625 RVA: 0x0002ED38 File Offset: 0x0002CF38
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.ColumnId = base.Request.QueryString["Id"];
				this.modelArea = this.bllBM.GetModel(Convert.ToInt32(this.ColumnId));
				if (this.modelArea != null)
				{
					this.ColumnPath = this.modelArea.ColumnPath;
				}
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["DateType"]))
			{
				this.DateType = base.Request.QueryString["DateType"];
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0002EE14 File Offset: 0x0002D014
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join ZB_BrandInfo b on a.ModelId=b.Id  left join ZB_TypeInfo c on a.TypeId = c.Id  ";
			string showField = "a.*,TypeName,BrandName";
			string orderField = " a.CreateTime desc,a.IsBfPass";
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0002EEA4 File Offset: 0x0002D0A4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.ColumnID=" + this.ColumnId);
			stringBuilder.Append("  and GuaranteePeriod >= GETDATE()");
			if (this.DateType == "year")
			{
				stringBuilder.Append("  and GuaranteePeriod <= DATEADD(YEAR,1,GetDate()) ");
			}
			else if (this.DateType == "month")
			{
				stringBuilder.Append("  and GuaranteePeriod <= DATEADD(MONTH,6,GetDate()) ");
			}
			if (this.ddlStatus.Text != "")
			{
				stringBuilder.Append(" and DeviceState = '" + this.ddlStatus.Text + "'");
			}
			if (!string.IsNullOrEmpty(this.hidBrandId.Value))
			{
				stringBuilder.Append(" and b.BrandPath like '%" + this.hidBrandId.Value + "%'");
			}
			if (!string.IsNullOrEmpty(this.HiddenFieldType.Value))
			{
				stringBuilder.Append(" and c.TypePath LIKE '%" + this.HiddenFieldType.Value + "%'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" and (a.DeviceName like '%{0}%' or a.DevicePrice like '%{0}%')", this.txtSearch.Text);
			}
			if (!string.IsNullOrEmpty(this.txtStartIndate.Text))
			{
				stringBuilder.AppendFormat(" and (a.EquipTime >=   CONVERT(varchar(100), '{0}', 20))", this.txtStartIndate.Text);
			}
			if (!string.IsNullOrEmpty(this.txtEndIndate.Text))
			{
				stringBuilder.AppendFormat(" and (a.EquipTime <= CONVERT(varchar(100), '{0}', 20 ))", this.txtEndIndate.Text);
			}
			if (!string.IsNullOrEmpty(this.ddlQRCode.SelectedValue.Trim()) && this.ddlQRCode.SelectedValue == "1")
			{
				stringBuilder.Append(" and a.QRCodeNo!=''");
			}
			else if (!string.IsNullOrEmpty(this.ddlQRCode.SelectedValue.Trim()) && this.ddlQRCode.SelectedValue == "0")
			{
				stringBuilder.Append(" and (a.QRCodeNo=''or a.QRCodeNo is null)");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0002F0F1 File Offset: 0x0002D2F1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0002F0FB File Offset: 0x0002D2FB
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0002F108 File Offset: 0x0002D308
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
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					YunEdu.BLL.Site_DictType site_DictType = new YunEdu.BLL.Site_DictType();
					DataTable dataTable = site_Dictionary.GetList("DictTypeId = 87 and DictValue ='" + this.modelDeviceInfo.DeviceState.ToString() + "'").Tables[0];
					Label label3 = (Label)e.Row.FindControl("lblState");
					object obj = dataTable.Rows[0]["DictText"];
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(obj.ToString()))
					{
						label3.Text = obj.ToString();
					}
					else
					{
						label3.Text = "状态异常";
					}
					Label label4 = (Label)e.Row.FindControl("lblPath");
					int value = this.modelDeviceInfo.ColumnId.Value;
					label4.Text = this.bllArea.GetModel(value).AreaName;
					Label label5 = (Label)e.Row.FindControl("lblSite");
					if (this.modelDeviceInfo.SiteId > 0)
					{
						int value2 = this.modelDeviceInfo.SiteId.Value;
						this.modelSiteInfo = this.bllSiteInfo.GetModel(value2);
						if (this.modelSiteInfo == null)
						{
							label5.Text = "";
						}
						else
						{
							string siteName = this.modelSiteInfo.SiteName;
							if (this.modelSiteInfo.ParentID.Value != 0)
							{
								string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
								label5.Text = siteName2 + " " + siteName;
							}
							else
							{
								label5.Text = siteName;
							}
						}
					}
					Label label6 = (Label)e.Row.FindControl("lblOwner");
					if (this.modelDeviceInfo != null)
					{
						this.model_UserInfos = this.bll_UserInfos.GetModelByUserId(this.modelDeviceInfo.Owner);
						if (this.model_UserInfos != null)
						{
							label6.Text = this.model_UserInfos.TName;
						}
					}
					Label label7 = (Label)e.Row.FindControl("lblAssignDate");
					if (this.modelDeviceInfo != null)
					{
						label7.Text = string.Format("{0:D}", this.modelDeviceInfo.AssignDate);
					}
				}
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0002F504 File Offset: 0x0002D704
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.hidPinpaiTxt.Value = this.citySel.Value;
			this.hidLeiXinTxt.Value = this.citySelType.Value;
			this.Bind();
			this.citySel.Value = this.hidPinpaiTxt.Value;
			this.citySelType.Value = this.hidLeiXinTxt.Value;
		}

		// Token: 0x04000587 RID: 1415
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000588 RID: 1416
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000589 RID: 1417
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400058A RID: 1418
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400058B RID: 1419
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400058C RID: 1420
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x0400058D RID: 1421
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x0400058E RID: 1422
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400058F RID: 1423
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000590 RID: 1424
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000591 RID: 1425
		private YunEdu.Model.UserInfos model_UserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000592 RID: 1426
		private YunEdu.BLL.UserInfos bll_UserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000593 RID: 1427
		public string ColumnId = string.Empty;

		// Token: 0x04000594 RID: 1428
		public string DateType = string.Empty;

		// Token: 0x04000595 RID: 1429
		public string ColumnPath = string.Empty;

		// Token: 0x04000596 RID: 1430
		protected HtmlForm form1;

		// Token: 0x04000597 RID: 1431
		protected HtmlGenericControl container;

		// Token: 0x04000598 RID: 1432
		protected Panel PnlAdminTop;

		// Token: 0x04000599 RID: 1433
		protected Label Label3;

		// Token: 0x0400059A RID: 1434
		protected DropDownList ddlPageSize;

		// Token: 0x0400059B RID: 1435
		protected Label Label6;

		// Token: 0x0400059C RID: 1436
		protected DropDownList ddlQRCode;

		// Token: 0x0400059D RID: 1437
		protected Label Label5;

		// Token: 0x0400059E RID: 1438
		protected HiddenField hidPinpaiTxt;

		// Token: 0x0400059F RID: 1439
		protected HtmlInputText citySel;

		// Token: 0x040005A0 RID: 1440
		protected Label LabelType;

		// Token: 0x040005A1 RID: 1441
		protected HiddenField hidLeiXinTxt;

		// Token: 0x040005A2 RID: 1442
		protected HtmlInputText citySelType;

		// Token: 0x040005A3 RID: 1443
		protected Label Label1;

		// Token: 0x040005A4 RID: 1444
		protected TextBox txtStartIndate;

		// Token: 0x040005A5 RID: 1445
		protected Label Label2;

		// Token: 0x040005A6 RID: 1446
		protected TextBox txtEndIndate;

		// Token: 0x040005A7 RID: 1447
		protected Label Label7;

		// Token: 0x040005A8 RID: 1448
		protected TextBox txtSearch;

		// Token: 0x040005A9 RID: 1449
		protected Label Label4;

		// Token: 0x040005AA RID: 1450
		protected DropDownList ddlStatus;

		// Token: 0x040005AB RID: 1451
		protected Button btnSearch;

		// Token: 0x040005AC RID: 1452
		protected GridView gvInfo;

		// Token: 0x040005AD RID: 1453
		protected AspNetPager AspNetPager1;

		// Token: 0x040005AE RID: 1454
		protected HiddenField hidBrandId;

		// Token: 0x040005AF RID: 1455
		protected HiddenField HiddenFieldType;

		// Token: 0x040005B0 RID: 1456
		protected HiddenField hidLevel;
	}
}
