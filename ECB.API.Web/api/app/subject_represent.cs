using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000054 RID: 84
	public class subject_represent : IHttpHandler
	{
		// Token: 0x06000376 RID: 886 RVA: 0x0004582C File Offset: 0x00043A2C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			if (type != null)
			{
				if (!(type == "getsubjectuser"))
				{
					if (!(type == "bindKdb"))
					{
						if (type == "delKdb")
						{
							this.delKdb(context);
						}
					}
					else
					{
						this.bindKdb(context);
					}
				}
				else
				{
					this.getsubjectuser(context);
				}
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000458BC File Offset: 0x00043ABC
		private void delKdb(HttpContext context)
		{
			string g = context.Request.QueryString["ClassId"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			ActionResult actionResult = new ActionResult();
			if (this.bll_subrepresent.Delete(subjectCode, new Guid(g)))
			{
				actionResult.msg = "删除成功";
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00045940 File Offset: 0x00043B40
		private void bindKdb(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.Form["ClassId"];
			string s = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string g2 = context.Request.Form["UserId"];
			string g3 = context.Request.Form["StudentID"];
			string subjectCode = context.Request.Form["SubjectCode"];
			string a = context.Request.Form["IsUpdata"];
			if (a != "1")
			{
				this.model_subrepresent = new ECB.API.Model.ecb_classSubjectRepresent();
				this.model_subrepresent.ClassId = new Guid(g);
				this.model_subrepresent.ColumnId = new int?(int.Parse(s));
				this.model_subrepresent.ColumnPath = columnPath;
				this.model_subrepresent.CreatDate = new DateTime?(DateTime.Now);
				this.model_subrepresent.CreatUserId = new Guid(g2);
				this.model_subrepresent.ID = Guid.NewGuid();
				this.model_subrepresent.StudentId = new Guid(g3);
				this.model_subrepresent.SubjectCode = subjectCode;
				if (this.bll_subrepresent.Add(this.model_subrepresent))
				{
					actionResult.code = true;
					actionResult.msg = "设置成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "参数错误";
				}
			}
			else
			{
				this.model_subrepresent = this.bll_subrepresent.Getmodelbysidwithcode(subjectCode, new Guid(g));
				this.model_subrepresent.StudentId = new Guid(g3);
				if (this.bll_subrepresent.Update(this.model_subrepresent))
				{
					actionResult.msg = "更换成功";
					actionResult.code = true;
				}
				else
				{
					actionResult.msg = "更换失败";
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00045B7C File Offset: 0x00043D7C
		private void getsubjectuser(HttpContext context)
		{
			string text = "";
			string text2 = context.Request.QueryString["ColumnId"];
			string text3 = context.Request.QueryString["TeacherNo"];
			string text4 = context.Request.QueryString["ClassID"];
			DataTable dataTable = new DataTable();
			string text5 = "";
			DataTable dataTable2 = new ECB.API.BLL.aspnet_Membership().GetList("UserName ='" + text3 + "'").Tables[0];
			if (dataTable2 != null && dataTable2.Rows.Count > 0)
			{
				text5 = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(new Guid(dataTable2.Rows[0]["UserId"].ToString()));
			}
			if (text5.Contains(4.ToString()))
			{
				dataTable = new ECB.API.BLL.JC_ClassInfos().GetClassBySchoolId(text2).Tables[0];
			}
			else
			{
				dataTable = new ECB.API.BLL.JC_Subjects().GetTeachClass(int.Parse(text2), text3, "").Tables[0];
			}
			if (dataTable.Rows.Count > 0)
			{
				text = "{\"data\":[";
				if (text4 != "")
				{
					text = text + "{\"Class\":" + JsonConvert.SerializeObject(new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(text4))) + ",";
					DataTable dataTable3 = this.bll_subrepresent.GetSubjects(new Guid(text4)).Tables[0];
					text += "\"subject\":[";
					if (dataTable3.Rows.Count > 0)
					{
						foreach (object obj in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string text6 = text;
							text = string.Concat(new string[]
							{
								text6,
								"{\"SubjectCode\":\"",
								dataRow["SubjectCode"].ToString(),
								"\",\"SubjectName\":\"",
								dataRow["SubjectName"].ToString(),
								"\",\"user\":"
							});
							DataTable dataTable4 = this.bll_subrepresent.getsubresprent(new Guid(text4), dataRow["SubjectCode"].ToString()).Tables[0];
							if (dataTable4.Rows.Count > 0)
							{
								text = text + JsonConvert.SerializeObject(dataTable4) + "},";
							}
							else
							{
								text += "{}},";
							}
						}
						text = text.TrimEnd(new char[]
						{
							','
						});
					}
					text += "]}";
				}
				else
				{
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						text = text + "{\"Class\":" + JsonConvert.SerializeObject(new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(dataRow2["ID"].ToString()))) + ",";
						DataTable dataTable3 = this.bll_subrepresent.GetSubjects(new Guid(dataRow2["ID"].ToString())).Tables[0];
						text += "\"subject\":[";
						if (dataTable3.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								string text6 = text;
								text = string.Concat(new string[]
								{
									text6,
									"{\"SubjectCode\":\"",
									dataRow["SubjectCode"].ToString(),
									"\",\"SubjectName\":\"",
									dataRow["SubjectName"].ToString(),
									"\",\"user\":"
								});
								DataTable dataTable4 = this.bll_subrepresent.getsubresprent(new Guid(dataRow2["ID"].ToString()), dataRow["SubjectCode"].ToString()).Tables[0];
								if (dataTable4.Rows.Count > 0)
								{
									text = text + JsonConvert.SerializeObject(dataTable4) + "},";
								}
								else
								{
									text += "{}},";
								}
							}
							text = text.TrimEnd(new char[]
							{
								','
							});
						}
						text += "]},";
					}
					text = text.TrimEnd(new char[]
					{
						','
					});
				}
				text += "]}";
			}
			context.Response.Write(text);
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00046150 File Offset: 0x00044350
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000183 RID: 387
		private ECB.API.Model.ecb_classSubjectRepresent model_subrepresent = new ECB.API.Model.ecb_classSubjectRepresent();

		// Token: 0x04000184 RID: 388
		private ECB.API.BLL.ecb_classSubjectRepresent bll_subrepresent = new ECB.API.BLL.ecb_classSubjectRepresent();

		// Token: 0x04000185 RID: 389
		private string _type = "";
	}
}
