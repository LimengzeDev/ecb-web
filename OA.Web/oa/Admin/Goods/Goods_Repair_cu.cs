using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x0200005B RID: 91
	public class Goods_Repair_cu : AdminCommonJC
	{
		// Token: 0x06000233 RID: 563 RVA: 0x0002CDD8 File Offset: 0x0002AFD8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.style = base.Request.QueryString["style"];
			if (!base.IsPostBack)
			{
				this.BindRepairType(this.style);
				string text = base.Request.QueryString["repairId"];
				if (text != null && text != "")
				{
					int repairID = Convert.ToInt32(base.Request.QueryString["repairId"]);
					this.ShowInfo(repairID);
					return;
				}
				this.txtShenGouName.Value = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
				this.hdShenGouUserId.Value = base.UserId;
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
				string autoNumber = OA.Common.GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
				this.txtApplyNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
				this.txtName.Value = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId)) + "的报修单";
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0002CF40 File Offset: 0x0002B140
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
				if (style == "2")
				{
					this.Literal1.Text = "装 备 报 修 单";
					return;
				}
			}
			this.Literal1.Text = "报 修 单";
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0002D064 File Offset: 0x0002B264
		private void ShowInfo(int RepairID)
		{
			this.modelRepair = this.bllRepair.GetModel(RepairID);
			this.txtApplyNo.Value = this.modelRepair.RepairNo;
			this.txtName.Value = this.modelRepair.RepairName;
			this.txtTime.Value = this.modelRepair.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelRepair.DeptName;
			this.txtShenGouName.Value = this.modelRepair.UserName;
			this.txtJiHua.Value = this.modelRepair.PlanTime.Value.ToShortDateString();
			this.txtSummary.Value = this.modelRepair.RepairMarks.ToString();
			this.modelreptype = this.bllreptype.GetModel(this.modelRepair.RepairTypeID.Value);
			if (this.modelreptype != null)
			{
				this.ddlStyle.SelectedValue = this.modelreptype.StyleID.ToString();
				if (this.modelreptype.StyleID == 1)
				{
					this.radRepairTypeList1.SelectedValue = this.modelRepair.RepairTypeID.ToString();
				}
				else if (this.modelreptype.StyleID == 2)
				{
					this.radRepairTypeList2.SelectedValue = this.modelRepair.RepairTypeID.ToString();
				}
			}
			this.txtPlace.Value = this.modelRepair.Place;
			this.hidImgList.Value = this.modelRepair.RepairImg;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0002D258 File Offset: 0x0002B458
		private void GoodsRepairApply(OA.Model.OA_Goods_Repair model)
		{
			string str = (this.ddlStyle.SelectedValue == "1") ? this.radRepairTypeList1.SelectedItem.Text : this.radRepairTypeList2.SelectedItem.Text;
			string text = "ColumnID=" + base.modelAreaUser.ColumnID;
			if (this.ddlStyle.SelectedValue == "1")
			{
				text = text + " and o.Type=" + 12;
			}
			else
			{
				text = text + " and o.Type=" + 22;
			}
			DataSet listByUser = new OA.BLL.OA_Goods_UserConfig().GetListByUser(text);
			if (listByUser != null && listByUser.Tables.Count > 0 && listByUser.Tables[0].Rows.Count > 0)
			{
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				string text2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				string text3 = string.Empty;
				int num = 0;
				foreach (object obj in listByUser.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					text3 = text3 + dataRow["UserName"].ToString() + "|";
					if (num % 100 == 0 || num == listByUser.Tables[0].Rows.Count)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						text3 = text3.Substring(0, text3.Length - 1);
						qyArticlesNews.title = this.modelRepair.UserName + "申请维修" + str + "，待审核！";
						qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/repair.png";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							base.Request.Url.Authority,
							"/m/oa/goods/goods_repair_detail.html?category=oa&MenuId=",
							text2,
							"&id=",
							model.RepairID
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = text3;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						text3 = "";
					}
				}
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0002D54C File Offset: 0x0002B74C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["repairId"]))
			{
				this.modelRepair = new OA.Model.OA_Goods_Repair();
				string autoNumber = OA.Common.GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
				this.modelRepair.RepairNo = autoNumber;
				this.modelRepair.CreateUser = new Guid(base.UserId);
				this.modelRepair.AreaId = new int?(base.modelAreaUser.ColumnID);
				this.modelRepair.AreaPath = base.modelAreaUser.ColumnPath;
			}
			else
			{
				this.modelRepair = this.bllRepair.GetModel(int.Parse(base.Request.QueryString["repairId"]));
			}
			this.modelRepair.CreateTime = new DateTime?(DateTime.Now);
			this.modelRepair.UserName = this.txtShenGouName.Value;
			List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
			if (modelByUserId != null && modelByUserId.Count > 0)
			{
				this.modelRepair.DeptID = new int?(modelByUserId[0].ID);
				this.modelRepair.DeptName = modelByUserId[0].DeptName;
			}
			this.modelRepair.RepairName = this.txtName.Value;
			this.modelRepair.PlanTime = new DateTime?(DateTime.Parse(this.txtJiHua.Value));
			this.modelRepair.RepairMarks = this.txtSummary.Value;
			this.modelRepair.Status = new int?(0);
			this.modelRepair.IsCheck = false;
			this.modelRepair.IsMaintenance = false;
			if (this.ddlStyle.SelectedValue == "1")
			{
				this.modelRepair.RepairTypeID = new int?(int.Parse(this.radRepairTypeList1.SelectedValue));
			}
			else
			{
				this.modelRepair.RepairTypeID = new int?(int.Parse(this.radRepairTypeList2.SelectedValue));
			}
			this.modelRepair.Place = this.txtPlace.Value;
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(this.hidImgList.Value))
			{
				string[] array = this.hidImgList.Value.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					string path = base.Server.MapPath(text);
					if (System.IO.File.Exists(path))
					{
						string extension = Path.GetExtension(path);
						if (extension == ".gif" || extension == ".jpg" || extension == ".png")
						{
							list.Add(text);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				this.modelRepair.RepairImg = string.Join("|", list);
			}
			if (string.IsNullOrEmpty(base.Request.QueryString["repairId"]))
			{
				int repairID = this.bllRepair.Add(this.modelRepair);
				this.modelRepair.RepairID = repairID;
				this.GoodsRepairApply(this.modelRepair);
			}
			else
			{
				this.bllRepair.Update(this.modelRepair);
				int repairID = this.modelRepair.RepairID;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "ShowMessage();");
		}

		// Token: 0x0400044D RID: 1101
		private OA.BLL.OA_Goods_Repair bllRepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x0400044E RID: 1102
		private OA.Model.OA_Goods_Repair modelRepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x0400044F RID: 1103
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000450 RID: 1104
		private OA.Model.OA_Goods_RepairType modelreptype = new OA.Model.OA_Goods_RepairType();

		// Token: 0x04000451 RID: 1105
		private OA.BLL.OA_Goods_RepairType bllreptype = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x04000452 RID: 1106
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x04000453 RID: 1107
		private aspnet_Modules_m bllmodule_m = new aspnet_Modules_m();

		// Token: 0x04000454 RID: 1108
		private string style = "";

		// Token: 0x04000455 RID: 1109
		protected HtmlForm form1;

		// Token: 0x04000456 RID: 1110
		protected Literal Literal1;

		// Token: 0x04000457 RID: 1111
		protected HtmlInputText txtApplyNo;

		// Token: 0x04000458 RID: 1112
		protected HtmlInputText txtName;

		// Token: 0x04000459 RID: 1113
		protected HtmlInputText txtTime;

		// Token: 0x0400045A RID: 1114
		protected HtmlInputText txtPlace;

		// Token: 0x0400045B RID: 1115
		protected HtmlInputText txtShenGouName;

		// Token: 0x0400045C RID: 1116
		protected HtmlInputHidden hdShenGouUserId;

		// Token: 0x0400045D RID: 1117
		protected HtmlInputText txtDeptName;

		// Token: 0x0400045E RID: 1118
		protected HtmlInputText txtJiHua;

		// Token: 0x0400045F RID: 1119
		protected DropDownList ddlStyle;

		// Token: 0x04000460 RID: 1120
		protected RadioButtonList radRepairTypeList1;

		// Token: 0x04000461 RID: 1121
		protected RadioButtonList radRepairTypeList2;

		// Token: 0x04000462 RID: 1122
		protected HtmlInputText txtSummary;

		// Token: 0x04000463 RID: 1123
		protected HiddenField hidImgList;

		// Token: 0x04000464 RID: 1124
		protected Button btnSubmit;
	}
}
