using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000104 RID: 260
	public class SchoolLostFound : IHttpHandler
	{
		// Token: 0x060006EA RID: 1770 RVA: 0x00095454 File Offset: 0x00093654
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (a == "getinfos")
				{
					context.Response.Write(this.GetLostFound(context));
					return;
				}
				if (a == "detailinfo")
				{
					context.Response.Write(this.GetDetailInfo(context));
					return;
				}
				if (a == "saveinfo")
				{
					context.Response.Write(this.SaveInfos(context));
					return;
				}
				if (!(a == "editdata"))
				{
					return;
				}
				context.Response.Write(this.GetEditData(context));
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00095524 File Offset: 0x00093724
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

		// Token: 0x060006EC RID: 1772 RVA: 0x000955D4 File Offset: 0x000937D4
		private string GetDetailInfo(HttpContext context)
		{
			string arg = context.Request["id"];
			DataTable value = GetRecordByPageOrder.GetListByVW("JC_SchoolLostFound", 1, "LostName 物品名,PickDate 拾取时间,PickPlace 拾取地点,Finder 拾取人,FinderContacts 联系方式,LostDesc 失物描述,FoundStatus 状态,Loser 领取人,ReceiveDate 领取时间,LoserContacts 领取人联系方式", string.Format("ID='{0}'", arg), "FoundStatus,PickDate DESC", null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00095628 File Offset: 0x00093828
		private string GetEditData(HttpContext context)
		{
			string text = context.Request["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelLostFound = this.bllLostFound.GetModel(new Guid(text));
				this.modelLostFound.LostDesc = StringHelper.DropHTML(this.modelLostFound.LostDesc);
				return JsonConvert.SerializeObject(this.modelLostFound);
			}
			return "[]";
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00095694 File Offset: 0x00093894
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

		// Token: 0x060006EF RID: 1775 RVA: 0x0009596C File Offset: 0x00093B6C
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x000959E6 File Offset: 0x00093BE6
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D48 RID: 3400
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x04000D49 RID: 3401
		private YunEdu.Model.JC_SchoolLostFound modelLostFound = new YunEdu.Model.JC_SchoolLostFound();

		// Token: 0x04000D4A RID: 3402
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000105 RID: 261
		private class ListInfos
		{
			// Token: 0x04000D4B RID: 3403
			public DataTable dt;

			// Token: 0x04000D4C RID: 3404
			public int totalPages;

			// Token: 0x04000D4D RID: 3405
			public int totalCount;
		}
	}
}
