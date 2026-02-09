using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK.ajax
{
	// Token: 0x02000002 RID: 2
	public class getxkstu : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "Getyxstu":
					this.Getyxstu(context);
					break;
				case "Getwxstu":
					this.Getwxstu(context);
					break;
				case "Getstu1":
					this.Getstu1(context);
					break;
				case "Getstu2":
					this.Getstu2(context);
					break;
				case "Getstu3":
					this.Getstu3(context);
					break;
				case "savexk":
					this.savexk(context);
					break;
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002158 File Offset: 0x00000358
		private void savexk(HttpContext context)
		{
			string value = context.Request.QueryString["ColumnId"];
			string text = context.Request.QueryString["select_config_id"];
			string value2 = context.Request.QueryString["object"];
			JArray jarray = (JArray)JsonConvert.DeserializeObject(value2);
			for (int i = 0; i < jarray.Count; i++)
			{
				string[] array = jarray[i].ToString().Split(new char[]
				{
					'|'
				});
				Guid guid = new Guid(array[0].ToString());
				string text2 = array[1].ToString();
				this.model_Student = this.bll_Student.GetModel(guid);
				if (this.model_Student != null)
				{
					string[] array2 = text2.Split(new char[]
					{
						','
					});
					if (this.bll_course.GetRecordCount(string.Concat(new object[]
					{
						"Subjects ='",
						array2[0].ToString(),
						"' and GradeId='",
						this.model_Student.GradeId,
						"'"
					})) > 0)
					{
						foreach (string text3 in array2)
						{
							this.model_course = this.bll_course.GetModel(text3.ToString(), this.model_Student.GradeId);
							if (this.model_course != null)
							{
								this.model_xkrecord.CourseId = this.model_course.Id;
								this.model_xkrecord.ColumnId = new int?(Convert.ToInt32(value));
								this.model_xkrecord.ColumnPath = this.model_course.ColumnPath;
								this.model_xkrecord.SelectTime = new DateTime?(DateTime.Now);
								this.model_xkrecord.StudentId = guid;
								this.model_xkrecord.TermId = this.model_course.TermId;
								this.model_xkrecord.Id = Guid.NewGuid();
								this.bll_xkrecord.Add(this.model_xkrecord);
							}
						}
					}
					else
					{
						this.model_course = this.bll_course.GetModel(text2, this.model_Student.GradeId);
						if (this.model_course != null)
						{
							this.model_xkrecord.CourseId = this.model_course.Id;
							this.model_xkrecord.ColumnId = new int?(Convert.ToInt32(value));
							this.model_xkrecord.ColumnPath = this.model_course.ColumnPath;
							this.model_xkrecord.SelectTime = new DateTime?(DateTime.Now);
							this.model_xkrecord.StudentId = guid;
							this.model_xkrecord.TermId = this.model_course.TermId;
							this.model_xkrecord.Id = Guid.NewGuid();
							if (this.bll_xkrecord.Add(this.model_xkrecord) > 0)
							{
								context.Response.Write("1");
							}
							else
							{
								context.Response.Write("-1");
							}
						}
					}
				}
			}
			if (this.bll_xkrecord.GetRecordCountbyGrade(this.model_Student.GradeId) > 0)
			{
				context.Response.Write("1");
			}
			else
			{
				context.Response.Write("-1");
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002520 File Offset: 0x00000720
		private void Getstu3(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["_class"];
			string text3 = context.Request.QueryString["select_config_id"];
			string text4 = context.Request.QueryString["subject_s"];
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model != null)
				{
					stringBuilder.Append("<table class='table table-striped table-hover no-margin'><tr><th>姓名</th><th>身份证</th><th>性别</th><th>班级</th><th>选修科目一</th><th>选修科目二</th><th>选修科目三</th><th>操作</th></tr>");
					DataTable dataTable = this.bll_Student.GetListwidthwhere(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"' and GradeId  ='",
						model.GradeId,
						"' and _Subjects like '%",
						text4.Split(new char[]
						{
							','
						})[0],
						"%",
						text4.Split(new char[]
						{
							','
						})[1],
						"%",
						text4.Split(new char[]
						{
							','
						})[2],
						"%'",
						text2
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.Append("<td>" + dataRow["StudentName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["IdCardNo"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
							}
							this.model_class = this.bll_class.GetModel(new Guid(dataRow["ClassId"].ToString()));
							if (this.model_class != null)
							{
								stringBuilder.Append("<td>" + this.model_class.ClassName + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							string[] array = text4.Split(new char[]
							{
								','
							});
							foreach (string text5 in array)
							{
								this.model_Subject = this.bll_Subject.GetModelBySubjectCode(text5.ToString(), Convert.ToInt32(text));
								if (this.model_Subject != null)
								{
									stringBuilder.Append("<td>" + this.model_Subject.SubjectName + "</td>");
								}
								else
								{
									stringBuilder.Append("<td></td>");
								}
							}
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a  id='btnEdit' onclick=\"Edit('",
								dataRow["StudentID"],
								"','",
								dataRow["_Subjects"],
								"');\" class='btn_Caozuo'>编辑</a></td>"
							}));
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000295C File Offset: 0x00000B5C
		private void Getstu2(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["_class"];
			string text3 = context.Request.QueryString["select_config_id"];
			string text4 = context.Request.QueryString["subject_s"];
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model != null)
				{
					stringBuilder.Append("<table class='table table-striped table-hover no-margin'><tr><th>姓名</th><th>身份证</th><th>性别</th><th>班级</th><th>选修科目一</th><th>选修科目二</th><th>操作</th></tr>");
					DataTable dataTable = this.bll_Student.GetListwidthwhere(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"' and GradeId  ='",
						model.GradeId,
						"' and _Subjects like '%",
						text4.Split(new char[]
						{
							','
						})[0],
						"%",
						text4.Split(new char[]
						{
							','
						})[1],
						"%'",
						text2
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.Append("<td>" + dataRow["StudentName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["IdCardNo"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
							}
							this.model_class = this.bll_class.GetModel(new Guid(dataRow["ClassId"].ToString()));
							if (this.model_class != null)
							{
								stringBuilder.Append("<td>" + this.model_class.ClassName + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							string[] array = text4.Split(new char[]
							{
								','
							});
							foreach (string text5 in array)
							{
								this.model_Subject = this.bll_Subject.GetModelBySubjectCode(text5.ToString(), Convert.ToInt32(text));
								if (this.model_Subject != null)
								{
									stringBuilder.Append("<td>" + this.model_Subject.SubjectName + "</td>");
								}
								else
								{
									stringBuilder.Append("<td></td>");
								}
							}
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a  id='btnEdit' onclick=\"Edit('",
								dataRow["StudentID"],
								"','",
								dataRow["_Subjects"],
								"');\" class='btn_Caozuo'>编辑</a></td>"
							}));
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002D70 File Offset: 0x00000F70
		private void Getstu1(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["_class"];
			string text3 = context.Request.QueryString["select_config_id"];
			string text4 = context.Request.QueryString["subject_s"];
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model != null)
				{
					stringBuilder.Append("<table class='table table-striped table-hover no-margin'><tr><th>姓名</th><th>身份证</th><th>性别</th><th>班级</th><th>选修科目一</th><th>操作</th></tr>");
					DataTable dataTable = this.bll_Student.GetListwidthwhere(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"' and GradeId  ='",
						model.GradeId,
						"' and _Subjects like '%",
						text4,
						"%'",
						text2
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.Append("<td>" + dataRow["StudentName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["IdCardNo"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
							}
							this.model_class = this.bll_class.GetModel(new Guid(dataRow["ClassId"].ToString()));
							if (this.model_class != null)
							{
								stringBuilder.Append("<td>" + this.model_class.ClassName + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(text4, Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								stringBuilder.Append("<td>" + this.model_Subject.SubjectName + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a  id='btnEdit' onclick=\"Edit('",
								dataRow["StudentID"],
								"','",
								dataRow["_Subjects"],
								"');\" class='btn_Caozuo'>编辑</a></td>"
							}));
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00003100 File Offset: 0x00001300
		private void Getyxstu(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["select_config_id"];
			string text3 = context.Request.QueryString["where"];
			stringBuilder.Append("<table class='table table-striped table-hover no-margin'><tr><th>姓名</th><th>身份证</th><th>性别</th><th>班级</th><th>选修科目一</th><th>选修科目二</th><th>选修科目三</th><th>操作</th></tr>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					DataTable dataTable = this.bll_Student.GetListwidthwhere(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"' and GradeId  ='",
						model.GradeId,
						"'",
						text3,
						" "
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.Append("<td>" + dataRow["StudentName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["IdCardNo"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
							}
							this.model_class = this.bll_class.GetModel(new Guid(dataRow["ClassId"].ToString()));
							if (this.model_class != null)
							{
								stringBuilder.Append("<td>" + this.model_class.ClassName + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							string[] array = dataRow["_Subjects"].ToString().Split(new char[]
							{
								','
							});
							if (array.Length > 0)
							{
								foreach (string text4 in array)
								{
									this.model_Subject = this.bll_Subject.GetModelBySubjectCode(text4.ToString(), Convert.ToInt32(text));
									if (this.model_Subject != null)
									{
										stringBuilder.Append("<td>" + this.model_Subject.SubjectName + "</td>");
									}
									else
									{
										stringBuilder.Append("<td></td>");
									}
								}
								if (array.Length != 3)
								{
									for (int j = 0; j < 3 - array.Length; j++)
									{
										stringBuilder.Append("<td></td>");
									}
								}
							}
							else
							{
								stringBuilder.Append("<td></td><td></td><td></td>");
							}
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a  id='btnEdit' onclick=\"Edit('",
								dataRow["StudentID"],
								"','",
								dataRow["_Subjects"],
								"');\" class='btn_Caozuo'>编辑</a></td>"
							}));
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000351C File Offset: 0x0000171C
		private void Getwxstu(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["select_config_id"];
			string text3 = context.Request.QueryString["where1"];
			string str = "";
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					stringBuilder.Append("<table id='wxstu' class='table table-striped table-hover no-margin'><thead><tr><th>姓名</th><th>身份证</th><th>性别</th><th>班级</th>");
					string[] array = model.Subjects.Split(new char[]
					{
						','
					});
					if (array.Length > 0)
					{
						for (int i = 0; i < array.Length; i++)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array[i].ToString(), Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
							}
						}
						stringBuilder.Append("</tr></thead>");
					}
					DataTable dataTable = this.bll_Student.GetListByNotxk(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"' and GradeId  ='",
						model.GradeId,
						"'",
						text3,
						" "
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						str = "<p class='tip tip-grey pull-right'><a href='javascript:' class='btn-blue' onclick='saveAll()'>保存</a></p>";
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td>",
								dataRow["StudentName"],
								" <span class='_stuID' style='display:none;'>",
								dataRow["Id"],
								"</span></td>"
							}));
							stringBuilder.Append("<td>" + dataRow["IdCardNo"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
							}
							this.model_class = this.bll_class.GetModel(new Guid(dataRow["ClassId"].ToString()));
							if (this.model_class != null)
							{
								stringBuilder.Append("<td>" + this.model_class.ClassName + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							for (int i = 0; i < array.Length; i++)
							{
								this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array[i].ToString(), Convert.ToInt32(text));
								if (this.model_Subject != null)
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<td><span id='",
										dataRow["Id"],
										"' class= 'course-choose' value='",
										array[i].ToString(),
										"' >选择</span></td>"
									}));
								}
							}
						}
					}
				}
			}
			context.Response.Write(str + stringBuilder.ToString());
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00003968 File Offset: 0x00001B68
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private ZBPK.BLL.fb_students bll_Student = new ZBPK.BLL.fb_students();

		// Token: 0x04000002 RID: 2
		private ZBPK.Model.fb_students model_Student = new ZBPK.Model.fb_students();

		// Token: 0x04000003 RID: 3
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x04000004 RID: 4
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();

		// Token: 0x04000005 RID: 5
		private ZBPK.Model.fb_class model_class = new ZBPK.Model.fb_class();

		// Token: 0x04000006 RID: 6
		private ZBPK.BLL.fb_class bll_class = new ZBPK.BLL.fb_class();

		// Token: 0x04000007 RID: 7
		private ZBPK.Model.xk_course model_course = new ZBPK.Model.xk_course();

		// Token: 0x04000008 RID: 8
		private ZBPK.BLL.xk_course bll_course = new ZBPK.BLL.xk_course();

		// Token: 0x04000009 RID: 9
		private ZBPK.Model.xk_record model_xkrecord = new ZBPK.Model.xk_record();

		// Token: 0x0400000A RID: 10
		private ZBPK.BLL.xk_record bll_xkrecord = new ZBPK.BLL.xk_record();
	}
}
