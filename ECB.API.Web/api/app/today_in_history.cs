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

namespace ECB.API.Web.api.app
{
	// Token: 0x0200005A RID: 90
	public class today_in_history : IHttpHandler
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x0004CC24 File Offset: 0x0004AE24
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			if (type != null)
			{
				if (!(type == "GetTodaylist"))
				{
					if (!(type == "Save"))
					{
						if (!(type == "Del"))
						{
							if (type == "GetDetail")
							{
								this.GetDetail(context);
							}
						}
						else
						{
							this.Del(context);
						}
					}
					else
					{
						this.Save(context);
					}
				}
				else
				{
					this.GetTodaylist(context);
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0004CCC8 File Offset: 0x0004AEC8
		private void GetDetail(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_history.GetList(1, "ID ='" + text + "'", "ID").Tables[0];
				ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(dataTable.Rows[0]["RecordUserId"].ToString()));
				if (model != null)
				{
					dataTable.Columns.Add("Creator");
					dataTable.Rows[0]["Creator"] = model.CName;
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

		// Token: 0x060003C9 RID: 969 RVA: 0x0004CDC8 File Offset: 0x0004AFC8
		private void Del(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.bll_history.Delete(new Guid(text));
				actionResult.code = true;
				actionResult.msg = "保存成功";
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "删除失败";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0004CE50 File Offset: 0x0004B050
		private void Save(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string title = context.Request.Form["title"];
			string text2 = context.Request.Form["content"];
			string text3 = context.Request.Form["zhaiyao"];
			string text4 = context.Request.Form["userId"];
			string s = context.Request.Form["historyTime"];
			string text5 = context.Request.Form["ImgUrl"];
			string text6 = context.Request.Form["Id"];
			if (context.Request.Files.Count > 0)
			{
				string text7 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					CodeTable.FileType.images,
					text,
					text4,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				string text8 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text7);
				for (int i = 0; i < context.Request.Files.Count; i++)
				{
					HttpPostedFile httpPostedFile = context.Request.Files[i];
					if (httpPostedFile != null)
					{
						if (!Directory.Exists(text8))
						{
							Directory.CreateDirectory(text8);
						}
						string str = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
						string str2 = string.Concat(new string[]
						{
							DateTime.Now.Year.ToString(),
							DateTime.Now.Month.ToString(),
							DateTime.Now.Day.ToString(),
							DateTime.Now.Hour.ToString(),
							DateTime.Now.Minute.ToString(),
							DateTime.Now.Second.ToString(),
							DateTime.Now.Millisecond.ToString()
						});
						httpPostedFile.SaveAs(text8 + str2 + "." + str);
						this.model_history.ImgUrl = text7 + str2 + "." + str;
					}
				}
			}
			if (!string.IsNullOrEmpty(text6))
			{
				this.model_history = this.bll_history.GetModel(new Guid(text6));
				if (this.model_history != null)
				{
					this.model_history.ColumnId = int.Parse(text);
					this.model_history.ColumnPath = columnPath;
					this.model_history.Content = text2;
					this.model_history.RecordDate = DateTime.Now;
					this.model_history.RecordUserId = new Guid(text4);
					this.model_history.Title = title;
					this.model_history.ToDay = DateTime.Parse(s);
					if (text3 != null)
					{
						this.model_history.ZhaiYao = text3;
					}
					else
					{
						this.model_history.ZhaiYao = StringHelper.DropHTML(text2, 255);
					}
					if (this.bll_history.Update(this.model_history))
					{
						actionResult.code = true;
						actionResult.msg = "保存成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "保存失败";
					}
				}
			}
			else
			{
				this.model_history.ColumnId = int.Parse(text);
				this.model_history.ColumnPath = columnPath;
				this.model_history.Content = text2;
				this.model_history.RecordDate = DateTime.Now;
				this.model_history.RecordUserId = new Guid(text4);
				this.model_history.Title = title;
				this.model_history.ToDay = DateTime.Parse(s);
				if (text3 != null)
				{
					this.model_history.ZhaiYao = text3;
				}
				else
				{
					this.model_history.ZhaiYao = StringHelper.DropHTML(text2, 255);
				}
				this.model_history.ID = Guid.NewGuid();
				if (this.bll_history.Add(this.model_history))
				{
					actionResult.code = true;
					actionResult.msg = "保存成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "保存失败";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0004D39C File Offset: 0x0004B59C
		private void GetTodaylist(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ColumnId"];
			string strWhere = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.QueryString["where"]))
			{
				DataTable data_where = JsonHelper.JsonToDataTable(context.Request.QueryString["where"]);
				strWhere = this.strWhere(data_where, text);
			}
			else
			{
				strWhere = " ColumnId= " + text + " ";
			}
			string orderField = " CONVERT(varchar(100), ToDay, 110) DESC ";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			DataTable dataTable = GetRecordByPageOrder.GetList("ecb_ToDayInHistory", pageSize, pageIndex, "*", strWhere, orderField, null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			else
			{
				actionResult.code = false;
				actionResult.data = dataTable;
				actionResult.msg = "未获取到数据";
			}
			actionResult.maxLenght = GetRecordByPageOrder.GetCount("ecb_ToDayInHistory", strWhere, null);
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "MM-dd"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0004D52C File Offset: 0x0004B72C
		private string strWhere(DataTable data_where, string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder("  ColumnId= " + columnId);
			foreach (object obj in data_where.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["ClassId"].ToString() != "")
				{
					stringBuilder.Append(" and a.ClassID='" + dataRow["ClassID"].ToString() + "'");
				}
				if (dataRow["SubjectsId"].ToString() != "")
				{
					stringBuilder.Append(" and a.SubjectCode=" + dataRow["SubjectsId"].ToString());
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0004D644 File Offset: 0x0004B844
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400019F RID: 415
		private ECB.API.Model.ecb_ToDayInHistory model_history = new ECB.API.Model.ecb_ToDayInHistory();

		// Token: 0x040001A0 RID: 416
		private ECB.API.BLL.ecb_ToDayInHistory bll_history = new ECB.API.BLL.ecb_ToDayInHistory();

		// Token: 0x040001A1 RID: 417
		private string _type = "";
	}
}
