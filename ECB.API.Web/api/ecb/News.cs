using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000071 RID: 113
	public class News
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x0006AA14 File Offset: 0x00068C14
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getClassNews"))
				{
					if (!(text2 == "getClassNewsInfo"))
					{
						if (!(text2 == "getNextClassNewsInfo"))
						{
							if (!(text2 == "getNewsCategory"))
							{
								if (text2 == "getNewsInfo")
								{
									this.getNewsInfo(context);
								}
							}
							else
							{
								this.getNewsCategory(context);
							}
						}
						else
						{
							this.getNextClassNewsInfo(context);
						}
					}
					else
					{
						this.getClassNewsInfo(context);
					}
				}
				else
				{
					this.getClassNews(context);
				}
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0006AAB4 File Offset: 0x00068CB4
		private void getClassNews(HttpContext context)
		{
			int num = 7;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			string a = context.Request.QueryString["showType"];
			string text4 = context.Request.QueryString["categoryId"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			int num2;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num2))
			{
				int num3 = this.bll_EcbNews.GetRecordCount("ColumnId='" + num2 + "'");
				num3 = (int)Math.Ceiling((double)num3 / (double)num);
				string text5 = "";
				if (a == "1")
				{
					text5 += " AND IsTop=1";
				}
				else if (a == "2")
				{
					text5 += " AND IsSlide=1 AND ImgUrl <>''";
				}
				else if (a == "3")
				{
					text5 += " AND  IsSlide=1 AND IsTop=1  AND ImgUrl <>'' ";
				}
				if (!string.IsNullOrEmpty(text4))
				{
					text5 = text5 + " AND CategoryId=" + text4;
				}
				DataTable dataTable = this.bll_EcbNews.GetListByPage(string.Concat(new object[]
				{
					"ColumnId='",
					num2,
					"' and IsPublish=1 ",
					text5
				}), " Sort ,AddTime DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				actionResult.data = dataTable;
				actionResult.pageCount = num3;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0006AD74 File Offset: 0x00068F74
		private void getClassNewsInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_EcbNews = this.bll_EcbNews.GetModel(id);
				actionResult.data = this.model_EcbNews;
				if (this.model_EcbNews != null)
				{
					actionResult.code = true;
					ECB.API.Model.ecb_news_category model = new ECB.API.BLL.ecb_news_category().GetModel(this.model_EcbNews.CategoryId);
					if (model != null)
					{
						actionResult.obj = model.Name;
					}
					ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(this.model_EcbNews.Author);
					if (model2 != null)
					{
						actionResult.obj1 = model2.CName;
					}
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0006AEA0 File Offset: 0x000690A0
		private void getNextClassNewsInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string a = context.Request.QueryString["showType"];
			string a2 = context.Request.QueryString["page_type"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_EcbNews = this.bll_EcbNews.GetModel(id);
				if (this.model_EcbNews != null)
				{
					string text2 = "";
					if (a == "1")
					{
						text2 += " AND IsTop=1";
					}
					else if (a == "2")
					{
						text2 += " AND IsSlide=1 AND ImgUrl <>''";
					}
					else if (a == "3")
					{
						text2 += " AND  IsSlide=1 AND IsTop=1  AND ImgUrl <>'' ";
					}
					DataTable dataTable = this.bllInterface.GetList("*", "ecb_news", string.Concat(new object[]
					{
						"ColumnId='",
						this.model_EcbNews.ColumnId,
						"' and IsPublish=1 ",
						text2
					}), " Sort ,AddTime DESC").Tables[0];
					int num = 0;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (a2 == "1")
						{
							if (dataRow["Id"].ToString() == id.ToString())
							{
								break;
							}
							this.model_EcbNews = this.bll_EcbNews.GetModel(new Guid(dataRow["Id"].ToString()));
							if (this.model_EcbNews != null)
							{
								actionResult.code = true;
								actionResult.data = this.model_EcbNews;
								ECB.API.Model.ecb_news_category model = new ECB.API.BLL.ecb_news_category().GetModel(this.model_EcbNews.CategoryId);
								if (model != null)
								{
									actionResult.obj = model.Name;
								}
								ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(this.model_EcbNews.Author);
								if (model2 != null)
								{
									actionResult.obj1 = model2.CName;
								}
							}
						}
						else if (a2 == "2")
						{
							if (num == 1)
							{
								this.model_EcbNews = this.bll_EcbNews.GetModel(new Guid(dataRow["Id"].ToString()));
								if (this.model_EcbNews != null)
								{
									actionResult.code = true;
									actionResult.data = this.model_EcbNews;
									ECB.API.Model.ecb_news_category model = new ECB.API.BLL.ecb_news_category().GetModel(this.model_EcbNews.CategoryId);
									if (model != null)
									{
										actionResult.obj = model.Name;
									}
									ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(this.model_EcbNews.Author);
									if (model2 != null)
									{
										actionResult.obj1 = model2.CName;
									}
								}
								break;
							}
							if (dataRow["Id"].ToString() == id.ToString())
							{
								num = 1;
							}
						}
					}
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0006B2E4 File Offset: 0x000694E4
		private void getNewsCategory(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			if (int.TryParse(context.Request.QueryString["columnId"], out num))
			{
				DataTable data = this.BLL_Category.GetList(0, "ParentId=0 and ColumnId=" + num, "SortId").Tables[0];
				actionResult.data = data;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0006B37C File Offset: 0x0006957C
		private void getNewsInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				string[] array = new string[3];
				string[] array2 = new string[3];
				this.model_EcbNews = this.bll_EcbNews.GetModel(id);
				actionResult.data = this.model_EcbNews;
				if (this.model_EcbNews != null)
				{
					actionResult.code = true;
					ECB.API.Model.ecb_news_category model = new ECB.API.BLL.ecb_news_category().GetModel(this.model_EcbNews.CategoryId);
					if (model != null)
					{
						array[0] = model.Name;
					}
					ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(this.model_EcbNews.Author);
					if (model2 != null)
					{
						array2[0] = model2.CName;
					}
					DataTable dataTable = this.bllInterface.GetList("*", "ecb_news", "ColumnId='" + this.model_EcbNews.ColumnId + "' and IsPublish=1 ", " Sort ,AddTime DESC").Tables[0];
					int num = 0;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["Id"].ToString() == id.ToString())
						{
							break;
						}
						this.model_EcbNews = this.bll_EcbNews.GetModel(new Guid(dataRow["Id"].ToString()));
						if (this.model_EcbNews != null)
						{
							actionResult.obj = this.model_EcbNews;
							model = new ECB.API.BLL.ecb_news_category().GetModel(this.model_EcbNews.CategoryId);
							if (model != null)
							{
								array[1] = model.Name;
							}
							model2 = new ECB.API.BLL.aspnet_Membership().GetModel(this.model_EcbNews.Author);
							if (model2 != null)
							{
								array2[1] = model2.CName;
							}
						}
					}
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						if (num == 1)
						{
							this.model_EcbNews = this.bll_EcbNews.GetModel(new Guid(dataRow["Id"].ToString()));
							if (this.model_EcbNews != null)
							{
								actionResult.obj1 = this.model_EcbNews;
								model = new ECB.API.BLL.ecb_news_category().GetModel(this.model_EcbNews.CategoryId);
								if (model != null)
								{
									array[2] = model.Name;
								}
								model2 = new ECB.API.BLL.aspnet_Membership().GetModel(this.model_EcbNews.Author);
								if (model2 != null)
								{
									array2[2] = model2.CName;
								}
							}
							break;
						}
						if (dataRow["Id"].ToString() == id.ToString())
						{
							num = 1;
						}
					}
					actionResult.obj2 = array;
					actionResult.obj3 = array2;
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0400021D RID: 541
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x0400021E RID: 542
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x0400021F RID: 543
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000220 RID: 544
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x04000221 RID: 545
		private Interface bllInterface = new Interface();

		// Token: 0x04000222 RID: 546
		private ECB.API.Model.ecb_news model_EcbNews = new ECB.API.Model.ecb_news();

		// Token: 0x04000223 RID: 547
		private ECB.API.BLL.ecb_news bll_EcbNews = new ECB.API.BLL.ecb_news();

		// Token: 0x04000224 RID: 548
		private ECB.API.BLL.ecb_news_category BLL_Category = new ECB.API.BLL.ecb_news_category();
	}
}
