using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x0200005A RID: 90
	public class Goods_Repair_Check : AdminCommonJC
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0002C860 File Offset: 0x0002AA60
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
			if (!base.IsPostBack)
			{
				this.BindRepairType(this.style);
				string text = base.Request.QueryString["id"];
				if (text != null && text != "")
				{
					int repairId = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(repairId);
					return;
				}
				this.txtShenGouName.Value = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
				this.hdShenGouUserId.Value = base.UserId;
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
				this.txtApplyNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
				this.txtName.Value = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId)) + "的报修单";
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0002CA14 File Offset: 0x0002AC14
		private void BindRepairType(string style)
		{
			DataSet list = this.bllreptype.GetList("ColumnID=" + base.modelAreaUser.ColumnID + " and StyleID=1");
			this.radRepairTypeList1.DataSource = list;
			this.radRepairTypeList1.DataTextField = "TypeName";
			this.radRepairTypeList1.DataValueField = "TypeID";
			this.radRepairTypeList1.DataBind();
			DataSet list2 = this.bllreptype.GetList("ColumnID=" + base.modelAreaUser.ColumnID + " and StyleID=2");
			this.radRepairTypeList2.DataSource = list2;
			this.radRepairTypeList2.DataTextField = "TypeName";
			this.radRepairTypeList2.DataValueField = "TypeID";
			this.radRepairTypeList2.DataBind();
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

		// Token: 0x06000231 RID: 561 RVA: 0x0002CB28 File Offset: 0x0002AD28
		private void ShowInfo(int repairId)
		{
			this.modelrepair = this.bllrepair.GetModel(repairId);
			this.txtApplyNo.Value = this.modelrepair.RepairNo;
			this.txtName.Value = this.modelrepair.RepairName;
			this.txtTime.Value = this.modelrepair.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelrepair.DeptName;
			this.txtShenGouName.Value = this.modelrepair.UserName;
			this.hdShenGouUserId.Value = this.modelrepair.CreateUser.ToString();
			this.txtJiHua.Value = this.modelrepair.PlanTime.Value.ToShortDateString();
			this.txtSummary.Value = this.modelrepair.RepairMarks.ToString();
			this.txtMarks.Value = this.modelrepair.Remark;
			this.modelreptype = this.bllreptype.GetModel(this.modelrepair.RepairTypeID.Value);
			if (this.modelreptype != null)
			{
				this.ddlStyle.SelectedValue = this.modelreptype.StyleID.ToString();
				if (this.modelreptype.StyleID == 1)
				{
					this.radRepairTypeList1.SelectedValue = this.modelrepair.RepairTypeID.ToString();
				}
				else if (this.modelreptype.StyleID == 2)
				{
					this.radRepairTypeList2.SelectedValue = this.modelrepair.RepairTypeID.ToString();
				}
			}
			if (this.modelrepair.IsCheck)
			{
				this.panle1.Visible = false;
			}
			if (!string.IsNullOrEmpty(this.modelrepair.RepairImg))
			{
				this.hidImgList.Value = this.modelrepair.RepairImg;
			}
		}

		// Token: 0x04000432 RID: 1074
		private OA.BLL.OA_Goods_Repair bllrepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x04000433 RID: 1075
		private OA.Model.OA_Goods_Repair modelrepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x04000434 RID: 1076
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000435 RID: 1077
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000436 RID: 1078
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000437 RID: 1079
		private OA.Model.OA_Goods_RepairType modelreptype = new OA.Model.OA_Goods_RepairType();

		// Token: 0x04000438 RID: 1080
		private OA.BLL.OA_Goods_RepairType bllreptype = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x04000439 RID: 1081
		protected string style = "";

		// Token: 0x0400043A RID: 1082
		protected HtmlForm form1;

		// Token: 0x0400043B RID: 1083
		protected Literal Literal1;

		// Token: 0x0400043C RID: 1084
		protected HtmlInputText txtApplyNo;

		// Token: 0x0400043D RID: 1085
		protected HtmlInputText txtName;

		// Token: 0x0400043E RID: 1086
		protected HtmlInputText txtTime;

		// Token: 0x0400043F RID: 1087
		protected HtmlInputText txtShenGouName;

		// Token: 0x04000440 RID: 1088
		protected HtmlInputHidden hdShenGouUserId;

		// Token: 0x04000441 RID: 1089
		protected HtmlInputText txtDeptName;

		// Token: 0x04000442 RID: 1090
		protected HtmlInputText txtJiHua;

		// Token: 0x04000443 RID: 1091
		protected DropDownList ddlStyle;

		// Token: 0x04000444 RID: 1092
		protected RadioButtonList radRepairTypeList1;

		// Token: 0x04000445 RID: 1093
		protected RadioButtonList radRepairTypeList2;

		// Token: 0x04000446 RID: 1094
		protected HtmlInputText txtSummary;

		// Token: 0x04000447 RID: 1095
		protected HiddenField hidImgList;

		// Token: 0x04000448 RID: 1096
		protected HtmlInputText txtMaintenanceName;

		// Token: 0x04000449 RID: 1097
		protected HiddenField hfReceiveIDs;

		// Token: 0x0400044A RID: 1098
		protected HtmlInputText txtMaintenancePhone;

		// Token: 0x0400044B RID: 1099
		protected HtmlInputText txtMarks;

		// Token: 0x0400044C RID: 1100
		protected HtmlGenericControl panle1;
	}
}
