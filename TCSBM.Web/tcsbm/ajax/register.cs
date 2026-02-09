using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm.ajax
{
	// Token: 0x02000002 RID: 2
	public class register : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "DataBind"))
				{
					if (!(text2 == "Del"))
					{
						if (!(text2 == "StuInfo"))
						{
							if (text2 == "Login")
							{
								this.Login(context);
							}
						}
						else
						{
							this.GetStuInfo(context);
						}
					}
					else
					{
						this.DelHonor(context);
					}
				}
				else
				{
					this.DataBind(context);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020DC File Offset: 0x000002DC
		private void DataBind(HttpContext context)
		{
			string text = context.Request.QueryString["ids"];
			if (string.IsNullOrEmpty(text))
			{
				context.Response.Write("");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text2 in text.Split(new char[]
			{
				'|'
			}))
			{
				Guid guid;
				if (Guid.TryParse(text2, out guid))
				{
					stringBuilder.Append("'" + text2 + "',");
				}
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			if (stringBuilder.Length > 0)
			{
				DataTable dataTable = this.bllAward.GetList(0, "id in(" + stringBuilder.ToString().Substring(0, stringBuilder.Length - 1) + ")", "CreateTime ").Tables[0];
				for (int j = 0; j < dataTable.Rows.Count; j++)
				{
					string arg = dataTable.Rows[j]["AwardsDesc"].ToString();
					if (dataTable.Rows[j]["AwardsDesc"].ToString().Length > 50)
					{
						arg = dataTable.Rows[j]["AwardsDesc"].ToString().Substring(0, 50) + "...";
					}
					stringBuilder2.Append(string.Format("    <tr aid='{2}'>\r\n                                                        <td class='td_no'>{0}</td>\r\n                                                        <td class='td_title'><a class='title' aid='{2}' href='javascript:void(0);'>{1}</a></td>\r\n                                                        <td><a class='del' aid='{2}' href='javascript:void(0);'>删除</a></td>\r\n                                                    </tr>", j + 1, arg, dataTable.Rows[j]["ID"]));
				}
			}
			context.Response.Write(stringBuilder2.ToString());
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000022E0 File Offset: 0x000004E0
		private void DelHonor(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				this.modelAward = this.bllAward.GetModel(id);
				if (this.modelAward != null)
				{
					string awardsImg = this.modelAward.AwardsImg;
					if (this.bllAward.Delete(id))
					{
						if (awardsImg != "" && File.Exists(context.Server.MapPath(awardsImg)))
						{
							File.Delete(context.Server.MapPath(awardsImg));
						}
						context.Response.Write("ok");
						return;
					}
				}
			}
			context.Response.Write("-1");
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000023B8 File Offset: 0x000005B8
		private void GetStuInfo(HttpContext context)
		{
			if (string.IsNullOrEmpty(context.Request.QueryString["idcardno"]))
			{
				context.Response.Write("暂无报名信息");
			}
			else
			{
				this.modelStuInfo = this.bllStuInfo.GetModelByIdCardNo(context.Request.QueryString["idcardno"]);
				if (this.modelStuInfo == null)
				{
					context.Response.Write("暂无报名信息");
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<table>");
					stringBuilder.Append("<tr><td style='width:150px;'>姓名:</td><td>" + this.modelStuInfo.StudentName + "</td><tr>");
					stringBuilder.Append("<tr><td>身份证号:</td><td>" + this.modelStuInfo.IdCardNo + "</td><tr>");
					string text = "";
					foreach (string text2 in this.modelStuInfo.EnrolItem.Split(new char[]
					{
						'|'
					}))
					{
						if (text2 != "")
						{
							DataTable dataTable = this.bllItem.GetList("Code='" + text2 + "'").Tables[0];
							if (dataTable.Rows.Count != 0)
							{
								text = text + dataTable.Rows[0]["Name"].ToString() + " , ";
							}
						}
					}
					stringBuilder.Append("<tr><td>报考项目:</td><td>" + ((text.Length == 0) ? "暂无" : text.Substring(0, text.Length - 2)) + "</td><tr>");
					string str;
					if (this.modelStuInfo.IsChecked)
					{
						if (this.modelStuInfo.CheckResult)
						{
							str = "<span class='pass'></span>";
						}
						else
						{
							str = "<span class='nopass'></span>";
						}
					}
					else
					{
						str = "<span class='wait'></span><a id='btnEdit' href='javascript:void(0);'>编辑报名信息</a>";
					}
					stringBuilder.Append("<tr><td>审核状态:</td><td>" + str + "</td><tr>");
					string str2 = "<span class='waitluque'></span>";
					if (this.modelStuInfo.MatriculateUserId != Guid.Empty)
					{
						if (this.modelStuInfo.IsMatriculate)
						{
							str2 = "<span class='luque'></span>";
						}
						else
						{
							str2 = "<span class='noluque'></span>";
						}
					}
					stringBuilder.Append("<tr><td>录取状态:</td><td>" + str2 + "</td><tr>");
					string text3 = "";
					DataTable dataTable2 = this.bllScore.GetScore("StudentId='" + this.modelStuInfo.Id + "'").Tables[0];
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						object obj2 = text3;
						text3 = string.Concat(new object[]
						{
							obj2,
							dataRow["Name"],
							"：",
							dataRow["ItemScore"].ToString(),
							"  "
						});
					}
					stringBuilder.Append("<tr><td>考试成绩:</td><td>" + ((text3 == "") ? "暂无" : text3) + "</td><tr>");
					stringBuilder.Append("</table>");
					context.Response.Write(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027AC File Offset: 0x000009AC
		private void Login(HttpContext context)
		{
			string text = context.Request["username"];
			string a = context.Request["pwd"];
			TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStuInfo.GetModelByIdCardNo(DataSecurity.FilteSQLStrAll(text.Trim().ToUpper()));
			if (modelByIdCardNo == null)
			{
				context.Response.Write("1");
			}
			else if (a != modelByIdCardNo.LoginPassword)
			{
				context.Response.Write("2");
			}
			else
			{
				context.Response.Write("0");
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002850 File Offset: 0x00000A50
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private TCSBM.BLL.TCSBM_Records bllRecords = new TCSBM.BLL.TCSBM_Records();

		// Token: 0x04000002 RID: 2
		private TCSBM.BLL.TCSBM_Awards bllAward = new TCSBM.BLL.TCSBM_Awards();

		// Token: 0x04000003 RID: 3
		private TCSBM.Model.TCSBM_Awards modelAward = new TCSBM.Model.TCSBM_Awards();

		// Token: 0x04000004 RID: 4
		private TCSBM.BLL.TCSBM_StudentInfo bllStuInfo = new TCSBM.BLL.TCSBM_StudentInfo();

		// Token: 0x04000005 RID: 5
		private TCSBM.Model.TCSBM_StudentInfo modelStuInfo = new TCSBM.Model.TCSBM_StudentInfo();

		// Token: 0x04000006 RID: 6
		private TCSBM.BLL.TCSBM_EnrolItem bllItem = new TCSBM.BLL.TCSBM_EnrolItem();

		// Token: 0x04000007 RID: 7
		private TCSBM.BLL.TCSBM_TestScore bllScore = new TCSBM.BLL.TCSBM_TestScore();
	}
}
