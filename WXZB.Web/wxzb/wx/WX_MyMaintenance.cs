using System;
using System.Drawing;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000043 RID: 67
	public class WX_MyMaintenance : AdminCommonJC
	{
		// Token: 0x06000186 RID: 390 RVA: 0x0001B4B4 File Offset: 0x000196B4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0001B4E0 File Offset: 0x000196E0
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("MaintenanceUser='" + base.UserId + "'");
			string selectedValue = this.ddlStatus.SelectedValue;
			if (selectedValue != null)
			{
				if (!(selectedValue == "0"))
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (selectedValue == "3")
							{
								stringBuilder.Append(" AND ZB_MaintenanceInfo.DeviceState=" + 4);
							}
						}
						else
						{
							stringBuilder.Append(" AND ZB_MaintenanceInfo.DeviceState=" + 7);
						}
					}
					else
					{
						stringBuilder.Append(" AND ZB_MaintenanceInfo.DeviceState=" + 3);
					}
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" AND(ZB_MaintenanceInfo.DeviceState=",
						10,
						" OR ZB_MaintenanceInfo.DeviceState=",
						2,
						")"
					}));
				}
			}
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				selectedValue = this.ddlType.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (selectedValue == "3")
							{
								stringBuilder.AppendFormat(" AND DeviceCode='{0}'", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" AND CHARINDEX('{0}',DeviceName)>0", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" AND RepairCode='{0}'", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001B6AC File Offset: 0x000198AC
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN dbo.ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", this.GetWhere().ToString(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN dbo.ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "MaintenanceId,DeviceId,RepairCode,RepairTime,MaintenanceFinishTime,ZB_MaintenanceInfo.DeviceState,SitePath,DeviceCode,DeviceName,ApplyClearingState", this.GetWhere().ToString(), "case ZB_MaintenanceInfo.DeviceState when 2 then 0 else 1 end,RepairTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001B72A File Offset: 0x0001992A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001B734 File Offset: 0x00019934
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0001B740 File Offset: 0x00019940
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = e.Row.FindControl("lbtnChangeRepair") as LinkButton;
				linkButton.Attributes.Add("href", "javascript:ChangeRepair('" + DataBinder.Eval(e.Row.DataItem, "MaintenanceId").ToString() + "')");
				LinkButton linkButton2 = e.Row.FindControl("lbtnShow") as LinkButton;
				LinkButton linkButton3 = e.Row.FindControl("lbtnEdit") as LinkButton;
				LinkButton linkButton4 = e.Row.FindControl("lbtnAccept") as LinkButton;
				switch ((CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), DataBinder.Eval(e.Row.DataItem, "DeviceState").ToString()))
				{
				case CommonEnum.WXState.school_maintenance:
					e.Row.FindControl("lbtnUndoResponse").Visible = true;
					linkButton.Visible = true;
					linkButton3.Visible = true;
					linkButton4.Visible = true;
					break;
				case CommonEnum.WXState.wait_Accept:
					linkButton3.Text = "修改";
					linkButton3.Visible = false;
					break;
				case CommonEnum.WXState.maintenance_finish:
				{
					CommonEnum.JSState jsstate = (CommonEnum.JSState)Enum.Parse(typeof(CommonEnum.JSState), DataBinder.Eval(e.Row.DataItem, "ApplyClearingState").ToString());
					if (jsstate == CommonEnum.JSState.wait_application)
					{
						LinkButton linkButton5 = e.Row.FindControl("lbtnApplyClearing") as LinkButton;
						linkButton5.Visible = true;
						linkButton5.ForeColor = Color.Red;
					}
					else if (jsstate == CommonEnum.JSState.no_examine)
					{
						linkButton3.Text = "修改";
						linkButton3.Visible = true;
						LinkButton linkButton5 = e.Row.FindControl("lbtnApplyClearing") as LinkButton;
						linkButton5.Visible = true;
						linkButton5.ForeColor = Color.Red;
					}
					break;
				}
				case CommonEnum.WXState.nopass_Accept:
					linkButton3.Text = "修改";
					linkButton3.Visible = true;
					linkButton2.Text = "查看原因";
					linkButton2.ForeColor = Color.Red;
					linkButton.Visible = true;
					linkButton4.Visible = true;
					break;
				case CommonEnum.WXState.wait_approve:
					linkButton.Visible = true;
					break;
				case CommonEnum.WXState.no_approve:
					linkButton.Visible = true;
					linkButton2.Text = "查看原因";
					linkButton2.ForeColor = Color.Red;
					linkButton3.Text = "修改";
					linkButton3.Visible = true;
					break;
				case CommonEnum.WXState.company_maintenance:
					e.Row.FindControl("lbtnUndoResponse").Visible = true;
					linkButton3.Visible = true;
					linkButton4.Visible = true;
					break;
				}
				LinkButton linkButton6 = e.Row.FindControl("lbtnShow") as LinkButton;
				Label label = e.Row.FindControl("lblStatus") as Label;
				string text = DataBinder.Eval(e.Row.DataItem, "ApplyClearingState").ToString();
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (!(text == "4"))
								{
									if (text == "5")
									{
										label.Text = "审核未通过";
										label.Style.Add("color", "Red");
										linkButton6.Visible = false;
									}
								}
								else
								{
									label.Text = "已结算";
								}
							}
							else
							{
								label.Text = "待结算";
							}
						}
						else
						{
							label.Text = "待审核";
						}
					}
					else
					{
						label.Text = "待申请";
						linkButton6.Visible = false;
					}
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001BB30 File Offset: 0x00019D30
		protected void lbtnUndoResponse_Command(object sender, CommandEventArgs e)
		{
			WXZB.Model.ZB_MaintenanceInfo model = this.bllMaintenanceInfo.GetModel(new Guid(e.CommandArgument.ToString()));
			if (model != null)
			{
				model.IsResponse = false;
				model.ResponseTime = null;
				model.MaintenanceUser = Guid.Empty;
				int valueOrDefault = model.DeviceState.GetValueOrDefault();
				int? num;
				if (num != null)
				{
					if (valueOrDefault != 2)
					{
						if (valueOrDefault == 10)
						{
							model.DeviceState = new int?(6);
						}
					}
					else
					{
						model.DeviceState = new int?(1);
					}
				}
				if (this.bllMaintenanceInfo.Update(model))
				{
					this.modelMaintainRecord.Id = Guid.NewGuid();
					this.modelMaintainRecord.MaintainId = model.MaintenanceId;
					this.modelMaintainRecord.DeviceState = model.DeviceState;
					this.modelMaintainRecord.Summary = "撤销响应";
					this.modelMaintainRecord.ColumnId = model.ColumnId;
					this.modelMaintainRecord.ColumnPath = model.ColumnPath;
					this.modelMaintainRecord.UserId = new Guid(base.UserId);
					this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
					this.bllMaintainRecord.Add(this.modelMaintainRecord);
					this.Bind();
				}
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001BC98 File Offset: 0x00019E98
		protected void lbtnShow_Command(object sender, CommandEventArgs e)
		{
			if (this.bllMaintenanceInfo.Exists(new Guid(e.CommandArgument.ToString())))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"top.topManager.openPage({ id: 'WX_Maintenance_view',href: '/wxzb/wx/WX_Maintenance_view.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=lbtnShow&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"',title: '维修详情'});"
				}));
			}
			else
			{
				MessageBox.Show(this, "操作失败，报单已不存在!");
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001BD4C File Offset: 0x00019F4C
		protected void lbtnApplyClearing_Command(object sender, CommandEventArgs e)
		{
			if (this.bllMaintenanceInfo.Exists(new Guid(e.CommandArgument.ToString())))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"top.topManager.openPage({ id: 'WX_Maintenance_clearing',href: '/wxzb/wx/WX_Maintenance_clearing.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=lbtnApplyClearing&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"',title: '申请结算'});"
				}));
			}
			else
			{
				MessageBox.Show(this, "操作失败，报单已不存在!");
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001BE00 File Offset: 0x0001A000
		protected void lbtnAccept_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				WXZB.Model.ZB_MaintenanceInfo model = this.bllMaintenanceInfo.GetModel(new Guid(e.CommandArgument.ToString()));
				if (model.MaintenanceDescription == "")
				{
					MessageBox.ResponseScript(this, "layer.msg('请先填写维修信息')");
				}
				else
				{
					model.DeviceState = new int?(3);
					this.bllMaintenanceInfo.Update(model);
					this.Bind();
				}
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0001BE88 File Offset: 0x0001A088
		protected void lbtnEdit_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"top.topManager.openPage({ id: 'WX_Maintenance_edit',href: '/wxzb/wx/WX_Maintenance_edit.aspx?purl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&maintenanceid=",
					e.CommandArgument,
					"',title: '修改维修信息'});"
				}));
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0001BF1C File Offset: 0x0001A11C
		public string SumMoney(Guid MaintenanceId)
		{
			string result;
			if (this.bll_SettleMent.Exists(MaintenanceId))
			{
				result = this.bll_SettleMent.GetMoneyCount(MaintenanceId).ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0400039A RID: 922
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x0400039B RID: 923
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x0400039C RID: 924
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x0400039D RID: 925
		private WXZB.BLL.ZB_SettleMent bll_SettleMent = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x0400039E RID: 926
		protected HtmlForm form1;

		// Token: 0x0400039F RID: 927
		protected Panel pnlSelect;

		// Token: 0x040003A0 RID: 928
		protected DropDownList ddlStatus;

		// Token: 0x040003A1 RID: 929
		protected DropDownList ddlType;

		// Token: 0x040003A2 RID: 930
		protected TextBox txtName;

		// Token: 0x040003A3 RID: 931
		protected Button btnSearch;

		// Token: 0x040003A4 RID: 932
		protected GridView gvInfo;

		// Token: 0x040003A5 RID: 933
		protected AspNetPager AspNetPager1;
	}
}
