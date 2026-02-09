using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api
{
	// Token: 0x02000021 RID: 33
	public class ecb_news : IHttpHandler
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0001FA1C File Offset: 0x0001DC1C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetNewsList":
				this.GetNewsList(context);
				break;
			case "GetNewsGategory":
				this.GetNewsGategory(context);
				break;
			case "SaveNews":
				this.SaveNews(context);
				break;
			case "GetNewsDetail":
				this.GetNewsDetail(context);
				break;
			case "upload_file":
				this.upload_file(context);
				break;
			case "DelNews":
				this.DelNews(context);
				break;
			case "SendNewS":
				this.SendNewS(context);
				break;
			case "getSliderNews":
				this.GetSliderNews(context);
				break;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001FB64 File Offset: 0x0001DD64
		private void SendNewS(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			string g = context.Request.QueryString["userId"];
			if (text != "null")
			{
				this.model_ecb_news = this.bll_ecb_news.GetModel(new Guid(text));
				if (this.model_ecb_news != null)
				{
					this.model_ecb_news.IsPublish = 1;
					this.model_ecb_news.UpdateTime = new DateTime?(DateTime.Now);
					this.model_ecb_news.UpdateUser = new Guid(g);
					if (this.bll_ecb_news.Update(this.model_ecb_news))
					{
						context.Response.Write("{\"msg\":\"发布成功\"}");
					}
				}
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001FC3C File Offset: 0x0001DE3C
		private void DelNews(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (text != "null")
			{
				this.bll_ecb_news.Delete(new Guid(text));
			}
			context.Response.Write("{\"msg\":\"删除成功\"}");
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001FC98 File Offset: 0x0001DE98
		private void upload_file(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["UserId"];
			string[] array = new string[context.Request.Files.Count];
			string text3 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}", new object[]
			{
				CodeTable.FileType.images,
				text,
				text2,
				DateTime.Now.ToString("yyyy"),
				DateTime.Now.ToString("MM")
			});
			string text4 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text3);
			for (int i = 0; i < context.Request.Files.Count; i++)
			{
				HttpPostedFile httpPostedFile = context.Request.Files[i];
				if (httpPostedFile != null)
				{
					if (!Directory.Exists(text4))
					{
						Directory.CreateDirectory(text4);
					}
					string filename = text4 + DateTime.Now.ToString("yyyyMMddHHmmss") + httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf('.'));
					array[i] = text3 + "/" + DateTime.Now.ToString("yyyyMMddHHmmss") + httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf('.'));
					httpPostedFile.SaveAs(filename);
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(array));
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001FE54 File Offset: 0x0001E054
		private void GetNewsDetail(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_ecb_news.GetList(1, "ID ='" + text + "'", "ID").Tables[0];
				dataTable.Columns.Add("CategoryName");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["CategoryName"] = this.bll_ecb_news_category.GetModel(int.Parse(dataRow["CategoryId"].ToString())).Name;
				}
				IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
				{
					DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm':'ss"
				};
				context.Response.Write(JsonConvert.SerializeObject(dataTable, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}));
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001FF90 File Offset: 0x0001E190
		private void SaveNews(HttpContext context)
		{
			string text = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string title = context.Request.Form["title"];
			string text2 = context.Request.Form["content"];
			string text3 = context.Request.Form["zhaiyao"];
			string a = context.Request.Form["Istop"];
			string a2 = context.Request.Form["Isslide"];
			string a3 = context.Request.Form["IsShowECB"];
			string a4 = context.Request.Form["Ispublish"];
			string text4 = context.Request.Form["userId"];
			string value = context.Request.Form["categoryId"];
			string text5 = context.Request.Form["ImgUrl"];
			string value2 = context.Request.Form["Sort"];
			string text6 = context.Request.Form["Id"];
			string arg = "1";
			string text7 = text5;
			if (context.Request.Files.Count > 0 && string.IsNullOrEmpty(text5))
			{
				string arg2 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					CodeTable.FileType.images,
					text,
					text4,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				string text8 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg2);
				for (int i = 0; i < context.Request.Files.Count; i++)
				{
					HttpPostedFile httpPostedFile = context.Request.Files[i];
					if (httpPostedFile != null)
					{
						if (!Directory.Exists(text8))
						{
							Directory.CreateDirectory(text8);
						}
						text7 = text8 + DateTime.Now.ToString("yyyyMMddHHmmss") + httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf('.'));
						httpPostedFile.SaveAs(text7);
						text7 = text7.Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "");
					}
				}
			}
			string s;
			if (!string.IsNullOrEmpty(text6))
			{
				this.model_ecb_news = this.bll_ecb_news.GetModel(new Guid(text6));
				this.model_ecb_news.AddTime = this.model_ecb_news.AddTime;
				this.model_ecb_news.Author = this.model_ecb_news.Author;
				this.model_ecb_news.CategoryId = Convert.ToInt32(value);
				this.model_ecb_news.ColumnId = Convert.ToInt32(text);
				this.model_ecb_news.ColumnPath = columnPath;
				this.model_ecb_news.Content = text2;
				if (text3 != "")
				{
					this.model_ecb_news.ZhaiYao = text3;
				}
				else
				{
					this.model_ecb_news.ZhaiYao = StringHelper.DropHTML(text2, 255);
				}
				this.model_ecb_news.ImgUrl = text7;
				this.model_ecb_news.IsPublish = 0;
				if (a2 != "true" && a2 != "1")
				{
					this.model_ecb_news.IsSlide = 0;
				}
				else
				{
					this.model_ecb_news.IsSlide = 1;
				}
				if (a != "true" && a != "1")
				{
					this.model_ecb_news.IsTop = 0;
				}
				else
				{
					this.model_ecb_news.IsTop = 1;
				}
				if (a3 != "true" && a3 != "1")
				{
					this.model_ecb_news.IsShowECB = 0;
				}
				else
				{
					this.model_ecb_news.IsShowECB = 1;
				}
				if (a4 != "true")
				{
					this.model_ecb_news.IsPublish = 0;
				}
				else
				{
					this.model_ecb_news.IsPublish = 1;
				}
				this.model_ecb_news.Sort = Convert.ToInt32(value2);
				this.model_ecb_news.Title = title;
				this.model_ecb_news.UpdateTime = new DateTime?(DateTime.Now);
				this.model_ecb_news.UpdateUser = new Guid(text4);
				string arg3;
				if (this.bll_ecb_news.Update(this.model_ecb_news))
				{
					arg3 = "保存成功";
				}
				else
				{
					arg3 = "保存失败";
				}
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg3);
			}
			else
			{
				this.model_ecb_news = new ECB.API.Model.ecb_news();
				this.model_ecb_news.AddTime = DateTime.Now;
				this.model_ecb_news.Author = new Guid(text4);
				this.model_ecb_news.CategoryId = Convert.ToInt32(value);
				this.model_ecb_news.ColumnId = Convert.ToInt32(text);
				this.model_ecb_news.ColumnPath = columnPath;
				this.model_ecb_news.Content = text2;
				if (text3 != "")
				{
					this.model_ecb_news.ZhaiYao = text3;
				}
				else
				{
					this.model_ecb_news.ZhaiYao = StringHelper.DropHTML(text2, 255);
				}
				this.model_ecb_news.ImgUrl = text7;
				this.model_ecb_news.IsPublish = 0;
				if (a2 != "true" && a2 != "1")
				{
					this.model_ecb_news.IsSlide = 0;
				}
				else
				{
					this.model_ecb_news.IsSlide = 1;
				}
				if (a != "true" && a != "1")
				{
					this.model_ecb_news.IsTop = 0;
				}
				else
				{
					this.model_ecb_news.IsTop = 1;
				}
				if (a3 != "true" && a3 != "1")
				{
					this.model_ecb_news.IsShowECB = 0;
				}
				else
				{
					this.model_ecb_news.IsShowECB = 1;
				}
				if (a4 != "true")
				{
					this.model_ecb_news.IsPublish = 0;
				}
				else
				{
					this.model_ecb_news.IsPublish = 1;
				}
				this.model_ecb_news.Sort = Convert.ToInt32(value2);
				this.model_ecb_news.Title = title;
				string arg3;
				if (this.bll_ecb_news.Add(this.model_ecb_news))
				{
					arg3 = "保存成功";
				}
				else
				{
					arg3 = "保存失败";
				}
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg3);
			}
			context.Response.Write(s);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00020718 File Offset: 0x0001E918
		private void GetNewsGategory(HttpContext context)
		{
			string str = context.Request.QueryString["ColumnId"];
			DataTable dataTable = this.bll_ecb_news_category.GetList(0, "1=1 and ColumnId = '" + str + "'", "SortId").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string value = null;
					if (Convert.ToInt32(dataRow["Depth"].ToString()) == 1)
					{
						value = dataRow["Name"].ToString();
					}
					else if (Convert.ToInt32(dataRow["Depth"].ToString()) >= 2)
					{
						string str2 = null;
						for (int i = 0; i < Convert.ToInt32(dataRow["Depth"].ToString()) - 1; i++)
						{
							str2 += "&nbsp;&nbsp;&nbsp;";
						}
						value = str2 + dataRow["Name"].ToString();
					}
					dataRow["Name"] = value;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dataTable));
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000208B8 File Offset: 0x0001EAB8
		private void GetNewsList(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["UserId"];
			string text3 = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.QueryString["where"]))
			{
				DataTable data_where = JsonHelper.JsonToDataTable(context.Request.QueryString["where"]);
				text3 = this.strWhere(data_where, text);
			}
			else
			{
				text3 = "a.ColumnId='" + text + "'";
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text3 = text3 + " and a.Author='" + text2 + "'";
			}
			else
			{
				text3 += " and a.IsPublish='1'";
			}
			string text4 = "1";
			string text5 = "获取数据成功！";
			string orderField = "AddTime DESC ";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			DataTable dataTable = this.bll_ecb_news.GetTopList(1, text).Tables[0];
			DataTable dataTable2 = GetRecordByPageOrder.GetList("ecb_news a left join aspnet_Membership b on a.Author = b.UserId LEFT JOIN ecb_news_category c ON a.CategoryId = c.Id", pageSize, pageIndex, "a.*,b.CName,c.Name ", text3, orderField, null).Tables[0];
			DataTable value = new DataTable();
			if (!string.IsNullOrEmpty(text2))
			{
				DataView dataView = new DataView(dataTable2);
				value = dataView.ToTable(true, new string[]
				{
					"Id",
					"ColumnId",
					"ColumnPath",
					"CategoryId",
					"ImgUrl",
					"Title",
					"ZhaiYao",
					"Content",
					"Author",
					"AddTime",
					"UpdateUser",
					"UpdateTime",
					"Sort",
					"IsPublish",
					"IsTop",
					"IsSlide",
					"IsShowECB",
					"CName",
					"Name"
				});
			}
			else if (dataTable.Rows.Count > 0 && dataTable2.Rows.Count > 0)
			{
				dataTable.Merge(dataTable2, true, MissingSchemaAction.Add);
				DataView dataView = new DataView(dataTable);
				value = dataView.ToTable(true, new string[]
				{
					"Id",
					"ColumnId",
					"ColumnPath",
					"CategoryId",
					"ImgUrl",
					"Title",
					"ZhaiYao",
					"Content",
					"Author",
					"AddTime",
					"UpdateUser",
					"UpdateTime",
					"Sort",
					"IsPublish",
					"IsTop",
					"IsSlide",
					"IsShowECB",
					"CName",
					"Name"
				});
			}
			int num = this.bll_ecb_news.GetnewsCount(text3);
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm"
			};
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"news\":{2},\"count\":{3}}}", new object[]
			{
				text4,
				text5,
				JsonConvert.SerializeObject(value, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}),
				num
			});
			context.Response.Write(s);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00020C94 File Offset: 0x0001EE94
		private string strWhere(DataTable data_where, string _ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId='" + _ColumnId + "'");
			foreach (object obj in data_where.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["CategoryId"].ToString() != "0")
				{
					stringBuilder.Append(" and a.CategoryId=" + dataRow["CategoryId"].ToString());
				}
				if (!string.IsNullOrEmpty(dataRow["title"].ToString().Trim()))
				{
					stringBuilder.AppendFormat(" and charindex('{0}',a.Title)>0 ", DataSecurity.FilteSQLStrAll(dataRow["title"].ToString().Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00020DB0 File Offset: 0x0001EFB0
		private void GetSliderNews(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["top"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out num);
			}
			if (num == 0)
			{
				num = 4;
			}
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				ECB.API.BLL.ecb_news ecb_news = new ECB.API.BLL.ecb_news();
				DataSet sliderList = ecb_news.GetSliderList(num, columnId);
				if (sliderList != null && sliderList.Tables.Count > 0 && sliderList.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = sliderList.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00020F14 File Offset: 0x0001F114
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400009C RID: 156
		private ECB.API.Model.ecb_news model_ecb_news = new ECB.API.Model.ecb_news();

		// Token: 0x0400009D RID: 157
		private ECB.API.BLL.ecb_news bll_ecb_news = new ECB.API.BLL.ecb_news();

		// Token: 0x0400009E RID: 158
		private ECB.API.Model.ecb_news_category model_ecb_news_category = new ECB.API.Model.ecb_news_category();

		// Token: 0x0400009F RID: 159
		private ECB.API.BLL.ecb_news_category bll_ecb_news_category = new ECB.API.BLL.ecb_news_category();

		// Token: 0x040000A0 RID: 160
		private string _type = "";
	}
}
