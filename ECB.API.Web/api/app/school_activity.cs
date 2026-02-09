using System;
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
	// Token: 0x02000043 RID: 67
	public class school_activity : IHttpHandler
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00037F1C File Offset: 0x0003611C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getList"))
				{
					if (!(text2 == "delete"))
					{
						if (!(text2 == "add"))
						{
							if (text2 == "setType")
							{
								this.setActivityType(context);
							}
						}
						else
						{
							this.AddSchoolActivity(context);
						}
					}
					else
					{
						this.DeleteSchoolActivity(context);
					}
				}
				else
				{
					this.GetSchoolActivityList(context);
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00037FA8 File Offset: 0x000361A8
		private void GetSchoolActivityList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string str = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["page"];
			string text3 = context.Request.QueryString["isEnable"];
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out num);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageIndex);
				string showField = " a.*,b.CName ";
				string text4 = " dbo.ecb_SchoolActivity a LEFT JOIN dbo.aspnet_Membership b ON a.CreateUserId=b.UserId  ";
				string text5 = " a.ColumnId =" + str + " ";
				if (!string.IsNullOrEmpty(text3))
				{
					text5 = text5 + " and IsEnable='" + text3 + "'";
				}
				string orderField = " a.CreateTime DESC ";
				int count = GetRecordByPageOrder.GetCount(text4, text5, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text4, num, pageIndex, showField, text5, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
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

		// Token: 0x060002D8 RID: 728 RVA: 0x00038178 File Offset: 0x00036378
		private void DeleteSchoolActivity(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (this.bll_SchoolActivity.Delete(empty))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到校园风采信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00038224 File Offset: 0x00036424
		private void AddSchoolActivity(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string title = context.Request.Form["Title"];
			string text = context.Request.Form["UserId"];
			string s = context.Request.Form["IsEnable"];
			string text2 = context.Request.Form["ImgPath"];
			string text3 = context.Request.Form["Id"];
			string text4 = "";
			string[] array = new string[context.Request.Files.Count];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					if (!string.IsNullOrEmpty(text3))
					{
						this.model_SchoolActivity = this.bll_SchoolActivity.GetModel(new Guid(text3));
					}
					this.model_SchoolActivity.ColumnId = model.ColumnID;
					this.model_SchoolActivity.ColumnPath = model.ColumnPath;
					this.model_SchoolActivity.Title = title;
					this.model_SchoolActivity.IsEnable = int.Parse(s);
					this.model_SchoolActivity.CreateUserId = model.UserId;
					this.model_SchoolActivity.CreateTime = DateTime.Now;
					if (context.Request.Files.Count > 0 && string.IsNullOrEmpty(text2))
					{
						string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.images,
							model.ColumnID,
							model.UserId,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
						string text5 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
						for (int i = 0; i < context.Request.Files.Count; i++)
						{
							HttpPostedFile httpPostedFile = context.Request.Files[i];
							if (httpPostedFile != null)
							{
								if (!Directory.Exists(text5))
								{
									Directory.CreateDirectory(text5);
								}
								array[i] = text4;
								httpPostedFile.SaveAs(text5 + httpPostedFile.FileName);
								text4 = text4 + (text5 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
							}
						}
						text4 = text4.Substring(0, text4.Length - 1);
						this.model_SchoolActivity.ImgPath = text4;
					}
					else
					{
						this.model_SchoolActivity.ImgPath = text2;
					}
					if (string.IsNullOrEmpty(text3))
					{
						this.model_SchoolActivity.ID = Guid.NewGuid();
						if (!this.bll_SchoolActivity.Add(this.model_SchoolActivity))
						{
							actionResult.code = false;
							actionResult.msg = "添加风采失败！";
						}
						else
						{
							actionResult.code = true;
							actionResult.msg = "添加风采成功！";
							ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
							ecb_Active_School.ColumnId = new int?(this.model_SchoolActivity.ColumnId);
							ecb_Active_School.ColumnPath = this.model_SchoolActivity.ColumnPath;
							ecb_Active_School.ScoreType = new int?(1);
							ecb_Active_School.Score = new decimal?(1m);
							ecb_Active_School.ContinueDays = new int?(0);
							ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
							ECB.API.BLL.ecb_Active_School ecb_Active_School2 = new ECB.API.BLL.ecb_Active_School();
							ecb_Active_School2.addActiveScore(ecb_Active_School);
						}
					}
					else
					{
						actionResult.code = true;
						if (!this.bll_SchoolActivity.Update(this.model_SchoolActivity))
						{
							actionResult.code = false;
							actionResult.msg = "修改风采失败！";
						}
						else
						{
							actionResult.code = true;
							actionResult.msg = "修改风采成功！";
						}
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000386C4 File Offset: 0x000368C4
		private void setActivityType(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			string s = context.Request.QueryString["isEnable"];
			Guid empty = Guid.Empty;
			this.model_SchoolActivity = new ECB.API.Model.ecb_SchoolActivity();
			actionResult.code = false;
			actionResult.msg = "未获取到校园风采信息";
			if (Guid.TryParse(input, out empty))
			{
				this.model_SchoolActivity = this.bll_SchoolActivity.GetModel(empty);
				if (this.model_SchoolActivity != null)
				{
					this.model_SchoolActivity.IsEnable = ((int.Parse(s) == 0) ? 1 : 0);
					if (this.bll_SchoolActivity.Update(this.model_SchoolActivity))
					{
						actionResult.code = true;
						actionResult.msg = "设置成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "设置失败";
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002DB RID: 731 RVA: 0x000387D8 File Offset: 0x000369D8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400014D RID: 333
		private ECB.API.Model.ecb_SchoolActivity model_SchoolActivity = new ECB.API.Model.ecb_SchoolActivity();

		// Token: 0x0400014E RID: 334
		private ECB.API.BLL.ecb_SchoolActivity bll_SchoolActivity = new ECB.API.BLL.ecb_SchoolActivity();
	}
}
