using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x0200005D RID: 93
	public class Goods_Repair_fix : AdminCommonJC
	{
		// Token: 0x0600023D RID: 573 RVA: 0x0002DF80 File Offset: 0x0002C180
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
				}
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0002E050 File Offset: 0x0002C250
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

		// Token: 0x0600023F RID: 575 RVA: 0x0002E164 File Offset: 0x0002C364
		private void ShowInfo(int repairId)
		{
			this.modelrepair = this.bllrepair.GetModel(repairId);
			this.hidRepairId.Value = this.modelrepair.RepairID.ToString();
			this.txtApplyNo.Value = this.modelrepair.RepairNo;
			this.txtName.Value = this.modelrepair.RepairName;
			this.txtTime.Value = this.modelrepair.CreateTime.Value.ToShortDateString();
			this.txtShenGouName.Value = this.modelrepair.UserName;
			this.hdShenGouUserId.Value = this.modelrepair.CreateUser.ToString();
			this.txtDeptName.Value = this.modelrepair.DeptName;
			this.txtJiHua.Value = this.modelrepair.PlanTime.Value.ToShortDateString();
			this.txtSummary.Value = this.modelrepair.RepairMarks.ToString();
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
			this.txtMaintenanceName.Value = this.modelrepair.MaintenanceName;
			this.txtMaintenancePhone.Value = this.modelrepair.MaintenancePhone;
			this.txtMarks.Value = this.modelrepair.Remark;
			if (this.modelrepair.IsMaintenance)
			{
				this.panle1.Visible = false;
			}
			if (!string.IsNullOrEmpty(this.modelrepair.RepairImg))
			{
				this.hidImgList.Value = this.modelrepair.RepairImg;
			}
			this.ddlStyle.Enabled = false;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0002E3FC File Offset: 0x0002C5FC
		protected void btnPass_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidRepairId.Value))
			{
				this.modelrepair = this.bllrepair.GetModel(int.Parse(this.hidRepairId.Value));
				if (this.modelrepair != null)
				{
					this.modelrepair.IsMaintenance = true;
					this.modelrepair.MaintenanceDate = new DateTime?(DateTime.Now);
					this.modelrepair.MaintenanceResult = bool.Parse(this.radMaintenance.SelectedValue);
					this.modelrepair.MaintenanceDesc = this.txtRemark.Value;
					this.modelrepair.Status = new int?(2);
					this.bllrepair.Update(this.modelrepair);
					this.GoodsRepairFix(this.modelrepair);
					MessageBox.ResponseScript(this, "ShowMessage();");
				}
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002E4D8 File Offset: 0x0002C6D8
		private void GoodsRepairFix(OA.Model.OA_Goods_Repair modelRepair)
		{
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string text = (this.ddlStyle.SelectedValue == "1") ? this.radRepairTypeList1.SelectedItem.Text : this.radRepairTypeList2.SelectedItem.Text;
			YunEdu.Model.aspnet_Users model = this.bll_users.GetModel(modelRepair.CreateUser);
			if (model != null)
			{
				string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				QyNewsMessage qyNewsMessage = new QyNewsMessage();
				QyArticlesNews qyArticlesNews = new QyArticlesNews();
				qyArticlesNews.title = "您申请维修的" + text + "，维修员已经维修完成，请查看结果！";
				qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/repair.png";
				qyArticlesNews.url = "http://" + base.Request.Url.Authority + "/m/oa/goods/goods_repair_detail.html?category=oa&MenuId=" + str;
				qyNewsMessage.news.articles.Add(qyArticlesNews);
				qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
				qyNewsMessage.touser = model.UserName;
				qyNewsMessage.toparty = null;
				qyNewsMessage.totag = null;
				qySendMessageApi.SendMessage(qyNewsMessage);
			}
			string text2 = "ColumnID=" + base.modelAreaUser.ColumnID;
			if (this.ddlStyle.SelectedValue == "1")
			{
				text2 = text2 + " and o.Type=" + 12;
			}
			else
			{
				text2 = text2 + " and o.Type=" + 22;
			}
			DataSet listByUser = new OA.BLL.OA_Goods_UserConfig().GetListByUser(text2);
			if (listByUser != null && listByUser.Tables.Count > 0 && listByUser.Tables[0].Rows.Count > 0)
			{
				string text3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				string text4 = string.Empty;
				int num = 0;
				foreach (object obj in listByUser.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					text4 = text4 + dataRow["UserName"].ToString() + "|";
					if (num % 100 == 0 || num == listByUser.Tables[0].Rows.Count)
					{
						QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
						QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
						text4 = text4.Substring(0, text4.Length - 1);
						qyArticlesNews2.title = modelRepair.UserName + "申请维修的" + text + "，维修员已经维修完成，请查看结果！";
						qyArticlesNews2.picurl = "http://" + base.Request.Url.Authority + "/m/images/repair.png";
						qyArticlesNews2.url = string.Concat(new object[]
						{
							"http://",
							base.Request.Url.Authority,
							"/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=",
							text3,
							"&id=",
							modelRepair.RepairID
						});
						qyNewsMessage2.news.articles.Add(qyArticlesNews2);
						qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage2.touser = text4;
						qyNewsMessage2.toparty = null;
						qyNewsMessage2.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage2);
						text4 = "";
					}
				}
			}
		}

		// Token: 0x04000485 RID: 1157
		private OA.BLL.OA_Goods_Repair bllrepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x04000486 RID: 1158
		private OA.Model.OA_Goods_Repair modelrepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x04000487 RID: 1159
		private OA.BLL.OA_Goods_RepairType bllreptype = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x04000488 RID: 1160
		private OA.Model.OA_Goods_RepairType modelreptype = new OA.Model.OA_Goods_RepairType();

		// Token: 0x04000489 RID: 1161
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400048A RID: 1162
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x0400048B RID: 1163
		protected string style = "";

		// Token: 0x0400048C RID: 1164
		protected HtmlForm form1;

		// Token: 0x0400048D RID: 1165
		protected Literal Literal1;

		// Token: 0x0400048E RID: 1166
		protected HtmlInputText txtApplyNo;

		// Token: 0x0400048F RID: 1167
		protected HtmlInputText txtName;

		// Token: 0x04000490 RID: 1168
		protected HtmlInputText txtTime;

		// Token: 0x04000491 RID: 1169
		protected HtmlInputText txtShenGouName;

		// Token: 0x04000492 RID: 1170
		protected HtmlInputHidden hdShenGouUserId;

		// Token: 0x04000493 RID: 1171
		protected HtmlInputText txtDeptName;

		// Token: 0x04000494 RID: 1172
		protected HtmlInputText txtJiHua;

		// Token: 0x04000495 RID: 1173
		protected DropDownList ddlStyle;

		// Token: 0x04000496 RID: 1174
		protected RadioButtonList radRepairTypeList1;

		// Token: 0x04000497 RID: 1175
		protected RadioButtonList radRepairTypeList2;

		// Token: 0x04000498 RID: 1176
		protected HtmlInputText txtSummary;

		// Token: 0x04000499 RID: 1177
		protected HiddenField hidImgList;

		// Token: 0x0400049A RID: 1178
		protected HtmlInputText txtMaintenanceName;

		// Token: 0x0400049B RID: 1179
		protected HiddenField hfReceiveIDs;

		// Token: 0x0400049C RID: 1180
		protected HtmlInputText txtMaintenancePhone;

		// Token: 0x0400049D RID: 1181
		protected HtmlInputText txtMarks;

		// Token: 0x0400049E RID: 1182
		protected RadioButtonList radMaintenance;

		// Token: 0x0400049F RID: 1183
		protected HtmlInputText txtRemark;

		// Token: 0x040004A0 RID: 1184
		protected HtmlGenericControl panle1;

		// Token: 0x040004A1 RID: 1185
		protected Button btnPass;

		// Token: 0x040004A2 RID: 1186
		protected HiddenField hidRepairId;
	}
}
