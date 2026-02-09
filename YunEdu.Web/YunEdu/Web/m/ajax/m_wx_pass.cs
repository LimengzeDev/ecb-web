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

namespace YunEdu.Web.m.ajax
{
	// Token: 0x02000216 RID: 534
	public class m_wx_pass : IHttpHandler
	{
		// Token: 0x06000F98 RID: 3992 RVA: 0x0014577C File Offset: 0x0014397C
		public void ProcessRequest(HttpContext context)
		{
			string key;
			switch (key = context.Request["action"].ToString())
			{
			case "getMaintainPasslist":
				this.getMaintainPasslist(context);
				return;
			case "getMaintainPassDetail":
				this.getMaintainPassDetail(context);
				return;
			case "SavaSchoolPass":
				this.SavaSchoolPass(context);
				return;
			case "SavaCountyPass":
				this.SavaCountyPass(context);
				return;
			case "getDeclarePassList":
				this.getDeclarePassList(context);
				return;
			case "getDeclarePassDetail":
				this.getDeclarePassDetail(context);
				return;
			case "SaveDeclarePass":
				this.SaveDeclarePass(context);
				return;
			case "getSettleMentPassList":
				this.getSettleMentPassList(context);
				return;
			case "getSettleMentPassDetail":
				this.getSettleMentPassDetail(context);
				return;
			case "SaveSettleMentPass":
				this.SaveSettleMentPass(context);
				return;
			case "getAccpetList":
				this.getAccpetList(context);
				return;
			case "getAccpetPassDetail":
				this.getAccpetPassDetail(context);
				return;
			case "SaveAcceptPass":
				this.SaveAcceptPass(context);
				break;

				return;
			}
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00145918 File Offset: 0x00143B18
		private void SavaCountyPass(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"].ToString()));
			if (model == null)
			{
				context.Response.Write("{\"result\":0,\"error\":\"报修装备信息不存在\"}");
				return;
			}
			if (model.DeviceState != 12)
			{
				context.Response.Write("{\"result\":0,\"error\":\"该报修装备已审核\"}");
				return;
			}
			if (!this._ac.RoleLevel.Contains(3.ToString()))
			{
				context.Response.Write("{\"result\":0,\"error\":\"您不是县级管理员，您没有权限操作\"}");
				return;
			}
			WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(model.MaintenanceId);
			try
			{
				modelByMaintainId.CountyApproveTime = new DateTime?(DateTime.Now);
				modelByMaintainId.CountyApproveUser = new Guid(this._ac.UserId);
				modelByMaintainId.CountyApproveIdea = context.Request["checkIdea"].ToString();
				if (bool.Parse(context.Request["IsPass"].ToString()))
				{
					modelByMaintainId.IsCountyApprove = true;
					if (new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId))
					{
						model.DeviceState = new int?(6);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
						this.modelMaintainRecord.Summary = "通过县级审核";
					}
				}
				else
				{
					modelByMaintainId.IsCountyApprove = false;
					if (new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId))
					{
						model.DeviceState = new int?(13);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
						this.modelMaintainRecord.Summary = "未通过县级审核";
					}
				}
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = model.MaintenanceId;
				this.modelMaintainRecord.DeviceState = model.DeviceState;
				this.modelMaintainRecord.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelMaintainRecord.UserId = new Guid(this._ac.UserId);
				this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
				new WXZB.BLL.ZB_MaintainRecord().Add(this.modelMaintainRecord);
				context.Response.Write("{\"result\":1,\"success\":\"\"}");
			}
			catch
			{
				context.Response.Write("{\"result\":0,\"error\":\"审核参数错误\"}");
			}
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00145B94 File Offset: 0x00143D94
		private void SavaSchoolPass(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"].ToString()));
			if (model == null)
			{
				context.Response.Write("{\"result\":0,\"error\":\"报修装备信息不存在\"}");
				return;
			}
			if (model.DeviceState != 7)
			{
				context.Response.Write("{\"result\":0,\"error\":\"该报修装备已审核\"}");
				return;
			}
			if (!this._ac.RoleLevel.Contains(4.ToString()))
			{
				context.Response.Write("{\"result\":0,\"error\":\"您不是学校管理员，您没有权限操作\"}");
				return;
			}
			WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(model.MaintenanceId);
			try
			{
				modelByMaintainId.ApproveTime = new DateTime?(DateTime.Now);
				modelByMaintainId.ApproveUser = new Guid(this._ac.UserId);
				modelByMaintainId.ApproveIdea = context.Request["checkIdea"].ToString();
				if (bool.Parse(context.Request["IsPass"].ToString()))
				{
					modelByMaintainId.IsApprove = true;
					if (new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId))
					{
						model.DeviceState = new int?(12);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
						this.modelMaintainRecord.Summary = "通过学校审核";
					}
				}
				else
				{
					modelByMaintainId.IsApprove = false;
					if (new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId))
					{
						model.MaintenanceType = new int?(0);
						model.DeviceState = new int?(9);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
						this.modelMaintainRecord.Summary = "未通过学校审核";
					}
				}
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = model.MaintenanceId;
				this.modelMaintainRecord.DeviceState = model.DeviceState;
				this.modelMaintainRecord.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelMaintainRecord.UserId = new Guid(this._ac.UserId);
				this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
				new WXZB.BLL.ZB_MaintainRecord().Add(this.modelMaintainRecord);
				context.Response.Write("{\"result\":1,\"success\":\"\"}");
			}
			catch
			{
				context.Response.Write("{\"result\":0,\"error\":\"审核参数错误\"}");
			}
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00145E1C File Offset: 0x0014401C
		private void getMaintainPasslist(HttpContext context)
		{
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			StringBuilder stringBuilder = new StringBuilder();
			if (this._ac.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"MaintenanceType=",
					1,
					" AND ZB_MaintenanceInfo.DeviceState in(",
					7,
					",",
					6,
					") AND ZB_MaintenanceInfo.ColumnId=",
					this._ac.modelAreaUser.ColumnID
				}));
			}
			else if (this._ac.RoleLevel.Contains(3.ToString()))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"(ZB_MaintenanceInfo.DeviceState=",
					13,
					" or ZB_MaintenanceInfo.DeviceState=",
					12,
					")AND CHARINDEX('",
					this._ac.modelAreaUser.ColumnPath,
					"',ZB_MaintenanceInfo.ColumnPath)>0 "
				}));
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"].ToString()))
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',DeviceName)>0 OR CHARINDEX('{0}',RepairCode)>0 OR CHARINDEX('{0}',DeviceCode)>0)", DataSecurity.FilteSQLStrAll(context.Request["keyword"].ToString().Trim()));
			}
			int count = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", num, pageIndex, "RepairCode,DeviceName,DeviceCode,SitePath,ZB_MaintenanceInfo.DeviceState,MaintenanceId", stringBuilder.ToString(), "case ZB_MaintenanceInfo.DeviceState when 7 then 0 when 4 then 99 else ZB_MaintenanceInfo.DeviceState end,RepairTime desc", null).Tables[0];
			StringBuilder stringBuilder2 = new StringBuilder();
			CommonEnum commonEnum = new CommonEnum();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = (commonEnum.GetWXState_Description(dataRow["DeviceState"].ToString()) == "未审批通过" || commonEnum.GetWXState_Description(dataRow["DeviceState"].ToString()) == "验收未通过") ? ("<span style=\"color:red;\">" + commonEnum.GetWXState_Description(dataRow["DeviceState"].ToString()) + "</span>") : commonEnum.GetWXState_Description(dataRow["DeviceState"].ToString());
				stringBuilder2.Append(string.Concat(new object[]
				{
					"{\"RepairCode\":\"",
					dataRow["RepairCode"],
					"\",\"DeviceName\":\"",
					dataRow["DeviceName"],
					"\",\"DeviceCode\":\"",
					dataRow["DeviceCode"],
					"\",\"SitePath\":\"",
					new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(dataRow["SitePath"].ToString()),
					"\",\"DeviceState\":\"",
					text,
					"\",\"MaintainId\":\"",
					dataRow["MaintenanceId"],
					"\"},"
				}));
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			context.Response.Write(string.Concat(new object[]
			{
				"{\"dt\":[",
				stringBuilder2.ToString(),
				"],\"totalCount\":",
				count,
				",\"totalPages\":",
				(int)Math.Ceiling((double)count / (double)num),
				"}"
			}));
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x00146218 File Offset: 0x00144418
		private void getMaintainPassDetail(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"]));
			if (model != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("RepairCode", model.RepairCode);
				string value = "";
				string value2 = "";
				YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(model.RepairUser);
				if (model2 != null)
				{
					value = model2.CName;
					value2 = (string.IsNullOrEmpty(model2.MobilePhone) ? "" : DESEncrypt.Decrypt(model2.MobilePhone));
				}
				dictionary.Add("RepairerCName", value);
				dictionary.Add("RepairerPhone", value2);
				dictionary.Add("RepairTime", model.RepairTime.Value.ToString("yyyy-MM-dd hh:mm:ss"));
				WXZB.Model.ZB_DeviceInfo model3 = new WXZB.BLL.ZB_DeviceInfo().GetModel(model.DeviceId);
				string value3 = "";
				string value4 = "";
				string value5 = "";
				string value6 = "";
				string value7 = "";
				if (model3 != null)
				{
					value3 = ((model3.GuaranteePeriod > DateTime.Now) ? "否" : "是");
					value4 = model3.DeviceName;
					value5 = new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(model3.SitePath);
					value6 = new WXZB.BLL.ZB_TypeInfo().GetTypeNameByPath(model3.TypeId.Value);
					value7 = new WXZB.BLL.ZB_BrandInfo().getBrandNameByPath(model3.ModelId.Value);
				}
				dictionary.Add("IsGuoBao", value3);
				dictionary.Add("DeviceName", value4);
				dictionary.Add("SiteName", value5);
				dictionary.Add("TypeName", value6);
				dictionary.Add("Brand", value7);
				dictionary.Add("MainDesc", model.FaultyDescription);
				dictionary.Add("IsSchoolPass", (model.DeviceState == 7 && this._ac.RoleLevel.Contains(4.ToString())) ? "1" : "0");
				string value8 = "";
				string value9 = "";
				WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(model.MaintenanceId);
				if (modelByMaintainId != null)
				{
					if (modelByMaintainId.IsApprove)
					{
						value8 = "<span style='color:blue;'>通过</span>";
					}
					else
					{
						value8 = "<span style='color:red;'>不通过</span>";
					}
					value9 = modelByMaintainId.ApproveIdea;
				}
				dictionary.Add("SchoolPassText", value8);
				dictionary.Add("SchoolPassIdea", value9);
				string value10 = "";
				string value11 = "";
				if (model.DeviceState == 12 && this._ac.RoleLevel.Contains(3.ToString()))
				{
					dictionary.Add("IsCountyPass", "1");
				}
				else if (modelByMaintainId != null && !modelByMaintainId.IsCountyApprove && model.DeviceState == 13)
				{
					dictionary.Add("IsCountyPass", "2");
					value10 = "<span style='color:red;'>不通过</span>";
					value11 = modelByMaintainId.CountyApproveIdea;
				}
				else
				{
					dictionary.Add("IsCountyPass", "0");
				}
				dictionary.Add("CountyPassText", value10);
				dictionary.Add("CountyPassIdea", value11);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x001465A0 File Offset: 0x001447A0
		private void SaveDeclarePass(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"].ToString()));
			if (model == null)
			{
				context.Response.Write("{\"result\":0,\"error\":\"报修装备信息不存在\"}");
				return;
			}
			if (model.ApplyClearingState != 2)
			{
				context.Response.Write("{\"result\":0,\"error\":\"该报修装备已审核费用\"}");
				return;
			}
			WXZB.Model.ZB_SettleMent zb_SettleMent = new WXZB.BLL.ZB_SettleMent().GetModelByMaintainId(model.MaintenanceId);
			if (zb_SettleMent == null)
			{
				zb_SettleMent = new WXZB.Model.ZB_SettleMent();
			}
			try
			{
				decimal num = 0m;
				DataTable dataTable = new WXZB.BLL.ZB_MaintainCost().GetList("MaintainId='" + model.MaintenanceId + "'").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						num += decimal.Parse(dataRow["Money"].ToString());
					}
				}
				zb_SettleMent.TotalMoney = new decimal?(num);
				zb_SettleMent.ExamineTime = new DateTime?(DateTime.Now);
				zb_SettleMent.ExamineUser = new Guid(this._ac.UserId);
				zb_SettleMent.ExamineIdea = context.Request["checkIdea"].ToString();
				if (bool.Parse(context.Request["IsPass"].ToString()))
				{
					zb_SettleMent.IsExamine = true;
					model.ApplyClearingState = new int?(3);
					new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
					this.modelMaintainRecord.Summary = "通过结算审核";
				}
				else
				{
					zb_SettleMent.IsExamine = false;
					model.ApplyClearingState = new int?(5);
					new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
					this.modelMaintainRecord.Summary = "未通过结算审核";
				}
				Guid maintainId = zb_SettleMent.MaintainId;
				if (zb_SettleMent.MaintainId != model.MaintenanceId)
				{
					zb_SettleMent.MaintainId = model.MaintenanceId;
					new WXZB.BLL.ZB_SettleMent().Add(zb_SettleMent);
				}
				else
				{
					new WXZB.BLL.ZB_SettleMent().Update(zb_SettleMent);
				}
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = model.MaintenanceId;
				this.modelMaintainRecord.DeviceState = model.DeviceState;
				this.modelMaintainRecord.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelMaintainRecord.UserId = new Guid(this._ac.UserId);
				this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
				new WXZB.BLL.ZB_MaintainRecord().Add(this.modelMaintainRecord);
				context.Response.Write("{\"result\":1,\"success\":\"\"}");
			}
			catch
			{
				context.Response.Write("{\"result\":0,\"error\":\"审核参数错误\"}");
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x001468EC File Offset: 0x00144AEC
		private void getDeclarePassList(HttpContext context)
		{
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ApplyClearingState IS NOT NULL AND ApplyClearingState!=" + 1);
			if (!string.IsNullOrEmpty(context.Request["SchoolId"].ToString()))
			{
				stringBuilder.Append(" AND MaintenanceType=0 AND CHARINDEX('" + this._ac.modelAreaUser.ColumnPath + "',ZB_MaintenanceInfo.ColumnPath)>0 AND ZB_MaintenanceInfo.ColumnId=" + DataSecurity.FilteSQLStrAll(context.Request["SchoolId"].ToString()));
			}
			else if (string.IsNullOrEmpty(context.Request["SchoolId"].ToString()))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" AND MaintenanceType IN(",
					2,
					",",
					1,
					")AND CHARINDEX('",
					this._ac.modelAreaUser.ColumnPath,
					"',ZB_MaintenanceInfo.ColumnPath)>0 "
				}));
			}
			else if (this._ac.RoleLevel.Contains(3.ToString()) && !string.IsNullOrEmpty(context.Request["keyword"].ToString()))
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',DeviceName)>0 OR CHARINDEX('{0}',RepairCode)>0 OR CHARINDEX('{0}',DeviceCode)>0)", DataSecurity.FilteSQLStrAll(context.Request["keyword"].ToString().Trim()));
			}
			int count = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", num, pageIndex, "RepairCode,DeviceName,DeviceCode,SitePath,ZB_MaintenanceInfo.DeviceState,MaintenanceId,ApplyClearingState,ApplyClearingTime", stringBuilder.ToString(), "case ApplyClearingState when 2 then 0 when 5 then 1 else ApplyClearingState end,RepairTime desc", null).Tables[0];
			StringBuilder stringBuilder2 = new StringBuilder();
			new CommonEnum();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder2.Append(string.Concat(new object[]
				{
					"{\"RepairCode\":\"",
					dataRow["RepairCode"],
					"\",\"DeviceName\":\"",
					dataRow["DeviceName"],
					"\",\"DeviceCode\":\"",
					dataRow["DeviceCode"],
					"\",\"SitePath\":\"",
					new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(dataRow["SitePath"].ToString()),
					"\",\"Status\":\"",
					EnumDescription.GetDescription((CommonEnum.JSState)Enum.Parse(typeof(CommonEnum.JSState), dataRow["ApplyClearingState"].ToString())),
					"\",\"MaintainId\":\"",
					dataRow["MaintenanceId"],
					"\",\"ApplyClearingTime\":\"",
					dataRow["ApplyClearingTime"],
					"\"},"
				}));
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			context.Response.Write(string.Concat(new object[]
			{
				"{\"dt\":[",
				stringBuilder2.ToString(),
				"],\"totalCount\":",
				count,
				",\"totalPages\":",
				(int)Math.Ceiling((double)count / (double)num),
				"}"
			}));
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00146CA8 File Offset: 0x00144EA8
		private void getDeclarePassDetail(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"]));
			if (model != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("RepairCode", model.RepairCode);
				string value = "";
				string value2 = "";
				YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(model.RepairUser);
				if (model2 != null)
				{
					value = model2.CName;
					value2 = (string.IsNullOrEmpty(model2.MobilePhone) ? "" : DESEncrypt.Decrypt(model2.MobilePhone));
				}
				dictionary.Add("RepairerCName", value);
				dictionary.Add("RepairerPhone", value2);
				dictionary.Add("RepairTime", model.RepairTime.Value.ToString("yyyy-MM-dd hh:mm:ss"));
				WXZB.Model.ZB_DeviceInfo model3 = new WXZB.BLL.ZB_DeviceInfo().GetModel(model.DeviceId);
				string value3 = "";
				string value4 = "";
				string value5 = "";
				string value6 = "";
				string value7 = "";
				if (model3 != null)
				{
					value3 = ((model3.GuaranteePeriod > DateTime.Now) ? "否" : "是");
					value4 = model3.DeviceName;
					value5 = new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(model3.SitePath);
					value6 = new WXZB.BLL.ZB_TypeInfo().GetTypeNameByPath(model3.TypeId.Value);
					value7 = new WXZB.BLL.ZB_BrandInfo().getBrandNameByPath(model3.ModelId.Value);
				}
				dictionary.Add("IsGuoBao", value3);
				dictionary.Add("DeviceName", value4);
				dictionary.Add("SiteName", value5);
				dictionary.Add("TypeName", value6);
				dictionary.Add("Brand", value7);
				dictionary.Add("MainDesc", model.FaultyDescription);
				decimal num = 0m;
				decimal num2 = 0m;
				decimal num3 = 0m;
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				DataTable dataTable = GetRecordByPageOrder.GetModel("ZB_MaintainCost LEFT JOIN Site_Dictionary ON DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='ZBUnit')AND DictValue=Convert(nvarchar(10),Unit)", "Money,CostName,DictText Unit,Quantity,UnitCost", string.Concat(new object[]
				{
					"CostType=",
					1,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				}), null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						num += decimal.Parse(dataRow["Money"].ToString());
					}
				}
				DataTable dataTable2 = GetRecordByPageOrder.GetModel("ZB_MaintainCost LEFT JOIN Site_Dictionary ON DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='ZBUnit')AND DictValue=Convert(nvarchar(10),Unit)", "Money,CostName,DictText Unit,Quantity,UnitCost,DeviceBrand,DeviceModel", string.Concat(new object[]
				{
					"CostType=",
					2,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				}), null).Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (!string.IsNullOrEmpty(dataRow2["Money"].ToString()))
					{
						num2 += decimal.Parse(dataRow2["Money"].ToString());
					}
				}
				DataTable dataTable3 = zb_MaintainCost.GetList(string.Concat(new object[]
				{
					"CostType=",
					3,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				})).Tables[0];
				foreach (object obj3 in dataTable3.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (!string.IsNullOrEmpty(dataRow3["Money"].ToString()))
					{
						num3 += decimal.Parse(dataRow3["Money"].ToString());
					}
				}
				dictionary.Add("ServiceCount", num);
				dictionary.Add("Service", dataTable);
				dictionary.Add("PartCount", num2);
				dictionary.Add("Part", dataTable2);
				dictionary.Add("VisitCount", num3);
				dictionary.Add("Visit", dataTable3);
				dictionary.Add("Total", num3 + num2 + num);
				dictionary.Add("IsDeclarePass", (model.ApplyClearingState == 2) ? "1" : "0");
				string value8 = "";
				string value9 = "";
				WXZB.Model.ZB_SettleMent modelByMaintainId = new WXZB.BLL.ZB_SettleMent().GetModelByMaintainId(model.MaintenanceId);
				if (modelByMaintainId != null)
				{
					if (modelByMaintainId.IsExamine)
					{
						value8 = "<span style='color:blue;'>通过</span>";
					}
					else
					{
						value8 = "<span style='color:red;'>不通过</span>";
					}
					value9 = modelByMaintainId.ExamineIdea;
				}
				dictionary.Add("DeclarePassText", value8);
				dictionary.Add("DeclarePassIdea", value9);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0014727C File Offset: 0x0014547C
		private void SaveSettleMentPass(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"].ToString()));
			if (model == null)
			{
				context.Response.Write("{\"result\":0,\"error\":\"报修装备信息不存在\"}");
				return;
			}
			if (model.ApplyClearingState != 3)
			{
				context.Response.Write("{\"result\":0,\"error\":\"该报修装备已结算\"}");
				return;
			}
			WXZB.Model.ZB_SettleMent modelByMaintainId = new WXZB.BLL.ZB_SettleMent().GetModelByMaintainId(model.MaintenanceId);
			try
			{
				model.ApplyClearingState = new int?(4);
				modelByMaintainId.IsSettlement = true;
				modelByMaintainId.SettlementTime = new DateTime?(DateTime.Now);
				if (new WXZB.BLL.ZB_SettleMent().Update(modelByMaintainId) && new WXZB.BLL.ZB_MaintenanceInfo().Update(model))
				{
					this.modelMaintainRecord.Id = Guid.NewGuid();
					this.modelMaintainRecord.MaintainId = model.MaintenanceId;
					this.modelMaintainRecord.DeviceState = model.DeviceState;
					this.modelMaintainRecord.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.modelMaintainRecord.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
					this.modelMaintainRecord.UserId = new Guid(this._ac.UserId);
					this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
					this.modelMaintainRecord.Summary = "费用结算成功";
					new WXZB.BLL.ZB_MaintainRecord().Add(this.modelMaintainRecord);
				}
				context.Response.Write("{\"result\":1,\"success\":\"\"}");
			}
			catch
			{
				context.Response.Write("{\"result\":0,\"error\":\"审核参数错误\"}");
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00147448 File Offset: 0x00145648
		private void getSettleMentPassList(HttpContext context)
		{
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ApplyClearingState=" + 3);
			if (this._ac.modelAreaUser.ColumnDepth > 3)
			{
				stringBuilder.Append(" AND ZB_MaintenanceInfo.ColumnId=" + this._ac.modelAreaUser.ColumnID);
			}
			else
			{
				stringBuilder.Append(" AND CHARINDEX('" + this._ac.modelAreaUser.ColumnPath + "',ZB_MaintenanceInfo.ColumnPath)>0 AND ZB_MaintenanceInfo.ColumnId=" + context.Request["SchoolId"]);
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"].ToString()))
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',DeviceName)>0 OR CHARINDEX('{0}',RepairCode)>0 OR CHARINDEX('{0}',DeviceCode)>0)", DataSecurity.FilteSQLStrAll(context.Request["keyword"].ToString().Trim()));
			}
			int count = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", num, pageIndex, "RepairCode,DeviceName,DeviceCode,SitePath,ZB_MaintenanceInfo.DeviceState,MaintenanceId,ApplyClearingState,ApplyClearingTime", stringBuilder.ToString(), "case ApplyClearingState when 2 then 0 when 5 then 1 else ApplyClearingState end,RepairTime desc", null).Tables[0];
			StringBuilder stringBuilder2 = new StringBuilder();
			new CommonEnum();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder2.Append(string.Concat(new object[]
				{
					"{\"RepairCode\":\"",
					dataRow["RepairCode"],
					"\",\"DeviceName\":\"",
					dataRow["DeviceName"],
					"\",\"DeviceCode\":\"",
					dataRow["DeviceCode"],
					"\",\"SitePath\":\"",
					new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(dataRow["SitePath"].ToString()),
					"\",\"Status\":\"",
					EnumDescription.GetDescription((CommonEnum.JSState)Enum.Parse(typeof(CommonEnum.JSState), dataRow["ApplyClearingState"].ToString())),
					"\",\"MaintainId\":\"",
					dataRow["MaintenanceId"],
					"\",\"ApplyClearingTime\":\"",
					dataRow["ApplyClearingTime"],
					"\"},"
				}));
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			context.Response.Write(string.Concat(new object[]
			{
				"{\"dt\":[",
				stringBuilder2.ToString(),
				"],\"totalCount\":",
				count,
				",\"totalPages\":",
				(int)Math.Ceiling((double)count / (double)num),
				"}"
			}));
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00147778 File Offset: 0x00145978
		private void getSettleMentPassDetail(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"]));
			if (model != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("RepairCode", model.RepairCode);
				string value = "";
				string value2 = "";
				YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(model.RepairUser);
				if (model2 != null)
				{
					value = model2.CName;
					value2 = (string.IsNullOrEmpty(model2.MobilePhone) ? "" : DESEncrypt.Decrypt(model2.MobilePhone));
				}
				dictionary.Add("RepairerCName", value);
				dictionary.Add("RepairerPhone", value2);
				dictionary.Add("RepairTime", model.RepairTime.Value.ToString("yyyy-MM-dd hh:mm:ss"));
				WXZB.Model.ZB_DeviceInfo model3 = new WXZB.BLL.ZB_DeviceInfo().GetModel(model.DeviceId);
				string value3 = "";
				string value4 = "";
				string value5 = "";
				string value6 = "";
				string value7 = "";
				if (model3 != null)
				{
					value3 = ((model3.GuaranteePeriod > DateTime.Now) ? "否" : "是");
					value4 = model3.DeviceName;
					value5 = new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(model3.SitePath);
					value6 = new WXZB.BLL.ZB_TypeInfo().GetTypeNameByPath(model3.TypeId.Value);
					value7 = new WXZB.BLL.ZB_BrandInfo().getBrandNameByPath(model3.ModelId.Value);
				}
				dictionary.Add("IsGuoBao", value3);
				dictionary.Add("DeviceName", value4);
				dictionary.Add("SiteName", value5);
				dictionary.Add("TypeName", value6);
				dictionary.Add("Brand", value7);
				dictionary.Add("MainDesc", model.FaultyDescription);
				decimal num = 0m;
				decimal num2 = 0m;
				decimal num3 = 0m;
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				DataTable dataTable = GetRecordByPageOrder.GetModel("ZB_MaintainCost LEFT JOIN Site_Dictionary ON DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='ZBUnit')AND DictValue=Convert(nvarchar(10),Unit)", "Money,CostName,DictText Unit,Quantity,UnitCost", string.Concat(new object[]
				{
					"CostType=",
					1,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				}), null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						num += decimal.Parse(dataRow["Money"].ToString());
					}
				}
				DataTable dataTable2 = GetRecordByPageOrder.GetModel("ZB_MaintainCost LEFT JOIN Site_Dictionary ON DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='ZBUnit')AND DictValue=Convert(nvarchar(10),Unit)", "Money,CostName,DictText Unit,Quantity,UnitCost,DeviceBrand,DeviceModel", string.Concat(new object[]
				{
					"CostType=",
					2,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				}), null).Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (!string.IsNullOrEmpty(dataRow2["Money"].ToString()))
					{
						num2 += decimal.Parse(dataRow2["Money"].ToString());
					}
				}
				DataTable dataTable3 = zb_MaintainCost.GetList(string.Concat(new object[]
				{
					"CostType=",
					3,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				})).Tables[0];
				foreach (object obj3 in dataTable3.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (!string.IsNullOrEmpty(dataRow3["Money"].ToString()))
					{
						num3 += decimal.Parse(dataRow3["Money"].ToString());
					}
				}
				dictionary.Add("ServiceCount", num);
				dictionary.Add("Service", dataTable);
				dictionary.Add("PartCount", num2);
				dictionary.Add("Part", dataTable2);
				dictionary.Add("VisitCount", num3);
				dictionary.Add("Visit", dataTable3);
				dictionary.Add("Total", num3 + num2 + num);
				CommonEnum.JSState jsstate = (CommonEnum.JSState)Enum.Parse(typeof(CommonEnum.JSState), model.ApplyClearingState.ToString());
				WXZB.Model.ZB_SettleMent modelByMaintainId = new WXZB.BLL.ZB_SettleMent().GetModelByMaintainId(model.MaintenanceId);
				string value8 = "";
				string value9 = "";
				string value10 = "";
				string value11 = "";
				if (modelByMaintainId != null)
				{
					YunEdu.Model.aspnet_Membership model4 = new YunEdu.BLL.aspnet_Membership().GetModel(modelByMaintainId.ExamineUser);
					if (model4 != null)
					{
						YunEdu.Model.BM_Areas model5 = new YunEdu.BLL.BM_Areas().GetModel(model4.ColumnID);
						if (model5 != null)
						{
							value8 = model5.AreaName;
						}
					}
					value9 = modelByMaintainId.ExamineTime.ToString();
					value10 = modelByMaintainId.ExamineIdea;
					value11 = modelByMaintainId.SettlementTime.ToString();
				}
				dictionary.Add("Audit", EnumDescription.GetDescription(jsstate));
				dictionary.Add("AuditUnit", value8);
				dictionary.Add("AuditTime", value9);
				dictionary.Add("AuditIdea", value10);
				dictionary.Add("SettleTime", value11);
				dictionary.Add("IsSettlePass", (model.ApplyClearingState == 3) ? "1" : "0");
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00147E04 File Offset: 0x00146004
		private void getAccpetList(HttpContext context)
		{
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"ZB_MaintenanceInfo.DeviceState IN(",
				3,
				",",
				5,
				",",
				4,
				")AND ZB_MaintenanceInfo.ColumnId=",
				this._ac.modelAreaUser.ColumnID
			}));
			if (!string.IsNullOrEmpty(context.Request["keyword"].ToString()))
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',DeviceName)>0 OR CHARINDEX('{0}',RepairCode)>0 OR CHARINDEX('{0}',DeviceCode)>0)", DataSecurity.FilteSQLStrAll(context.Request["keyword"].ToString().Trim()));
			}
			int count = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId", num, pageIndex, "RepairCode,DeviceName,DeviceCode,SitePath,ZB_MaintenanceInfo.DeviceState,RepairTime,MaintenanceType,MaintenanceId,ZB_MaintenanceInfo.ColumnId", stringBuilder.ToString(), "case ZB_MaintenanceInfo.DeviceState when 4 then 5 when 5 then 4 else ZB_MaintenanceInfo.DeviceState end,RepairTime desc", null).Tables[0];
			StringBuilder stringBuilder2 = new StringBuilder();
			new CommonEnum();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = "";
				if (int.Parse(dataRow["MaintenanceType"].ToString()) == 1)
				{
					WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(new Guid(dataRow["MaintenanceId"].ToString()));
					if (modelByMaintainId != null)
					{
						Guid companiessId = modelByMaintainId.CompaniessId;
						if (modelByMaintainId.CompaniessId != Guid.Empty)
						{
							text = new WXZB.BLL.ZB_Companiess().GetModel(modelByMaintainId.CompaniessId).Name;
							goto IL_203;
						}
					}
					text = "未知企业";
				}
				else if (int.Parse(dataRow["MaintenanceType"].ToString()) == 0)
				{
					text = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(dataRow["ColumnId"].ToString())).AreaName;
				}
				IL_203:
				stringBuilder2.Append(string.Concat(new object[]
				{
					"{\"RepairCode\":\"",
					dataRow["RepairCode"],
					"\",\"DeviceName\":\"",
					dataRow["DeviceName"],
					"\",\"DeviceCode\":\"",
					dataRow["DeviceCode"],
					"\",\"SitePath\":\"",
					new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(dataRow["SitePath"].ToString()),
					"\",\"Status\":\"",
					EnumDescription.GetDescription((CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), dataRow["DeviceState"].ToString())),
					"\",\"MaintainId\":\"",
					dataRow["MaintenanceId"],
					"\",\"RepairTime\":\"",
					dataRow["RepairTime"],
					"\",\"MaintainUnit\":\"",
					text,
					"\"},"
				}));
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			context.Response.Write(string.Concat(new object[]
			{
				"{\"dt\":[",
				stringBuilder2.ToString(),
				"],\"totalCount\":",
				count,
				",\"totalPages\":",
				(int)Math.Ceiling((double)count / (double)num),
				"}"
			}));
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x001481F0 File Offset: 0x001463F0
		private void getAccpetPassDetail(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"]));
			if (model != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("RepairCode", model.RepairCode);
				string value = "";
				string value2 = "";
				YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(model.RepairUser);
				if (model2 != null)
				{
					value = model2.CName;
					value2 = (string.IsNullOrEmpty(model2.MobilePhone) ? "" : DESEncrypt.Decrypt(model2.MobilePhone));
				}
				dictionary.Add("RepairerCName", value);
				dictionary.Add("RepairerPhone", value2);
				dictionary.Add("RepairTime", model.RepairTime.Value.ToString("yyyy-MM-dd hh:mm:ss"));
				WXZB.Model.ZB_DeviceInfo model3 = new WXZB.BLL.ZB_DeviceInfo().GetModel(model.DeviceId);
				string value3 = "";
				string value4 = "";
				string value5 = "";
				string value6 = "";
				string value7 = "";
				if (model3 != null)
				{
					value3 = ((model3.GuaranteePeriod > DateTime.Now) ? "否" : "是");
					value4 = model3.DeviceName;
					value5 = new WXZB.BLL.ZB_SiteInfo().GetSiteNameByPath(model3.SitePath);
					value6 = new WXZB.BLL.ZB_TypeInfo().GetTypeNameByPath(model3.TypeId.Value);
					value7 = new WXZB.BLL.ZB_BrandInfo().getBrandNameByPath(model3.ModelId.Value);
				}
				dictionary.Add("IsGuoBao", value3);
				dictionary.Add("DeviceName", value4);
				dictionary.Add("SiteName", value5);
				dictionary.Add("TypeName", value6);
				dictionary.Add("Brand", value7);
				dictionary.Add("MainDesc", model.FaultyDescription);
				decimal num = 0m;
				decimal num2 = 0m;
				decimal num3 = 0m;
				WXZB.BLL.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost();
				DataTable dataTable = GetRecordByPageOrder.GetModel("ZB_MaintainCost LEFT JOIN Site_Dictionary ON DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='ZBUnit')AND DictValue=Convert(nvarchar(10),Unit)", "Money,CostName,DictText Unit,Quantity,UnitCost", string.Concat(new object[]
				{
					"CostType=",
					1,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				}), null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						num += decimal.Parse(dataRow["Money"].ToString());
					}
				}
				DataTable dataTable2 = GetRecordByPageOrder.GetModel("ZB_MaintainCost LEFT JOIN Site_Dictionary ON DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='ZBUnit')AND DictValue=Convert(nvarchar(10),Unit)", "Money,CostName,DictText Unit,Quantity,UnitCost,DeviceBrand,DeviceModel", string.Concat(new object[]
				{
					"CostType=",
					2,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				}), null).Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (!string.IsNullOrEmpty(dataRow2["Money"].ToString()))
					{
						num2 += decimal.Parse(dataRow2["Money"].ToString());
					}
				}
				DataTable dataTable3 = zb_MaintainCost.GetList(string.Concat(new object[]
				{
					"CostType=",
					3,
					" and MaintainId='",
					model.MaintenanceId,
					"'"
				})).Tables[0];
				foreach (object obj3 in dataTable3.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (!string.IsNullOrEmpty(dataRow3["Money"].ToString()))
					{
						num3 += decimal.Parse(dataRow3["Money"].ToString());
					}
				}
				dictionary.Add("ServiceCount", num);
				dictionary.Add("Service", dataTable);
				dictionary.Add("PartCount", num2);
				dictionary.Add("Part", dataTable2);
				dictionary.Add("VisitCount", num3);
				dictionary.Add("Visit", dataTable3);
				dictionary.Add("Total", num3 + num2 + num);
				dictionary.Add("IsAcceptPass", (model.DeviceState == 3) ? "1" : "0");
				new WXZB.BLL.ZB_SettleMent().GetModelByMaintainId(model.MaintenanceId);
				if (model.IsAccept)
				{
					dictionary.Add("AcceptPassText", "<span style='color:blue;'>通过</span>");
				}
				else
				{
					dictionary.Add("AcceptPassText", "<span style='color:red;'>不通过</span>");
				}
				dictionary.Add("AcceptPassIdea", model.AcceptOpinion);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x001487B0 File Offset: 0x001469B0
		private void SaveAcceptPass(HttpContext context)
		{
			WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(new Guid(context.Request["MaintainId"].ToString()));
			if (model == null)
			{
				context.Response.Write("{\"result\":0,\"error\":\"报修装备信息不存在\"}");
				return;
			}
			if (model.DeviceState != 3)
			{
				context.Response.Write("{\"result\":0,\"error\":\"该报修装备已验收\"}");
				return;
			}
			if (new WXZB.BLL.ZB_SettleMent().GetModelByMaintainId(model.MaintenanceId) == null)
			{
				WXZB.Model.ZB_SettleMent zb_SettleMent = new WXZB.Model.ZB_SettleMent();
			}
			try
			{
				model.AcceptTIme = new DateTime?(DateTime.Now);
				model.AcceptUser = new Guid(this._ac.UserId);
				model.AcceptOpinion = context.Request["checkIdea"].ToString();
				if (bool.Parse(context.Request["IsPass"].ToString()))
				{
					this.modelMaintainRecord.Summary = "装备验收通过";
					model.IsAccept = true;
					model.IsMaintenanceFinish = true;
					model.DeviceState = new int?(4);
					model.ApplyClearingState = new int?(1);
					model.MaintenanceFinishTime = new DateTime?(DateTime.Now);
					if (new WXZB.BLL.ZB_MaintenanceInfo().Update(model))
					{
						WXZB.Model.ZB_DeviceInfo model2 = new WXZB.BLL.ZB_DeviceInfo().GetModel(model.DeviceId);
						if (model2 != null)
						{
							model2.DeviceState = new int?(0);
							if (model2.MaintenanceNum == null)
							{
								model2.MaintenanceNum = new int?(1);
							}
							else
							{
								model2.MaintenanceNum = new int?(model2.MaintenanceNum.Value + 1);
							}
							new WXZB.BLL.ZB_DeviceInfo().Update(model2);
						}
					}
				}
				else
				{
					this.modelMaintainRecord.Summary = "装备验收不通过";
					model.IsAccept = false;
					model.IsMaintenanceFinish = false;
					model.DeviceState = new int?(5);
					new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
				}
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = model.MaintenanceId;
				this.modelMaintainRecord.DeviceState = model.DeviceState;
				this.modelMaintainRecord.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelMaintainRecord.UserId = new Guid(this._ac.UserId);
				this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
				new WXZB.BLL.ZB_MaintainRecord().Add(this.modelMaintainRecord);
				context.Response.Write("{\"result\":1,\"success\":\"\"}");
			}
			catch
			{
				context.Response.Write("{\"result\":0,\"error\":\"审核参数错误\"}");
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x00148A88 File Offset: 0x00146C88
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001FA6 RID: 8102
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04001FA7 RID: 8103
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();
	}
}
