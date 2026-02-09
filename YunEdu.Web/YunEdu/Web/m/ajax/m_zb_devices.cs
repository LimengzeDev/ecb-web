using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin.Apis;

namespace YunEdu.Web.m.ajax
{
	// Token: 0x02000217 RID: 535
	public class m_zb_devices : IHttpHandler
	{
		// Token: 0x06000FA8 RID: 4008 RVA: 0x00148AAC File Offset: 0x00146CAC
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				this.ac = new AdminCommonJC();
				context.Response.ContentType = "application/json";
				string text = context.Request.QueryString["action"];
				string a;
				if (!string.IsNullOrEmpty(text) && (a = text) != null)
				{
					if (!(a == "getinfo"))
					{
						if (!(a == "saveinfo"))
						{
							if (!(a == "getlist"))
							{
								if (a == "getRepairDetail")
								{
									this.getRepairDetail(context);
								}
							}
							else
							{
								this.GetList(context);
							}
						}
						else
						{
							this.SaveInfo(context);
						}
					}
					else
					{
						this.GetDeviceInfo(context);
					}
				}
			}
			catch (Exception)
			{
				context.Response.Write("{\"resault\":\"1\"}");
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00148B74 File Offset: 0x00146D74
		private void GetDeviceInfo(HttpContext context)
		{
			string text = context.Request.QueryString["QRCodeNo"];
			if (!string.IsNullOrEmpty(text))
			{
				WXZB.Model.ZB_DeviceInfo model = this.bll_devices.GetModel(text);
				if (model != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("DeviceCode", model.DeviceCode);
					dictionary.Add("DeviceName", model.DeviceName);
					dictionary.Add("EquipNo", model.EquipNo);
					dictionary.Add("TypeName", this.bllTypeInfo.GetTypeNameByPath(model.TypeId.Value));
					dictionary.Add("BrandName", this.bllBrandInfo.getBrandNameByPath(model.ModelId.Value));
					dictionary.Add("DevicePrice", model.DevicePrice.Value.ToString());
					DataTable dataTable = this.bllDictionary.GetList("DictTypeId = 87 and DictValue ='" + model.DeviceState.ToString() + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						dictionary.Add("DeviceState", dataTable.Rows[0]["DictText"].ToString());
					}
					else
					{
						dictionary.Add("DeviceState", "");
					}
					this.modelArea = this.bllArea.GetModel(Convert.ToInt32(model.ColumnId));
					dictionary.Add("AreaName", (this.modelArea != null) ? this.modelArea.AreaName : "");
					string value = string.Empty;
					if (model.SiteId > 0)
					{
						this.modelSiteInfo = this.bllSiteInfo.GetModel(Convert.ToInt32(model.SiteId));
						if (this.modelSiteInfo != null)
						{
							string siteName = this.modelSiteInfo.SiteName;
							if (this.modelSiteInfo.ParentID.Value != 0)
							{
								string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
								value = siteName2 + " " + siteName;
							}
							else
							{
								value = siteName;
							}
						}
					}
					dictionary.Add("SiteName", value);
					dictionary.Add("EquipTime", (model.EquipTime != null) ? model.EquipTime.Value.ToString("yyyy-MM-dd") : "");
					dictionary.Add("GuaranteePeriod", (model.GuaranteePeriod != null) ? model.GuaranteePeriod.Value.ToString("yyyy-MM-dd") : "");
					YunEdu.Model.aspnet_Membership model2 = this.bll_Membership.GetModel(model.Owner);
					dictionary.Add("Owner", (model2 != null) ? model2.CName : "");
					dictionary.Add("MoneyPlace", model.MoneyPlace);
					dictionary.Add("Supplier", model.Supplier);
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00148EC4 File Offset: 0x001470C4
		private void getRepairDetail(HttpContext context)
		{
			Guid maintenanceId;
			if (Guid.TryParse(context.Request.QueryString["id"], out maintenanceId))
			{
				this.modelMaintence = this.bllMaintence.GetModel(maintenanceId);
				if (this.modelMaintence != null)
				{
					this.model_device = this.bll_devices.GetModel(this.modelMaintence.DeviceId);
					if (this.model_device != null)
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary.Add("RepairCode", this.modelMaintence.RepairCode);
						dictionary.Add("DeviceName", this.model_device.DeviceName);
						dictionary.Add("TypeName", this.bllTypeInfo.GetTypeNameByPath(this.model_device.TypeId.Value));
						dictionary.Add("BrandName", this.bllBrandInfo.getBrandNameByPath(this.model_device.ModelId.Value));
						DataTable dataTable = this.bllDictionary.GetList("DictTypeId = 87 and DictValue ='" + this.model_device.DeviceState.ToString() + "'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							dictionary.Add("DeviceState", dataTable.Rows[0]["DictText"].ToString());
						}
						else
						{
							dictionary.Add("DeviceState", "");
						}
						dictionary.Add("SiteName", this.bllSiteInfo.GetSiteName(this.model_device.SiteId.ToString()));
						dictionary.Add("Desc", this.modelMaintence.FaultyDescription);
						dictionary.Add("Pictrue", this.modelMaintence.Pictrue);
						context.Response.Write(JsonConvert.SerializeObject(dictionary));
					}
				}
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x001490B0 File Offset: 0x001472B0
		private void SaveInfo(HttpContext context)
		{
			string text = context.Request.QueryString["hidImgMediaId"];
			string text2 = context.Request.QueryString["hidImgList"];
			try
			{
				List<string> list = new List<string>();
				string directory = CodeTable.GetDirectory(this.ac.modelAreaUser.ColumnPath, this.ac.UserName, CodeTable.FileType.images);
				if (!string.IsNullOrEmpty(text))
				{
					foreach (string media_id in text.Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string text3 = this._uploadFileApi.DownLoadFile(directory, media_id);
						if (!string.IsNullOrEmpty(text3))
						{
							list.Add(text3);
						}
					}
				}
				text2 += string.Join("|", list);
			}
			catch (Exception)
			{
				text2 = "";
			}
			string text4 = context.Request.QueryString["QRCodeNo"];
			string text5 = context.Request.QueryString["Desc"];
			if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5))
			{
				WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
				WXZB.Model.ZB_DeviceInfo model = zb_DeviceInfo.GetModel(text4);
				WXZB.BLL.ZB_MaintenanceInfo zb_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();
				WXZB.Model.ZB_MaintenanceInfo zb_MaintenanceInfo2 = new WXZB.Model.ZB_MaintenanceInfo();
				WXZB.BLL.ZB_MaintainRecord zb_MaintainRecord = new WXZB.BLL.ZB_MaintainRecord();
				WXZB.Model.ZB_MaintainRecord zb_MaintainRecord2 = new WXZB.Model.ZB_MaintainRecord();
				if (model != null)
				{
					if (model.DeviceState != 0)
					{
						context.Response.Write("{\"resault\":\"不能报修" + EnumDescription.GetDescription((CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), model.DeviceState.ToString())) + "的装备\"}");
						return;
					}
					if (this.ac.modelAreaUser.ColumnID != model.ColumnId)
					{
						context.Response.Write("{\"resault\":\"只能报修本校的装备\"}");
						return;
					}
					zb_MaintenanceInfo2.MaintenanceId = Guid.NewGuid();
					zb_MaintenanceInfo2.DeviceId = model.Id;
					zb_MaintenanceInfo2.RepairUser = new Guid(this.ac.UserId);
					zb_MaintenanceInfo2.RepairTime = new DateTime?(DateTime.Now);
					zb_MaintenanceInfo2.FaultyDescription = text5;
					zb_MaintenanceInfo2.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
					zb_MaintenanceInfo2.ColumnPath = this.ac.modelAreaUser.ColumnPath;
					zb_MaintenanceInfo2.IsMaintenanceFinish = false;
					zb_MaintenanceInfo2.IsAccept = false;
					zb_MaintenanceInfo2.Pictrue = text2;
					zb_MaintenanceInfo2.DeviceState = new int?(1);
					zb_MaintenanceInfo2.RepairCode = zb_MaintenanceInfo.GetNewRepairCode(this.ac.modelAreaUser.ColumnID);
					zb_MaintenanceInfo2.MaintenanceType = new int?(0);
					zb_MaintainRecord2.Id = Guid.NewGuid();
					zb_MaintainRecord2.MaintainId = zb_MaintenanceInfo2.MaintenanceId;
					zb_MaintainRecord2.DeviceState = zb_MaintenanceInfo2.DeviceState;
					zb_MaintainRecord2.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
					zb_MaintainRecord2.ColumnPath = this.ac.modelAreaUser.ColumnPath;
					zb_MaintainRecord2.UserId = new Guid(this.ac.UserId);
					zb_MaintainRecord2.Time = zb_MaintenanceInfo2.RepairTime;
					zb_MaintainRecord2.Summary = "新增报修";
					model.DeviceState = new int?(1);
					if (zb_MaintenanceInfo.Add(zb_MaintenanceInfo2) && zb_DeviceInfo.Update(model) && zb_MaintainRecord.Add(zb_MaintainRecord2))
					{
						context.Response.Write("{\"resault\":\"success\"}");
						return;
					}
				}
			}
			context.Response.Write("{\"resault\":\"参数错误\"}");
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00149474 File Offset: 0x00147674
		private void GetList(HttpContext context)
		{
			WXZB.BLL.ZB_SiteInfo zb_SiteInfo = new WXZB.BLL.ZB_SiteInfo();
			new WXZB.Model.ZB_SiteInfo();
			int pageIndex = int.Parse(context.Request.Form["page"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.RepairUser = '" + this.ac.UserId.ToString() + "'");
			if (!string.IsNullOrEmpty(context.Request.Form["keyword"]))
			{
				stringBuilder.AppendFormat(" AND (b.DeviceName like '%{0}%' or b.DeviceCode like '%{0}%' or a.RepairCode = '{0}')", context.Request.Form["keyword"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo a LEFT JOIN ZB_DeviceInfo b ON a.DeviceId = b.Id ", 5, pageIndex, "a.MaintenanceId,b.DeviceName,b.SiteId,a.RepairCode,case WHEN a.RepairTime is null then '' else Convert(varchar(30),a.RepairTime,20) END RepairTime,a.DeviceState", stringBuilder.ToString(), "RepairTime desc", null).Tables[0];
			m_zb_devices.ListInfos listInfos = new m_zb_devices.ListInfos();
			dataTable.Columns.Add(new DataColumn("SiteName", Type.GetType("System.String")));
			dataTable.Columns.Add(new DataColumn("Status", Type.GetType("System.String")));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["SiteName"] = zb_SiteInfo.GetSiteName(dataRow["SiteId"].ToString());
				CommonEnum.WXState wxstate = (CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), dataRow["DeviceState"].ToString());
				dataRow["Status"] = EnumDescription.GetDescription(wxstate);
			}
			listInfos.dt = dataTable;
			listInfos.totalCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo a LEFT JOIN ZB_DeviceInfo b ON a.DeviceId = b.Id ", stringBuilder.ToString(), null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x00149680 File Offset: 0x00147880
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001FA8 RID: 8104
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001FA9 RID: 8105
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001FAA RID: 8106
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04001FAB RID: 8107
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001FAC RID: 8108
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04001FAD RID: 8109
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04001FAE RID: 8110
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04001FAF RID: 8111
		private WXZB.Model.ZB_BrandInfo modelBrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04001FB0 RID: 8112
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04001FB1 RID: 8113
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04001FB2 RID: 8114
		private WXZB.BLL.ZB_DeviceInfo bll_devices = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04001FB3 RID: 8115
		private WXZB.Model.ZB_DeviceInfo model_device = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04001FB4 RID: 8116
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintence = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04001FB5 RID: 8117
		private WXZB.Model.ZB_MaintenanceInfo modelMaintence = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04001FB6 RID: 8118
		private QyUploadFileApi _uploadFileApi = new QyUploadFileApi();

		// Token: 0x04001FB7 RID: 8119
		private AdminCommonJC ac;

		// Token: 0x02000218 RID: 536
		private class ListInfos
		{
			// Token: 0x04001FB8 RID: 8120
			public DataTable dt;

			// Token: 0x04001FB9 RID: 8121
			public int totalPages;

			// Token: 0x04001FBA RID: 8122
			public int totalCount;
		}
	}
}
