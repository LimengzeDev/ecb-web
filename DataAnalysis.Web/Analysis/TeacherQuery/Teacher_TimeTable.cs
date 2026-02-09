using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x0200003F RID: 63
	public class Teacher_TimeTable : AdminCommonJC
	{
		// Token: 0x06000146 RID: 326 RVA: 0x00018168 File Offset: 0x00016368
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.strTeacherId = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				if (!base.IsPostBack)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000181D4 File Offset: 0x000163D4
		private void Show()
		{
			YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this.strTeacherId));
			if (modelByUserId != null)
			{
				DataTable dataTable = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(modelByUserId.ColumnId.ToString()).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.lblTitle.Text = modelByUserId.TName + " 个人课表";
					DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId = 28").Tables[0];
					DataTable dataTable3 = new YunEdu.BLL.JC_Subjects().GetList(string.Concat(new object[]
					{
						"StatusCode='1' AND TeacherNo='",
						modelByUserId.UserNo,
						"' and ColumnId=",
						modelByUserId.ColumnId
					})).Tables[0];
					for (int i = 0; i < dataTable3.Rows.Count; i++)
					{
						dataTable2.DefaultView.RowFilter = "DictValue='" + dataTable3.Rows[i]["SubjectCode"] + "'";
						DataTable dataTable4 = DbHelperSQL.Query(string.Concat(new object[]
						{
							"DECLARE @code VARCHAR(10) SET @code = '",
							dataTable3.Rows[i]["SubjectCode"],
							"' SELECT ClassName,Weekday,STUFF((CASE WHEN Class0=@code THEN'0,'ELSE''END+CASE WHEN Class1=@code THEN'1,'ELSE''END+CASE WHEN Class2=@code THEN'2,'ELSE''END+CASE WHEN Class3=@code THEN'3,'ELSE''END+CASE WHEN Class4=@code THEN'4,'ELSE''END+CASE WHEN Class5=@code THEN'5,'ELSE''END+CASE WHEN Class6=@code THEN'6,'ELSE''END+CASE WHEN Class7=@code THEN'7,'ELSE''END+CASE WHEN Class8=@code THEN'8,'ELSE''END+CASE WHEN Class9=@code THEN'9,'ELSE''END+CASE WHEN Class10=@code THEN'10,'ELSE''END+CASE WHEN Class11=@code THEN'11,'ELSE''END+CASE WHEN Class12=@code THEN'12,'ELSE''END),LEN(CASE WHEN Class0=@code THEN'0,'ELSE''END+CASE WHEN Class1=@code THEN'1,'ELSE''END+CASE WHEN Class2=@code THEN'2,'ELSE''END+CASE WHEN Class3=@code THEN'3,'ELSE''END+CASE WHEN Class4=@code THEN'4,'ELSE''END+CASE WHEN Class5=@code THEN'5,'ELSE''END+CASE WHEN Class6=@code THEN'6,'ELSE''END+CASE WHEN Class7=@code THEN'7,'ELSE''END+CASE WHEN Class8=@code THEN'8,'ELSE''END+CASE WHEN Class9=@code THEN'9,'ELSE''END+CASE WHEN Class10=@code THEN'10,'ELSE''END+CASE WHEN Class11=@code THEN'11,'ELSE''END+CASE WHEN Class12=@code THEN'12,'ELSE''END),1,'') AS Class FROM JC_Timetable LEFT JOIN JC_ClassInfos ON  JC_Timetable.ClassID =  JC_ClassInfos.ID WHERE ClassID='",
							dataTable3.Rows[i]["ClassID"],
							"' AND TermID='",
							dataTable.Rows[0]["ID"],
							"'"
						}), null).Tables[0];
						for (int j = 0; j < dataTable4.Rows.Count; j++)
						{
							string[] array = dataTable4.Rows[j]["Class"].ToString().Split(new char[]
							{
								','
							});
							for (int k = 0; k < array.Length; k++)
							{
								if (!string.IsNullOrEmpty(array[k].Trim()))
								{
									if (dataTable2.DefaultView.Count > 0)
									{
										if (!this.dictionarylist.ContainsKey("Subject" + dataTable4.Rows[j]["Weekday"].ToString().Trim() + array[k].Trim()))
										{
											this.dictionarylist.Add("Subject" + dataTable4.Rows[j]["Weekday"].ToString().Trim() + array[k].Trim(), dataTable2.DefaultView.ToTable().Rows[0]["DictText"].ToString() + "  " + dataTable4.Rows[j]["ClassName"].ToString());
										}
									}
								}
							}
						}
					}
				}
				return;
			}
			throw new Exception("你没有教师信息！");
		}

		// Token: 0x040002E8 RID: 744
		public Dictionary<string, string> dictionarylist = new Dictionary<string, string>();

		// Token: 0x040002E9 RID: 745
		private string strTeacherId = Guid.Empty.ToString();

		// Token: 0x040002EA RID: 746
		protected HtmlForm form1;

		// Token: 0x040002EB RID: 747
		protected Label lblTitle;
	}
}
