using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x0200005C RID: 92
	public class Goods_Repair_finish : AdminCommonJC
	{
		// Token: 0x06000239 RID: 569 RVA: 0x0002D928 File Offset: 0x0002BB28
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["style"]) || base.Request.QueryString["style"] == "false")
			{
				this.style = "1";
			}
			else
			{
				this.style = base.Request.QueryString["style"];
			}
			string a;
			if (!string.IsNullOrEmpty(base.Request.QueryString["type"]) && (a = base.Request.QueryString["type"]) != null)
			{
				if (!(a == "my"))
				{
					if (a == "shenhe" || a == "fix")
					{
						this.btnPass.Visible = true;
					}
				}
				else
				{
					this.btnPass.Visible = false;
				}
			}
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.BindRepairType(this.style);
				if (text != null && text != "")
				{
					int repairId = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(repairId);
				}
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002DA70 File Offset: 0x0002BC70
		private void BindRepairType(string style)
		{
			DataSet list = this.bllreptype.GetList(string.Concat(new object[]
			{
				"StyleID=",
				style,
				" and ColumnID=",
				base.modelAreaUser.ColumnID
			}));
			this.radRepairTypeList.DataSource = list;
			this.radRepairTypeList.DataTextField = "TypeName";
			this.radRepairTypeList.DataValueField = "TypeID";
			this.radRepairTypeList.DataBind();
			if (style != null)
			{
				if (style == "1")
				{
					this.Literal1.Text = "物 品 报 修 单";
					return;
				}
				if (!(style == "2"))
				{
					return;
				}
				this.Literal1.Text = "装 备 报 修 单";
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0002DB38 File Offset: 0x0002BD38
		private void ShowInfo(int repairId)
		{
			this.modelrepair = this.bllrepair.GetModel(repairId);
			this.txtApplyNo.Value = this.modelrepair.RepairNo;
			this.txtName.Value = this.modelrepair.RepairName;
			this.txtTime.Value = this.modelrepair.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelrepair.DeptName;
			this.txtShenGouName.Value = this.modelrepair.UserName;
			this.txtJiHua.Value = this.modelrepair.PlanTime.Value.ToShortDateString();
			this.txtSummary.Value = this.modelrepair.RepairMarks.ToString();
			this.txtMarks.Value = this.modelrepair.Remark;
			this.txtPlace.Value = this.modelrepair.Place;
			this.txtMaintenance.Value = this.modelrepair.MaintenanceName;
			this.txtPhone.Value = this.modelrepair.MaintenancePhone;
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelrepair.CheckUser);
			if (model != null)
			{
				this.txtCheckName.Value = model.CName;
			}
			if (this.modelrepair.ConfirmMaintenanceTime != null)
			{
				this.txtConfirmMaintanceTime.Value = this.modelrepair.ConfirmMaintenanceTime.Value.ToShortDateString();
			}
			if (this.modelrepair.MaintenanceDate != null)
			{
				this.txtMaintanceDate.Value = this.modelrepair.MaintenanceDate.Value.ToShortDateString();
			}
			this.lblRepairType.Visible = true;
			this.radRepairTypeList.Visible = false;
			OA.Model.OA_Goods_RepairType model2 = this.bllreptype.GetModel(this.modelrepair.RepairTypeID.Value);
			if (!string.IsNullOrEmpty(this.modelrepair.RepairImg))
			{
				this.hidImgList.Value = this.modelrepair.RepairImg;
			}
			if (model2 != null)
			{
				this.lblRepairType.Text = model2.TypeName;
			}
			if (this.modelrepair.Status != 1)
			{
				this.txtMaintenance.Disabled = true;
				this.txtPhone.Disabled = true;
				this.btnPass.Visible = false;
				if ((this.modelrepair.Status == 2 && this.modelrepair.IsMaintenance) || this.modelrepair.Status == 9)
				{
					this.lblWxResult.Visible = true;
					this.rdbMaintenanceResult.Visible = false;
					if (this.modelrepair.MaintenanceResult)
					{
						this.lblWxResult.Text = "维修完成";
						this.lblWxDesc.Text = "维修心得";
					}
					else
					{
						this.lblWxResult.Text = "维修失败";
						this.lblWxDesc.Text = "失败原因";
					}
					this.txtWxDesc.Value = this.modelrepair.MaintenanceDesc;
					this.txtWxDesc.Attributes["ReadOnly"] = "ReadOnly";
					return;
				}
			}
			else if (!this.modelrepair.MaintenanceUserId.ToString().ToLower().Equals(base.UserId.ToLower()))
			{
				this.txtWxDesc.Attributes["ReadOnly"] = "ReadOnly";
				this.rdbMaintenanceResult.Enabled = false;
			}
		}

		// Token: 0x04000465 RID: 1125
		private OA.BLL.OA_Goods_Repair bllrepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x04000466 RID: 1126
		private OA.Model.OA_Goods_Repair modelrepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x04000467 RID: 1127
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000468 RID: 1128
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000469 RID: 1129
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x0400046A RID: 1130
		private OA.BLL.OA_Goods_RepairType bllreptype = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x0400046B RID: 1131
		private string style = "";

		// Token: 0x0400046C RID: 1132
		protected HtmlForm form1;

		// Token: 0x0400046D RID: 1133
		protected Literal Literal1;

		// Token: 0x0400046E RID: 1134
		protected HtmlInputText txtApplyNo;

		// Token: 0x0400046F RID: 1135
		protected HtmlInputText txtName;

		// Token: 0x04000470 RID: 1136
		protected HtmlInputText txtTime;

		// Token: 0x04000471 RID: 1137
		protected HtmlInputText txtShenGouName;

		// Token: 0x04000472 RID: 1138
		protected HtmlInputText txtDeptName;

		// Token: 0x04000473 RID: 1139
		protected HtmlInputText txtJiHua;

		// Token: 0x04000474 RID: 1140
		protected RadioButtonList radRepairTypeList;

		// Token: 0x04000475 RID: 1141
		protected Label lblRepairType;

		// Token: 0x04000476 RID: 1142
		protected HtmlInputText txtPlace;

		// Token: 0x04000477 RID: 1143
		protected HtmlInputText txtSummary;

		// Token: 0x04000478 RID: 1144
		protected HiddenField hidImgList;

		// Token: 0x04000479 RID: 1145
		protected HtmlInputText txtCheckName;

		// Token: 0x0400047A RID: 1146
		protected HtmlInputText txtMarks;

		// Token: 0x0400047B RID: 1147
		protected HtmlInputText txtMaintenance;

		// Token: 0x0400047C RID: 1148
		protected HtmlInputText txtPhone;

		// Token: 0x0400047D RID: 1149
		protected HtmlInputText txtMaintanceDate;

		// Token: 0x0400047E RID: 1150
		protected HtmlInputText txtConfirmMaintanceTime;

		// Token: 0x0400047F RID: 1151
		protected Label lblWxResult;

		// Token: 0x04000480 RID: 1152
		protected RadioButtonList rdbMaintenanceResult;

		// Token: 0x04000481 RID: 1153
		protected Label lblWxDesc;

		// Token: 0x04000482 RID: 1154
		protected HtmlInputText txtWxDesc;

		// Token: 0x04000483 RID: 1155
		protected HtmlGenericControl panle1;

		// Token: 0x04000484 RID: 1156
		protected HtmlButton btnPass;
	}
}
