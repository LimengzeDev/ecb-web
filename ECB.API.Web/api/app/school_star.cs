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
	// Token: 0x02000049 RID: 73
	public class school_star : IHttpHandler
	{
		// Token: 0x06000314 RID: 788 RVA: 0x0003DAD0 File Offset: 0x0003BCD0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getStars":
				this.GetStars(context);
				break;
			case "getTypeList":
				this.GetTypeList(context);
				break;
			case "setStar":
				this.SetStar(context);
				break;
			case "addStarType":
				this.AddStarType(context);
				break;
			case "deleteStarType":
				this.DeleteStarType(context);
				break;
			case "GetStarDetail":
				this.GetStarDetail(context);
				break;
			case "GetStarsbyMonth":
				this.GetStarsbyMonth(context);
				break;
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0003DBE4 File Offset: 0x0003BDE4
		private void GetStarDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				DataTable detail = this.bll_schoolStar.GetDetail(id);
				actionResult.data = detail;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0003DC4C File Offset: 0x0003BE4C
		private void GetTypeList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataTable dataTable = this.bll_schoolStarType.GetList(0, "ColumnId=" + num, "OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0003DD0C File Offset: 0x0003BF0C
		private void GetStars(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.BLL.JC_TermInfos jc_TermInfos = new ECB.API.BLL.JC_TermInfos();
				ECB.API.Model.JC_TermInfos curTerm = jc_TermInfos.GetCurTerm(num);
				if (curTerm != null)
				{
					DataTable dataTable = this.bll_schoolStar.GetList(num, curTerm.ID).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0003DE14 File Offset: 0x0003C014
		private void SetStar(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string g = context.Request.Form["studentId"];
			string g2 = context.Request.Form["starType"];
			string praiseDesc = context.Request.Form["description"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid typeId = new Guid(g2);
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.BLL.JC_TermInfos jc_TermInfos = new ECB.API.BLL.JC_TermInfos();
				ECB.API.BLL.JC_StudentInfos jc_StudentInfos = new ECB.API.BLL.JC_StudentInfos();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_StudentInfos model2 = jc_StudentInfos.GetModel(new Guid(g));
					if (model2 != null)
					{
						ECB.API.Model.JC_TermInfos curTerm = jc_TermInfos.GetCurTerm(model.ColumnID);
						ECB.API.Model.ecb_SchoolStars ecb_SchoolStars = this.bll_schoolStar.GetModel(model.ColumnID, typeId, curTerm.ID);
						if (ecb_SchoolStars != null)
						{
							ecb_SchoolStars.ClassId = model2.ClassID;
							ecb_SchoolStars.GradeId = model2.GradeID;
							ecb_SchoolStars.TermId = curTerm.ID;
							ecb_SchoolStars.StudentId = model2.ID;
							ecb_SchoolStars.CreateTime = DateTime.Now;
							ecb_SchoolStars.CreateUserId = model.UserId;
							ecb_SchoolStars.PraiseDesc = praiseDesc;
							this.bll_schoolStar.Update(ecb_SchoolStars);
						}
						else
						{
							ecb_SchoolStars = new ECB.API.Model.ecb_SchoolStars();
							ecb_SchoolStars.Id = Guid.NewGuid();
							ecb_SchoolStars.ColumnId = model.ColumnID;
							ecb_SchoolStars.ColumnPath = model.ColumnPath;
							ecb_SchoolStars.TypeId = typeId;
							ecb_SchoolStars.ClassId = model2.ClassID;
							ecb_SchoolStars.GradeId = model2.GradeID;
							ecb_SchoolStars.TermId = curTerm.ID;
							ecb_SchoolStars.StudentId = model2.ID;
							ecb_SchoolStars.CreateTime = DateTime.Now;
							ecb_SchoolStars.CreateUserId = model.UserId;
							ecb_SchoolStars.PraiseDesc = praiseDesc;
							this.bll_schoolStar.Add(ecb_SchoolStars);
						}
						ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
						xy_app_msg.id = Guid.NewGuid();
						xy_app_msg.cateId = "05";
						xy_app_msg.catePath = "05";
						xy_app_msg.businessId = ecb_SchoolStars.Id.ToString();
						xy_app_msg.send_time = new DateTime?(DateTime.Now);
						xy_app_msg.send_userId = model.UserId;
						xy_app_msg.msg_type = new int?(2);
						xy_app_msg.receive_type = new int?(3);
						xy_app_msg.msg_title = "校园之星";
						xy_app_msg.msg_content = new ECB.API.BLL.BM_Areas().GetModel(model.ColumnID).AreaName + "新一代校园之星产生了，快来看看吧！";
						List<string> list = new List<string>();
						list = new ECB.API.BLL.JC_StudentInfos().getprentsIdsbyColumnId(model.ColumnID);
						DataSet listCustom = new ECB.API.BLL.UserInfos().GetListCustom("a.ColumnId = " + model.ColumnID);
						if (listCustom != null && listCustom.Tables.Count > 0 && listCustom.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in listCustom.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (dataRow["UserID"].ToString() != "")
								{
									list.Add(dataRow["UserID"].ToString().ToLower() ?? "");
								}
							}
						}
						list.Remove(text.ToLower());
						if (list.Count > 0)
						{
							xy_app_msg.receive_num = new int?(list.Count);
							new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/school-star-list.html", "");
						}
						actionResult.code = true;
						actionResult.msg = "设置成功";
						actionResult.data = ecb_SchoolStars.Id.ToString();
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "未获取到学生信息";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份信息失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份信息失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0003E318 File Offset: 0x0003C518
		private void AddStarType(HttpContext context)
		{
			int num = 0;
			int orderId = 99;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["orderId"];
			string name = DataSecurity.FilteSQLStr(context.Request.Form["name"]);
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out orderId);
			}
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				if (!this.bll_schoolStarType.Exists(num, name))
				{
					ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
					ECB.API.Model.ecb_SchoolStarsType ecb_SchoolStarsType = new ECB.API.Model.ecb_SchoolStarsType();
					ecb_SchoolStarsType.ColumnId = model.ColumnID;
					ecb_SchoolStarsType.ColumnPath = model.ColumnPath;
					ecb_SchoolStarsType.Name = name;
					ecb_SchoolStarsType.OrderId = orderId;
					this.bll_schoolStarType.Add(ecb_SchoolStarsType);
					actionResult.code = true;
					actionResult.msg = "添加成功";
					actionResult.data = ecb_SchoolStarsType.ID;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "此类型已存在";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "添加失败";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0003E488 File Offset: 0x0003C688
		private void DeleteStarType(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				if (!this.bll_schoolStar.ExistsRecord(empty))
				{
					this.bll_schoolStarType.Delete(empty);
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "此类型已被使用,不能删除";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "类型信息不存在";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0003E54C File Offset: 0x0003C74C
		private void GetStarsbyMonth(HttpContext context)
		{
			int num = 12;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num2;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num2))
			{
				string text2 = context.Request.QueryString["page"];
				if (!string.IsNullOrEmpty(text2) && text2 != "0")
				{
					int.TryParse(text2, out pageIndex);
				}
				int recordCount = this.bll_schoolStar.GetRecordCount(" ColumnId=" + num2);
				int pageCount = (int)Math.Ceiling((double)recordCount / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList("ecb_SchoolStars a left join ecb_SchoolStarsType b on a.TypeId=b.ID left join aspnet_Membership c on a.StudentId=c.UserId ", num, pageIndex, "a.*,b.Name StarType,c.CName,c.Photo,CONVERT(varchar(7),CreateTime, 120 ) Date", " a.ColumnId=" + num2, "a.CreateTime DESC", null).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					string b = "";
					List<school_star.CollapseEntity> list = new List<school_star.CollapseEntity>();
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						string text3 = dataTable.Rows[i]["Date"].ToString();
						if (text3 != b)
						{
							school_star.CollapseEntity collapseEntity = new school_star.CollapseEntity
							{
								starsDate = Convert.ToDateTime(text3).ToString("yyyy年MM月")
							};
							DataRow[] array = dataTable.Select(" Date='" + text3 + "' ");
							if (array != null && array.Length > 0)
							{
								foreach (DataRow dataRow in array)
								{
									school_star.CollapseChilds item = new school_star.CollapseChilds
									{
										Id = dataRow["Id"].ToString(),
										Photo = dataRow["Photo"].ToString(),
										StarType = dataRow["StarType"].ToString(),
										CName = dataRow["CName"].ToString(),
										PraiseDesc = dataRow["PraiseDesc"].ToString()
									};
									collapseEntity.childs.Add(item);
								}
							}
							b = text3;
							list.Add(collapseEntity);
						}
					}
					actionResult.code = true;
					actionResult.obj = list;
					actionResult.pageCount = pageCount;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "暂无信息";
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0003E874 File Offset: 0x0003CA74
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000167 RID: 359
		private ECB.API.BLL.ecb_SchoolStars bll_schoolStar = new ECB.API.BLL.ecb_SchoolStars();

		// Token: 0x04000168 RID: 360
		private ECB.API.BLL.ecb_SchoolStarsType bll_schoolStarType = new ECB.API.BLL.ecb_SchoolStarsType();

		// Token: 0x0200004A RID: 74
		private class CollapseEntity
		{
			// Token: 0x170000BC RID: 188
			// (get) Token: 0x0600031E RID: 798 RVA: 0x0003E8A8 File Offset: 0x0003CAA8
			// (set) Token: 0x0600031F RID: 799 RVA: 0x0003E8BF File Offset: 0x0003CABF
			public string starsDate { get; set; }

			// Token: 0x04000169 RID: 361
			public List<school_star.CollapseChilds> childs = new List<school_star.CollapseChilds>();
		}

		// Token: 0x0200004B RID: 75
		private class CollapseChilds
		{
			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06000321 RID: 801 RVA: 0x0003E8DC File Offset: 0x0003CADC
			// (set) Token: 0x06000322 RID: 802 RVA: 0x0003E8F3 File Offset: 0x0003CAF3
			public string Id { get; set; }

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000323 RID: 803 RVA: 0x0003E8FC File Offset: 0x0003CAFC
			// (set) Token: 0x06000324 RID: 804 RVA: 0x0003E913 File Offset: 0x0003CB13
			public string Photo { get; set; }

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000325 RID: 805 RVA: 0x0003E91C File Offset: 0x0003CB1C
			// (set) Token: 0x06000326 RID: 806 RVA: 0x0003E933 File Offset: 0x0003CB33
			public string StarType { get; set; }

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000327 RID: 807 RVA: 0x0003E93C File Offset: 0x0003CB3C
			// (set) Token: 0x06000328 RID: 808 RVA: 0x0003E953 File Offset: 0x0003CB53
			public string CName { get; set; }

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000329 RID: 809 RVA: 0x0003E95C File Offset: 0x0003CB5C
			// (set) Token: 0x0600032A RID: 810 RVA: 0x0003E973 File Offset: 0x0003CB73
			public string PraiseDesc { get; set; }
		}
	}
}
