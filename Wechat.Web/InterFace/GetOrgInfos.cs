using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Web.InterFace;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200001A RID: 26
	public class GetOrgInfos : IHttpHandler
	{
		// Token: 0x06000088 RID: 136 RVA: 0x0000DC48 File Offset: 0x0000BE48
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				string text = context.Request.Form["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetDeptList"))
					{
						if (!(text2 == "GetOrgContacts"))
						{
							if (text2 == "GetOrgDeptUsers")
							{
								this.GetOrgDeptUsers(context);
							}
						}
						else
						{
							this.GetOrgContacts(context);
						}
					}
					else
					{
						this.GetDeptList(context);
					}
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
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

		// Token: 0x0600008A RID: 138 RVA: 0x0000DD7C File Offset: 0x0000BF7C
		private void GetOrgContacts(HttpContext context)
		{
			string text = context.Request.Form["methodType"];
			string text2 = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			Dictionary<string, List<GetTeacherInfos.AddressInfo>> dictionary = new Dictionary<string, List<GetTeacherInfos.AddressInfo>>();
			int columnID = this._ac.modelAreaUser.ColumnID;
			string text3 = string.Concat(new string[]
			{
				"ColumnId =",
				columnID.ToString(),
				" and TName like '",
				text2,
				"%'"
			});
			if (!string.IsNullOrEmpty(text))
			{
				if (!text.ToLower().Equals("name"))
				{
					if (text.ToLower().Equals("dept"))
					{
						string text4 = context.Request.Form["deptId"];
						if (!string.IsNullOrEmpty(text4))
						{
							DataSet orgUserInfos;
							if (!string.IsNullOrEmpty(text2))
							{
								orgUserInfos = this.bll_area.GetOrgUserInfos(columnID, text2);
							}
							else
							{
								orgUserInfos = this.bll_area.GetOrgUserInfos(int.Parse(text4));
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
										phone = DESEncrypt.Decrypt(dataRow["Phone"].ToString());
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
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000E090 File Offset: 0x0000C290
		private void GetOrgDeptUsers(HttpContext context)
		{
			string where = this.GetWhere(context);
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			int count = GetRecordByPageOrder.GetCount("UserInfos a left join  JC_TeacherDept b on a.UserNo=b.TeacherNo left join BM_Areas c on a.ColumnId=c.ColumnID left join JC_Department d on b.DeptId=d.ID", where, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("UserInfos a left join  JC_TeacherDept b on a.UserNo=b.TeacherNo left join BM_Areas c on a.ColumnId=c.ColumnID left join JC_Department d on b.DeptId=d.ID", num, pageIndex, "a.*,c.AreaName,d.DeptName", where, "a.ColumnId", null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["Telephone"] != null && !string.IsNullOrEmpty(dataRow["Telephone"].ToString()))
					{
						dataRow["Telephone"] = DESEncrypt.Decrypt(dataRow["Telephone"].ToString());
					}
				}
			}
			GetOrgInfos.ListInfos listInfos = new GetOrgInfos.ListInfos();
			listInfos.dt = dataTable;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000E204 File Offset: 0x0000C404
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (!string.IsNullOrEmpty(context.Request["columnpath"]))
			{
				text += string.Format("and (a.ColumnPath='{0}')", context.Request["columnpath"]);
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format("and (a.TName like '{0}%' or a.UserNo='{0}')", DataSecurity.FilteSQLStr(context.Request["keyword"]));
			}
			if (!string.IsNullOrEmpty(context.Request["dept"]) && context.Request["dept"].ToString() != "0")
			{
				text += string.Format("and b.DeptId={0}", context.Request["dept"]);
			}
			return text;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000E300 File Offset: 0x0000C500
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400007C RID: 124
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400007D RID: 125
		private aspnet_Membership bllMebership = new aspnet_Membership();

		// Token: 0x0400007E RID: 126
		private BM_Areas bll_area = new BM_Areas();

		// Token: 0x0200001B RID: 27
		private class ListInfos
		{
			// Token: 0x0400007F RID: 127
			public DataTable dt;

			// Token: 0x04000080 RID: 128
			public int totalPages;

			// Token: 0x04000081 RID: 129
			public int totalCount;
		}
	}
}
