using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200003C RID: 60
	public class project_manager : IHttpHandler
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00035858 File Offset: 0x00033A58
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getList"))
				{
					if (!(text2 == "clearAuthResult"))
					{
						if (!(text2 == "GetErtificationList"))
						{
							if (text2 == "ChearErtificationResults")
							{
								this.ChearErtificationResults(context);
							}
						}
						else
						{
							this.GetErtificationList(context);
						}
					}
					else
					{
						this.ClearAuthResult(context);
					}
				}
				else
				{
					this.GetProjectList(context);
				}
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000358E4 File Offset: 0x00033AE4
		private void GetErtificationList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["AreaPath"];
			string text2 = context.Request.QueryString["name"];
			string strWhere = string.Empty;
			if (!string.IsNullOrEmpty(text2))
			{
				strWhere = string.Concat(new string[]
				{
					" AreaPath+'|' like '",
					text,
					"|%' and IsEnabled=1 and len(isnull(AuthResult,''))>0 and CHARINDEX('",
					text2,
					"',SystemName) >0"
				});
			}
			else
			{
				strWhere = " AreaPath+'|' like '" + text + "|%' and IsEnabled=1 and len(isnull(AuthResult,''))>0";
			}
			string orderField = "ID ";
			int num = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_Config", num, pageIndex, "*", strWhere, orderField, null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("fullname");
				string text3 = "";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string[] array = dataRow["AreaPath"].ToString().Split(new char[]
					{
						'|'
					});
					foreach (string text4 in array)
					{
						if (text4 != "")
						{
							text3 += new ECB.API.BLL.BM_Areas().GetModel(int.Parse(text4)).AreaName;
						}
					}
					dataRow["fullname"] = text3;
				}
				actionResult.code = true;
				actionResult.data = dataTable;
				int count = GetRecordByPageOrder.GetCount("JC_Config", strWhere, null);
				actionResult.pageCount = (int)Math.Ceiling((double)count / (double)num);
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到数据";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00035B78 File Offset: 0x00033D78
		private void ChearErtificationResults(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.JC_Config model = new ECB.API.BLL.JC_Config().GetModel(new Guid(text));
				model.AuthResult = "";
				if (new ECB.API.BLL.JC_Config().Update(model))
				{
					actionResult.code = true;
					actionResult.msg = "清除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "清除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息错误";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00035C38 File Offset: 0x00033E38
		private void GetProjectList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				string showField = "ID,b.ColumnID,b.AreaName,DomainName,SystemName,UseVersion";
				string text4 = "JC_Config a left join BM_Areas b on a.AreaId=b.ColumnID";
				string strWhere = "a.AreaPath+'|' like '" + model.ColumnPath + "|%' and len(isnull(ApiUrl,''))>0 and IsEnabled=1";
				string orderField = "a.AreaId";
				int count = GetRecordByPageOrder.GetCount(text4, strWhere, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text4, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["DomainName"] = DESEncrypt.Decrypt(dataRow["DomainName"].ToString(), "Xue@Yun%66");
					}
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00035E8C File Offset: 0x0003408C
		private void ClearAuthResult(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["projectId"];
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(empty);
				if (model != null)
				{
					model.AuthResult = "";
					jc_Config.Update(model);
					actionResult.code = true;
					actionResult.msg = "清除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未找到配置信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未找到配置信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00035F58 File Offset: 0x00034158
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
