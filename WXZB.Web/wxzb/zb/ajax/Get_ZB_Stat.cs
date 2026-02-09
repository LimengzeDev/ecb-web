using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x0200005B RID: 91
	public class Get_ZB_Stat : IHttpHandler
	{
		// Token: 0x06000221 RID: 545 RVA: 0x000293F8 File Offset: 0x000275F8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetAmountStat"))
					{
						if (!(text2 == "getSchoolStat"))
						{
							if (!(text2 == "devicelist"))
							{
								if (text2 == "GetReportCustom")
								{
									this.GetReportCustom(context);
								}
							}
							else
							{
								this.GetSchoolDevices(context);
							}
						}
						else
						{
							this.GetSchoolStat(context);
						}
					}
					else
					{
						this.GetAmountStat(context);
					}
				}
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00029490 File Offset: 0x00027690
		private void GetAmountStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			string propeCode = context.Request.QueryString["propCode"];
			if (columnID == 0)
			{
				columnID = this._adminHomePage.modelAreaUser.ColumnID;
			}
			DataSet amountStat = this.bll_devices.GetAmountStat(columnID, propeCode, "");
			if (amountStat != null && amountStat.Tables.Count > 0 && amountStat.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in amountStat.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td class=\"typename\"><span>" + dataRow["TypeName"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["CurrentAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["CurrentTotalMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["AddAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["AddMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["BFAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["BFMoney"].ToString() + "</span></td>");
					stringBuilder.Append("</tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"13\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0002970C File Offset: 0x0002790C
		private void GetSchoolStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			if (columnID == 0)
			{
				columnID = this._adminHomePage.modelAreaUser.ColumnID;
			}
			int parentTypeId;
			int.TryParse(context.Request.QueryString["parentTypeId"], out parentTypeId);
			DataSet schoolsStat = this.bll_devices.GetSchoolsStat(columnID, parentTypeId);
			if (schoolsStat != null && schoolsStat.Tables.Count > 0 && schoolsStat.Tables[0].Rows.Count > 0)
			{
				int num = 1;
				foreach (object obj in schoolsStat.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td>" + num.ToString() + "</td>");
					stringBuilder.Append("<td class=\"typename\"><span>" + dataRow["TypeName"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["XingHao"].ToString() + "</td>");
					stringBuilder.Append("<td>" + dataRow["Units"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["Price"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["CurrentAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["CurrentTotalMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["AllAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["AllTotalMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["AddAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["AddMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["BFAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["BFMoney"].ToString() + "</span></td>");
					stringBuilder.Append("</tr>");
					num++;
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"13\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00029A74 File Offset: 0x00027C74
		private void GetReportCustom(HttpContext context)
		{
			string text = context.Request.QueryString["columnIds"];
			string text2 = context.Request.QueryString["secondTypes"];
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			foreach (string text3 in text.Split(new char[]
			{
				','
			}))
			{
				if (!string.IsNullOrEmpty(text3))
				{
					list.Add(int.Parse(text3));
				}
			}
			foreach (string text3 in text2.Split(new char[]
			{
				','
			}))
			{
				if (!string.IsNullOrEmpty(text3))
				{
					list2.Add(int.Parse(text3));
				}
			}
			DataSet reportCustom = this.bll_devices.GetReportCustom(list, list2);
			StringBuilder stringBuilder = new StringBuilder();
			if (reportCustom != null && reportCustom.Tables.Count > 0 && reportCustom.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in reportCustom.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					foreach (object obj2 in reportCustom.Tables[0].Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						if (dataColumn.ColumnName == "AreaName")
						{
							stringBuilder.Append("<td class=\"school_name\"><span>" + dataRow[dataColumn.ColumnName] + "</span></td>");
						}
						else
						{
							stringBuilder.Append("<td>" + dataRow[dataColumn.ColumnName] + "</td>");
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00029D48 File Offset: 0x00027F48
		private void GetSchoolDevices(HttpContext context)
		{
			string s = string.Empty;
			int num = 10;
			if (context.Request.QueryString["page"] != null)
			{
				s = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out num);
			}
			GetZBTypeList.CommonModel commonModel = new GetZBTypeList.CommonModel();
			string strWhere = this.GetStrWhere(context);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetList("ZB_DeviceInfo", num, int.Parse(s), "*", strWhere, "CreateTime desc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td>" + dataRow["DeviceName"].ToString() + "</td>");
					stringBuilder.Append("<td>" + dataRow["DeviceCode"].ToString() + "</td>");
					DataTable dataTable = GetRecordByPageOrder.GetModel("Site_Dictionary", "*", "DictTypeId=87 and DictValue=" + int.Parse(dataRow["DeviceState"].ToString()), null).Tables[0];
					if (dataTable != null)
					{
						stringBuilder.Append("<td>" + dataTable.Rows[0]["DictText"] + "</td>");
					}
					else
					{
						stringBuilder.Append("<td>-</td>");
					}
					this.type1 = this.blltype.GetModel(int.Parse(dataRow["TypeId"].ToString()));
					if (this.type1 != null)
					{
						stringBuilder.Append("<td>" + this.blltype.GetTypeNameByPath(this.type1.TypePath) + "</td>");
					}
					else
					{
						stringBuilder.Append("<td>无</td>");
					}
					this.modelbrand = this.bllbrand.GetModel(int.Parse(dataRow["ModelId"].ToString()));
					if (this.modelbrand != null)
					{
						stringBuilder.Append("<td>" + this.bllbrand.getBrandNameByPath(this.modelbrand.BrandPath) + "</td>");
					}
					else
					{
						stringBuilder.Append("<td>无</td>");
					}
					stringBuilder.Append("<td>" + dataRow["DevicePrice"].ToString() + "</td>");
					this.modelsite = this.bllsite.GetModel(int.Parse(dataRow["SiteId"].ToString()));
					if (this.modelsite != null)
					{
						stringBuilder.Append("<td>" + this.bllsite.GetSiteNameByPath(this.modelsite.SitePath) + "</td>");
					}
					else
					{
						stringBuilder.Append("<td>无</td>");
					}
					if (string.IsNullOrEmpty(dataRow["MaintenanceNum"].ToString()))
					{
						dataRow["MaintenanceNum"] = "0";
					}
					stringBuilder.Append(string.Concat(new string[]
					{
						"<td><a href=\"javascript:MaintenNum('",
						dataRow["Id"].ToString(),
						"');\"> ",
						dataRow["MaintenanceNum"].ToString(),
						" </a></td>"
					}));
					stringBuilder.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			commonModel.Content = stringBuilder.ToString();
			commonModel.totalCount = GetRecordByPageOrder.GetCount("ZB_DeviceInfo", strWhere, null);
			commonModel.totalPages = (commonModel.totalCount + num - 1) / num;
			if (commonModel.totalPages == 0)
			{
				commonModel.Content = "<tr><td colspan=\"12\">暂无数据</td></tr>";
				commonModel.totalCount = 0;
				commonModel.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(commonModel));
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0002A230 File Offset: 0x00028430
		private string GetStrWhere(HttpContext context)
		{
			string text = "1=1 and ColumnId ='" + context.Request.Form["columnId"] + "'";
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string text2 = context.Request.Form["droptype"];
				if (text2 != null)
				{
					if (!(text2 == "1"))
					{
						if (text2 == "2")
						{
							text = text + " and DeviceName like '%" + str + "%'";
						}
					}
					else
					{
						text = text + " and DeviceCode like '%" + str + "%'";
					}
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["ddlMaintenStateId"]) && context.Request.Form["ddlMaintenStateId"].Trim() != "0")
			{
				text = text + " and DeviceState like " + context.Request.Form["ddlMaintenStateId"];
			}
			if (!string.IsNullOrEmpty(context.Request.Form["ddlDeviceBrand"]) && context.Request.Form["ddlDeviceBrand"].Trim() != "0")
			{
				text = text + " and ModelId in ( select BrandModeid from ZB_BrandModelInfo where ParentID=" + context.Request.Form["ddlDeviceBrand"] + ")";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["hidTypeId"]) && context.Request.Form["hidTypeId"].Trim() != "0")
			{
				string text3 = text;
				text = string.Concat(new string[]
				{
					text3,
					" and ( TypeId in ( select Id from ZB_TypeInfo where ParentID=",
					context.Request.Form["hidTypeId"],
					") or TypeId=",
					context.Request.Form["hidTypeId"],
					" )"
				});
			}
			string text4 = context.Request.Form["hidSchoolId"];
			if (!string.IsNullOrEmpty(context.Request.Form["hidSchoolId"]) && !context.Request.Form["hidSchoolId"].Equals("0"))
			{
				this.modelAreas = this.bllAreas.GetModel(int.Parse(context.Request.Form["hidSchoolId"]));
				if (this.modelAreas != null)
				{
					text = text + " and ColumnPath like '" + this.modelAreas.ColumnPath + "%'";
				}
			}
			return text;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0002A588 File Offset: 0x00028788
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040004D0 RID: 1232
		private AdminCommonJC _adminHomePage = new AdminCommonJC();

		// Token: 0x040004D1 RID: 1233
		private WXZB.BLL.ZB_DeviceInfo bll_devices = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040004D2 RID: 1234
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004D3 RID: 1235
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x040004D4 RID: 1236
		private YunEdu.Model.Site_Dictionary modelDictionary = new YunEdu.Model.Site_Dictionary();

		// Token: 0x040004D5 RID: 1237
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040004D6 RID: 1238
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040004D7 RID: 1239
		private WXZB.Model.ZB_TypeInfo type1 = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040004D8 RID: 1240
		private WXZB.BLL.ZB_SiteInfo bllsite = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x040004D9 RID: 1241
		private WXZB.Model.ZB_SiteInfo modelsite = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x040004DA RID: 1242
		private WXZB.BLL.ZB_BrandInfo bllbrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x040004DB RID: 1243
		private WXZB.Model.ZB_BrandInfo modelbrand = new WXZB.Model.ZB_BrandInfo();
	}
}
