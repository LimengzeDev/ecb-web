using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.m.ajax
{
	// Token: 0x02000044 RID: 68
	public class m_zb_fix : IHttpHandler
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0002419C File Offset: 0x0002239C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getschoolfixresponselist":
				this.GetSchoolFixResponseList(context);
				break;
			case "getrepairinfo":
				this.GetRepairInfo(context);
				break;
			case "repairresponse":
				this.RepairResponse(context);
				break;
			case "getfixlist":
				this.GetSchoolFixList(context);
				break;
			case "unresponse":
				this.RepairUnResponse(context);
				break;
			case "addServerItem":
				this.AddServerItem(context);
				break;
			case "GetUnits":
				this.GetUnits(context);
				break;
			case "getservercosts":
				this.GetServerCosts(context);
				break;
			case "deletecost":
				this.DeleteCost(context);
				break;
			case "getserverinfo":
				this.GetServerInfo(context);
				break;
			case "updateserverinfo":
				this.UpdateServerCost(context);
				break;
			case "addpjcost":
				this.AddPJCost(context);
				break;
			case "getpjcosts":
				this.GetPJCosts(context);
				break;
			case "getpjinfo":
				this.GetPJInfo(context);
				break;
			case "updatepjcost":
				this.UpdatePJCost(context);
				break;
			case "getmaintenaceinfo":
				this.GetMaintenaceInfo(context);
				break;
			case "savemaintenaceinfo":
				this.SaveMaintenaceInfo(context);
				break;
			case "checksubmit":
				this.CheckSubmit(context);
				break;
			case "getcompaniess":
				this.GetCompaniess(context);
				break;
			case "repairtransfer":
				this.RepairTransfer(context);
				break;
			case "applyclear":
				this.ApplyClear(context);
				break;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0002444C File Offset: 0x0002264C
		private void RepairResponse(HttpContext context)
		{
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId))
			{
				WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
				WXZB.BLL.ZB_MaintainRecord zb_MaintainRecord = new WXZB.BLL.ZB_MaintainRecord();
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(maintenanceId);
				model.IsResponse = true;
				model.ResponseTime = new DateTime?(DateTime.Now);
				model.MaintenanceUser = new Guid(this._ac.UserId);
				if (DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["RolesName"].Value).Split(new char[]
				{
					','
				}).Contains("QyUser"))
				{
					model.DeviceState = new int?(10);
				}
				else
				{
					model.DeviceState = new int?(2);
				}
				WXZB.Model.ZB_DeviceInfo model2 = zb_DeviceInfo.GetModel(model.DeviceId);
				if (model2 != null)
				{
					model2.DeviceState = new int?(2);
					zb_DeviceInfo.Update(model2);
				}
				WXZB.Model.ZB_MaintainRecord zb_MaintainRecord2 = new WXZB.Model.ZB_MaintainRecord();
				zb_MaintainRecord2.Id = Guid.NewGuid();
				zb_MaintainRecord2.MaintainId = model.DeviceId;
				zb_MaintainRecord2.DeviceState = model.DeviceState;
				zb_MaintainRecord2.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				zb_MaintainRecord2.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				zb_MaintainRecord2.UserId = new Guid(this._ac.UserId);
				zb_MaintainRecord2.Time = new DateTime?(DateTime.Now);
				zb_MaintainRecord2.Summary = "响应维修";
				if (zb_MaintenanceInfo.Update(model) && zb_MaintainRecord.Add(zb_MaintainRecord2))
				{
					context.Response.Write("success");
				}
				else
				{
					context.Response.Write("fail");
				}
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00024658 File Offset: 0x00022858
		private void RepairUnResponse(HttpContext context)
		{
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId))
			{
				WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
				WXZB.BLL.ZB_MaintainRecord zb_MaintainRecord = new WXZB.BLL.ZB_MaintainRecord();
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(maintenanceId);
				if (model != null)
				{
					model.IsResponse = false;
					model.ResponseTime = null;
					model.MaintenanceUser = Guid.Empty;
					if (model.DeviceState == 2)
					{
						model.DeviceState = new int?(1);
					}
					if (model.DeviceState == 10)
					{
						model.DeviceState = new int?(6);
					}
					if (zb_MaintenanceInfo.Update(model))
					{
						zb_MaintainRecord.Add(new WXZB.Model.ZB_MaintainRecord
						{
							Id = Guid.NewGuid(),
							MaintainId = model.MaintenanceId,
							DeviceState = model.DeviceState,
							Summary = "撤销响应",
							ColumnId = model.ColumnId,
							ColumnPath = model.ColumnPath,
							UserId = new Guid(this._ac.UserId),
							Time = new DateTime?(DateTime.Now)
						});
						context.Response.Write("success");
					}
				}
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0002480C File Offset: 0x00022A0C
		private void CheckSubmit(HttpContext context)
		{
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(maintenanceId);
				if (model.MaintenanceDescription == "")
				{
					dictionary.Add("code", "fail");
					dictionary.Add("msg", "请填写维修记录！");
				}
				else
				{
					model.DeviceState = new int?(3);
					zb_MaintenanceInfo.Update(model);
					dictionary.Add("code", "success");
					dictionary.Add("msg", "");
				}
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000248E4 File Offset: 0x00022AE4
		private void GetRepairInfo(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId))
			{
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.BLL.ZB_BrandInfo zb_BrandInfo = new WXZB.BLL.ZB_BrandInfo();
				WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(maintenanceId);
				if (model != null)
				{
					WXZB.Model.ZB_DeviceInfo model2 = zb_DeviceInfo.GetModel(model.DeviceId);
					dictionary.Add("RepairCode", model.RepairCode);
					string value = string.Empty;
					string value2 = string.Empty;
					YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(model.RepairUser);
					if (model3 != null)
					{
						if (!string.IsNullOrEmpty(model3.MobilePhone))
						{
							value = DESEncrypt.Decrypt(model3.MobilePhone);
						}
						value2 = model3.CName;
					}
					dictionary.Add("RepairerCName", value2);
					dictionary.Add("RepairerPhone", value);
					dictionary.Add("RepairTime", model.RepairTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
					dictionary.Add("IsGuoBao", (model2.GuaranteePeriod.Value > DateTime.Now) ? "否" : "是");
					dictionary.Add("DeviceName", model2.DeviceName);
					dictionary.Add("SiteName", zb_DeviceInfo.GetSiteName(model2.Id));
					dictionary.Add("TypeName", zb_DeviceInfo.GetTypeName(model2.Id));
					dictionary.Add("Brand", zb_BrandInfo.getBrandNameByPath(model2.ModelId.Value));
					dictionary.Add("MainDesc", model.FaultyDescription);
					WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(model.MaintenanceId);
					if (modelByMaintainId != null)
					{
						dictionary.Add("CompanyId", modelByMaintainId.CompaniessId.ToString());
						dictionary.Add("FaultyDescription", model.FaultyDescription);
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00024B28 File Offset: 0x00022D28
		private void GetSchoolFixResponseList(HttpContext context)
		{
			WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
			string text = "dbo.ZB_MaintenanceInfo a LEFT JOIN dbo.ZB_DeviceInfo b ON a.DeviceId=b.Id LEFT JOIN dbo.ZB_TypeInfo c ON b.TypeId=c.Id";
			string showField = "a.*,c.TypeName";
			string schoolFixResponseWhere = this.GetSchoolFixResponseWhere(context);
			int num = 7;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("dt", null);
			dictionary.Add("totalCount", null);
			dictionary.Add("totalPages", null);
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int count = GetRecordByPageOrder.GetCount(text, schoolFixResponseWhere, null);
			DataTable dataTable = GetRecordByPageOrder.GetList(text, num, pageIndex, showField, schoolFixResponseWhere, "a.DeviceState,a.RepairTime desc", null).Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("MaintenanceId", typeof(Guid));
			dataTable2.Columns.Add("RepairCode", typeof(string));
			dataTable2.Columns.Add("DeviceName", typeof(string));
			dataTable2.Columns.Add("SiteName", typeof(string));
			dataTable2.Columns.Add("RepairerCName", typeof(string));
			dataTable2.Columns.Add("RepairerPhone", typeof(string));
			dataTable2.Columns.Add("RepairTime", typeof(string));
			dataTable2.Columns.Add("IsRead", typeof(string));
			YunEdu.BLL.JC_Message jc_Message = new YunEdu.BLL.JC_Message();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable2.NewRow();
				Guid id = new Guid(dataRow["DeviceId"].ToString());
				dataRow2["MaintenanceId"] = dataRow["MaintenanceId"];
				dataRow2["RepairCode"] = dataRow["RepairCode"];
				dataRow2["DeviceName"] = zb_DeviceInfo.GetDeviceName(id);
				dataRow2["SiteName"] = zb_DeviceInfo.GetSiteName(id);
				string value = string.Empty;
				string value2 = string.Empty;
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["RepairUser"].ToString()));
				if (model != null && !string.IsNullOrEmpty(model.MobilePhone))
				{
					value = DESEncrypt.Decrypt(model.MobilePhone);
					value2 = model.CName;
				}
				dataRow2["RepairerPhone"] = value;
				dataRow2["RepairerCName"] = value2;
				dataRow2["RepairTime"] = DateTime.Parse(dataRow["RepairTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
				if (jc_Message.IsRead(new Guid(this._ac.UserId), dataRow["MaintenanceId"].ToString()))
				{
					dataRow2["IsRead"] = "1";
				}
				else
				{
					dataRow2["IsRead"] = "0";
				}
				dataTable2.Rows.Add(dataRow2);
			}
			dictionary["dt"] = dataTable2;
			dictionary["totalCount"] = count;
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00024F18 File Offset: 0x00023118
		private string GetSchoolFixResponseWhere(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["RolesName"].Value).Split(new char[]
			{
				','
			}).Contains("QyUser"))
			{
				stringBuilder.AppendFormat("a.MaintenanceType={0} AND a.DeviceState='{1}'AND MaintenanceId IN(select MaintainId from ZB_Company_MaintainInfo where CompaniessId in(select companyid from ZB_QY_User where UserId='{2}'))", 1, 6, this._ac.UserId);
			}
			else
			{
				stringBuilder.AppendFormat("a.ColumnId ={0} and a.DeviceState in ('{1}','{2}') AND c.ParentID IN (SELECT TypeId FROM dbo.ZB_DivisionDetail WHERE GroupId IN (SELECT GroupId FROM dbo.ZB_DivisionUser WHERE UserId ='{3}'))", new object[]
				{
					this._ac.modelAreaUser.ColumnID.ToString(),
					1,
					11,
					this._ac.UserId
				});
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00024FFC File Offset: 0x000231FC
		private void GetSchoolFixList(HttpContext context)
		{
			WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
			string text = "dbo.ZB_MaintenanceInfo a LEFT JOIN dbo.ZB_DeviceInfo b ON a.DeviceId=b.Id LEFT JOIN dbo.ZB_TypeInfo c ON b.TypeId=c.Id";
			string showField = "a.*,c.TypeName";
			string strWhere = "a.MaintenanceUser='" + this._ac.UserId + "'";
			int num = 7;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("dt", null);
			dictionary.Add("totalCount", null);
			dictionary.Add("totalPages", null);
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int count = GetRecordByPageOrder.GetCount(text, strWhere, null);
			DataTable dataTable = GetRecordByPageOrder.GetList(text, num, pageIndex, showField, strWhere, "a.DeviceState,a.RepairTime desc", null).Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("MaintenanceId", typeof(Guid));
			dataTable2.Columns.Add("RepairCode", typeof(string));
			dataTable2.Columns.Add("DeviceName", typeof(string));
			dataTable2.Columns.Add("SiteName", typeof(string));
			dataTable2.Columns.Add("RepairerCName", typeof(string));
			dataTable2.Columns.Add("RepairerPhone", typeof(string));
			dataTable2.Columns.Add("RepairTime", typeof(string));
			dataTable2.Columns.Add("IsRead", typeof(string));
			dataTable2.Columns.Add("WXStatus", typeof(string));
			dataTable2.Columns.Add("WXStatusCode", typeof(string));
			dataTable2.Columns.Add("JSStatus", typeof(string));
			dataTable2.Columns.Add("JSStatusCode", typeof(string));
			YunEdu.BLL.JC_Message jc_Message = new YunEdu.BLL.JC_Message();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable2.NewRow();
				Guid id = new Guid(dataRow["DeviceId"].ToString());
				dataRow2["MaintenanceId"] = dataRow["MaintenanceId"];
				dataRow2["RepairCode"] = dataRow["RepairCode"];
				dataRow2["DeviceName"] = zb_DeviceInfo.GetDeviceName(id);
				dataRow2["SiteName"] = zb_DeviceInfo.GetSiteName(id);
				string value = string.Empty;
				string value2 = string.Empty;
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["RepairUser"].ToString()));
				if (model != null && !string.IsNullOrEmpty(model.MobilePhone))
				{
					value = DESEncrypt.Decrypt(model.MobilePhone);
					value2 = model.CName;
				}
				dataRow2["RepairerPhone"] = value;
				dataRow2["RepairerCName"] = value2;
				dataRow2["RepairTime"] = DateTime.Parse(dataRow["RepairTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
				if (jc_Message.IsRead(new Guid(this._ac.UserId), dataRow["MaintenanceId"].ToString()))
				{
					dataRow2["IsRead"] = "1";
				}
				else
				{
					dataRow2["IsRead"] = "0";
				}
				dataRow2["WXStatus"] = new CommonEnum().GetWXState_Description(dataRow["DeviceState"].ToString());
				dataRow2["WXStatusCode"] = dataRow["DeviceState"].ToString();
				if (dataRow["ApplyClearingState"] != null)
				{
					string text2 = dataRow["ApplyClearingState"].ToString();
					if (text2 == null)
					{
						goto IL_4D8;
					}
					if (!(text2 == "1"))
					{
						if (!(text2 == "2"))
						{
							if (!(text2 == "3"))
							{
								if (!(text2 == "4"))
								{
									if (!(text2 == "5"))
									{
										goto IL_4D8;
									}
									dataRow2["JSStatus"] = "审核未通过";
								}
								else
								{
									dataRow2["JSStatus"] = "已结算";
								}
							}
							else
							{
								dataRow2["JSStatus"] = "待结算";
							}
						}
						else
						{
							dataRow2["JSStatus"] = "待审核";
						}
					}
					else
					{
						dataRow2["JSStatus"] = "待申请";
					}
					goto IL_503;
					IL_4D8:
					dataRow2["JSStatus"] = "";
				}
				else
				{
					dataRow2["JSStatus"] = "";
				}
				IL_503:
				dataRow2["JSStatusCode"] = dataRow["ApplyClearingState"].ToString();
				dataTable2.Rows.Add(dataRow2);
			}
			dictionary["dt"] = dataTable2;
			dictionary["totalCount"] = count;
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000255DC File Offset: 0x000237DC
		private void AddServerItem(HttpContext context)
		{
			Guid guid = Guid.Parse(context.Request.QueryString["MaintenceId"]);
			string costName = context.Request.QueryString["ServerName"];
			int value = int.Parse(context.Request.QueryString["ServerNum"]);
			int value2 = int.Parse(context.Request.QueryString["unit"]);
			decimal value3 = decimal.Parse(context.Request.QueryString["ServerPrice"]);
			string remark = context.Request.QueryString["Remark"];
			WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
			if (new WXZB.BLL.ZB_MaintenanceInfo().Exists(guid))
			{
				WXZB.Model.ZB_MaintainCost zb_MaintainCost2 = new WXZB.Model.ZB_MaintainCost();
				zb_MaintainCost2.MaintainId = guid;
				zb_MaintainCost2.CostName = costName;
				zb_MaintainCost2.Quantity = new int?(value);
				zb_MaintainCost2.Unit = new int?(value2);
				zb_MaintainCost2.UnitCost = new decimal?(value3);
				zb_MaintainCost2.Remark = remark;
				zb_MaintainCost2.CreateDate = new DateTime?(DateTime.Now);
				WXZB.Model.ZB_MaintainCost zb_MaintainCost3 = zb_MaintainCost2;
				int? quantity = zb_MaintainCost2.Quantity;
				decimal? unitCost = zb_MaintainCost2.UnitCost;
				zb_MaintainCost3.Money = ((quantity != null & unitCost != null) ? new decimal?(quantity.GetValueOrDefault() * unitCost.GetValueOrDefault()) : null);
				zb_MaintainCost2.CostType = new int?(1);
				zb_MaintainCost2.CreateUser = new Guid(this._ac.UserId);
				int num = zb_MaintainCost.Add(zb_MaintainCost2);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("code", "success");
				dictionary.Add("id", num.ToString());
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000257CC File Offset: 0x000239CC
		private void GetUnits(HttpContext context)
		{
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=88 ORDER BY DictTextOrder");
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000257FC File Offset: 0x000239FC
		private void GetServerCosts(HttpContext context)
		{
			Guid maintenaceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenaceId))
			{
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				DataSet serverCosts = zb_MaintainCost.GetServerCosts(maintenaceId);
				context.Response.Write(JsonConvert.SerializeObject(serverCosts));
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00025850 File Offset: 0x00023A50
		private void DeleteCost(HttpContext context)
		{
			int costId;
			if (int.TryParse(context.Request.QueryString["id"], out costId))
			{
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				zb_MaintainCost.Delete(costId);
				context.Response.Write("success");
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000258A4 File Offset: 0x00023AA4
		private void GetServerInfo(HttpContext context)
		{
			int costId;
			if (int.TryParse(context.Request.QueryString["id"], out costId))
			{
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				WXZB.Model.ZB_MaintainCost model = zb_MaintainCost.GetModel(costId);
				if (model != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("CostId", model.CostId.ToString());
					dictionary.Add("ServerName", model.CostName);
					dictionary.Add("ServerNum", model.Quantity.ToString());
					dictionary.Add("UnitCode", model.Unit.Value.ToString());
					dictionary.Add("ServerPrice", model.UnitCost.Value.ToString());
					dictionary.Add("Remark", model.Remark);
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000259BC File Offset: 0x00023BBC
		private void UpdateServerCost(HttpContext context)
		{
			int costId = int.Parse(context.Request.QueryString["CostId"]);
			Guid guid = Guid.Parse(context.Request.QueryString["MaintenceId"]);
			string costName = context.Request.QueryString["ServerName"];
			int value = int.Parse(context.Request.QueryString["ServerNum"]);
			int value2 = int.Parse(context.Request.QueryString["unit"]);
			decimal value3 = decimal.Parse(context.Request.QueryString["ServerPrice"]);
			string remark = context.Request.QueryString["Remark"];
			WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
			if (new WXZB.BLL.ZB_MaintenanceInfo().Exists(guid))
			{
				WXZB.Model.ZB_MaintainCost model = zb_MaintainCost.GetModel(costId);
				model.MaintainId = guid;
				model.CostName = costName;
				model.Quantity = new int?(value);
				model.Unit = new int?(value2);
				model.UnitCost = new decimal?(value3);
				model.Remark = remark;
				model.CreateDate = new DateTime?(DateTime.Now);
				WXZB.Model.ZB_MaintainCost zb_MaintainCost2 = model;
				int? quantity = model.Quantity;
				decimal? unitCost = model.UnitCost;
				zb_MaintainCost2.Money = ((quantity != null & unitCost != null) ? new decimal?(quantity.GetValueOrDefault() * unitCost.GetValueOrDefault()) : null);
				model.CostType = new int?(1);
				model.CreateUser = new Guid(this._ac.UserId);
				zb_MaintainCost.Update(model);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("code", "success");
				dictionary.Add("id", costId.ToString());
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00025BCC File Offset: 0x00023DCC
		private void AddPJCost(HttpContext context)
		{
			Guid guid = Guid.Parse(context.Request.QueryString["MaintenceId"]);
			string costName = context.Request.QueryString["PJName"];
			string deviceBrand = context.Request.QueryString["PJBrand"];
			string deviceModel = context.Request.QueryString["PJModal"];
			int value = int.Parse(context.Request.QueryString["PJNum"]);
			int value2 = int.Parse(context.Request.QueryString["unit"]);
			decimal value3 = decimal.Parse(context.Request.QueryString["PJPrice"]);
			string remark = context.Request.QueryString["Remark"];
			WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
			if (new WXZB.BLL.ZB_MaintenanceInfo().Exists(guid))
			{
				WXZB.Model.ZB_MaintainCost zb_MaintainCost2 = new WXZB.Model.ZB_MaintainCost();
				zb_MaintainCost2.DeviceBrand = deviceBrand;
				zb_MaintainCost2.DeviceModel = deviceModel;
				zb_MaintainCost2.CostName = costName;
				zb_MaintainCost2.Quantity = new int?(value);
				zb_MaintainCost2.Unit = new int?(value2);
				zb_MaintainCost2.UnitCost = new decimal?(value3);
				zb_MaintainCost2.Remark = remark;
				zb_MaintainCost2.CreateDate = new DateTime?(DateTime.Now);
				zb_MaintainCost2.CreateUser = new Guid(this._ac.UserId);
				zb_MaintainCost2.MaintainId = guid;
				WXZB.Model.ZB_MaintainCost zb_MaintainCost3 = zb_MaintainCost2;
				int? quantity = zb_MaintainCost2.Quantity;
				decimal? unitCost = zb_MaintainCost2.UnitCost;
				zb_MaintainCost3.Money = ((quantity != null & unitCost != null) ? new decimal?(quantity.GetValueOrDefault() * unitCost.GetValueOrDefault()) : null);
				zb_MaintainCost2.CostType = new int?(2);
				int num = zb_MaintainCost.Add(zb_MaintainCost2);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("code", "success");
				dictionary.Add("id", num.ToString());
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00025DFC File Offset: 0x00023FFC
		private void UpdatePJCost(HttpContext context)
		{
			int costId = int.Parse(context.Request.QueryString["CostId"]);
			Guid guid = Guid.Parse(context.Request.QueryString["MaintenceId"]);
			string costName = context.Request.QueryString["PJName"];
			string deviceBrand = context.Request.QueryString["PJBrand"];
			string deviceModel = context.Request.QueryString["PJModal"];
			int value = int.Parse(context.Request.QueryString["PJNum"]);
			int value2 = int.Parse(context.Request.QueryString["unit"]);
			decimal value3 = decimal.Parse(context.Request.QueryString["PJPrice"]);
			string remark = context.Request.QueryString["Remark"];
			WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
			if (new WXZB.BLL.ZB_MaintenanceInfo().Exists(guid))
			{
				WXZB.Model.ZB_MaintainCost model = zb_MaintainCost.GetModel(costId);
				model.DeviceBrand = deviceBrand;
				model.DeviceModel = deviceModel;
				model.CostName = costName;
				model.Quantity = new int?(value);
				model.Unit = new int?(value2);
				model.UnitCost = new decimal?(value3);
				model.Remark = remark;
				model.CreateUser = new Guid(this._ac.UserId);
				model.CreateDate = new DateTime?(DateTime.Now);
				model.MaintainId = guid;
				WXZB.Model.ZB_MaintainCost zb_MaintainCost2 = model;
				int? quantity = model.Quantity;
				decimal? unitCost = model.UnitCost;
				zb_MaintainCost2.Money = ((quantity != null & unitCost != null) ? new decimal?(quantity.GetValueOrDefault() * unitCost.GetValueOrDefault()) : null);
				model.CostType = new int?(2);
				zb_MaintainCost.Update(model);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("code", "success");
				dictionary.Add("id", costId.ToString());
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0002604C File Offset: 0x0002424C
		private void GetPJInfo(HttpContext context)
		{
			int costId;
			if (int.TryParse(context.Request.QueryString["id"], out costId))
			{
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				WXZB.Model.ZB_MaintainCost model = zb_MaintainCost.GetModel(costId);
				if (model != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("CostId", model.CostId.ToString());
					dictionary.Add("ServerName", model.CostName);
					dictionary.Add("ServerNum", model.Quantity.ToString());
					dictionary.Add("UnitCode", model.Unit.Value.ToString());
					dictionary.Add("ServerPrice", model.UnitCost.Value.ToString());
					dictionary.Add("Brand", model.DeviceBrand);
					dictionary.Add("Modal", model.DeviceModel);
					dictionary.Add("Remark", model.Remark);
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00026188 File Offset: 0x00024388
		private void GetPJCosts(HttpContext context)
		{
			Guid maintenaceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenaceId))
			{
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				DataSet pjcosts = zb_MaintainCost.GetPJCosts(maintenaceId);
				context.Response.Write(JsonConvert.SerializeObject(pjcosts));
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000261DC File Offset: 0x000243DC
		private void GetMaintenaceInfo(HttpContext context)
		{
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				WXZB.BLL.ZB_BrandInfo zb_BrandInfo = new WXZB.BLL.ZB_BrandInfo();
				WXZB.BLL.ZB_SettleMent zb_SettleMent = new WXZB.BLL.ZB_SettleMent();
				WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.BLL.ZB_Company_MaintainInfo zb_Company_MaintainInfo = new WXZB.BLL.ZB_Company_MaintainInfo();
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(guid);
				if (model != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					WXZB.Model.ZB_DeviceInfo model2 = zb_DeviceInfo.GetModel(model.DeviceId);
					YunEdu.Model.aspnet_Membership model3 = aspnet_Membership.GetModel(model.RepairUser);
					dictionary.Add("RepairCode", model.RepairCode);
					dictionary.Add("RepairUser", "");
					dictionary.Add("RepairPhone", "");
					if (model3 != null)
					{
						dictionary["RepairUser"] = model3.CName;
						if (!string.IsNullOrEmpty(model3.MobilePhone))
						{
							dictionary["RepairPhone"] = DESEncrypt.Decrypt(model3.MobilePhone);
						}
					}
					dictionary.Add("RepairTime", model.RepairTime.ToString());
					dictionary.Add("IsGuoBao", (model2.GuaranteePeriod.Value > DateTime.Now) ? "否" : "是");
					dictionary.Add("DeviceName", model2.DeviceName);
					dictionary.Add("SiteName", zb_DeviceInfo.GetSiteName(model2.Id));
					dictionary.Add("TypeName", zb_DeviceInfo.GetTypeName(model2.Id));
					dictionary.Add("Brand", zb_BrandInfo.getBrandNameByPath(model2.ModelId.Value));
					dictionary.Add("RepairDesc", model.FaultyDescription);
					dictionary.Add("MaintenUnit", "");
					if (model.MaintenanceType == 1)
					{
						WXZB.BLL.ZB_Companiess zb_Companiess = new WXZB.BLL.ZB_Companiess();
						WXZB.Model.ZB_Companiess modelByUserId = zb_Companiess.GetModelByUserId(model.MaintenanceUser);
						if (modelByUserId != null)
						{
							dictionary["MaintenUnit"] = modelByUserId.Name;
						}
					}
					else if (model.MaintenanceType == 0)
					{
						YunEdu.Model.BM_Areas bm_Areas2 = bm_Areas.DataTableToList(bm_Areas.GetAreaInfo(model.MaintenanceUser).Tables[0])[0];
						dictionary["MaintenUnit"] = bm_Areas2.AreaName;
					}
					dictionary.Add("ResponseTime", model.ResponseTime.ToString());
					dictionary.Add("MaintenUser", "");
					dictionary.Add("MaintenUserPhone", "");
					dictionary.Add("MaintenDesc", model.MaintenanceDescription);
					dictionary.Add("SMFCost", "");
					YunEdu.Model.aspnet_Membership model4 = aspnet_Membership.GetModel(model.MaintenanceUser);
					if (model4 != null)
					{
						dictionary["MaintenUser"] = model4.CName;
						if (!string.IsNullOrEmpty(model4.MobilePhone))
						{
							dictionary["MaintenUserPhone"] = DESEncrypt.Decrypt(model4.MobilePhone);
						}
					}
					DataTable dataTable = zb_MaintainCost.GetList(string.Concat(new object[]
					{
						"MaintainId='",
						guid,
						"'AND CostType=",
						3
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						dictionary["SMFCost"] = dataTable.Rows[0]["Money"].ToString();
					}
					if (model.DeviceState == 9)
					{
						WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = zb_Company_MaintainInfo.GetModelByMaintainId(model.MaintenanceId);
						if (modelByMaintainId != null)
						{
							dictionary.Add("ApproveUser", new YunEdu.BLL.aspnet_Users().GetCName(modelByMaintainId.ApproveUser));
							dictionary.Add("ApproveTime", modelByMaintainId.ApproveTime.ToString());
							dictionary.Add("ApproveIdea", modelByMaintainId.ApproveIdea);
						}
					}
					dictionary.Add("AcceptUser", "");
					dictionary.Add("AcceptTime", "");
					dictionary.Add("AcceptOption", "");
					YunEdu.Model.aspnet_Membership model5 = aspnet_Membership.GetModel(model.AcceptUser);
					if (model5 != null)
					{
						dictionary.Add("IsAccept", model.IsAccept ? "是" : "否");
						dictionary["AcceptUser"] = model5.CName;
						dictionary["AcceptTime"] = model.AcceptTIme.ToString();
						dictionary["AcceptOption"] = model.AcceptOpinion;
					}
					if (model.ApplyClearingUser != Guid.Empty)
					{
						dictionary.Add("ApplyClearUnit", "");
						if (model.MaintenanceType == 1)
						{
							WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = zb_Company_MaintainInfo.GetModelByMaintainId(model.MaintenanceId);
							if (modelByMaintainId != null && modelByMaintainId.CompanyId != null)
							{
								dictionary["ApplyClearUnit"] = new WXZB.BLL.ZB_Companiess().GetModel(modelByMaintainId.CompaniessId).Name;
							}
						}
						else if (model.MaintenanceType == 0)
						{
							dictionary["ApplyClearUnit"] = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(model.ColumnId)).AreaName;
						}
						dictionary.Add("ApplyClearTime", model.ApplyClearingTime.ToString());
					}
					WXZB.Model.ZB_SettleMent modelByMaintainId2 = zb_SettleMent.GetModelByMaintainId(model.MaintenanceId);
					if (modelByMaintainId2 != null)
					{
						dictionary.Add("JSStatus", "");
						dictionary.Add("JSAuditUnit", "");
						if (!string.IsNullOrEmpty(model.ApplyClearingState.ToString()))
						{
							CommonEnum.JSState jsstate = (CommonEnum.JSState)Enum.Parse(typeof(CommonEnum.JSState), model.ApplyClearingState.ToString());
							dictionary["JSStatus"] = EnumDescription.GetDescription(jsstate);
						}
						YunEdu.Model.aspnet_Membership model6 = aspnet_Membership.GetModel(modelByMaintainId2.ExamineUser);
						if (model6 != null)
						{
							YunEdu.Model.BM_Areas model7 = bm_Areas.GetModel(model6.ColumnID);
							if (model7 != null)
							{
								dictionary["JSAuditUnit"] = model7.AreaName;
							}
						}
						dictionary.Add("JSAuditTime", modelByMaintainId2.ExamineTime.ToString());
						dictionary.Add("JSAuditIdea", modelByMaintainId2.ExamineIdea);
						dictionary.Add("JSTime", modelByMaintainId2.SettlementTime.ToString());
					}
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00026A04 File Offset: 0x00024C04
		private void SaveMaintenaceInfo(HttpContext context)
		{
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.Form["id"], out maintenanceId))
			{
				string text = context.Request.Form["maintenanceDesc"];
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(maintenanceId);
				if (model != null && new Guid(this._ac.UserId) == model.MaintenanceUser)
				{
					model.MaintenanceDescription = text;
					if (model.DeviceState == 9)
					{
						if (model.MaintenanceType == 1)
						{
							model.DeviceState = new int?(10);
						}
						else
						{
							model.DeviceState = new int?(2);
						}
					}
					if (zb_MaintenanceInfo.Update(model))
					{
						WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
						WXZB.Model.ZB_MaintainCost zb_MaintainCost2 = new WXZB.Model.ZB_MaintainCost();
						zb_MaintainCost2.CostType = new int?(3);
						if (!string.IsNullOrEmpty(context.Request.Form["smfCost"]))
						{
							zb_MaintainCost2.Money = new decimal?(decimal.Parse(context.Request.Form["smfCost"]));
						}
						else
						{
							zb_MaintainCost2.Money = new decimal?(0m);
						}
						zb_MaintainCost2.MaintainId = model.MaintenanceId;
						zb_MaintainCost2.Quantity = new int?(1);
						zb_MaintainCost2.CreateDate = new DateTime?(DateTime.Now);
						zb_MaintainCost2.CreateUser = new Guid(this._ac.UserId);
						DataTable dataTable = zb_MaintainCost.GetList(string.Concat(new object[]
						{
							"MaintainId='",
							model.MaintenanceId,
							"'AND CostType=",
							3
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							zb_MaintainCost2.CostId = int.Parse(dataTable.Rows[0]["CostId"].ToString());
							zb_MaintainCost.Update(zb_MaintainCost2);
						}
						else
						{
							zb_MaintainCost.Add(zb_MaintainCost2);
						}
						WXZB.Model.ZB_MaintainRecord zb_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();
						zb_MaintainRecord.Id = Guid.NewGuid();
						zb_MaintainRecord.MaintainId = model.MaintenanceId;
						zb_MaintainRecord.DeviceState = model.DeviceState;
						zb_MaintainRecord.Summary = "填写维修单：" + text;
						zb_MaintainRecord.ColumnId = model.ColumnId;
						zb_MaintainRecord.ColumnPath = model.ColumnPath;
						zb_MaintainRecord.UserId = new Guid(this._ac.UserId);
						zb_MaintainRecord.Time = new DateTime?(DateTime.Now);
						new WXZB.BLL.ZB_MaintainRecord().Add(zb_MaintainRecord);
						context.Response.Write("success");
					}
				}
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00026D30 File Offset: 0x00024F30
		private void GetCompaniess(HttpContext context)
		{
			WXZB.BLL.ZB_Companiess zb_Companiess = new WXZB.BLL.ZB_Companiess();
			string[] array = this._ac.modelAreaUser.ColumnPath.Split(new char[]
			{
				'|'
			});
			string str = string.Empty;
			if (array.Length <= 3)
			{
				str = this._ac.modelAreaUser.ColumnID.ToString();
			}
			else if (array.Length >= 4)
			{
				str = array[2];
			}
			else
			{
				str = this._ac.modelAreaUser.ColumnID.ToString();
			}
			DataSet list = zb_Companiess.GetList("ColumnId=" + str);
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00026DF0 File Offset: 0x00024FF0
		private void RepairTransfer(HttpContext context)
		{
			Guid maintenanceId;
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId) && Guid.TryParse(context.Request.QueryString["companyId"], out id))
			{
				string faultyDescription = context.Request.QueryString["faultyDesc"];
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_Companiess model = new WXZB.BLL.ZB_Companiess().GetModel(id);
				WXZB.Model.ZB_MaintenanceInfo model2 = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(maintenanceId);
				if (model != null)
				{
					if (model2 != null && model2.MaintenanceUser == new Guid(this._ac.UserId))
					{
						model2.FaultyDescription = faultyDescription;
						model2.MaintenanceType = new int?(1);
						model2.DeviceState = new int?(7);
						zb_MaintenanceInfo.Update(model2);
						WXZB.Model.ZB_Company_MaintainInfo zb_Company_MaintainInfo = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(model2.MaintenanceId);
						if (zb_Company_MaintainInfo == null)
						{
							zb_Company_MaintainInfo = new WXZB.Model.ZB_Company_MaintainInfo();
						}
						zb_Company_MaintainInfo.MaintainId = model2.MaintenanceId;
						zb_Company_MaintainInfo.SubmitCompanyTime = new DateTime?(DateTime.Now);
						zb_Company_MaintainInfo.CompaniessId = model.Id;
						zb_Company_MaintainInfo.ApproveIdea = null;
						zb_Company_MaintainInfo.ApproveTime = null;
						zb_Company_MaintainInfo.ApproveUser = Guid.Empty;
						zb_Company_MaintainInfo.IsApprove = false;
						if (zb_Company_MaintainInfo.Id == Guid.Empty)
						{
							zb_Company_MaintainInfo.Id = Guid.NewGuid();
							new WXZB.BLL.ZB_Company_MaintainInfo().Add(zb_Company_MaintainInfo);
						}
						else
						{
							new WXZB.BLL.ZB_Company_MaintainInfo().Update(zb_Company_MaintainInfo);
						}
						WXZB.Model.ZB_MaintainRecord zb_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();
						zb_MaintainRecord.Id = Guid.NewGuid();
						zb_MaintainRecord.MaintainId = model2.MaintenanceId;
						zb_MaintainRecord.DeviceState = model2.DeviceState;
						zb_MaintainRecord.Summary = "维修转报：" + model.Name + " " + model.ContactPhone;
						zb_MaintainRecord.ColumnId = model2.ColumnId;
						zb_MaintainRecord.ColumnPath = model2.ColumnPath;
						zb_MaintainRecord.UserId = new Guid(this._ac.UserId);
						zb_MaintainRecord.Time = new DateTime?(DateTime.Now);
						new WXZB.BLL.ZB_MaintainRecord().Add(zb_MaintainRecord);
						context.Response.Write("success");
					}
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0002707C File Offset: 0x0002527C
		private void ApplyClear(HttpContext context)
		{
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId))
			{
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_MaintenanceInfo model = zb_MaintenanceInfo.GetModel(maintenanceId);
				if (model != null)
				{
					model.ApplyClearingUser = new Guid(this._ac.UserId);
					model.ApplyClearingTime = new DateTime?(DateTime.Now);
					model.ApplyClearingState = new int?(2);
					zb_MaintenanceInfo.Update(model);
					WXZB.Model.ZB_MaintainRecord zb_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();
					zb_MaintainRecord.Id = Guid.NewGuid();
					zb_MaintainRecord.MaintainId = model.MaintenanceId;
					zb_MaintainRecord.DeviceState = model.DeviceState;
					zb_MaintainRecord.Summary = "申请结算：" + this._ac.UserName;
					zb_MaintainRecord.ColumnId = model.ColumnId;
					zb_MaintainRecord.ColumnPath = model.ColumnPath;
					zb_MaintainRecord.UserId = new Guid(this._ac.UserId);
					zb_MaintainRecord.Time = new DateTime?(DateTime.Now);
					new WXZB.BLL.ZB_MaintainRecord().Add(zb_MaintainRecord);
					context.Response.Write("success");
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001BB RID: 443 RVA: 0x000271B8 File Offset: 0x000253B8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000123 RID: 291
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
