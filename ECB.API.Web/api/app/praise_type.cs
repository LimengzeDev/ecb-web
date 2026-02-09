using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200003A RID: 58
	public class praise_type : IHttpHandler
	{
		// Token: 0x06000295 RID: 661 RVA: 0x00034BD8 File Offset: 0x00032DD8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetPraiseType":
				this.GetPraiseType(context);
				break;
			case "AddChildtype":
				this.AddChildtype(context);
				break;
			case "upload_file":
				this.upload_file(context);
				break;
			case "gettypedetail":
				this.gettypedetail(context);
				break;
			case "del":
				this.del(context);
				break;
			case "delparentId":
				this.delparentId(context);
				break;
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00034CEC File Offset: 0x00032EEC
		private void delparentId(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			string str = "";
			if (text != "null")
			{
				int recordCount = this.bll_praisetype.GetRecordCount("ParentId = '" + text + "'");
				if (recordCount > 0)
				{
					str = "该类型下存在子级，请先删除子级！";
				}
				else
				{
					this.bll_praisetype.Delete(new Guid(text));
					str = "删除成功";
				}
			}
			context.Response.Write("{\"msg\":\"" + str + "\"}");
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00034D94 File Offset: 0x00032F94
		private void del(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (text != "null")
			{
				this.bll_praisetype.Del(new Guid(text));
			}
			context.Response.Write("{\"msg\":\"删除成功\"}");
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00034DF0 File Offset: 0x00032FF0
		private void gettypedetail(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable value = this.bll_praisetype.GetList(1, "ID ='" + text + "'", "ID").Tables[0];
				IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
				{
					DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm':'ss"
				};
				context.Response.Write(JsonConvert.SerializeObject(value, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}));
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00034E88 File Offset: 0x00033088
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
					array[i] = text3 + DateTime.Now.ToString("yyyyMMddHHmmss") + httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf('.'));
					httpPostedFile.SaveAs(filename);
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(array));
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00035040 File Offset: 0x00033240
		private void AddChildtype(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.Form["ParentId"];
			string name = context.Request.Form["Name"];
			string text = context.Request.Form["UserId"];
			string text2 = context.Request.Form["imgPath"];
			string text3 = "";
			string[] array = new string[context.Request.Files.Count];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					this.model_praisetype = new ECB.API.Model.Ecb_PraiseType();
					this.model_praisetype.ColumnId = model.ColumnID;
					this.model_praisetype.ColumnPath = model.ColumnPath;
					this.model_praisetype.Name = name;
					this.model_praisetype.ParentId = new Guid(g);
					this.model_praisetype.OrderId = this.bll_praisetype.GetMaxorder("ColumnId =" + model.ColumnID) + 1;
					if (context.Request.Files.Count > 0)
					{
						string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.images,
							model.ColumnID,
							model.UserId,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
						string text4 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
						for (int i = 0; i < context.Request.Files.Count; i++)
						{
							HttpPostedFile httpPostedFile = context.Request.Files[i];
							if (httpPostedFile != null)
							{
								if (!Directory.Exists(text4))
								{
									Directory.CreateDirectory(text4);
								}
								array[i] = text3;
								httpPostedFile.SaveAs(text4 + httpPostedFile.FileName);
								text3 = text3 + (text4 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
							}
						}
						text3 = text3.Substring(0, text3.Length - 1);
						this.model_praisetype.ImgPath = text3;
					}
					else if (!string.IsNullOrEmpty(text2))
					{
						this.model_praisetype.ImgPath = text2;
					}
					if (!this.bll_praisetype.Existsbyname(model.ColumnID, Guid.Empty, name))
					{
						if (this.bll_praisetype.Add(this.model_praisetype))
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
					else
					{
						actionResult.code = false;
						actionResult.msg = "保存失败,已存在相同类型";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600029B RID: 667 RVA: 0x00035408 File Offset: 0x00033608
		private void GetPraiseType(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text2 = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out columnId))
			{
				DataSet listbyParentId = this.bll_praisetype.GetListbyParentId(columnId, Guid.Empty);
				if (listbyParentId != null && listbyParentId.Tables.Count > 0 && listbyParentId.Tables[0].Rows.Count > 0)
				{
					List<praise_type.CollapseEntity> list = new List<praise_type.CollapseEntity>();
					foreach (object obj in listbyParentId.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						praise_type.CollapseEntity collapseEntity = new praise_type.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["Name"].ToString(),
							parentId = dataRow["ParentId"].ToString(),
							imgurl = dataRow["ImgPath"].ToString()
						};
						DataSet listbyParentId2 = this.bll_praisetype.GetListbyParentId(columnId, new Guid(collapseEntity.id));
						if (listbyParentId2 != null && listbyParentId2.Tables.Count > 0 && listbyParentId2.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in listbyParentId2.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								praise_type.CollapseEntity item = new praise_type.CollapseEntity
								{
									id = dataRow2["ID"].ToString(),
									name = dataRow2["Name"].ToString(),
									parentId = dataRow2["ParentId"].ToString(),
									imgurl = dataRow2["ImgPath"].ToString()
								};
								collapseEntity.childs.Add(item);
							}
						}
						list.Add(collapseEntity);
					}
					actionResult.code = true;
					actionResult.data = list;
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00035784 File Offset: 0x00033984
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000131 RID: 305
		private ECB.API.Model.Ecb_PraiseType model_praisetype = new ECB.API.Model.Ecb_PraiseType();

		// Token: 0x04000132 RID: 306
		private ECB.API.BLL.Ecb_PraiseType bll_praisetype = new ECB.API.BLL.Ecb_PraiseType();

		// Token: 0x04000133 RID: 307
		private string _type = "";

		// Token: 0x0200003B RID: 59
		private class CollapseEntity
		{
			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x0600029E RID: 670 RVA: 0x000357C4 File Offset: 0x000339C4
			// (set) Token: 0x0600029F RID: 671 RVA: 0x000357DB File Offset: 0x000339DB
			public string name { get; set; }

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060002A0 RID: 672 RVA: 0x000357E4 File Offset: 0x000339E4
			// (set) Token: 0x060002A1 RID: 673 RVA: 0x000357FB File Offset: 0x000339FB
			public string id { get; set; }

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060002A2 RID: 674 RVA: 0x00035804 File Offset: 0x00033A04
			// (set) Token: 0x060002A3 RID: 675 RVA: 0x0003581B File Offset: 0x00033A1B
			public string parentId { get; set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060002A4 RID: 676 RVA: 0x00035824 File Offset: 0x00033A24
			// (set) Token: 0x060002A5 RID: 677 RVA: 0x0003583B File Offset: 0x00033A3B
			public string imgurl { get; set; }

			// Token: 0x04000134 RID: 308
			public List<praise_type.CollapseEntity> childs = new List<praise_type.CollapseEntity>();
		}
	}
}
