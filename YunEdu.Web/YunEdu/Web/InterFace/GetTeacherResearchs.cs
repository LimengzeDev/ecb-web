using System;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000204 RID: 516
	public class GetTeacherResearchs : IHttpHandler
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x0013D398 File Offset: 0x0013B598
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (!(a == "getinfos"))
				{
					return;
				}
				context.Response.Write(this.GetResearchs(context));
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0013D400 File Offset: 0x0013B600
		private string GetResearchs(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			GetTeacherResearchs.ListInfos listInfos = new GetTeacherResearchs.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_TeacherResearchs left join UserInfos on UserInfos.UserNo=TeacherNo", pageSize, pageIndex, "JC_TeacherResearchs.ID,TName,IsFirstAuthor,AwardsName,ToAwardsUnit,RankCode,LeveCode,case WHEN AwardsDate is null then '' else Convert(varchar(30),AwardsDate,20) END AwardsDate", where, "AwardsDate DESC", null).Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("ID");
			dataTable2.Columns.Add("AwardsName");
			dataTable2.Columns.Add("ToAwardsUnit");
			dataTable2.Columns.Add("RankCode");
			dataTable2.Columns.Add("LeveCode");
			dataTable2.Columns.Add("AwardsDate");
			dataTable2.Columns.Add("FilePath");
			dataTable2.Columns.Add("TeacherName");
			dataTable2.Columns.Add("IsFirstAuthor");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable2.NewRow();
				DataSet dataSet = new DataSet();
				dataRow2["ID"] = dataRow["ID"];
				dataRow2["AwardsName"] = dataRow["AwardsName"];
				dataRow2["ToAwardsUnit"] = dataRow["ToAwardsUnit"];
				dataRow2["AwardsDate"] = dataRow["AwardsDate"];
				dataRow2["TeacherName"] = dataRow["TName"];
				dataRow2["IsFirstAuthor"] = dataRow["IsFirstAuthor"];
				DataTable dataTable3 = new Site_DictType().GetAllList().Tables[0];
				string value = string.Empty;
				if (dataRow["RankCode"] != null)
				{
					dataTable3.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
					if (dataTable3.DefaultView.Count > 0)
					{
						dataSet.Clear();
						dataSet = new Site_Dictionary().GetList(string.Concat(new object[]
						{
							"DictTypeId=",
							dataTable3.DefaultView.ToTable().Rows[0]["DictTypeId"],
							" AND DictValue='",
							dataRow["RankCode"].ToString(),
							"'"
						}));
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							value = dataSet.Tables[0].Rows[0]["DictText"].ToString();
						}
					}
				}
				string value2 = string.Empty;
				if (dataRow["LeveCode"] != null)
				{
					dataTable3.DefaultView.RowFilter = "DictTypeNo='JB'";
					if (dataTable3.DefaultView.Count > 0)
					{
						dataSet.Clear();
						dataSet = new Site_Dictionary().GetList(string.Concat(new object[]
						{
							"DictTypeId=",
							dataTable3.DefaultView.ToTable().Rows[0]["DictTypeId"],
							" AND DictValue='",
							dataRow["LeveCode"].ToString(),
							"'"
						}));
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							value2 = dataSet.Tables[0].Rows[0]["DictText"].ToString();
						}
					}
				}
				string text = string.Empty;
				dataSet = new JC_AwardsAttachment().GetList("HonorCode='" + dataRow["id"] + "'");
				foreach (object obj2 in dataSet.Tables[0].Rows)
				{
					DataRow dataRow3 = (DataRow)obj2;
					text = text + dataRow3["FilePath"] + "|";
				}
				dataRow2["RankCode"] = value;
				dataRow2["LeveCode"] = value2;
				dataRow2["FilePath"] = text;
				dataTable2.Rows.Add(dataRow2);
			}
			listInfos.dt = dataTable2;
			listInfos.title = this.strTitle;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0013D948 File Offset: 0x0013BB48
		private string GetWhere(HttpContext context)
		{
			string text = context.Request["columnid"];
			string text2 = "1=1 ";
			if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				text2 = text2 + "and TeacherNo='" + GetRecordByPageOrder.GetModelField("UserInfos", "UserNo", "UserID='" + this.ac.UserId + "'") + "'";
				this.strTitle = "我的科研";
			}
			else
			{
				string text3 = text2;
				text2 = string.Concat(new string[]
				{
					text3,
					"and (JC_TeacherResearchs.ColumnPath='",
					this.ac.modelAreaUser.ColumnPath,
					"'or JC_TeacherResearchs.ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%')"
				});
				this.strTitle = "科研成果";
			}
			if (!string.IsNullOrEmpty(text))
			{
				string modelField = GetRecordByPageOrder.GetModelField("BM_Areas", "ColumnPath", "ColumnID='" + text + "'");
				string text4 = text2;
				text2 = string.Concat(new string[]
				{
					text4,
					"and (JC_TeacherResearchs.ColumnPath='",
					modelField,
					"'or JC_TeacherResearchs.ColumnPath like'",
					modelField,
					"|%')"
				});
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text2 += string.Format(" and (AwardsName like '%{0}%'or ResearchName like '%{0}%'or AwardsDesc like '%{0}%') ", context.Request["keyword"]);
			}
			return text2;
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x0013DAD4 File Offset: 0x0013BCD4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F55 RID: 8021
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04001F56 RID: 8022
		public string strTitle = string.Empty;

		// Token: 0x02000205 RID: 517
		private class ListInfos
		{
			// Token: 0x04001F57 RID: 8023
			public DataTable dt;

			// Token: 0x04001F58 RID: 8024
			public int totalPages;

			// Token: 0x04001F59 RID: 8025
			public int totalCount;

			// Token: 0x04001F5A RID: 8026
			public string title;
		}
	}
}
