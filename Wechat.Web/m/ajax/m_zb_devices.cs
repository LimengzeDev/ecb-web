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

namespace Wechat.Web.m.ajax
{
	// Token: 0x02000042 RID: 66
	public class m_zb_devices : IHttpHandler
	{
		// Token: 0x0600019C RID: 412 RVA: 0x000233CC File Offset: 0x000215CC
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				this.ac = new AdminCommonJC();
				context.Response.ContentType = "application/json";
				string text = context.Request.QueryString["action"];
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = text;
					if (text2 != null)
					{
						if (!(text2 == "getinfo"))
						{
							if (!(text2 == "saveinfo"))
							{
								if (!(text2 == "getlist"))
								{
									if (text2 == "getRepairDetail")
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
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"resault\":\"1\"}");
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000234A8 File Offset: 0x000216A8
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

		// Token: 0x0600019E RID: 414 RVA: 0x00023848 File Offset: 0x00021A48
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

		// Token: 0x0600019F RID: 415 RVA: 0x00023A60 File Offset: 0x00021C60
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
			catch (Exception ex)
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

		// Token: 0x060001A0 RID: 416 RVA: 0x00023E94 File Offset: 0x00022094
		private void GetList(HttpContext context)
		{
			WXZB.BLL.ZB_SiteInfo zb_SiteInfo = new WXZB.BLL.ZB_SiteInfo();
			WXZB.Model.ZB_SiteInfo zb_SiteInfo2 = new WXZB.Model.ZB_SiteInfo();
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000240C4 File Offset: 0x000222C4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000110 RID: 272
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000111 RID: 273
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000112 RID: 274
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000113 RID: 275
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000114 RID: 276
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000115 RID: 277
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000116 RID: 278
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000117 RID: 279
		private WXZB.Model.ZB_BrandInfo modelBrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000118 RID: 280
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000119 RID: 281
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400011A RID: 282
		private WXZB.BLL.ZB_DeviceInfo bll_devices = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400011B RID: 283
		private WXZB.Model.ZB_DeviceInfo model_device = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400011C RID: 284
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintence = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x0400011D RID: 285
		private WXZB.Model.ZB_MaintenanceInfo modelMaintence = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400011E RID: 286
		private QyUploadFileApi _uploadFileApi = new QyUploadFileApi();

		// Token: 0x0400011F RID: 287
		private AdminCommonJC ac;

		// Token: 0x02000043 RID: 67
		private class ListInfos
		{
			// Token: 0x04000120 RID: 288
			public DataTable dt;

			// Token: 0x04000121 RID: 289
			public int totalPages;

			// Token: 0x04000122 RID: 290
			public int totalCount;
		}
	}
}
