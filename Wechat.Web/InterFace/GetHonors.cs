using System;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200000D RID: 13
	public class GetHonors : IHttpHandler
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00006BD8 File Offset: 0x00004DD8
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
						if (!(text == "getstuinfos"))
						{
							if (text == "getzhidaoinfos")
							{
								context.Response.Write(this.GetZhiDaoHonors(context));
							}
						}
						else
						{
							context.Response.Write(this.GetStuHonors(context));
						}
					}
					else
					{
						context.Response.Write(this.GetTeacherHonors(context));
					}
				}
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00006C94 File Offset: 0x00004E94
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

		// Token: 0x0600003C RID: 60 RVA: 0x00007228 File Offset: 0x00005428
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
				string text3 = text2;
				text2 = string.Concat(new string[]
				{
					text3,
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

		// Token: 0x0600003D RID: 61 RVA: 0x000073D4 File Offset: 0x000055D4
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

		// Token: 0x0600003E RID: 62 RVA: 0x00007858 File Offset: 0x00005A58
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

		// Token: 0x0600003F RID: 63 RVA: 0x00007F70 File Offset: 0x00006170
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
							this.ac.StudentId,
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000080A0 File Offset: 0x000062A0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000037 RID: 55
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000038 RID: 56
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000039 RID: 57
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400003A RID: 58
		public string strTitle = string.Empty;

		// Token: 0x0200000E RID: 14
		private class ListInfos
		{
			// Token: 0x0400003B RID: 59
			public DataTable dt;

			// Token: 0x0400003C RID: 60
			public int totalPages;

			// Token: 0x0400003D RID: 61
			public int totalCount;

			// Token: 0x0400003E RID: 62
			public string title;
		}
	}
}
