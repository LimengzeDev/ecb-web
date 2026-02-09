using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000045 RID: 69
	public class WX_MyRepair_list : AdminCommonJC
	{
		// Token: 0x06000197 RID: 407 RVA: 0x0001C120 File Offset: 0x0001A320
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				bool flag = false;
				this.modelAreas = this.bllAreas.GetModel(base.modelAreaUser.ColumnID);
				if (this.modelAreas != null)
				{
					if ((this.modelAreas.ColumnDepth == 3 && base.RoleLevel.Contains(3.ToString())) || base.RoleLevel.Contains(4.ToString()))
					{
						flag = true;
					}
				}
				if (!base.RoleLevel.Contains(6.ToString()) && !flag)
				{
					throw new Exception("只有县级与校级教师和维修员有该页面权限");
				}
				this.Bind();
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0001C1F4 File Offset: 0x0001A3F4
		private void Bind()
		{
			string text = "ZB_MaintenanceInfo a LEFT JOIN ZB_DeviceInfo b ON a.DeviceId = b.Id";
			string where = this.GetWhere();
			string showField = "a.*";
			string orderField = "RepairTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0001C268 File Offset: 0x0001A468
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.RepairUser = '" + base.UserId.ToString() + "'");
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" AND (b.DeviceName like '%{0}%' or b.DeviceCode like '%{0}%' or a.RepairCode = '{0}')", this.txtSearch.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0001C2D4 File Offset: 0x0001A4D4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex].Value.ToString()))
				{
					string g = this.gvInfo.DataKeys[e.Row.RowIndex].Value.ToString();
					this.model_MaintentnanceInfo = this.bll_MaintentnanceInfo.GetModel(new Guid(g));
					Guid deviceId = this.model_MaintentnanceInfo.DeviceId;
					Label label = (Label)e.Row.FindControl("lblDeviceName");
					Label label2 = (Label)e.Row.FindControl("lblDeviceSite");
					Label label3 = (Label)e.Row.FindControl("lblRepairUserName");
					Label label4 = (Label)e.Row.FindControl("lblRepairState");
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
					label.Text = this.bll_deviceInfo.GetDeviceName(deviceId);
					label2.Text = this.bll_deviceInfo.GetSiteName(deviceId);
					label3.Text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this.model_MaintentnanceInfo.RepairUser.ToString()));
					if (this.model_MaintentnanceInfo.DeviceState != null)
					{
						int value = this.model_MaintentnanceInfo.DeviceState.Value;
						label4.Text = new CommonEnum().GetWXState_Description(value.ToString());
						if (value == 1)
						{
							label4.Text = "等待学校响应";
							hyperLink.Visible = true;
							linkButton.Visible = true;
						}
					}
				}
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0001C4F4 File Offset: 0x0001A6F4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001C4FE File Offset: 0x0001A6FE
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001C508 File Offset: 0x0001A708
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index]["MaintenanceId"].ToString();
				this.model_MaintentnanceInfo = this.bll_MaintentnanceInfo.GetModel(new Guid(g));
				this.model_deviceInfo = this.bll_deviceInfo.GetModel(this.model_MaintentnanceInfo.DeviceId);
				if (this.model_MaintentnanceInfo != null && (this.model_MaintentnanceInfo.DeviceState == 1 || this.model_MaintentnanceInfo.DeviceState == 6))
				{
					Guid deviceId = this.model_MaintentnanceInfo.DeviceId;
					WXZB.BLL.ZB_MaintainRecord zb_MaintainRecord = new WXZB.BLL.ZB_MaintainRecord();
					WXZB.Model.ZB_MaintainRecord zb_MaintainRecord2 = new WXZB.Model.ZB_MaintainRecord();
					zb_MaintainRecord2.Id = Guid.NewGuid();
					zb_MaintainRecord2.MaintainId = this.model_MaintentnanceInfo.MaintenanceId;
					zb_MaintainRecord2.DeviceState = new int?(0);
					zb_MaintainRecord2.Summary = "装备 :" + this.model_deviceInfo.DeviceName + "删除报修申请";
					zb_MaintainRecord2.ColumnId = this.model_MaintentnanceInfo.ColumnId;
					zb_MaintainRecord2.ColumnPath = this.model_MaintentnanceInfo.ColumnPath;
					zb_MaintainRecord2.UserId = new Guid(base.UserId);
					zb_MaintainRecord2.Time = new DateTime?(DateTime.Now);
					bool flag = this.bll_MaintentnanceInfo.Delete(new Guid(g));
					this.model_deviceInfo = this.bll_deviceInfo.GetModel(deviceId);
					if (this.model_deviceInfo != null)
					{
						this.model_deviceInfo.DeviceState = new int?(0);
						flag = this.bll_deviceInfo.Update(this.model_deviceInfo);
					}
					if (flag)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功！');</script>");
						this.Bind();
					}
				}
			}
		}

		// Token: 0x040003AD RID: 941
		private WXZB.BLL.ZB_MaintenanceInfo bll_MaintentnanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040003AE RID: 942
		private WXZB.Model.ZB_MaintenanceInfo model_MaintentnanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x040003AF RID: 943
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040003B0 RID: 944
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x040003B1 RID: 945
		private WXZB.BLL.ZB_DeviceInfo bll_deviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040003B2 RID: 946
		private WXZB.Model.ZB_DeviceInfo model_deviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040003B3 RID: 947
		protected HtmlForm form1;

		// Token: 0x040003B4 RID: 948
		protected Panel PnlAdminTop;

		// Token: 0x040003B5 RID: 949
		protected Label Label7;

		// Token: 0x040003B6 RID: 950
		protected TextBox txtSearch;

		// Token: 0x040003B7 RID: 951
		protected Button btnSearch;

		// Token: 0x040003B8 RID: 952
		protected GridView gvInfo;

		// Token: 0x040003B9 RID: 953
		protected AspNetPager AspNetPager1;
	}
}
