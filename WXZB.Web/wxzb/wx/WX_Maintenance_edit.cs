using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200003F RID: 63
	public class WX_Maintenance_edit : AdminCommonJC
	{
		// Token: 0x06000164 RID: 356 RVA: 0x0001874C File Offset: 0x0001694C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["maintenanceid"]))
			{
				Guid.TryParse(base.Request.QueryString["maintenanceid"], out this.MaintenanceId);
			}
			base.CheckIsHistory(false);
			this.modelMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(this.MaintenanceId);
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000187CC File Offset: 0x000169CC
		private void Show()
		{
			this.gvServer.DataSource = this.bllMaintainCost.GetList(string.Concat(new object[]
			{
				"MaintainId='",
				this.MaintenanceId,
				"'AND CostType=",
				1,
				" ORDER BY CreateDate"
			}));
			this.gvServer.DataBind();
			this.gvParts.DataSource = this.bllMaintainCost.GetList(string.Concat(new object[]
			{
				"MaintainId='",
				this.MaintenanceId,
				"'AND CostType=",
				2,
				" ORDER BY CreateDate"
			}));
			this.gvParts.DataBind();
			DataTable dataTable = this.bllMaintainCost.GetList(string.Concat(new object[]
			{
				"MaintainId='",
				this.MaintenanceId,
				"'AND CostType=",
				3
			})).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.txtVisitCost.Text = dataTable.Rows[0]["Money"].ToString();
			}
			if (this.modelMaintenanceInfo != null)
			{
				this.lblResponseTime.Text = this.modelMaintenanceInfo.ResponseTime.ToString();
				this.txtMaintenanceDescription.Text = this.modelMaintenanceInfo.MaintenanceDescription;
				if (this.modelMaintenanceInfo.MaintenanceType == 1)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelMaintenanceInfo.MaintenanceUser);
					if (model != null)
					{
						this.lblMaintenUser.Text = model.CName;
						this.lblMaintenUserPhone.Text = model.MobilePhone;
						WXZB.Model.ZB_Companiess modelByUserId = new WXZB.BLL.ZB_Companiess().GetModelByUserId(this.modelMaintenanceInfo.MaintenanceUser);
						if (modelByUserId != null)
						{
							this.lblMaintenUnit.Text = modelByUserId.Name;
						}
					}
				}
				else if (this.modelMaintenanceInfo.MaintenanceType == 0)
				{
					this.lblMaintenUser.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.modelMaintenanceInfo.MaintenanceUser);
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelMaintenanceInfo.MaintenanceUser);
					if (model != null)
					{
						if (model.MobilePhone != null)
						{
							this.lblMaintenUserPhone.Text = DESEncrypt.Decrypt(model.MobilePhone);
						}
						YunEdu.Model.BM_Areas model2 = new YunEdu.BLL.BM_Areas().GetModel(model.ColumnID);
						if (model2 != null)
						{
							if (model2.ColumnDepth < 4 && model2.IsSub == 1)
							{
								this.lblMaintenUnit.Text = new YunEdu.BLL.BM_Areas().GetModel(model2.ParentID.Value).AreaName;
							}
							else
							{
								this.lblMaintenUnit.Text = model2.AreaName;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00018B60 File Offset: 0x00016D60
		protected void btnServer_Click(object sender, EventArgs e)
		{
			if (this.modelMaintenanceInfo != null && this.modelMaintenanceInfo.MaintenanceUser == new Guid(base.UserId))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"layer.open({\r\n                    type: 2,\r\n                    title: '新增服务费用',\r\n                    skin: 'layui-layer-rim',\r\n                    shift: 5,\r\n                    area: ['600px', '360px'],\r\n                    content: 'WX_Server_Edit.aspx?purl=",
					base.Request.QueryString["purl"],
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&maintenanceid=",
					this.MaintenanceId,
					"'});"
				}));
			}
			else
			{
				MessageBox.Show(this, "操作失败,数据异常。请刷新加载页面");
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00018C20 File Offset: 0x00016E20
		protected void btnPart_Click(object sender, EventArgs e)
		{
			if (this.modelMaintenanceInfo != null && this.modelMaintenanceInfo.MaintenanceUser == new Guid(base.UserId))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"layer.open({\r\n                    type: 2,\r\n                    title: '新增配件费用',\r\n                    skin: 'layui-layer-rim',\r\n                    shift: 5,\r\n                    area: ['600px', '430px'],\r\n                    content: 'WX_Part_Edit.aspx?purl=",
					base.Request.QueryString["purl"],
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&maintenanceid=",
					this.MaintenanceId,
					"'});"
				}));
			}
			else
			{
				MessageBox.Show(this, "操作失败,数据异常。请刷新加载页面");
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00018CE0 File Offset: 0x00016EE0
		protected void lbtnEditServer_Command(object sender, CommandEventArgs e)
		{
			MessageBox.ResponseScript(this, string.Concat(new string[]
			{
				"layer.open({\r\n                    type: 2,\r\n                    title: '修改服务费用',\r\n                    skin: 'layui-layer-rim',\r\n                    shift: 5,\r\n                    area: ['600px', '360px'],\r\n                    content: 'WX_Server_Edit.aspx?purl=",
				base.Request.QueryString["purl"],
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&cid=",
				e.CommandArgument.ToString(),
				"'});"
			}));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00018D60 File Offset: 0x00016F60
		protected void lbtnDelServer_Command(object sender, CommandEventArgs e)
		{
			if (new WXZB.BLL.ZB_MaintainCost().Delete(int.Parse(e.CommandArgument.ToString())))
			{
				this.gvServer.DataSource = this.bllMaintainCost.GetList(string.Concat(new object[]
				{
					"MaintainId='",
					this.MaintenanceId,
					"'AND CostType=",
					1,
					" ORDER BY CreateDate"
				}));
				this.gvServer.DataBind();
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00018DF0 File Offset: 0x00016FF0
		protected void lbtnEditPart_Command(object sender, CommandEventArgs e)
		{
			MessageBox.ResponseScript(this, string.Concat(new string[]
			{
				"layer.open({\r\n                    type: 2,\r\n                    title: '修改配件费用',\r\n                    skin: 'layui-layer-rim',\r\n                    shift: 5,\r\n                    area: ['600px', '430px'],\r\n                    content: 'WX_Part_Edit.aspx?purl=",
				base.Request.QueryString["purl"],
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&cid=",
				e.CommandArgument.ToString(),
				"'});"
			}));
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00018E70 File Offset: 0x00017070
		protected void lbtnDelPart_Command(object sender, CommandEventArgs e)
		{
			if (new WXZB.BLL.ZB_MaintainCost().Delete(int.Parse(e.CommandArgument.ToString())))
			{
				this.gvServer.DataSource = this.bllMaintainCost.GetList(string.Concat(new object[]
				{
					"MaintainId='",
					this.MaintenanceId,
					"'AND CostType=",
					2,
					" ORDER BY CreateDate"
				}));
				this.gvServer.DataBind();
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00018F00 File Offset: 0x00017100
		protected void btnRefresh_Click(object sender, EventArgs e)
		{
			this.gvServer.DataSource = this.bllMaintainCost.GetList(string.Concat(new object[]
			{
				"MaintainId='",
				this.MaintenanceId,
				"'AND CostType=",
				1,
				" ORDER BY CreateDate"
			}));
			this.gvServer.DataBind();
			this.gvParts.DataSource = this.bllMaintainCost.GetList(string.Concat(new object[]
			{
				"MaintainId='",
				this.MaintenanceId,
				"'AND CostType=",
				2,
				" ORDER BY CreateDate"
			}));
			this.gvParts.DataBind();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00018FCC File Offset: 0x000171CC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.modelMaintenanceInfo != null && new Guid(base.UserId) == this.modelMaintenanceInfo.MaintenanceUser)
			{
				this.modelMaintenanceInfo.MaintenanceDescription = this.txtMaintenanceDescription.Text;
				if (this.modelMaintenanceInfo.DeviceState == 9)
				{
					if (this.modelMaintenanceInfo.MaintenanceType == 1)
					{
						this.modelMaintenanceInfo.DeviceState = new int?(10);
					}
					else
					{
						this.modelMaintenanceInfo.DeviceState = new int?(2);
					}
				}
				if (new WXZB.BLL.ZB_MaintenanceInfo().Update(this.modelMaintenanceInfo))
				{
					WXZB.Model.ZB_MaintainCost zb_MaintainCost = new WXZB.Model.ZB_MaintainCost();
					zb_MaintainCost.CostType = new int?(3);
					if (string.IsNullOrEmpty(this.txtVisitCost.Text.Trim()))
					{
						zb_MaintainCost.Money = new decimal?(0m);
					}
					else
					{
						zb_MaintainCost.Money = new decimal?(decimal.Parse(this.txtVisitCost.Text));
					}
					zb_MaintainCost.MaintainId = this.modelMaintenanceInfo.MaintenanceId;
					zb_MaintainCost.CreateDate = new DateTime?(DateTime.Now);
					zb_MaintainCost.CreateUser = new Guid(base.UserId);
					DataTable dataTable = this.bllMaintainCost.GetList(string.Concat(new object[]
					{
						"MaintainId='",
						this.modelMaintenanceInfo.MaintenanceId,
						"'AND CostType=",
						3
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						zb_MaintainCost.CostId = int.Parse(dataTable.Rows[0]["CostId"].ToString());
						new WXZB.BLL.ZB_MaintainCost().Update(zb_MaintainCost);
					}
					else
					{
						new WXZB.BLL.ZB_MaintainCost().Add(zb_MaintainCost);
					}
					WXZB.Model.ZB_MaintainRecord zb_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();
					zb_MaintainRecord.Id = Guid.NewGuid();
					zb_MaintainRecord.MaintainId = this.modelMaintenanceInfo.MaintenanceId;
					zb_MaintainRecord.DeviceState = this.modelMaintenanceInfo.DeviceState;
					zb_MaintainRecord.Summary = "填写维修单：" + this.txtMaintenanceDescription.Text;
					zb_MaintainRecord.ColumnId = this.modelMaintenanceInfo.ColumnId;
					zb_MaintainRecord.ColumnPath = this.modelMaintenanceInfo.ColumnPath;
					zb_MaintainRecord.UserId = new Guid(base.UserId);
					zb_MaintainRecord.Time = new DateTime?(DateTime.Now);
					new WXZB.BLL.ZB_MaintainRecord().Add(zb_MaintainRecord);
					MessageBox.ResponseScript(this, "alert('保存成功!');top.topManager.reloadPage('" + base.Request.QueryString["t"] + "');top.topManager.closePage();");
				}
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000192D0 File Offset: 0x000174D0
		public string GetUnitName(string code)
		{
			if (!string.IsNullOrEmpty(code))
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=88 and DictValue='" + code + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					return dataTable.Rows[0]["DictText"].ToString();
				}
			}
			return "";
		}

		// Token: 0x04000337 RID: 823
		private Guid MaintenanceId = Guid.Empty;

		// Token: 0x04000338 RID: 824
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000339 RID: 825
		private WXZB.BLL.ZB_MaintainCost bllMaintainCost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x0400033A RID: 826
		protected HtmlForm form1;

		// Token: 0x0400033B RID: 827
		protected Button btnRefresh;

		// Token: 0x0400033C RID: 828
		protected Button btnServer;

		// Token: 0x0400033D RID: 829
		protected GridView gvServer;

		// Token: 0x0400033E RID: 830
		protected Button btnPart;

		// Token: 0x0400033F RID: 831
		protected GridView gvParts;

		// Token: 0x04000340 RID: 832
		protected TextBox txtVisitCost;

		// Token: 0x04000341 RID: 833
		protected Label lblMaintenUnit;

		// Token: 0x04000342 RID: 834
		protected Label lblResponseTime;

		// Token: 0x04000343 RID: 835
		protected Label lblMaintenUser;

		// Token: 0x04000344 RID: 836
		protected Label lblMaintenUserPhone;

		// Token: 0x04000345 RID: 837
		protected TextBox txtMaintenanceDescription;

		// Token: 0x04000346 RID: 838
		protected Button btnSubmit;
	}
}
