using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200005A RID: 90
	public class Payment_Orders
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x00015838 File Offset: 0x00014838
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00015858 File Offset: 0x00014858
		public bool Add(Payment_Orders model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00015878 File Offset: 0x00014878
		public bool Update(Payment_Orders model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00015898 File Offset: 0x00014898
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x000158B8 File Offset: 0x000148B8
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x000158E0 File Offset: 0x000148E0
		public Payment_Orders GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00015900 File Offset: 0x00014900
		public Payment_Orders GetModelByCache(Guid Id)
		{
			string cacheKey = "Payment_OrdersModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (Payment_Orders)obj;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001599C File Offset: 0x0001499C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x000159BC File Offset: 0x000149BC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000159DC File Offset: 0x000149DC
		public List<Payment_Orders> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00015A10 File Offset: 0x00014A10
		public List<Payment_Orders> DataTableToList(DataTable dt)
		{
			List<Payment_Orders> list = new List<Payment_Orders>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					Payment_Orders payment_Orders = this.dal.DataRowToModel(dt.Rows[i]);
					if (payment_Orders != null)
					{
						list.Add(payment_Orders);
					}
				}
			}
			return list;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00015A88 File Offset: 0x00014A88
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00015AA8 File Offset: 0x00014AA8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00015AC8 File Offset: 0x00014AC8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00015AEC File Offset: 0x00014AEC
		public DataSet GetMyOrders(Guid userId)
		{
			return this.dal.GetMyOrders(userId);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00015B0C File Offset: 0x00014B0C
		public Payment_Orders GetModel(string orderNo)
		{
			return this.dal.GetModel(orderNo);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00015B2C File Offset: 0x00014B2C
		public void ProcessOrder(string order_no, string paytype, string payaccount, string out_trade_no, string paystatus, bool ischarge)
		{
			Payment_Orders model = this.GetModel(order_no);
			aspnet_Users aspnet_Users = new aspnet_Users();
			aspnet_Applications aspnet_Applications = new aspnet_Applications();
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			if (model != null && model.Status == 0.ToString())
			{
				Guid applicationId = aspnet_Applications.GetApplicationId();
				string text = aspnet_Roles.GetRoleLevel(model.UserId);
				if (string.IsNullOrEmpty(text))
				{
					text = "";
				}
				string[] source = text.Split(new char[]
				{
					','
				});
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("OrderId", model.Id);
				dictionary.Add("ModuleId", model.ModuleId);
				dictionary.Add("Out_trade_no", out_trade_no);
				dictionary.Add("ColumnId", model.ColumnId.Value);
				dictionary.Add("ColumnPath", model.ColumnPath);
				dictionary.Add("OrderNo", model.OrderNo);
				dictionary.Add("CostTime", DateTime.Now);
				dictionary.Add("UserId", model.UserId);
				dictionary.Add("UserName", aspnet_Users.GetCName(model.UserId));
				dictionary.Add("Amount", model.Total);
				dictionary.Add("PayType", paytype);
				dictionary.Add("PayAccount", payaccount);
				dictionary.Add("PayStatus", paystatus);
				dictionary.Add("PayTime", DateTime.Now);
				dictionary.Add("IsCharge", ischarge);
				dictionary.Add("Status", 1.ToString());
				dictionary.Add("Phone", "");
				if (source.Contains(6.ToString()))
				{
					UserInfos userInfos = new UserInfos();
					UserInfos model2 = userInfos.GetModel(model.UserId);
					if (model2 != null && !string.IsNullOrEmpty(model2.MobilePhone))
					{
						try
						{
							dictionary["Phone"] = DEncrypt.Decrypt(model2.MobilePhone);
						}
						catch (Exception)
						{
							dictionary["Phone"] = "";
						}
					}
				}
				else if (source.Contains(7.ToString()))
				{
					JC_StudentInfos jc_StudentInfos = new JC_StudentInfos();
					JC_StudentInfos model3 = jc_StudentInfos.GetModel(model.UserId);
					if (model3 != null && !string.IsNullOrEmpty(model3.TelPhone))
					{
						dictionary["Phone"] = model3.TelPhone;
					}
				}
				else if (source.Contains(6.ToString()))
				{
					JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
					JC_FamilyInfos model4 = jc_FamilyInfos.GetModel(model.UserId);
					if (model4 != null && !string.IsNullOrEmpty(model4.TelPhone))
					{
						dictionary["Phone"] = model4.TelPhone;
					}
				}
				this.SetOrderEnd(dictionary);
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00015E9C File Offset: 0x00014E9C
		private void SetOrderEnd(Dictionary<string, object> data)
		{
			this.dal.SetOrderEnd(data);
		}

		// Token: 0x04000059 RID: 89
		private readonly IPayment_Orders dal = DataAccess.CreatePayment_Orders();
	}
}
