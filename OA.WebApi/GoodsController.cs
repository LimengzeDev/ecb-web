using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Http;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;

namespace OA.WebApi
{
	// Token: 0x02000004 RID: 4
	public class GoodsController : BaseController
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002368 File Offset: 0x00000568
		[ActionName("goodslist")]
		[HttpGet]
		public string GetGoodsList(string user, string d)
		{
			Guid userId;
			Guid.TryParse(user, out userId);
			int.TryParse(d, out this._page);
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetGoodsList(userId);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023AC File Offset: 0x000005AC
		[HttpPost]
		[ActionName("goodslist")]
		public string GongWenSearch(BaseController.SearchForm search)
		{
			this._strWhere = "GoodsName LIKE '%" + search.KeyWord + "%'";
			Guid userId;
			Guid.TryParse(search.UserId, out userId);
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetGoodsList(userId);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002404 File Offset: 0x00000604
		[NonAction]
		private string GetGoodsList(Guid userId)
		{
			GoodsController.GoodsList goodsList = new GoodsController.GoodsList();
			this._strWhere = this._strWhere + " and AreaId=" + base.GetColumnID(userId.ToString());
			IList<GoodsController.GoodsModel> list = new List<GoodsController.GoodsModel>();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_GoodsInfo", this._pageSize, this._page, "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					GoodsController.GoodsModel goodsModel = new GoodsController.GoodsModel();
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					if (this.modelGoodsInfo != null)
					{
						goodsModel.GoodsID = this.modelGoodsInfo.GoodsID.ToString();
						goodsModel.GoodPrice = this.modelGoodsInfo.GoodPrice.Value.ToString();
						goodsModel.No = this.modelGoodsInfo.GoodsNo;
						goodsModel.GoodsName = this.modelGoodsInfo.GoodsName;
						goodsModel.GoodsCount = this.modelGoodsInfo.GoodsCount.Value.ToString();
						list.Add(goodsModel);
					}
				}
				catch (Exception)
				{
				}
			}
			goodsList.GoodsInfo = list;
			goodsList.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_GoodsInfo", this._strWhere);
			goodsList.totalPages = (goodsList.totalCount + this._pageSize - 1) / this._pageSize;
			if (goodsList.totalPages == 0)
			{
				goodsList.totalCount = 0;
				goodsList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(goodsList);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000025F4 File Offset: 0x000007F4
		[ActionName("goodsinfo")]
		[HttpGet]
		public string GetGoodsInfo(string id)
		{
			GoodsController.GoodsModel goodsModel = new GoodsController.GoodsModel();
			if (!string.IsNullOrEmpty(id))
			{
				this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(id));
				if (this.modelGoodsInfo != null)
				{
					goodsModel.GoodsID = this.modelGoodsInfo.GoodsID.ToString();
					goodsModel.GoodPrice = this.modelGoodsInfo.GoodPrice.Value.ToString();
					goodsModel.No = this.modelGoodsInfo.GoodsNo;
					goodsModel.GoodsName = this.modelGoodsInfo.GoodsName;
					goodsModel.GoodsCount = this.modelGoodsInfo.GoodsCount.Value.ToString();
					goodsModel.Specification = this.modelGoodsInfo.Specification;
					goodsModel.JiLiang = this.modelGoodsInfo.Unit;
					goodsModel.State = this.modelGoodsInfo.State.ToString();
					goodsModel.Beizhu = this.modelGoodsInfo.Summary;
				}
			}
			return JsonConvert.SerializeObject(goodsModel);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000270C File Offset: 0x0000090C
		[ActionName("goodscu")]
		[HttpPost]
		public string GoodsInfoCu(GoodsController.GoodsModel goods)
		{
			string result = "";
			try
			{
				if (goods.GoodsID != null && goods.GoodsID != "")
				{
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(goods.GoodsID));
					decimal value = this.modelGoodsInfo.GoodPrice.Value;
					this.modelGoodsInfo.GoodsName = goods.GoodsName;
					this.modelGoodsInfo.Specification = goods.Specification;
					this.modelGoodsInfo.GoodsCount = new int?(int.Parse(goods.GoodsCount));
					this.modelGoodsInfo.GoodPrice = new decimal?(decimal.Parse(goods.GoodPrice));
					this.modelGoodsInfo.State = new int?(int.Parse(goods.State));
					this.modelGoodsInfo.UpdateTime = new DateTime?(DateTime.Now);
					this.modelGoodsInfo.UpdateUser = new Guid(goods.UserId);
					this.modelGoodsInfo.Unit = goods.JiLiang;
					this.bllGoodsInfo.Update(this.modelGoodsInfo);
					result = "修改成功";
				}
				else
				{
					this.modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();
					this.modelGoodsInfo.GoodsNo = goods.No;
					this.modelGoodsInfo.GoodsName = goods.GoodsName;
					this.modelGoodsInfo.Specification = goods.Specification;
					this.modelGoodsInfo.GoodsCount = new int?(int.Parse(goods.GoodsCount));
					this.modelGoodsInfo.GoodPrice = new decimal?(decimal.Parse(goods.GoodPrice));
					this.modelGoodsInfo.CreateTime = new DateTime?(DateTime.Now);
					this.modelGoodsInfo.CreateUser = new Guid(goods.UserId);
					this.modelGoodsInfo.State = new int?(int.Parse(goods.State));
					this.modelGoodsInfo.Summary = goods.Beizhu;
					this.modelGoodsInfo.Unit = goods.JiLiang;
					this.modelGoodsInfo.AreaID = new int?(base.GetColumnID(goods.UserId));
					this.modelGoodsInfo.AreaPath = base.GetColumnPath(goods.UserId);
					this.bllGoodsInfo.Add(this.modelGoodsInfo);
					result = "success";
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000298C File Offset: 0x00000B8C
		[HttpGet]
		[ActionName("goodsrepairdetail")]
		public string GoodsRepairDetai(string id)
		{
			string result = "";
			int repairID;
			if (!string.IsNullOrEmpty(id) && int.TryParse(id, out repairID))
			{
				this.modelRepair = this.bllRepair.GetModel(repairID);
				if (this.modelRepair != null)
				{
					OA.BLL.OA_Goods_RepairType oa_Goods_RepairType = new OA.BLL.OA_Goods_RepairType();
					result = JsonConvert.SerializeObject(new Dictionary<string, string>
					{
						{
							"RepairNo",
							this.modelRepair.RepairNo
						},
						{
							"RepairWuPin",
							oa_Goods_RepairType.GetModel(this.modelRepair.RepairTypeID.Value).TypeName
						},
						{
							"CreateTime",
							this.modelRepair.CreateTime.Value.ToString("yyyy-MM-dd")
						},
						{
							"Place",
							this.modelRepair.Place
						},
						{
							"CreatorName",
							this.modelRepair.UserName
						},
						{
							"CreatorPhone",
							this.modelRepair.CreatorPhone
						},
						{
							"DeptName",
							this.modelRepair.DeptName
						},
						{
							"PlanTime",
							this.modelRepair.PlanTime.Value.ToString("yyyy-MM-dd")
						},
						{
							"MaintenanceName",
							this.modelRepair.MaintenanceName
						},
						{
							"MaintenancePhone",
							this.modelRepair.MaintenancePhone
						},
						{
							"RepairMarks",
							this.modelRepair.RepairMarks
						}
					});
				}
			}
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002B1C File Offset: 0x00000D1C
		[HttpGet]
		[ActionName("goodsrepair")]
		public string GoodsRepair()
		{
			return GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002B40 File Offset: 0x00000D40
		[ActionName("goodsrepair")]
		[HttpGet]
		public string GoodsRepair(string id)
		{
			this._strWhere = "columnid=" + id;
			this.sb = new StringBuilder();
			foreach (object obj in new OA.BLL.OA_Goods_RepairType().GetList(0, this._strWhere, "SortID").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.sb.Append("<label class=\"label_c3\">");
				this.sb.AppendFormat("<input type=\"radio\" id=\"radio_set_{0}\" name=\"radio-1-set\" class=\"radio_c3\" value=\"{1}\" wupin=\"{2}\">", dataRow["TypeID"].ToString(), dataRow["TypeID"].ToString(), dataRow["TypeName"].ToString());
				this.sb.AppendFormat("<span for=\"radio_set_{0}\" class=\"radioInput_c3\"></span>{1}", dataRow["TypeID"].ToString(), dataRow["TypeName"].ToString());
				this.sb.Append("</label>");
			}
			return this.sb.ToString();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002C74 File Offset: 0x00000E74
		[HttpPost]
		[ActionName("goodsrepair")]
		public string GoodsRepair(GoodsController.GoodsRepairModel gr)
		{
			string result = "";
			try
			{
				string id = gr.ID;
				if (id == null)
				{
					this.modelRepair = new OA.Model.OA_Goods_Repair();
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
					this.modelRepair.RepairNo = autoNumber;
					this.modelRepair.CreateUser = new Guid(gr.UserId);
				}
				else
				{
					this.modelRepair = this.bllRepair.GetModel(int.Parse(id));
				}
				this.modelRepair.CreateTime = new DateTime?(DateTime.Now);
				this.modelRepair.UserName = gr.UserName;
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(gr.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.modelRepair.DeptID = new int?(modelByUserId[0].ID);
					this.modelRepair.DeptName = modelByUserId[0].DeptName;
				}
				this.modelRepair.RepairName = gr.RepairName;
				this.modelRepair.PlanTime = new DateTime?(DateTime.Parse(gr.JihuaDate));
				this.modelRepair.RepairMarks = gr.Remark;
				this.modelRepair.Status = new int?(0);
				this.modelRepair.IsCheck = false;
				this.modelRepair.IsMaintenance = false;
				this.modelRepair.RepairTypeID = new int?(int.Parse(gr.WuPin));
				this.modelRepair.AreaId = new int?(base.GetColumnID(gr.UserId));
				this.modelRepair.AreaPath = base.GetColumnPath(gr.UserId);
				this.modelRepair.Place = gr.Place;
				if (id == null)
				{
					int num = this.bllRepair.Add(this.modelRepair);
					if (num > 0)
					{
						this.modelRepair.RepairID = num;
					}
				}
				else
				{
					this.bllRepair.Update(this.modelRepair);
				}
				int value = 0;
				decimal value2 = 0m;
				this.modelRepair.TotalCount = new int?(value);
				this.modelRepair.TotalPrice = new decimal?(value2);
				this.bllRepair.Update(this.modelRepair);
				result = "success";
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002EDC File Offset: 0x000010DC
		[HttpGet]
		[ActionName("goodsrepairlist")]
		public string GetGoodsRepairList(string user, int d)
		{
			Guid userId;
			Guid.TryParse(user, out userId);
			this._page = d;
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetGoodsRepairList(userId, "");
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002F20 File Offset: 0x00001120
		[HttpPost]
		[ActionName("goodsrepairlist")]
		public string GetGoodsRepairList(GoodsController.SearchInfo search)
		{
			Guid userId;
			Guid.TryParse(search.UserId, out userId);
			this._page = search.Page;
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetGoodsRepairList(userId, search.KeyWord);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002F70 File Offset: 0x00001170
		private string GetGoodsRepairList(Guid userId, string keyword = "")
		{
			GoodsController.GoodsRepairList goodsRepairList = new GoodsController.GoodsRepairList();
			this._strWhere = "a.CreateUser='" + userId + "'";
			if (!string.IsNullOrEmpty(keyword))
			{
				this._strWhere = this._strWhere + " and  b.TypeName like '" + keyword + "%'";
			}
			this._strWhere += " and a.RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
			this._orderCondition = "RepairNo desc";
			this._field = "b.TypeName,a.*";
			IList<GoodsController.GoodsRepairStatus> list = new List<GoodsController.GoodsRepairStatus>();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_Repair a left join OA_Goods_RepairType b on a.RepairTypeID=b.TypeID", this._pageSize, this._page, this._field, this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					new OA.BLL.OA_Goods_RepairType();
					list.Add(new GoodsController.GoodsRepairStatus
					{
						RepairID = dataRow["RepairID"].ToString(),
						RepairWuPin = dataRow["TypeName"].ToString(),
						Status = this.bllRepair.GetStatus(dataRow["Status"].ToString(), true),
						RepairTime = dataRow["CreateTime"].ToString(),
						MaintenanceName = dataRow["MaintenanceName"].ToString(),
						MaintenancePhone = dataRow["MaintenancePhone"].ToString(),
						CreatorUserId = dataRow["CreateUser"].ToString()
					});
				}
				catch (Exception)
				{
				}
			}
			goodsRepairList.GoodsRepairInfo = list;
			goodsRepairList.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_Repair a left join OA_Goods_RepairType b on a.RepairTypeID=b.TypeID", this._strWhere);
			goodsRepairList.totalPages = (goodsRepairList.totalCount + this._pageSize - 1) / this._pageSize;
			if (goodsRepairList.totalPages == 0)
			{
				goodsRepairList.totalCount = 0;
				goodsRepairList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(goodsRepairList);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003198 File Offset: 0x00001398
		[HttpGet]
		[ActionName("goodsmanager")]
		public string RepairListManager(string user, int d)
		{
			Guid userId;
			Guid.TryParse(user, out userId);
			this._page = d;
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetRepairList(userId, GoodsController.GetRepairType.Manager, "");
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000031DC File Offset: 0x000013DC
		[ActionName("goodsmanager")]
		[HttpPost]
		public string RepairListManager(GoodsController.SearchInfo search)
		{
			Guid userId;
			Guid.TryParse(search.UserId, out userId);
			this._page = search.Page;
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetRepairList(userId, GoodsController.GetRepairType.Manager, search.KeyWord);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000322C File Offset: 0x0000142C
		[HttpPost]
		[ActionName("goodsrepaircheck")]
		public string RepairCheck(GoodsController.GoodsRepairCheck repairCheck)
		{
			this.modelRepair = this.bllRepair.GetModel(int.Parse(repairCheck.RepairId));
			bool flag;
			if (repairCheck.Check)
			{
				this.modelRepair.IsCheck = true;
				this.modelRepair.Status = new int?(1);
				this.modelRepair.CheckTime = new DateTime?(DateTime.Now);
				this.modelRepair.Remark = repairCheck.Remark;
				this.modelRepair.MaintenanceName = repairCheck.MaintenanceName;
				this.modelRepair.MaintenancePhone = repairCheck.MaintenancePhone;
				this.modelRepair.MaintenanceUserId = new Guid(repairCheck.MaintenanceUserId);
				flag = this.bllRepair.Update(this.modelRepair);
			}
			else
			{
				this.modelRepair.IsCheck = false;
				this.modelRepair.Status = new int?(-1);
				this.modelRepair.CheckTime = new DateTime?(DateTime.Now);
				this.modelRepair.Remark = repairCheck.Remark;
				this.modelRepair.MaintenanceName = "";
				this.modelRepair.MaintenancePhone = "";
				this.modelRepair.MaintenanceUserId = Guid.Empty;
				flag = this.bllRepair.Update(this.modelRepair);
			}
			if (flag)
			{
				return "success";
			}
			return "false";
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003388 File Offset: 0x00001588
		private string GetRepairList(Guid userId, GoodsController.GetRepairType type, string keyword = "")
		{
			int columnID = base.GetColumnID(userId.ToString());
			GoodsController.GoodsRepairList goodsRepairList = new GoodsController.GoodsRepairList();
			switch (type)
			{
			case GoodsController.GetRepairType.Manager:
				this._strWhere = "a.AreaId=" + columnID.ToString();
				break;
			case GoodsController.GetRepairType.Fix:
				this._strWhere = "a.MaintenanceUserId='" + userId + "' and a.Status not in (-1,0) ";
				break;
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				this._strWhere = this._strWhere + " and  b.TypeName like '" + keyword + "%'";
			}
			this._strWhere += " and a.RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
			this._orderCondition = "RepairNo desc";
			this._field = "b.TypeName,a.*";
			IList<GoodsController.GoodsRepairStatus> list = new List<GoodsController.GoodsRepairStatus>();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_Repair a left join OA_Goods_RepairType b on a.RepairTypeID=b.TypeID", this._pageSize, this._page, this._field, this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					new OA.BLL.OA_Goods_RepairType();
					list.Add(new GoodsController.GoodsRepairStatus
					{
						RepairID = dataRow["RepairID"].ToString(),
						RepairWuPin = dataRow["TypeName"].ToString(),
						StatusCode = dataRow["Status"].ToString(),
						Place = dataRow["Place"].ToString(),
						Status = this.bllRepair.GetStatus(dataRow["Status"].ToString(), true),
						RepairTime = dataRow["CreateTime"].ToString(),
						MaintenanceName = dataRow["MaintenanceName"].ToString(),
						MaintenancePhone = dataRow["MaintenancePhone"].ToString(),
						CreatorUserId = dataRow["CreateUser"].ToString()
					});
				}
				catch (Exception)
				{
				}
			}
			goodsRepairList.GoodsRepairInfo = list;
			goodsRepairList.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_Repair a left join OA_Goods_RepairType b on a.RepairTypeID=b.TypeID", this._strWhere);
			goodsRepairList.totalPages = (goodsRepairList.totalCount + this._pageSize - 1) / this._pageSize;
			if (goodsRepairList.totalPages == 0)
			{
				goodsRepairList.totalCount = 0;
				goodsRepairList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(goodsRepairList);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003648 File Offset: 0x00001848
		[ActionName("goodsrepairfixer")]
		[HttpGet]
		public string GetRepairListByFix(string user, int d)
		{
			Guid userId;
			Guid.TryParse(user, out userId);
			this._page = d;
			if (userId.Equals(new Guid("00000000-0000-0000-0000-000000000000")))
			{
				return "{\"error\" : \"调用该方法需要您登录。\"}";
			}
			return this.GetRepairList(userId, GoodsController.GetRepairType.Fix, "");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000368C File Offset: 0x0000188C
		[ActionName("goodsrepairfixer")]
		[HttpPost]
		public string RepariFixed(GoodsController.GoodsFix goodsfix)
		{
			this.modelRepair = this.bllRepair.GetModel(int.Parse(goodsfix.RepairId));
			this.modelRepair.Status = new int?(2);
			this.modelRepair.MaintenanceResult = goodsfix.FixResult;
			this.modelRepair.MaintenanceDesc = goodsfix.MaintenanceDesc;
			this.modelRepair.IsMaintenance = true;
			this.modelRepair.MaintenanceDate = new DateTime?(DateTime.Now);
			bool flag = this.bllRepair.Update(this.modelRepair);
			if (flag)
			{
				return "{\"code\" : \"ok\",\"msg\":\"保存成功！\"}";
			}
			return "{\"code\" : \"error\",\"msg\":\"保存失败！\"}";
		}

		// Token: 0x04000005 RID: 5
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000006 RID: 6
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000007 RID: 7
		private OA.BLL.OA_Goods_Repair bllRepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x04000008 RID: 8
		private OA.Model.OA_Goods_Repair modelRepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x04000009 RID: 9
		private OA.BLL.OA_Goods_RepairInfos bllrepairinfo = new OA.BLL.OA_Goods_RepairInfos();

		// Token: 0x0400000A RID: 10
		private OA.Model.OA_Goods_RepairInfos modelrepairinfo = new OA.Model.OA_Goods_RepairInfos();

		// Token: 0x0400000B RID: 11
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x0400000C RID: 12
		private string _strWhere = "1=1";

		// Token: 0x0400000D RID: 13
		private string _orderCondition = "";

		// Token: 0x0400000E RID: 14
		private string _field = "";

		// Token: 0x0400000F RID: 15
		private int _page = 1;

		// Token: 0x04000010 RID: 16
		private int _pageSize = 5;

		// Token: 0x04000011 RID: 17
		private StringBuilder sb = new StringBuilder();

		// Token: 0x02000005 RID: 5
		private enum GetRepairType
		{
			// Token: 0x04000013 RID: 19
			Apply = 1,
			// Token: 0x04000014 RID: 20
			Manager,
			// Token: 0x04000015 RID: 21
			Fix
		}

		// Token: 0x02000006 RID: 6
		public class GoodsList
		{
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600001F RID: 31 RVA: 0x000037C6 File Offset: 0x000019C6
			// (set) Token: 0x06000020 RID: 32 RVA: 0x000037CE File Offset: 0x000019CE
			public IList<GoodsController.GoodsModel> GoodsInfo { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000021 RID: 33 RVA: 0x000037D7 File Offset: 0x000019D7
			// (set) Token: 0x06000022 RID: 34 RVA: 0x000037DF File Offset: 0x000019DF
			public int totalPages { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000023 RID: 35 RVA: 0x000037E8 File Offset: 0x000019E8
			// (set) Token: 0x06000024 RID: 36 RVA: 0x000037F0 File Offset: 0x000019F0
			public int totalCount { get; set; }
		}

		// Token: 0x02000007 RID: 7
		public class GoodsModel
		{
			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000026 RID: 38 RVA: 0x00003801 File Offset: 0x00001A01
			// (set) Token: 0x06000027 RID: 39 RVA: 0x00003809 File Offset: 0x00001A09
			public string GoodsID { get; set; }

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000028 RID: 40 RVA: 0x00003812 File Offset: 0x00001A12
			// (set) Token: 0x06000029 RID: 41 RVA: 0x0000381A File Offset: 0x00001A1A
			public string No { get; set; }

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x0600002A RID: 42 RVA: 0x00003823 File Offset: 0x00001A23
			// (set) Token: 0x0600002B RID: 43 RVA: 0x0000382B File Offset: 0x00001A2B
			public string GoodsName { get; set; }

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600002C RID: 44 RVA: 0x00003834 File Offset: 0x00001A34
			// (set) Token: 0x0600002D RID: 45 RVA: 0x0000383C File Offset: 0x00001A3C
			public string Specification { get; set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600002E RID: 46 RVA: 0x00003845 File Offset: 0x00001A45
			// (set) Token: 0x0600002F RID: 47 RVA: 0x0000384D File Offset: 0x00001A4D
			public string JiLiang { get; set; }

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000030 RID: 48 RVA: 0x00003856 File Offset: 0x00001A56
			// (set) Token: 0x06000031 RID: 49 RVA: 0x0000385E File Offset: 0x00001A5E
			public string GoodsCount { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000032 RID: 50 RVA: 0x00003867 File Offset: 0x00001A67
			// (set) Token: 0x06000033 RID: 51 RVA: 0x0000386F File Offset: 0x00001A6F
			public string GoodPrice { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000034 RID: 52 RVA: 0x00003878 File Offset: 0x00001A78
			// (set) Token: 0x06000035 RID: 53 RVA: 0x00003880 File Offset: 0x00001A80
			public string State { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000036 RID: 54 RVA: 0x00003889 File Offset: 0x00001A89
			// (set) Token: 0x06000037 RID: 55 RVA: 0x00003891 File Offset: 0x00001A91
			public string Beizhu { get; set; }

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000038 RID: 56 RVA: 0x0000389A File Offset: 0x00001A9A
			// (set) Token: 0x06000039 RID: 57 RVA: 0x000038A2 File Offset: 0x00001AA2
			public string UserId { get; set; }
		}

		// Token: 0x02000008 RID: 8
		public class GoodsRepairList
		{
			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600003B RID: 59 RVA: 0x000038B3 File Offset: 0x00001AB3
			// (set) Token: 0x0600003C RID: 60 RVA: 0x000038BB File Offset: 0x00001ABB
			public IList<GoodsController.GoodsRepairStatus> GoodsRepairInfo { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600003D RID: 61 RVA: 0x000038C4 File Offset: 0x00001AC4
			// (set) Token: 0x0600003E RID: 62 RVA: 0x000038CC File Offset: 0x00001ACC
			public int totalPages { get; set; }

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600003F RID: 63 RVA: 0x000038D5 File Offset: 0x00001AD5
			// (set) Token: 0x06000040 RID: 64 RVA: 0x000038DD File Offset: 0x00001ADD
			public int totalCount { get; set; }
		}

		// Token: 0x02000009 RID: 9
		public class GoodsRepairStatus
		{
			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000042 RID: 66 RVA: 0x000038EE File Offset: 0x00001AEE
			// (set) Token: 0x06000043 RID: 67 RVA: 0x000038F6 File Offset: 0x00001AF6
			public string RepairID { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000044 RID: 68 RVA: 0x000038FF File Offset: 0x00001AFF
			// (set) Token: 0x06000045 RID: 69 RVA: 0x00003907 File Offset: 0x00001B07
			public string RepairWuPin { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000046 RID: 70 RVA: 0x00003910 File Offset: 0x00001B10
			// (set) Token: 0x06000047 RID: 71 RVA: 0x00003918 File Offset: 0x00001B18
			public string Status { get; set; }

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000048 RID: 72 RVA: 0x00003921 File Offset: 0x00001B21
			// (set) Token: 0x06000049 RID: 73 RVA: 0x00003929 File Offset: 0x00001B29
			public string StatusCode { get; set; }

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x0600004A RID: 74 RVA: 0x00003932 File Offset: 0x00001B32
			// (set) Token: 0x0600004B RID: 75 RVA: 0x0000393A File Offset: 0x00001B3A
			public string RepairTime { get; set; }

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600004C RID: 76 RVA: 0x00003943 File Offset: 0x00001B43
			// (set) Token: 0x0600004D RID: 77 RVA: 0x0000394B File Offset: 0x00001B4B
			public string MaintenanceName { get; set; }

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600004E RID: 78 RVA: 0x00003954 File Offset: 0x00001B54
			// (set) Token: 0x0600004F RID: 79 RVA: 0x0000395C File Offset: 0x00001B5C
			public string MaintenancePhone { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000050 RID: 80 RVA: 0x00003965 File Offset: 0x00001B65
			// (set) Token: 0x06000051 RID: 81 RVA: 0x0000396D File Offset: 0x00001B6D
			public string Place { get; set; }

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000052 RID: 82 RVA: 0x00003976 File Offset: 0x00001B76
			// (set) Token: 0x06000053 RID: 83 RVA: 0x0000397E File Offset: 0x00001B7E
			public string CreatorUserId { get; set; }
		}

		// Token: 0x0200000A RID: 10
		public class GoodsRepairModel
		{
			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000055 RID: 85 RVA: 0x0000398F File Offset: 0x00001B8F
			// (set) Token: 0x06000056 RID: 86 RVA: 0x00003997 File Offset: 0x00001B97
			public string ID { get; set; }

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000057 RID: 87 RVA: 0x000039A0 File Offset: 0x00001BA0
			// (set) Token: 0x06000058 RID: 88 RVA: 0x000039A8 File Offset: 0x00001BA8
			public string No { get; set; }

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000059 RID: 89 RVA: 0x000039B1 File Offset: 0x00001BB1
			// (set) Token: 0x0600005A RID: 90 RVA: 0x000039B9 File Offset: 0x00001BB9
			public string RepairName { get; set; }

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600005B RID: 91 RVA: 0x000039C2 File Offset: 0x00001BC2
			// (set) Token: 0x0600005C RID: 92 RVA: 0x000039CA File Offset: 0x00001BCA
			public string BxDate { get; set; }

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600005D RID: 93 RVA: 0x000039D3 File Offset: 0x00001BD3
			// (set) Token: 0x0600005E RID: 94 RVA: 0x000039DB File Offset: 0x00001BDB
			public string UserName { get; set; }

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600005F RID: 95 RVA: 0x000039E4 File Offset: 0x00001BE4
			// (set) Token: 0x06000060 RID: 96 RVA: 0x000039EC File Offset: 0x00001BEC
			public string DeptName { get; set; }

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000061 RID: 97 RVA: 0x000039F5 File Offset: 0x00001BF5
			// (set) Token: 0x06000062 RID: 98 RVA: 0x000039FD File Offset: 0x00001BFD
			public string JihuaDate { get; set; }

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000063 RID: 99 RVA: 0x00003A06 File Offset: 0x00001C06
			// (set) Token: 0x06000064 RID: 100 RVA: 0x00003A0E File Offset: 0x00001C0E
			public string Remark { get; set; }

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000065 RID: 101 RVA: 0x00003A17 File Offset: 0x00001C17
			// (set) Token: 0x06000066 RID: 102 RVA: 0x00003A1F File Offset: 0x00001C1F
			public string CheckUser { get; set; }

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000067 RID: 103 RVA: 0x00003A28 File Offset: 0x00001C28
			// (set) Token: 0x06000068 RID: 104 RVA: 0x00003A30 File Offset: 0x00001C30
			public string WuPin { get; set; }

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000069 RID: 105 RVA: 0x00003A39 File Offset: 0x00001C39
			// (set) Token: 0x0600006A RID: 106 RVA: 0x00003A41 File Offset: 0x00001C41
			public string UserId { get; set; }

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00003A4A File Offset: 0x00001C4A
			// (set) Token: 0x0600006C RID: 108 RVA: 0x00003A52 File Offset: 0x00001C52
			public string Place { get; set; }
		}

		// Token: 0x0200000B RID: 11
		public class SearchInfo
		{
			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600006E RID: 110 RVA: 0x00003A63 File Offset: 0x00001C63
			// (set) Token: 0x0600006F RID: 111 RVA: 0x00003A6B File Offset: 0x00001C6B
			public string KeyWord { get; set; }

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000070 RID: 112 RVA: 0x00003A74 File Offset: 0x00001C74
			// (set) Token: 0x06000071 RID: 113 RVA: 0x00003A7C File Offset: 0x00001C7C
			public string UserId { get; set; }

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x06000072 RID: 114 RVA: 0x00003A85 File Offset: 0x00001C85
			// (set) Token: 0x06000073 RID: 115 RVA: 0x00003A8D File Offset: 0x00001C8D
			public int Page { get; set; }
		}

		// Token: 0x0200000C RID: 12
		public class GoodsRepairCheck
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000075 RID: 117 RVA: 0x00003A9E File Offset: 0x00001C9E
			// (set) Token: 0x06000076 RID: 118 RVA: 0x00003AA6 File Offset: 0x00001CA6
			public string RepairId { get; set; }

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000077 RID: 119 RVA: 0x00003AAF File Offset: 0x00001CAF
			// (set) Token: 0x06000078 RID: 120 RVA: 0x00003AB7 File Offset: 0x00001CB7
			public bool Check { get; set; }

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000079 RID: 121 RVA: 0x00003AC0 File Offset: 0x00001CC0
			// (set) Token: 0x0600007A RID: 122 RVA: 0x00003AC8 File Offset: 0x00001CC8
			public string MaintenanceName { get; set; }

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x0600007B RID: 123 RVA: 0x00003AD1 File Offset: 0x00001CD1
			// (set) Token: 0x0600007C RID: 124 RVA: 0x00003AD9 File Offset: 0x00001CD9
			public string MaintenancePhone { get; set; }

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x0600007D RID: 125 RVA: 0x00003AE2 File Offset: 0x00001CE2
			// (set) Token: 0x0600007E RID: 126 RVA: 0x00003AEA File Offset: 0x00001CEA
			public string MaintenanceUserId { get; set; }

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00003AF3 File Offset: 0x00001CF3
			// (set) Token: 0x06000080 RID: 128 RVA: 0x00003AFB File Offset: 0x00001CFB
			public string Remark { get; set; }

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x06000081 RID: 129 RVA: 0x00003B04 File Offset: 0x00001D04
			// (set) Token: 0x06000082 RID: 130 RVA: 0x00003B0C File Offset: 0x00001D0C
			public string CheckUserId { get; set; }
		}

		// Token: 0x0200000D RID: 13
		public class GoodsFix
		{
			// Token: 0x17000035 RID: 53
			// (get) Token: 0x06000084 RID: 132 RVA: 0x00003B1D File Offset: 0x00001D1D
			// (set) Token: 0x06000085 RID: 133 RVA: 0x00003B25 File Offset: 0x00001D25
			public string RepairId { get; set; }

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x06000086 RID: 134 RVA: 0x00003B2E File Offset: 0x00001D2E
			// (set) Token: 0x06000087 RID: 135 RVA: 0x00003B36 File Offset: 0x00001D36
			public bool FixResult { get; set; }

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000088 RID: 136 RVA: 0x00003B3F File Offset: 0x00001D3F
			// (set) Token: 0x06000089 RID: 137 RVA: 0x00003B47 File Offset: 0x00001D47
			public string MaintenanceDesc { get; set; }
		}
	}
}
