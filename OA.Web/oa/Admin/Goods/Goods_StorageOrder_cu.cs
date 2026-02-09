using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000063 RID: 99
	public class Goods_StorageOrder_cu : AdminCommonJC
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0002F004 File Offset: 0x0002D204
		protected void Page_Load(object sender, EventArgs e)
		{
			string str = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]).Substring(0, 2);
			this._redirectMenuId = DESEncrypt.Encrypt(this.bll_modules.GetList("ModuleId like '" + str + "%' and  IsShow=1 and ModuleUrl like '/oa/Admin/Goods/Goods_StorageOrder.aspx%'").Tables[0].Rows[0]["ModuleId"].ToString());
			string value = base.Request.QueryString["id"];
			string text = base.Request.QueryString["applyid"];
			string text2 = base.Request.QueryString["collectid"];
			string text3 = base.Request.QueryString["repairid"];
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(text))
				{
					this.ApplyToStorageOrder(text);
					this.orderType = "rk";
				}
				else if (!string.IsNullOrEmpty(text2))
				{
					this.CollectToStorageOrder(text2);
					this.orderType = "ck";
				}
				else if (!string.IsNullOrEmpty(text3))
				{
					this.RepairToStorageOrder(text3);
					this.orderType = "ck";
				}
				else if (!string.IsNullOrEmpty(value))
				{
					int orderId = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(orderId);
				}
				else
				{
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
					this.txtUName.Value = cname;
					this.hdUserId.Value = base.UserId;
					List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
					if (modelByUserId != null && modelByUserId.Count > 0)
					{
						this.txtDeptName.Value = modelByUserId[0].DeptName;
					}
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("KC", "OA_Goods_StorageOrder", "StorOrderNo");
					this.txtOrderNo.Value = autoNumber;
					this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
					if (!string.IsNullOrEmpty(base.Request.QueryString["type"]))
					{
						this.orderType = base.Request.QueryString["type"];
					}
					else
					{
						this.orderType = "rk";
					}
				}
				MessageBox.ResponseScript(this, "var orderType='" + this.orderType + "';");
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0002F290 File Offset: 0x0002D490
		private void ApplyToStorageOrder(string applyid)
		{
			this.modelApply = this.bllapply.GetModel(int.Parse(applyid));
			if (this.modelApply != null)
			{
				this.hdUserId.Value = this.modelcollect.CreateUser.ToString();
				this.txtUName.Value = new OA.BLL.aspnet_Users().GetCName(this.modelApply.CreateUser);
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(this.modelApply.CreateUser);
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("KC", "OA_Goods_StorageOrder", "StorOrderNo");
				this.txtOrderNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
				this.txtName.Value = this.modelApply.ApplyName + " - 入库单";
				this.Text4.Value = this.modelApply.ApplyMarks.ToString();
				int num = 0;
				foreach (object obj in this.bllappinfo.GetList("ApplyNo='" + this.modelApply.ApplyNo + "'").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					if (this.modelGoodsInfo != null)
					{
						this.sb.AppendFormat("<tr id=\"{0}\" class=\"{1}\">", "goods-item-" + num, "goods-item");
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsNo);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsName);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.Specification);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.Unit);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodPrice);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsCount);
						this.sb.AppendFormat("<td><input type=\"hidden\" name=\"h1\" value=\"{0}\" /><input type=\"text\" name=\"a1\" class=\"input-bo\"  value=\"{1}\" readonly /></td>", this.modelGoodsInfo.GoodsID, dataRow["GoodsCount"].ToString());
						this.sb.AppendFormat("<td>{0}</td>", dataRow["TotalPrice"].ToString());
						this.sb.AppendFormat("<td>-</td>", new object[0]);
					}
				}
				this.lblTotalPrice.InnerText = this.modelApply.TotalPrice.Value.ToString();
				this.AddNewItem.Visible = false;
				this.Literal1.Text = this.sb.ToString();
				OA.Model.UserInfos modelByUserId2 = this.bllUserinfo.GetModelByUserId(this.modelApply.CheckUser);
				if (modelByUserId2 != null)
				{
					this.txtCheckName.Value = modelByUserId2.TName;
					AdminHomePage.Receive receive = new AdminHomePage.Receive();
					receive.UserId = modelByUserId2.UserID.ToString();
					receive.ColumnId = modelByUserId2.ColumnId.ToString();
					receive.ColumnPath = modelByUserId2.ColumnPath;
					this.txtCheckID.Value = new JavaScriptSerializer().Serialize(receive);
				}
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0002F6A0 File Offset: 0x0002D8A0
		private void CollectToStorageOrder(string collectid)
		{
			this.modelcollect = this.bllcollect.GetModel(int.Parse(collectid));
			if (this.modelcollect != null)
			{
				this.hdUserId.Value = this.modelcollect.CreateUser.ToString();
				this.txtUName.Value = new OA.BLL.aspnet_Users().GetCName(this.modelcollect.CreateUser);
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(this.modelcollect.CreateUser);
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("KC", "OA_Goods_StorageOrder", "StorOrderNo");
				this.txtOrderNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
				this.txtName.Value = this.modelcollect.CollectName + " - 出库单";
				this.Text4.Value = this.modelcollect.CollectMarks.ToString();
				int num = 0;
				foreach (object obj in this.bllcollectinfo.GetList("CollectNo='" + this.modelcollect.CollectNo + "'").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					if (this.modelGoodsInfo != null)
					{
						this.sb.AppendFormat("<tr id=\"{0}\" class=\"{1}\">", "goods-item-" + num, "goods-item");
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsNo);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsName);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.Specification);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.Unit);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodPrice);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsCount);
						this.sb.AppendFormat("<td><input type=\"hidden\" name=\"h1\" value=\"{0}\" /><input type=\"text\" name=\"a1\" class=\"input-bo\"  value=\"{1}\" readonly /></td>", this.modelGoodsInfo.GoodsID, dataRow["GoodsCount"].ToString());
						this.sb.AppendFormat("<td>{0}</td>", dataRow["TotalPrice"].ToString());
						this.sb.AppendFormat("<td>-</td>", new object[0]);
					}
				}
				this.lblTotalPrice.InnerText = this.modelcollect.TotalPrice.Value.ToString();
				this.AddNewItem.Visible = false;
				this.Literal1.Text = this.sb.ToString();
				OA.Model.UserInfos modelByUserId2 = this.bllUserinfo.GetModelByUserId(this.modelcollect.CheckUser);
				if (modelByUserId2 != null)
				{
					this.txtCheckName.Value = modelByUserId2.TName;
					AdminHomePage.Receive receive = new AdminHomePage.Receive();
					receive.UserId = modelByUserId2.UserID.ToString();
					receive.ColumnId = modelByUserId2.ColumnId.ToString();
					receive.ColumnPath = modelByUserId2.ColumnPath;
					this.txtCheckID.Value = new JavaScriptSerializer().Serialize(receive);
				}
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0002FAB0 File Offset: 0x0002DCB0
		private void RepairToStorageOrder(string repairid)
		{
			this.modelrepair = this.bllrepair.GetModel(int.Parse(repairid));
			if (this.modelrepair != null)
			{
				this.hdUserId.Value = this.modelrepair.CreateUser.ToString();
				this.txtUName.Value = new OA.BLL.aspnet_Users().GetCName(this.modelrepair.CreateUser);
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(this.modelrepair.CreateUser);
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.txtDeptName.Value = modelByUserId[0].DeptName;
				}
				string autoNumber = GetRecordByPageOrder.GetAutoNumber("KC", "OA_Goods_StorageOrder", "StorOrderNo");
				this.txtOrderNo.Value = autoNumber;
				this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
				this.txtName.Value = this.modelrepair.RepairName + " - 出库单";
				this.Text4.Value = this.modelrepair.RepairMarks.ToString();
				int num = 0;
				foreach (object obj in this.bllrepairinfo.GetList("RepairNo='" + this.modelrepair.RepairNo + "'").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					if (this.modelGoodsInfo != null)
					{
						this.sb.AppendFormat("<tr id=\"{0}\" class=\"{1}\">", "goods-item-" + num, "goods-item");
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsNo);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsName);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.Specification);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.Unit);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodPrice);
						this.sb.AppendFormat("<td>{0}</td>", this.modelGoodsInfo.GoodsCount);
						this.sb.AppendFormat("<td><input type=\"hidden\" name=\"h1\" value=\"{0}\" /><input type=\"text\" name=\"a1\" class=\"input-bo\"  value=\"{1}\" readonly /></td>", this.modelGoodsInfo.GoodsID, dataRow["GoodsCount"].ToString());
						this.sb.AppendFormat("<td>{0}</td>", dataRow["TotalPrice"].ToString());
						this.sb.AppendFormat("<td>-</td>", new object[0]);
					}
				}
				this.lblTotalPrice.InnerText = this.modelrepair.TotalPrice.Value.ToString();
				this.AddNewItem.Visible = false;
				this.Literal1.Text = this.sb.ToString();
				OA.Model.UserInfos modelByUserId2 = this.bllUserinfo.GetModelByUserId(this.modelrepair.CheckUser);
				if (modelByUserId2 != null)
				{
					this.txtCheckName.Value = modelByUserId2.TName;
					AdminHomePage.Receive receive = new AdminHomePage.Receive();
					receive.UserId = modelByUserId2.UserID.ToString();
					receive.ColumnId = modelByUserId2.ColumnId.ToString();
					receive.ColumnPath = modelByUserId2.ColumnPath;
					this.txtCheckID.Value = new JavaScriptSerializer().Serialize(receive);
				}
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0002FEC0 File Offset: 0x0002E0C0
		private void ShowInfo(int orderId)
		{
			this.modelOrder = this.bllOrder.GetModel(orderId);
			this.txtOrderNo.Value = this.modelOrder.StorOrderNo;
			this.txtName.Value = this.modelOrder.StorOrderName;
			this.txtTime.Value = this.modelOrder.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelOrder.DeptName;
			this.txtUName.Value = this.modelOrder.UserName;
			this.txtJiHua.Value = this.modelOrder.PlanTime.Value.ToShortDateString();
			this.Text4.Value = this.modelOrder.StorOrderMarks.ToString();
			OA.Model.UserInfos modelByUserId = this.bllUserinfo.GetModelByUserId(this.modelOrder.CheckUser);
			if (modelByUserId != null)
			{
				this.txtCheckName.Value = modelByUserId.TName;
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.UserId = modelByUserId.UserID.ToString();
				receive.ColumnId = modelByUserId.ColumnId.ToString();
				receive.ColumnPath = modelByUserId.ColumnPath;
				this.txtCheckID.Value = new JavaScriptSerializer().Serialize(receive);
			}
			if (this.modelOrder.StorageType == 1)
			{
				this.orderType = "rk";
				return;
			}
			if (this.modelOrder.StorageType == 2)
			{
				this.orderType = "ck";
			}
		}

		// Token: 0x040004D4 RID: 1236
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x040004D5 RID: 1237
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x040004D6 RID: 1238
		private OA.BLL.OA_Goods_StorageOrder bllOrder = new OA.BLL.OA_Goods_StorageOrder();

		// Token: 0x040004D7 RID: 1239
		private OA.Model.OA_Goods_StorageOrder modelOrder = new OA.Model.OA_Goods_StorageOrder();

		// Token: 0x040004D8 RID: 1240
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x040004D9 RID: 1241
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x040004DA RID: 1242
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x040004DB RID: 1243
		private OA.BLL.OA_Goods_Apply bllapply = new OA.BLL.OA_Goods_Apply();

		// Token: 0x040004DC RID: 1244
		private OA.Model.OA_Goods_Apply modelApply = new OA.Model.OA_Goods_Apply();

		// Token: 0x040004DD RID: 1245
		private OA.BLL.OA_Goods_ApplyInfos bllappinfo = new OA.BLL.OA_Goods_ApplyInfos();

		// Token: 0x040004DE RID: 1246
		private OA.BLL.OA_Goods_Collect bllcollect = new OA.BLL.OA_Goods_Collect();

		// Token: 0x040004DF RID: 1247
		private OA.Model.OA_Goods_Collect modelcollect = new OA.Model.OA_Goods_Collect();

		// Token: 0x040004E0 RID: 1248
		private OA.BLL.OA_Goods_CollectInfos bllcollectinfo = new OA.BLL.OA_Goods_CollectInfos();

		// Token: 0x040004E1 RID: 1249
		private OA.BLL.OA_Goods_Repair bllrepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x040004E2 RID: 1250
		private OA.Model.OA_Goods_Repair modelrepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x040004E3 RID: 1251
		private OA.BLL.OA_Goods_RepairInfos bllrepairinfo = new OA.BLL.OA_Goods_RepairInfos();

		// Token: 0x040004E4 RID: 1252
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x040004E5 RID: 1253
		private string orderType = "";

		// Token: 0x040004E6 RID: 1254
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040004E7 RID: 1255
		public string _redirectMenuId = string.Empty;

		// Token: 0x040004E8 RID: 1256
		protected HtmlForm form1;

		// Token: 0x040004E9 RID: 1257
		protected HtmlInputText txtOrderNo;

		// Token: 0x040004EA RID: 1258
		protected HtmlInputText txtName;

		// Token: 0x040004EB RID: 1259
		protected HtmlInputText txtTime;

		// Token: 0x040004EC RID: 1260
		protected HtmlInputText txtUName;

		// Token: 0x040004ED RID: 1261
		protected HtmlInputHidden hdUserId;

		// Token: 0x040004EE RID: 1262
		protected HtmlInputText txtDeptName;

		// Token: 0x040004EF RID: 1263
		protected HtmlInputText txtJiHua;

		// Token: 0x040004F0 RID: 1264
		protected HtmlInputText Text4;

		// Token: 0x040004F1 RID: 1265
		protected HtmlInputText txtCheckName;

		// Token: 0x040004F2 RID: 1266
		protected HiddenField txtCheckID;

		// Token: 0x040004F3 RID: 1267
		protected HiddenField hidPhones;

		// Token: 0x040004F4 RID: 1268
		protected HtmlAnchor AddNewItem;

		// Token: 0x040004F5 RID: 1269
		protected Literal Literal1;

		// Token: 0x040004F6 RID: 1270
		protected HtmlGenericControl lblTotalPrice;
	}
}
