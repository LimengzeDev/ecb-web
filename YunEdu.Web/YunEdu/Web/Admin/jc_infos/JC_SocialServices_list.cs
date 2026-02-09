using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200017E RID: 382
	public class JC_SocialServices_list : AdminCommonJC
	{
		// Token: 0x06000AC7 RID: 2759 RVA: 0x000E978C File Offset: 0x000E798C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = true;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x000E9808 File Offset: 0x000E7A08
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this.BindgvData();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000E9844 File Offset: 0x000E7A44
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDelete.Visible;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x000E9870 File Offset: 0x000E7A70
		private void BindgvData()
		{
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SocialServices", strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(" JC_SocialServices", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", strWhere, "Comment", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000E98DD File Offset: 0x000E7ADD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000E98E8 File Offset: 0x000E7AE8
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_SocialServices_edit.aspx?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000E9940 File Offset: 0x000E7B40
		public string GetSchoolName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(obj.ToString()));
				if (bm_Areas != null)
				{
					result = bm_Areas.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000E9980 File Offset: 0x000E7B80
		public string GetTermName(string termId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(termId))
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(termId));
				if (model != null)
				{
					result = "[" + model.SchoolYear + "]" + model.TermName;
				}
			}
			return result;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000E99CC File Offset: 0x000E7BCC
		public string GetGradeName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_GradeInfos jc_GradeInfos = new YunEdu.Model.JC_GradeInfos();
				jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				if (jc_GradeInfos != null)
				{
					result = jc_GradeInfos.GradeName;
				}
			}
			return result;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x000E9A0C File Offset: 0x000E7C0C
		public string GetClassName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
				jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(obj.ToString()));
				if (jc_ClassInfos != null)
				{
					result = jc_ClassInfos.ClassName;
				}
			}
			return result;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x000E9A4C File Offset: 0x000E7C4C
		public string GetStudentName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_StudentInfos jc_StudentInfos = new YunEdu.Model.JC_StudentInfos();
				jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(obj.ToString()));
				if (jc_StudentInfos != null)
				{
					result = jc_StudentInfos.StudentName;
				}
			}
			return result;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x000E9A8C File Offset: 0x000E7C8C
		public string GetComment(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='76' and dictValue='" + obj + "'");
				if (list.Tables[0].Rows.Count > 0)
				{
					result = list.Tables[0].Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x000E9B00 File Offset: 0x000E7D00
		public string GetProject(string strProject, string strCount)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(strProject))
			{
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=75");
				if (list.Tables[0].Rows.Count > 0)
				{
					for (int i = 0; i < strProject.Split(new char[]
					{
						','
					}).Length; i++)
					{
						list.Tables[0].DefaultView.RowFilter = "DictValue = '" + strProject.Split(new char[]
						{
							','
						})[i] + "'";
						if (list.Tables[0].DefaultView.Count > 0)
						{
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"],
								"：<b>",
								strCount.Split(new char[]
								{
									','
								})[i],
								"</b>次,&nbsp;"
							});
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000E9C40 File Offset: 0x000E7E40
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					new YunEdu.BLL.JC_SocialServices().Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.BindgvData();
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000E9CEC File Offset: 0x000E7EEC
		private string GetStrWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',ColumnPath)>0 OR ColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and GradeId='{0}'", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and TermId='{0}'", this.Area_Class1.TermId);
			}
			if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat(" and(ClassId IN(SELECT ID FROM JC_ClassInfos WHERE TeacherNo='{0}')OR ClassId IN(SELECT ClassID FROM JC_Subjects WHERE JC_Subjects.TeacherNo='{0}'AND JC_Subjects.TermID=JC_SocialServices.TermId))", base.UserName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x000E9DF8 File Offset: 0x000E7FF8
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					new YunEdu.BLL.JC_SocialServices().Delete(id);
				}
			}
			this.BindgvData();
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x000E9EA8 File Offset: 0x000E80A8
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x0400162B RID: 5675
		protected HtmlForm form1;

		// Token: 0x0400162C RID: 5676
		protected Panel pnlButtons;

		// Token: 0x0400162D RID: 5677
		protected Area_Class Area_Class1;

		// Token: 0x0400162E RID: 5678
		protected Button btnQuery;

		// Token: 0x0400162F RID: 5679
		protected Button btnDelete;

		// Token: 0x04001630 RID: 5680
		protected Button btnAdd;

		// Token: 0x04001631 RID: 5681
		protected GridView gvData;

		// Token: 0x04001632 RID: 5682
		protected Panel pnlPage;

		// Token: 0x04001633 RID: 5683
		protected AspNetPager AspNetPager1;
	}
}
