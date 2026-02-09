using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000E8 RID: 232
	public class GetClassLog : IHttpHandler
	{
		// Token: 0x06000646 RID: 1606 RVA: 0x0008934C File Offset: 0x0008754C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string key;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (key = context.Request["type"]) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x600063f-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x600063f-1 = new Dictionary<string, int>(8)
					{
						{
							"getinfos",
							0
						},
						{
							"detailinfo",
							1
						},
						{
							"GetClass",
							2
						},
						{
							"getlist",
							3
						},
						{
							"GetGrade",
							4
						},
						{
							"firstdata",
							5
						},
						{
							"addinfo",
							6
						},
						{
							"saveinfo",
							7
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x600063f-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						context.Response.Write(this.GetLog(context));
						return;
					case 1:
						context.Response.Write(this.GetDetailInfo(context));
						return;
					case 2:
						this.GetClassInfo(context);
						return;
					case 3:
						context.Response.Write(this.GetStudentList(context));
						return;
					case 4:
						this.GetGradeList(context);
						return;
					case 5:
						context.Response.Write(this.InitData(context));
						return;
					case 6:
						context.Response.Write(this.AddInfos(context));
						return;
					case 7:
						context.Response.Write(this.SaveInfo(context));
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000894CC File Offset: 0x000876CC
		private string SaveInfo(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["ID"]))
			{
				this.modelClassLogs = this.bllClassLogs.GetModel(new Guid(context.Request["ID"]));
				if (this.modelClassLogs.TeacherId != new Guid(DESEncrypt.Decrypt(context.Request["UserId"])))
				{
					return "{\"resault\":\"只可编辑自己发布的评价!\"}";
				}
				this.modelClassLogs.Contents = context.Request["Contents"];
				this.modelClassLogs.TypeCode = context.Request["TypeCode"];
				this.modelClassLogs.LogTime = new DateTime?(DateTime.Now);
				if (this.bllClassLogs.Update(this.modelClassLogs))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"保存失败!\"}";
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000895B4 File Offset: 0x000877B4
		private string AddInfos(HttpContext context)
		{
			Guid teacherId = new Guid(DESEncrypt.Decrypt(context.Request["UserId"]));
			string[] array = context.Request["StudentId"].Split(new char[]
			{
				','
			});
			if (array.Length > 0)
			{
				int num = 0;
				foreach (string text in array)
				{
					if (!(text == string.Empty))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(text));
						DataTable dataTable = this.bllTerm.GetList("IsCurrentTerm=1 and SchoolColumnId=" + this.modelStudent.ColumnId).Tables[0];
						if (dataTable.Rows.Count == 0)
						{
							return "{\"resault\":\"所在学校没有当前学期！\"}";
						}
						this.modelClassLogs.ID = Guid.NewGuid();
						this.modelClassLogs.SchoolColumnID = this.modelStudent.ColumnId;
						this.modelClassLogs.SchoolColumnPath = this.modelStudent.ColumnPath;
						this.modelClassLogs.TermId = new Guid(dataTable.Rows[0]["ID"].ToString());
						this.modelClassLogs.GradeId = this.modelStudent.GradeID;
						this.modelClassLogs.ClassId = this.modelStudent.ClassID;
						this.modelClassLogs.StudentId = new Guid(text);
						this.modelClassLogs.TeacherId = teacherId;
						this.modelClassLogs.LogTime = new DateTime?(DateTime.Now);
						this.modelClassLogs.TypeCode = context.Request["TypeCode"];
						this.modelClassLogs.Contents = context.Request["Contents"];
						this.modelClassLogs.SchoolYear = this.ac.ModelTermInfos(this.modelStudent.ColumnId.ToString()).SchoolYear;
						if (this.bllClassLogs.Add(this.modelClassLogs))
						{
							num++;
						}
					}
				}
				if (num == array.Length)
				{
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					string text2 = "";
					string tname = this.bllUserInfos.GetModelByUserId(this.modelClassLogs.TeacherId).TName;
					string url = HttpContext.Current.Request.Url.Host + "/m/yun/m_classlog_list_detail.html?id=" + this.modelClassLogs.ID;
					new List<string>();
					foreach (string str in array)
					{
						text2 = text2 + "'" + str + "',";
					}
					text2 = text2.Substring(0, text2.Length - 1);
					int num2 = 0;
					List<YunEdu.Model.aspnet_Users> modelList = this.bllUser.GetModelList(string.Format("UserId in ({0})", text2));
					foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
					{
						num2++;
						stringBuilder.Append(aspnet_Users.UserName);
						stringBuilder.Append("|");
						DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
						for (int k = 0; k < list.Tables[0].Rows.Count; k++)
						{
							stringBuilder2.Append(list.Tables[0].Rows[k]["UserName"] + "|");
						}
						if (num2 % 100 == 0 || num2 == modelList.Count)
						{
							qyArticlesNews.title = "班务日志";
							qyArticlesNews.description = tname + "发布了班务日志。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/classlog.jpg";
							qyArticlesNews.url = url;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
							qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							this._messageApi.SendMessage(qyNewsMessage);
							stringBuilder.Clear();
							if (stringBuilder2.Length > 0)
							{
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
								qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
								this._messageApi.SendMessage(qyNewsMessage);
								stringBuilder2.Clear();
							}
						}
					}
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"添加失败!\"}";
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00089B04 File Offset: 0x00087D04
		private string InitData(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList("DictTypeId=68").Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00089B34 File Offset: 0x00087D34
		private string GetLog(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			GetClassLog.ListInfos listInfos = new GetClassLog.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_ClassLogs a left join JC_StudentInfos b on b.ID = a.StudentId left join JC_ClassInfos d on a.ClassId=d.ID", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_ClassLogs a left join JC_StudentInfos b on b.ID = a.StudentId \r\nleft join Site_Dictionary c on c.DictTypeId=68 and c.DictValue=a.TypeCode left join JC_ClassInfos d on a.ClassId=d.ID", pageSize, pageIndex, "a.ID,StudentName,DictText,Contents,case WHEN a.LogTime is null then '' else Convert(varchar(30),a.LogTime,20) END  Time,TeacherId,d.ClassName ", where, "LogTime DESC", null).Tables[0];
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "TName";
			dataTable.Columns.Add(dataColumn);
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["TName"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00089C8C File Offset: 0x00087E8C
		private string GetDetailInfo(HttpContext context)
		{
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (array == null)
			{
				throw new Exception("登录超时，重新登录！");
			}
			if (!string.IsNullOrEmpty(context.Request["id"]))
			{
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_ClassLogs a left join BM_Areas b on b.ColumnID = a.SchoolColumnID left join \r\n                JC_GradeInfos c on c.ID = a.GradeId left join \r\n                JC_ClassInfos d on d.ID = a.ClassId left join \r\n                JC_TermInfos e on e.ID = a.TermId left join \r\n                JC_StudentInfos f on f.ID = a.StudentId left join Site_Dictionary g on DictTypeId=68 and DictValue=a.TypeCode ", 1, "TeacherId,AreaName,GradeName,TermName,ClassName,DictText Type,StudentName,a.TypeCode,LogTime,Contents,case WHEN a.LogTime is null then '' else Convert(varchar(30),a.LogTime,20) END Time,Contents", string.Format("a.ID='{0}'", context.Request["id"]), "", null).Tables[0];
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = Type.GetType("System.String");
				dataColumn.ColumnName = "TName";
				dataTable.Columns.Add(dataColumn);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["TName"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
				}
				return JsonConvert.SerializeObject(dataTable);
			}
			return "{}";
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00089DF8 File Offset: 0x00087FF8
		private void GetGradeList(HttpContext context)
		{
			string text = context.Request["SchoolId"];
			string fldName = "ID,GradeName";
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			string teacherNo = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			DataSet value = null;
			try
			{
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(6.ToString()))
				{
					if (array.Contains(4.ToString()))
					{
						value = jc_GradeInfos.GetGradeBySchoolId(text);
					}
					else
					{
						value = jc_Subjects.GetTeachGrade(int.Parse(text), teacherNo);
					}
				}
				else if (array.Contains(8.ToString()))
				{
					string text2 = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
					text2 = text2.Substring(0, text2.Length - 1);
					this.modelStudent = this.bllStudent.GetModelByUserName(text2);
					if (this.modelStudent != null)
					{
						value = GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, fldName, "ID='" + this.modelStudent.GradeID + "'", "OrderId", null);
					}
				}
				else if (array.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
					if (this.modelStudent != null)
					{
						value = GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, fldName, "ID='" + this.modelStudent.GradeID + "'", "OrderId", null);
					}
				}
				else
				{
					value = jc_GradeInfos.GetGradeBySchoolId(text);
				}
				string s = JsonConvert.SerializeObject(value);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0008A054 File Offset: 0x00088254
		private void GetClassInfo(HttpContext context)
		{
			string text = context.Request["GradeId"];
			DataSet dataSet = new DataSet();
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			try
			{
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(6.ToString()))
				{
					string str = "";
					if (!string.IsNullOrEmpty(text))
					{
						str = string.Format("and a.GradeId='{0}'", text);
					}
					dataSet = GetRecordByPageOrder.GetListByVW(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}'", this.ac.UserName) + str, 0, "DISTINCT b.ID,b.ClassName,b.OrderId", "", "b.OrderId ", null);
				}
				else if (array.Contains(8.ToString()))
				{
					string text2 = this.ac.UserName;
					text2 = text2.Substring(0, text2.Length - 1);
					this.modelStudent = this.bllStudent.GetModelByUserName(text2);
					if (this.modelStudent != null)
					{
						dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "ID='" + this.modelStudent.ClassID + "'", "OrderId", null);
					}
				}
				else if (array.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
					if (this.modelStudent != null)
					{
						dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "ID='" + this.modelStudent.ClassID + "'", "OrderId", null);
					}
				}
				else
				{
					dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "GradeId='" + text + "'", "OrderId", null);
				}
				string s = JsonConvert.SerializeObject(dataSet.Tables[0]);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0008A2B0 File Offset: 0x000884B0
		private string GetStudentList(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["classid"]))
			{
				string arg = context.Request["classid"];
				DataTable value = GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "ID,StudentName,Photo", string.Format("ClassID='{0}'", arg), "StudentName", null).Tables[0];
				return JsonConvert.SerializeObject(value);
			}
			return "[]";
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0008A320 File Offset: 0x00088520
		private string TranslateCode(DataTable dict, string typeId, object code)
		{
			string result = string.Empty;
			if (code != null)
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code.ToString());
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0008A388 File Offset: 0x00088588
		private string GetWhere(HttpContext context)
		{
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			string text = "1=1 ";
			string text2 = DESEncrypt.Decrypt(context.Request["UserId"]);
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (source.Contains(7.ToString()))
			{
				text += string.Format("and a.StudentId='{0}'", text2.ToString());
			}
			else if (source.Contains(8.ToString()))
			{
				string text3 = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				text3 = text3.Substring(0, text3.Length - 1);
				this.modelStudent = this.bllStudent.GetModelByUserName(text3);
				if (this.modelStudent != null)
				{
					text += string.Format("and a.StudentId='{0}'", this.modelStudent.ID);
				}
				else
				{
					text = "1=2";
				}
			}
			else if (source.Contains(6.ToString()))
			{
				DataTable dataTable = jc_Subjects.GetList(string.Format(" TeacherNo='{0}' ", userInfos.GetModelByUserId(new Guid(text2)).UserNo)).Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					return "  1=2";
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("'");
					stringBuilder.Append(dataRow["ClassID"]);
					stringBuilder.Append("' ,");
				}
				string arg = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
				text += string.Format(" and a.ClassID in ({0})", arg);
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (ClassName like '%{0}%' or StudentName like '%{0}%')", context.Request["keyword"].Trim());
			}
			return text;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0008A618 File Offset: 0x00088818
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CA2 RID: 3234
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000CA3 RID: 3235
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000CA4 RID: 3236
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000CA5 RID: 3237
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000CA6 RID: 3238
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CA7 RID: 3239
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000CA8 RID: 3240
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000CA9 RID: 3241
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000CAA RID: 3242
		private YunEdu.BLL.JC_ClassLogs bllClassLogs = new YunEdu.BLL.JC_ClassLogs();

		// Token: 0x04000CAB RID: 3243
		private YunEdu.Model.JC_ClassLogs modelClassLogs = new YunEdu.Model.JC_ClassLogs();

		// Token: 0x04000CAC RID: 3244
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000CAD RID: 3245
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x020000E9 RID: 233
		private class ListInfos
		{
			// Token: 0x04000CAE RID: 3246
			public DataTable dt;

			// Token: 0x04000CAF RID: 3247
			public int totalPages;

			// Token: 0x04000CB0 RID: 3248
			public int totalCount;
		}
	}
}
