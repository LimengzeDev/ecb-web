using System;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000F0 RID: 240
	public class GetHonors : IHttpHandler
	{
		// Token: 0x06000675 RID: 1653 RVA: 0x0008D258 File Offset: 0x0008B458
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (a == "getinfos")
				{
					context.Response.Write(this.GetTeacherHonors(context));
					return;
				}
				if (a == "getstuinfos")
				{
					context.Response.Write(this.GetStuHonors(context));
					return;
				}
				if (!(a == "getzhidaoinfos"))
				{
					return;
				}
				context.Response.Write(this.GetZhiDaoHonors(context));
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0008D300 File Offset: 0x0008B500
		private string GetTeacherHonors(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			GetHonors.ListInfos listInfos = new GetHonors.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_TeacherHonors", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_TeacherHonors left join UserInfos on UserInfos.UserNo=TeacherNo", pageSize, pageIndex, "JC_TeacherHonors.ID,TName,AwardsName,ToAwardsUnit,AwardsDesc,RankCode,LeveCode,case WHEN AwardsDate is null then '' else Convert(varchar(30),AwardsDate,20) END AwardsDate", where, "AwardsDate DESC", null).Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("ID");
			dataTable2.Columns.Add("AwardsName");
			dataTable2.Columns.Add("ToAwardsUnit");
			dataTable2.Columns.Add("RankCode");
			dataTable2.Columns.Add("LeveCode");
			dataTable2.Columns.Add("AwardsDate");
			dataTable2.Columns.Add("FilePath");
			dataTable2.Columns.Add("TeacherName");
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
				DataTable dataTable3 = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
				string value = string.Empty;
				if (dataRow["RankCode"] != null)
				{
					dataTable3.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
					if (dataTable3.DefaultView.Count > 0)
					{
						dataSet.Clear();
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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
				dataSet = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + dataRow["id"] + "'");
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

		// Token: 0x06000677 RID: 1655 RVA: 0x0008D81C File Offset: 0x0008BA1C
		private string GetWhere(HttpContext context)
		{
			string text = context.Request["columnid"];
			string text2 = "1=1 ";
			if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				text2 = text2 + "and TeacherNo='" + GetRecordByPageOrder.GetModelField("UserInfos", "UserNo", "UserID='" + this.ac.UserId + "'") + "'";
				this.strTitle = "我的荣誉";
			}
			else
			{
				string text3 = text2;
				text2 = string.Concat(new string[]
				{
					text3,
					"and (JC_TeacherHonors.ColumnPath='",
					this.ac.modelAreaUser.ColumnPath,
					"'or JC_TeacherHonors.ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%')"
				});
				this.strTitle = "教师荣誉";
			}
			if (!string.IsNullOrEmpty(text))
			{
				string modelField = GetRecordByPageOrder.GetModelField("BM_Areas", "ColumnPath", "ColumnID='" + text + "'");
				string text4 = text2;
				text2 = string.Concat(new string[]
				{
					text4,
					"and (JC_TeacherHonors.ColumnPath='",
					modelField,
					"'or JC_TeacherHonors.ColumnPath like'",
					modelField,
					"|%')"
				});
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text2 += string.Format(" and (AwardsName like '%{0}%' or AwardsDesc like '%{0}%') ", context.Request["keyword"]);
			}
			return text2;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0008D9A8 File Offset: 0x0008BBA8
		private string GetStuHonors(HttpContext context)
		{
			int pageSize = 5;
			string stuWhere = this.GetStuWhere(context);
			GetHonors.ListInfos listInfos = new GetHonors.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_StudentHonors", stuWhere, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_StudentHonors", pageSize, pageIndex, "ID,AwardsName,ToAwardsUnit,RankCode,LeveCode,case WHEN AwardsDate is null then '' else Convert(varchar(30),AwardsDate,20) END AwardsDate", stuWhere, "AwardsDate DESC", null).Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("ID");
			dataTable2.Columns.Add("AwardsName");
			dataTable2.Columns.Add("ToAwardsUnit");
			dataTable2.Columns.Add("RankCode");
			dataTable2.Columns.Add("LeveCode");
			dataTable2.Columns.Add("AwardsDate");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable2.NewRow();
				DataSet dataSet = new DataSet();
				dataRow2["ID"] = dataRow["ID"];
				dataRow2["AwardsName"] = dataRow["AwardsName"];
				dataRow2["ToAwardsUnit"] = dataRow["ToAwardsUnit"];
				dataRow2["AwardsDate"] = dataRow["AwardsDate"];
				DataTable dataTable3 = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
				string value = string.Empty;
				if (dataRow["RankCode"] != null)
				{
					dataTable3.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
					if (dataTable3.DefaultView.Count > 0)
					{
						dataSet.Clear();
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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
				dataRow2["RankCode"] = value;
				dataRow2["LeveCode"] = value2;
				dataTable2.Rows.Add(dataRow2);
			}
			listInfos.dt = dataTable2;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0008DDC4 File Offset: 0x0008BFC4
		private string GetZhiDaoHonors(HttpContext context)
		{
			int pageSize = 5;
			string text = "Tutor='" + Guid.Empty + "'";
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (AwardsName like '%{0}%'or AwardsDesc like '%{0}%'or UserID in(select id from JC_StudentInfos where(CHARINDEX(StudentName,'{0}')>0 OR CHARINDEX(StudentCode,'{0}')>0) AND ColumnId=JC_StudentHonors.ColumnID))", context.Request["keyword"]);
			}
			GetHonors.ListInfos listInfos = new GetHonors.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_StudentHonors", text, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_StudentHonors", pageSize, pageIndex, "ID,UserID,ClassID,AwardsName,ToAwardsUnit,TypeCode,RankCode,LeveCode,case WHEN AwardsDate is null then '' else Convert(varchar(30),AwardsDate,20) END AwardsDate", text, "AwardsDate DESC", null).Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("ID");
			dataTable2.Columns.Add("StudentName");
			dataTable2.Columns.Add("StudentCode");
			dataTable2.Columns.Add("Class");
			dataTable2.Columns.Add("AwardsName");
			dataTable2.Columns.Add("ToAwardsUnit");
			dataTable2.Columns.Add("Type");
			dataTable2.Columns.Add("Rank");
			dataTable2.Columns.Add("Leve");
			dataTable2.Columns.Add("AwardsDate");
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable2.NewRow();
				DataSet dataSet = new DataSet();
				dataRow2["ID"] = dataRow["ID"];
				dataRow2["StudentName"] = "";
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["UserID"].ToString()));
				if (this.modelstudentinfos != null)
				{
					dataRow2["StudentName"] = this.modelstudentinfos.StudentName;
					dataRow2["StudentCode"] = this.modelstudentinfos.StudentCode;
				}
				YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(new Guid(dataRow["ClassID"].ToString()));
				if (model != null)
				{
					dataRow2["Class"] = model.ClassName;
				}
				dataRow2["AwardsName"] = dataRow["AwardsName"];
				dataRow2["ToAwardsUnit"] = dataRow["ToAwardsUnit"];
				dataRow2["AwardsDate"] = DateTime.Parse(dataRow["AwardsDate"].ToString()).ToString("yyyy-MM-dd");
				DataTable dataTable3 = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
				string value = string.Empty;
				if (dataRow["RankCode"] != null)
				{
					dataTable3.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
					if (dataTable3.DefaultView.Count > 0)
					{
						dataSet.Clear();
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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
				string value3 = "";
				if (dataRow["TypeCode"] != null)
				{
					dataTable3.DefaultView.RowFilter = "DictTypeNo='XSHJLB'";
					if (dataTable3.DefaultView.Count > 0)
					{
						dataSet.Clear();
						dataSet = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
						{
							"DictTypeId=",
							dataTable3.DefaultView.ToTable().Rows[0]["DictTypeId"],
							" AND DictValue='",
							dataRow["TypeCode"].ToString(),
							"'"
						}));
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							value3 = dataSet.Tables[0].Rows[0]["DictText"].ToString();
						}
					}
				}
				dataRow2["Type"] = value3;
				dataRow2["Rank"] = value;
				dataRow2["Leve"] = value2;
				dataTable2.Rows.Add(dataRow2);
			}
			listInfos.dt = dataTable2;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0008E438 File Offset: 0x0008C638
		private string GetStuWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (this.ac.modelAreaUser != null)
			{
				if (this.ac.RoleLevel.Contains(8.ToString()))
				{
					YunEdu.Model.JC_FamilyInfos modelByUserId = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(this.ac.UserId);
					if (modelByUserId != null)
					{
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							"and UserID='",
							modelByUserId.StudentId,
							"'"
						});
					}
				}
				if (this.ac.RoleLevel.Contains(7.ToString()))
				{
					text = text + "and UserID='" + this.ac.UserId + "'";
				}
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (AwardsName like '%{0}%' or AwardsDesc like '%{0}%') ", context.Request["keyword"]);
			}
			return text;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0008E538 File Offset: 0x0008C738
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CD3 RID: 3283
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000CD4 RID: 3284
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000CD5 RID: 3285
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CD6 RID: 3286
		public string strTitle = string.Empty;

		// Token: 0x020000F1 RID: 241
		private class ListInfos
		{
			// Token: 0x04000CD7 RID: 3287
			public DataTable dt;

			// Token: 0x04000CD8 RID: 3288
			public int totalPages;

			// Token: 0x04000CD9 RID: 3289
			public int totalCount;

			// Token: 0x04000CDA RID: 3290
			public string title;
		}
	}
}
