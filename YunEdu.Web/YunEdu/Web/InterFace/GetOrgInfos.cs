using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000FD RID: 253
	public class GetOrgInfos : IHttpHandler
	{
		// Token: 0x060006C3 RID: 1731 RVA: 0x0009376C File Offset: 0x0009196C
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				string text = context.Request.Form["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetDeptList")
					{
						this.GetDeptList(context);
						return;
					}
					if (a == "GetOrgContacts")
					{
						this.GetOrgContacts(context);
						return;
					}
					if (!(a == "GetOrgDeptUsers"))
					{
						return;
					}
					this.GetOrgDeptUsers(context);
				}
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000937FC File Offset: 0x000919FC
		private void GetDeptList(HttpContext context)
		{
			JC_Department jc_Department = new JC_Department();
			DataSet list = jc_Department.GetList(this._ac.modelAreaUser.ColumnID);
			string s = string.Empty;
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				s = Json.DataTableToJSON(list.Tables[0], "dt");
			}
			context.Response.Write(s);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0009387C File Offset: 0x00091A7C
		private void GetOrgContacts(HttpContext context)
		{
			string text = context.Request.Form["methodType"];
			string text2 = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			Dictionary<string, List<GetTeacherInfos.AddressInfo>> dictionary = new Dictionary<string, List<GetTeacherInfos.AddressInfo>>();
			int columnID = this._ac.modelAreaUser.ColumnID;
			string.Concat(new string[]
			{
				"ColumnId =",
				columnID.ToString(),
				" and TName like '",
				text2,
				"%'"
			});
			if (!string.IsNullOrEmpty(text) && !text.ToLower().Equals("name") && text.ToLower().Equals("dept"))
			{
				string text3 = context.Request.Form["deptId"];
				if (!string.IsNullOrEmpty(text3))
				{
					DataSet orgUserInfos;
					if (!string.IsNullOrEmpty(text2))
					{
						orgUserInfos = this.bll_area.GetOrgUserInfos(columnID, text2);
					}
					else
					{
						orgUserInfos = this.bll_area.GetOrgUserInfos(int.Parse(text3));
					}
					if (orgUserInfos != null && orgUserInfos.Tables.Count > 0 && orgUserInfos.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in orgUserInfos.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (!dictionary.ContainsKey(dataRow["DeptName"].ToString()))
							{
								dictionary.Add(dataRow["DeptName"].ToString(), new List<GetTeacherInfos.AddressInfo>());
							}
							string name = dataRow["CName"].ToString();
							string userId = dataRow["UserId"].ToString();
							string phone = "";
							if (dataRow["Phone"] != DBNull.Value && dataRow["Phone"].ToString() != "")
							{
								phone = dataRow["Phone"].ToString();
							}
							dictionary[dataRow["DeptName"].ToString()].Add(new GetTeacherInfos.AddressInfo
							{
								Name = name,
								Phone = phone,
								UserId = userId
							});
						}
					}
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00093B30 File Offset: 0x00091D30
		private void GetOrgDeptUsers(HttpContext context)
		{
			string where = this.GetWhere(context);
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			int count = GetRecordByPageOrder.GetCount("BM_Areas a left join  JC_Department b on a.DeptId=b.ID", where, null);
			DataTable dt = GetRecordByPageOrder.GetList("BM_Areas a left join  JC_Department b on a.DeptId=b.ID", num, pageIndex, "a.*,b.DeptName", where, "a.AreaName", null).Tables[0];
			GetOrgInfos.ListInfos listInfos = new GetOrgInfos.ListInfos();
			listInfos.dt = dt;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00093BCC File Offset: 0x00091DCC
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (!string.IsNullOrEmpty(context.Request["columnpath"]))
			{
				text += string.Format("and (a.ColumnPath='{0}' or a.ColumnPath like '{0}|%')", context.Request["columnpath"]);
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format("and (a.AreaName like '%{0}%' or a.UserName = '{0}')", DataSecurity.FilteSQLStr(context.Request["keyword"]));
			}
			if (!string.IsNullOrEmpty(context.Request["dept"]) && context.Request["dept"].ToString() != "0")
			{
				text += string.Format("and a.DeptId={0}", context.Request["dept"]);
			}
			return text;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00093CAE File Offset: 0x00091EAE
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D18 RID: 3352
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000D19 RID: 3353
		private aspnet_Membership bllMebership = new aspnet_Membership();

		// Token: 0x04000D1A RID: 3354
		private BM_Areas bll_area = new BM_Areas();

		// Token: 0x020000FE RID: 254
		private class ListInfos
		{
			// Token: 0x04000D1B RID: 3355
			public DataTable dt;

			// Token: 0x04000D1C RID: 3356
			public int totalPages;

			// Token: 0x04000D1D RID: 3357
			public int totalCount;
		}
	}
}
