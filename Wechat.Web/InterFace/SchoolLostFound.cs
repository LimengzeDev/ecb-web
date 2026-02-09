using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000020 RID: 32
	public class SchoolLostFound : IHttpHandler
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x0000EE84 File Offset: 0x0000D084
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (!(text == "getinfos"))
					{
						if (!(text == "detailinfo"))
						{
							if (!(text == "saveinfo"))
							{
								if (text == "editdata")
								{
									context.Response.Write(this.GetEditData(context));
								}
							}
							else
							{
								context.Response.Write(this.SaveInfos(context));
							}
						}
						else
						{
							context.Response.Write(this.GetDetailInfo(context));
						}
					}
					else
					{
						context.Response.Write(this.GetLostFound(context));
					}
				}
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000EF64 File Offset: 0x0000D164
		private string GetLostFound(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			SchoolLostFound.ListInfos listInfos = new SchoolLostFound.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_SchoolLostFound", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dt = GetRecordByPageOrder.GetList("JC_SchoolLostFound ", pageSize, pageIndex, "ID,LostName,LostDesc,FoundStatus,case WHEN PickDate is null then '' else Convert(varchar(30),PickDate,20) END PickDate", where, "FoundStatus,PickDate DESC", null).Tables[0];
			listInfos.dt = dt;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000F020 File Offset: 0x0000D220
		private string GetDetailInfo(HttpContext context)
		{
			string arg = context.Request["id"];
			DataTable value = GetRecordByPageOrder.GetListByVW("JC_SchoolLostFound", 1, "LostName 物品名,PickDate 拾取时间,PickPlace 拾取地点,Finder 拾取人,FinderContacts 联系方式,LostDesc 失物描述,FoundStatus 状态,Loser 领取人,ReceiveDate 领取时间,LoserContacts 领取人联系方式", string.Format("ID='{0}'", arg), "FoundStatus,PickDate DESC", null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000F078 File Offset: 0x0000D278
		private string GetEditData(HttpContext context)
		{
			string text = context.Request["id"];
			string result;
			if (!string.IsNullOrEmpty(text))
			{
				this.modelLostFound = this.bllLostFound.GetModel(new Guid(text));
				this.modelLostFound.LostDesc = StringHelper.DropHTML(this.modelLostFound.LostDesc);
				result = JsonConvert.SerializeObject(this.modelLostFound);
			}
			else
			{
				result = "[]";
			}
			return result;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000F0EC File Offset: 0x0000D2EC
		private string SaveInfos(HttpContext context)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			if (context.Request["ID"] != "null" && context.Request["ID"] != "")
			{
				this.modelLostFound = this.bllLostFound.GetModel(new Guid(context.Request["ID"]));
				if (this.modelLostFound.LastEditBy != new Guid(DESEncrypt.Decrypt(context.Request["UserId"])))
				{
					return "{\"resault\":\"只可编辑自己发布的评价!\"}";
				}
				this.modelLostFound = this.bllLostFound.GetModel(new Guid(context.Request["ID"]));
				this.modelLostFound.LostName = context.Request["LostName"];
				this.modelLostFound.PickDate = new DateTime?(Convert.ToDateTime(context.Request["PickDate"]));
				this.modelLostFound.PickPlace = context.Request["PickPlace"];
				this.modelLostFound.LostDesc = context.Request["LostDesc"];
				this.modelLostFound.FinderContacts = context.Request["FinderContacts"];
				if (this.bllLostFound.Update(this.modelLostFound))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			else
			{
				this.modelLostFound.ID = Guid.NewGuid();
				this.modelLostFound.SchoolColumnID = new int?(this.ac.modelAreaUser.ColumnID);
				this.modelLostFound.SchoolColumnPath = this.ac.modelAreaUser.ColumnPath;
				this.modelLostFound.LostName = context.Request["LostName"];
				this.modelLostFound.PickDate = new DateTime?(Convert.ToDateTime(context.Request["PickDate"]));
				this.modelLostFound.PickPlace = context.Request["PickPlace"];
				this.modelLostFound.LostDesc = context.Request["LostDesc"];
				this.modelLostFound.Finder = aspnet_Users.GetCName(new Guid(this.ac.UserId));
				this.modelLostFound.FinderContacts = context.Request["FinderContacts"];
				this.modelLostFound.FoundStatus = new int?(0);
				this.modelLostFound.LastEditDate = new DateTime?(DateTime.Now);
				this.modelLostFound.LastEditBy = new Guid(this.ac.UserId);
				if (this.bllLostFound.Add(this.modelLostFound))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"fail\"}";
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000F404 File Offset: 0x0000D604
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (this.ac.modelAreaUser != null)
			{
				text = text + "and SchoolColumnID=" + this.ac.modelAreaUser.ColumnID;
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (LostName like '%{0}%' or LostDesc like '%{0}%'or PickPlace like '%{0}%') ", context.Request["keyword"]);
			}
			return text;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000F490 File Offset: 0x0000D690
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400008B RID: 139
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x0400008C RID: 140
		private YunEdu.Model.JC_SchoolLostFound modelLostFound = new YunEdu.Model.JC_SchoolLostFound();

		// Token: 0x0400008D RID: 141
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000021 RID: 33
		private class ListInfos
		{
			// Token: 0x0400008E RID: 142
			public DataTable dt;

			// Token: 0x0400008F RID: 143
			public int totalPages;

			// Token: 0x04000090 RID: 144
			public int totalCount;
		}
	}
}
