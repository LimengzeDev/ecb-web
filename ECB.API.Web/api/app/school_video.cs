using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200004C RID: 76
	public class school_video : IHttpHandler
	{
		// Token: 0x0600032C RID: 812 RVA: 0x0003E984 File Offset: 0x0003CB84
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "Getschoolvideos":
				this.Getschoolvideos(context);
				break;
			case "SaveVideo":
				this.SaveVideo(context);
				break;
			case "getschoolvideocount":
				this.getschoolvideocount(context);
				break;
			case "update":
				this.update(context);
				break;
			case "delvideo":
				this.delvideo(context);
				break;
			case "moveup":
				this.moveup(context);
				break;
			case "movedown":
				this.movedown(context);
				break;
			case "deletefiles":
				this.deletefiles(context);
				break;
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0003EACC File Offset: 0x0003CCCC
		private void deletefiles(HttpContext context)
		{
			string jsonData = context.Request.QueryString["filelist"];
			DataTable dataTable = JsonHelper.JsonToDataTable(jsonData);
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = ConfigHelper.GetConfigString("UPLOADROOT") + dataRow["path"].ToString();
				}
			}
			context.Response.Write("{\"code\":\"1\"}");
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0003EBA0 File Offset: 0x0003CDA0
		private void movedown(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.bll_schoolvideo.MoveDown(new Guid(text));
			}
			context.Response.Write("{\"code\":\"1\"}");
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0003EBF4 File Offset: 0x0003CDF4
		private void moveup(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.bll_schoolvideo.MoveUp(new Guid(text));
			}
			context.Response.Write("{\"code\":\"1\"}");
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0003EC48 File Offset: 0x0003CE48
		private void delvideo(HttpContext context)
		{
			string g = context.Request.QueryString["Id"];
			this.model_schoolvideo = this.bll_schoolvideo.GetModel(new Guid(g));
			string str;
			if (this.model_schoolvideo != null)
			{
				this.bll_schoolvideo.Del(new Guid(g));
				str = "1";
			}
			else
			{
				str = "0";
			}
			context.Response.Write("{\"code\":\"" + str + "\"}");
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0003ECD8 File Offset: 0x0003CED8
		private void update(HttpContext context)
		{
			string g = context.Request.QueryString["Id"];
			string s = context.Request.QueryString["IsTop"];
			this.model_schoolvideo = this.bll_schoolvideo.GetModel(new Guid(g));
			string str;
			if (this.model_schoolvideo != null)
			{
				this.model_schoolvideo.IsTop = int.Parse(s);
				this.bll_schoolvideo.Update(this.model_schoolvideo);
				str = "1";
			}
			else
			{
				str = "0";
			}
			context.Response.Write("{\"code\":\"" + str + "\"}");
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0003ED90 File Offset: 0x0003CF90
		private void getschoolvideocount(HttpContext context)
		{
			string str = context.Request.QueryString["ColumnId"];
			int recordCount = this.bll_schoolvideo.GetRecordCount("ColumnId =" + str);
			context.Response.Write("{\"Count\":\"" + recordCount + "\"}");
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0003EDEC File Offset: 0x0003CFEC
		private void SaveVideo(HttpContext context)
		{
			string s = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string jsonData = context.Request.Form["filelist"];
			string g = context.Request.Form["UserId"];
			string name = context.Request.Form["title"];
			List<VideoInfo> list = new List<VideoInfo>();
			DataTable dataTable = JsonHelper.JsonToDataTable(jsonData);
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(new VideoInfo
					{
						name = dataRow["name"].ToString(),
						path = dataRow["path"].ToString()
					});
				}
			}
			this.model_schoolvideo = new ECB.API.Model.ecb_SchoolVideo();
			this.model_schoolvideo.ColumnId = int.Parse(s);
			this.model_schoolvideo.ColumnPath = columnPath;
			this.model_schoolvideo.CreateDate = DateTime.Now;
			this.model_schoolvideo.CreateUserId = new Guid(g);
			this.model_schoolvideo.Name = name;
			this.model_schoolvideo.IsTop = 0;
			this.bll_schoolvideo.Add(list, this.model_schoolvideo);
			context.Response.Write("{\"msg\":\"保存成功\"}");
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0003EFC4 File Offset: 0x0003D1C4
		private void Getschoolvideos(HttpContext context)
		{
			string str = context.Request.QueryString["ColumnId"];
			DataTable value = this.bll_schoolvideo.GetList(0, "ColumnId =" + str, "Sort").Tables[0];
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm':'ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(value, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0003F048 File Offset: 0x0003D248
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000170 RID: 368
		private string _type = "";

		// Token: 0x04000171 RID: 369
		private ECB.API.Model.ecb_SchoolVideo model_schoolvideo = new ECB.API.Model.ecb_SchoolVideo();

		// Token: 0x04000172 RID: 370
		private ECB.API.BLL.ecb_SchoolVideo bll_schoolvideo = new ECB.API.BLL.ecb_SchoolVideo();
	}
}
