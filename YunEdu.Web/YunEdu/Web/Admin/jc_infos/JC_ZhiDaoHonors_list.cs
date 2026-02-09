using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200006D RID: 109
	public class JC_ZhiDaoHonors_list : AdminCommonJC
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00030BB0 File Offset: 0x0002EDB0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.bllTerm.BindTermList(this.ddlTerm, base.modelAreaUser.ColumnID);
				this.ddlSelectSearch.Items.Add(new ListItem("学生", "1"));
				this.ddlSelectSearch.Items.Add(new ListItem("学籍号", "2"));
				this.ddlSelectSearch.Items.Add(new ListItem("荣誉名称", "3"));
				this.ddlSelectSearch.Items.Add(new ListItem("授权单位", "4"));
				this.ddlSelectSearch.Items.Add(new ListItem("教师名", "5"));
				this.Bind();
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00030C88 File Offset: 0x0002EE88
		public void Bind()
		{
			string[] array = this.ddlTerm.SelectedValue.Split(new char[]
			{
				'|'
			});
			if (array.Length == 2)
			{
				this._termId = array[0];
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentHonors", this.GetWhere(), null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_StudentHonors", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "CreateDate desc", null);
			this.gvData.DataBind();
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00030D28 File Offset: 0x0002EF28
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				result = model.AreaName;
			}
			return result;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00030D5C File Offset: 0x0002EF5C
		public string GetTermName(Guid TermId)
		{
			string result = string.Empty;
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(TermId);
			if (model != null)
			{
				result = model.TermName;
			}
			return result;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00030D88 File Offset: 0x0002EF88
		public string GetGradeName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				if (model != null)
				{
					result = model.GradeName;
				}
			}
			return result;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00030DC0 File Offset: 0x0002EFC0
		public string GetClassName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				this.modelClassInfos = this.bllClassInfos.GetModel(new Guid(obj.ToString()));
				if (this.modelClassInfos != null)
				{
					result = this.modelClassInfos.ClassName;
				}
			}
			return result;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00030E08 File Offset: 0x0002F008
		public string GetStudentName(object obj)
		{
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel((Guid)obj);
			if (model != null)
			{
				return model.StudentName;
			}
			return string.Empty;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00030E38 File Offset: 0x0002F038
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			if (obj != null)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (dataTable.DefaultView.Count > 0)
				{
					DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (list.Tables[0].Rows.Count > 0)
					{
						result = list.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00030F30 File Offset: 0x0002F130
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00030F38 File Offset: 0x0002F138
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1 ");
			string selectedValue;
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()) && (selectedValue = this.ddlSelectSearch.SelectedValue) != null)
			{
				if (!(selectedValue == "1"))
				{
					if (!(selectedValue == "2"))
					{
						if (!(selectedValue == "3"))
						{
							if (!(selectedValue == "4"))
							{
								if (selectedValue == "5")
								{
									stringBuilder.AppendFormat(" and Tutor in (select UserID from UserInfos where TName like '%{0}%' and ColumnId={1}) ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()), base.modelAreaUser.ColumnID);
								}
							}
							else
							{
								stringBuilder.AppendFormat(" and ToAwardsUnit like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" and AwardsName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" and StudentCode like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
				else
				{
					stringBuilder.AppendFormat(" and UserID in (SELECT ID FROM JC_StudentInfos where JC_StudentHonors.ColumnID=JC_StudentInfos.ColumnId and JC_StudentHonors.ClassID=JC_StudentInfos.ClassID and StudentName like'%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
			}
			if (base.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.Append(" and Tutor='" + base.UserId + "'");
			}
			else
			{
				if (!base.RoleLevel.Contains(4.ToString()))
				{
					return "1=2";
				}
				stringBuilder.Append(" and ISNULL(Tutor,'00000000-0000-0000-0000-000000000000')<>'00000000-0000-0000-0000-000000000000' and ColumnID=" + base.modelAreaUser.ColumnID);
			}
			if (!string.IsNullOrEmpty(this._termId))
			{
				stringBuilder.Append(" and TermId='" + this._termId + "'");
			}
			else
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				Guid id = jc_TermInfos.ID;
				stringBuilder.Append(" and TermId='" + jc_TermInfos.ID + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00031177 File Offset: 0x0002F377
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000559 RID: 1369
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x0400055A RID: 1370
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400055B RID: 1371
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400055C RID: 1372
		private YunEdu.Model.JC_StudentHonors modelStudentHonors = new YunEdu.Model.JC_StudentHonors();

		// Token: 0x0400055D RID: 1373
		private YunEdu.BLL.JC_StudentHonors bllStudentHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x0400055E RID: 1374
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400055F RID: 1375
		private string _termId = string.Empty;

		// Token: 0x04000560 RID: 1376
		protected HtmlForm form1;

		// Token: 0x04000561 RID: 1377
		protected Panel PnlList;

		// Token: 0x04000562 RID: 1378
		protected DropDownList ddlTerm;

		// Token: 0x04000563 RID: 1379
		protected DropDownList ddlSelectSearch;

		// Token: 0x04000564 RID: 1380
		protected TextBox txtKeywords;

		// Token: 0x04000565 RID: 1381
		protected Button btnSearch;

		// Token: 0x04000566 RID: 1382
		protected GridView gvData;

		// Token: 0x04000567 RID: 1383
		protected Panel pnlPage;

		// Token: 0x04000568 RID: 1384
		protected AspNetPager AspNetPager1;
	}
}
