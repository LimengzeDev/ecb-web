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
	// Token: 0x0200004B RID: 75
	public class WX_RepairRespond : AdminCommonJC
	{
		// Token: 0x060001BB RID: 443 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				bool flag = false;
				this.modelAreas = this.bllAreas.GetModel(base.modelAreaUser.ColumnID);
				if (this.modelAreas != null)
				{
					if (this.modelAreas.ColumnDepth == 3 && base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(4.ToString()))
					{
						flag = true;
					}
				}
				if (!base.RoleLevel.Contains(6.ToString()) && !flag && !base.RoleList.Contains("QyUser"))
				{
					throw new Exception("只有县级与校级维修员有该页面权限");
				}
				this.Bind();
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0001E294 File Offset: 0x0001C494
		private void Bind()
		{
			string text = "ZB_MaintenanceInfo a LEFT JOIN ZB_DeviceInfo b ON a.DeviceId = b.Id LEFT JOIN dbo.ZB_TypeInfo c ON b.TypeId =c.Id  ";
			string where = this.GetWhere();
			string showField = "a.*";
			string orderField = "RepairTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001E308 File Offset: 0x0001C508
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 ");
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" AND (b.DeviceName like '%{0}%' or b.DeviceCode = '{0}' or a.RepairCode = '{0}')", this.txtSearch.Text);
			}
			if (base.RoleList.Contains("QyUser"))
			{
				stringBuilder.Append(" AND a.MaintenanceType=1 AND a.DeviceState='" + 6 + "'");
				stringBuilder.Append(" AND MaintenanceId in (select MaintainId from ZB_Company_MaintainInfo where CompaniessId in(select companyid from ZB_QY_User where UserId='" + base.UserId + "'))");
			}
			else
			{
				stringBuilder.Append(" AND a.ColumnId = '" + base.modelAreaUser.ColumnID.ToString() + "' ");
				stringBuilder.Append(string.Concat(new object[]
				{
					" AND a.DeviceState in ('",
					1,
					"','",
					11,
					"') AND c.ParentID IN(SELECT TypeId FROM dbo.ZB_DivisionDetail WHERE GroupId IN (SELECT GroupId FROM dbo.ZB_DivisionUser WHERE UserId ='",
					base.UserId.ToString(),
					"' ))"
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0001E438 File Offset: 0x0001C638
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex].Value.ToString()))
				{
					string text = this.gvInfo.DataKeys[e.Row.RowIndex].Value.ToString();
					this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(new Guid(text));
					Guid deviceId = this.modelMaintenanceInfo.DeviceId;
					Label label = (Label)e.Row.FindControl("lblBack");
					Label label2 = (Label)e.Row.FindControl("lblDeviceName");
					Label label3 = (Label)e.Row.FindControl("lblDeviceSite");
					Label label4 = (Label)e.Row.FindControl("lblRepairUserName");
					Label label5 = (Label)e.Row.FindControl("lblDetail");
					label2.Text = this.bllDeviceInfo.GetDeviceName(deviceId);
					label3.Text = this.bllDeviceInfo.GetSiteName(deviceId);
					label4.Text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this.modelMaintenanceInfo.RepairUser.ToString()));
					label5.Attributes.Add("onclick", "btnRepairDetail('" + text + "')");
					label.Attributes.Add("onclick", "btnBackTo('" + text + "')");
					HtmlInputButton htmlInputButton = (HtmlInputButton)e.Row.FindControl("btnReason");
					if (this.modelMaintenanceInfo.DeviceState == 11)
					{
						htmlInputButton.Visible = true;
					}
					else
					{
						htmlInputButton.Visible = false;
					}
					if (this.modelMaintenanceInfo.MaintenanceType == 1 && this.modelMaintenanceInfo.DeviceState == 6)
					{
						label.Visible = true;
					}
					else
					{
						label.Visible = false;
					}
				}
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0001E6B0 File Offset: 0x0001C8B0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnResponse")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				Guid maintenanceId = new Guid(this.gvInfo.DataKeys[index][0].ToString());
				this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(maintenanceId);
				this.modelMaintenanceInfo.IsResponse = true;
				this.modelMaintenanceInfo.ResponseTime = new DateTime?(DateTime.Now);
				this.modelMaintenanceInfo.MaintenanceUser = new Guid(base.UserId);
				if (new YunEdu.BLL.aspnet_Membership().GetRecordCount("UserId='" + base.UserId + "'") > 0)
				{
					this.modelMaintenanceInfo.DeviceState = new int?(10);
				}
				else
				{
					this.modelMaintenanceInfo.DeviceState = new int?(2);
				}
				this.modelDeviceInfo = this.bllDeviceInfo.GetModel(this.modelMaintenanceInfo.DeviceId);
				if (this.modelDeviceInfo != null)
				{
					this.modelDeviceInfo.DeviceState = new int?(2);
					this.bllDeviceInfo.Update(this.modelDeviceInfo);
				}
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = this.modelMaintenanceInfo.DeviceId;
				this.modelMaintainRecord.DeviceState = this.modelMaintenanceInfo.DeviceState;
				this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelMaintainRecord.UserId = new Guid(base.UserId);
				this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
				this.modelMaintainRecord.Summary = "响应维修";
				if (this.bllMaintenanceInfo.Update(this.modelMaintenanceInfo) && this.bllMaintainRecord.Add(this.modelMaintainRecord))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('响应成功!'); </script>");
					this.Bind();
				}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001E8F9 File Offset: 0x0001CAF9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001E903 File Offset: 0x0001CB03
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0001E910 File Offset: 0x0001CB10
		protected void btnBack_Click(object sender, EventArgs e)
		{
			if (this.txtReason.Text == "")
			{
				MessageBox.ResponseScript(this, "layer.msg('请输入退回原因')");
			}
			else
			{
				Guid maintenanceId;
				if (Guid.TryParse(this.hidBackId.Value, out maintenanceId))
				{
					this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(maintenanceId);
					if (this.modelMaintenanceInfo != null)
					{
						if (this.modelMaintenanceInfo.MaintenanceType == 1 && this.modelMaintenanceInfo.DeviceState == 6)
						{
							this.modelMaintenanceInfo.DeviceState = new int?(11);
							this.modelMaintenanceInfo.ComBackReason = this.txtReason.Text;
							this.modelMaintenanceInfo.IsResponse = false;
							this.modelMaintenanceInfo.MaintenanceUser = Guid.Empty;
							this.modelMaintenanceInfo.MaintenanceDescription = "";
							this.modelMaintenanceInfo.MaintenanceType = new int?(0);
							if (this.bllMaintenanceInfo.Update(this.modelMaintenanceInfo))
							{
								this.modelMaintainRecord.Id = Guid.NewGuid();
								this.modelMaintainRecord.MaintainId = this.modelMaintenanceInfo.DeviceId;
								this.modelMaintainRecord.DeviceState = this.modelMaintenanceInfo.DeviceState;
								this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
								this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
								this.modelMaintainRecord.UserId = new Guid(base.UserId);
								this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
								this.modelMaintainRecord.Summary = "企业退回";
								this.bllMaintainRecord.Add(this.modelMaintainRecord);
								MessageBox.ResponseScript(this, "layer.msg('回退成功');ReflashPage();");
							}
						}
					}
				}
				MessageBox.ResponseScript(this, "layer.msg('参数错误')");
			}
		}

		// Token: 0x040003FA RID: 1018
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040003FB RID: 1019
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x040003FC RID: 1020
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040003FD RID: 1021
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040003FE RID: 1022
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040003FF RID: 1023
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000400 RID: 1024
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x04000401 RID: 1025
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x04000402 RID: 1026
		private WXZB.BLL.ZB_DivisionUser bll_DivisionUser = new WXZB.BLL.ZB_DivisionUser();

		// Token: 0x04000403 RID: 1027
		private WXZB.BLL.ZB_DivisionDetail bll_DivisionDetail = new WXZB.BLL.ZB_DivisionDetail();

		// Token: 0x04000404 RID: 1028
		protected HtmlForm form1;

		// Token: 0x04000405 RID: 1029
		protected Panel pnlSelect;

		// Token: 0x04000406 RID: 1030
		protected Label Label7;

		// Token: 0x04000407 RID: 1031
		protected TextBox txtSearch;

		// Token: 0x04000408 RID: 1032
		protected Button btnSearch;

		// Token: 0x04000409 RID: 1033
		protected Panel pVoteItemPanel;

		// Token: 0x0400040A RID: 1034
		protected GridView gvInfo;

		// Token: 0x0400040B RID: 1035
		protected AspNetPager AspNetPager1;

		// Token: 0x0400040C RID: 1036
		protected HiddenField hidBackId;

		// Token: 0x0400040D RID: 1037
		protected TextBox txtReason;

		// Token: 0x0400040E RID: 1038
		protected Button btnBack;
	}
}
