using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200001E RID: 30
	public class GetSchoolInfos : IHttpHandler
	{
		// Token: 0x0600009D RID: 157 RVA: 0x0000E77C File Offset: 0x0000C97C
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				context.Response.ContentType = "application/json";
				string text = context.Request.Form["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetInfo"))
					{
						if (!(text2 == "GetList"))
						{
							if (text2 == "GetUserColumnPath")
							{
								this.GetUserColumnPath(context);
							}
						}
						else
						{
							this.GetSchoolList(context);
						}
					}
					else
					{
						this.GetInfo(context);
					}
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000E834 File Offset: 0x0000CA34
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
						string strWhere = string.Format("a.ColumnID={0}", text);
						DataSet model = GetRecordByPageOrder.GetModel(tbName, fldName, strWhere, null);
						s = JsonConvert.SerializeObject(model);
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

		// Token: 0x0600009F RID: 159 RVA: 0x0000EA3C File Offset: 0x0000CC3C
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

		// Token: 0x060000A0 RID: 160 RVA: 0x0000EC80 File Offset: 0x0000CE80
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000EE0C File Offset: 0x0000D00C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000087 RID: 135
		private JC_SchoolInfos bllSchool = new JC_SchoolInfos();

		// Token: 0x04000088 RID: 136
		private int _PageSize = 10;

		// Token: 0x0200001F RID: 31
		private class School
		{
			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060000A3 RID: 163 RVA: 0x0000EE3C File Offset: 0x0000D03C
			// (set) Token: 0x060000A4 RID: 164 RVA: 0x0000EE53 File Offset: 0x0000D053
			public string SchoolName { get; set; }

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060000A5 RID: 165 RVA: 0x0000EE5C File Offset: 0x0000D05C
			// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000EE73 File Offset: 0x0000D073
			public string ColumnId { get; set; }
		}
	}
}
