using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using XSDA.BLL;
using YunEdu.BLL;

namespace XSDA.Web.xsda.ajax
{
	// Token: 0x0200000C RID: 12
	public class xsda_studentWorks : IHttpHandler
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000067B4 File Offset: 0x000049B4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "GetWorks")
				{
					this.GetWorks(context);
					return;
				}
				if (!(a == "GetHonors"))
				{
					return;
				}
				this.GetHonors(context);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00006818 File Offset: 0x00004A18
		private void GetWorks(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.QueryString["TermId"]))
			{
				Guid.TryParse(context.Request.QueryString["TermId"], out this.TermId);
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["StudentId"]))
			{
				Guid.TryParse(context.Request.QueryString["StudentId"], out this.StudentId);
			}
			string strWhere = string.Concat(new string[]
			{
				"StudentId = '",
				this.StudentId.ToString(),
				"' and TermId = '",
				this.TermId.ToString(),
				"' "
			});
			DataSet list = this._bll_studetnWorks.GetList(strWhere);
			string s = JsonConvert.SerializeObject(list);
			context.Response.Write(s);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00006910 File Offset: 0x00004B10
		private void GetHonors(HttpContext context)
		{
			string strWhere = "UserId = '" + context.Request.QueryString["studentId"] + "'";
			DataTable dataTable = new JC_StudentHonors().GetList(strWhere).Tables[0];
			List<xsda_studentWorks.StudentHonors> list = new List<xsda_studentWorks.StudentHonors>();
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					xsda_studentWorks.StudentHonors studentHonors = new xsda_studentWorks.StudentHonors();
					studentHonors.ID = dataRow["ID"].ToString();
					studentHonors.AwardsDate = "";
					if (!string.IsNullOrEmpty(dataRow["AwardsDate"].ToString()))
					{
						studentHonors.AwardsDate = Convert.ToDateTime(dataRow["AwardsDate"].ToString()).ToString("yyyy-MM-dd");
					}
					studentHonors.AwardsName = dataRow["AwardsName"].ToString();
					studentHonors.IsShowInClass = dataRow["IsShowInClass"].ToString();
					studentHonors.IsPassSchool = dataRow["IsPassSchool"].ToString();
					DataTable dataTable2 = new JC_AwardsAttachment().GetList(string.Format("HonorCode='{0}'", studentHonors.ID)).Tables[0];
					List<string> list2 = new List<string>();
					if (dataTable2.Rows.Count > 0)
					{
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							if (dataRow2["FilePath"].ToString() != "")
							{
								list2.Add(dataRow2["FilePath"].ToString());
							}
						}
					}
					studentHonors.FilePath = list2;
					list.Add(studentHonors);
				}
			}
			string s = JsonConvert.SerializeObject(list);
			context.Response.Write(s);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00006B70 File Offset: 0x00004D70
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000052 RID: 82
		private DA_XS_StudentWorks _bll_studetnWorks = new DA_XS_StudentWorks();

		// Token: 0x04000053 RID: 83
		private DA_XS_GrowAttachment _bll_growAttachment = new DA_XS_GrowAttachment();

		// Token: 0x04000054 RID: 84
		private Guid TermId = Guid.Empty;

		// Token: 0x04000055 RID: 85
		private Guid StudentId = Guid.Empty;

		// Token: 0x0200000D RID: 13
		public class StudentHonors
		{
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000035 RID: 53 RVA: 0x00006BB0 File Offset: 0x00004DB0
			// (set) Token: 0x06000034 RID: 52 RVA: 0x00006BA7 File Offset: 0x00004DA7
			public string ID { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000037 RID: 55 RVA: 0x00006BC1 File Offset: 0x00004DC1
			// (set) Token: 0x06000036 RID: 54 RVA: 0x00006BB8 File Offset: 0x00004DB8
			public string AwardsDate { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000038 RID: 56 RVA: 0x00006BC9 File Offset: 0x00004DC9
			// (set) Token: 0x06000039 RID: 57 RVA: 0x00006BD1 File Offset: 0x00004DD1
			public string AwardsName { get; set; }

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600003B RID: 59 RVA: 0x00006BE3 File Offset: 0x00004DE3
			// (set) Token: 0x0600003A RID: 58 RVA: 0x00006BDA File Offset: 0x00004DDA
			public List<string> FilePath { get; set; }

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600003D RID: 61 RVA: 0x00006BF4 File Offset: 0x00004DF4
			// (set) Token: 0x0600003C RID: 60 RVA: 0x00006BEB File Offset: 0x00004DEB
			public string IsShowInClass { get; set; }

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x0600003F RID: 63 RVA: 0x00006C05 File Offset: 0x00004E05
			// (set) Token: 0x0600003E RID: 62 RVA: 0x00006BFC File Offset: 0x00004DFC
			public string IsPassSchool { get; set; }
		}
	}
}
