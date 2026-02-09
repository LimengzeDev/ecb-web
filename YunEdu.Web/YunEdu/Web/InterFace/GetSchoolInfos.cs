using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000101 RID: 257
	public class GetSchoolInfos : IHttpHandler
	{
		// Token: 0x060006D8 RID: 1752 RVA: 0x00094068 File Offset: 0x00092268
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				context.Response.ContentType = "application/json";
				string text = context.Request.Form["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetInfo")
					{
						this.GetInfo(context);
						return;
					}
					if (a == "GetList")
					{
						this.GetSchoolList(context);
						return;
					}
					if (!(a == "GetUserColumnPath"))
					{
						return;
					}
					this.GetUserColumnPath(context);
				}
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0009410C File Offset: 0x0009230C
		private void GetInfo(HttpContext context)
		{
			string s = string.Empty;
			string text = context.Request.Form["ColumnId"];
			string fldName = "a.AreaName '学校名称',SchoolCode '学校代码',SchoolingLength '学制(年)',b.Address '学校地址',c.DictText '寄宿制形式',b.OfficePhone '办公电话',b.PostalCode '邮政编码',b.SchoolEmail '电子信箱'";
			string tbName = "BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID left join Site_Dictionary c on c.DictTypeId=53 and b.lodgeTypeCode=c.DictValue";
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					string strWhere = string.Format("a.ColumnID={0}", text);
					DataSet model = GetRecordByPageOrder.GetModel(tbName, fldName, strWhere, null);
					s = JsonConvert.SerializeObject(model);
				}
				else if (!source.Contains("1") && !source.Contains("2") && !source.Contains("3"))
				{
					BM_Areas bm_Areas = new BM_Areas();
					DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(g));
					if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
					{
						text = areaInfo.Tables[0].Rows[0]["ColumnId"].ToString();
						string strWhere2 = string.Format("a.ColumnID={0}", text);
						DataSet model2 = GetRecordByPageOrder.GetModel(tbName, fldName, strWhere2, null);
						s = JsonConvert.SerializeObject(model2);
					}
				}
				else
				{
					s = "{\"error\":\"1\"}";
				}
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x000942E8 File Offset: 0x000924E8
		private void GetSchoolList(HttpContext context)
		{
			string str = context.Request.Form["ColumnPath"];
			string text = context.Request.Form["keyword"];
			int pageSize = this._PageSize;
			int pageIndex = int.Parse(context.Request.Form["CurrentPageIndex"]);
			string text2 = "ColumnPath like '" + str + "%' and ColumnDepth>=4";
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text2 + " and AreaName like '%" + DataSecurity.FilteSQLStrAll(text) + "%'";
			}
			string orderField = "customOrderId asc,ColumnOrder asc";
			int count = GetRecordByPageOrder.GetCount("bm_areas", text2, null);
			int num = count / this._PageSize;
			int num2 = count % this._PageSize;
			if (num2 > 0)
			{
				num++;
			}
			DataSet list = GetRecordByPageOrder.GetList("bm_areas", pageSize, pageIndex, "AreaName,UserName,AreaPwd,ColumnCount,ColumnId", text2, orderField, null);
			List<GetSchoolInfos.School> list2 = new List<GetSchoolInfos.School>();
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list2.Add(new GetSchoolInfos.School
					{
						SchoolName = dataRow["AreaName"].ToString(),
						ColumnId = dataRow["ColumnId"].ToString()
					});
				}
			}
			string text3 = JsonConvert.SerializeObject(list2);
			text3 = string.Concat(new string[]
			{
				"{\"pageCount\":\"",
				num.ToString(),
				"\",\"list\":",
				text3,
				"}"
			});
			context.Response.Write(text3);
			context.Response.End();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x000944FC File Offset: 0x000926FC
		private void GetUserColumnPath(HttpContext context)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (context.Request.Cookies["UserId"] != null)
			{
				BM_Areas bm_Areas = new BM_Areas();
				string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
				DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(g));
				if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
				{
					text2 = areaInfo.Tables[0].Rows[0]["ColumnID"].ToString();
					text = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
					text3 = areaInfo.Tables[0].Rows[0]["ColumnDepth"].ToString();
				}
			}
			string s = string.Concat(new string[]
			{
				"{\"ColumnID\":\"",
				text2,
				"\",\"ColumnPath\":\"",
				text,
				"\",\"ColumnDepth\":\"",
				text3,
				"\"}"
			});
			context.Response.Write(s);
			context.Response.End();
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00094672 File Offset: 0x00092872
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D23 RID: 3363
		private JC_SchoolInfos bllSchool = new JC_SchoolInfos();

		// Token: 0x04000D24 RID: 3364
		private int _PageSize = 10;

		// Token: 0x02000102 RID: 258
		private class School
		{
			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060006DE RID: 1758 RVA: 0x00094690 File Offset: 0x00092890
			// (set) Token: 0x060006DF RID: 1759 RVA: 0x00094698 File Offset: 0x00092898
			public string SchoolName { get; set; }

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060006E0 RID: 1760 RVA: 0x000946A1 File Offset: 0x000928A1
			// (set) Token: 0x060006E1 RID: 1761 RVA: 0x000946A9 File Offset: 0x000928A9
			public string ColumnId { get; set; }
		}
	}
}
