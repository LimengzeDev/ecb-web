using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x02000009 RID: 9
	public class xk_course_list : AdminCommonJC
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00006A74 File Offset: 0x00004C74
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			this.model_xkselctcfg = this.bll_xkselectcfg.GetModel(this.select_config_id);
			if (this.model_xkselctcfg == null)
			{
				MessageBox.ResponseScript(this, "layer.msg('当前选课年级不存在！',{icon:6,time:0});");
			}
			else
			{
				if (this.bll_xkcourse.GetRecordCount("GradeId='" + this.model_xkselctcfg.GradeId + "'") > 0)
				{
					this.Show = "true";
				}
				else
				{
					this.Show = "";
				}
				if (!base.IsPostBack)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00006B5C File Offset: 0x00004D5C
		public void Bind()
		{
			this.modelgrade = this.bllgrade.GetModel(this.model_xkselctcfg.GradeId);
			if (this.modelgrade != null)
			{
				this.Name = string.Concat(new object[]
				{
					this.modelgrade.EnterSchoolYear,
					"级",
					this.modelgrade.GradeName,
					"选课分班(开课设置)"
				});
			}
			string where = this.GetWhere();
			string text = "xk_course a  left join JC_GradeInfos b on a.GradeId = b.ID left join JC_TermInfos c on a.TermId = c.ID ";
			string showField = "  a.*";
			string orderField = " Name";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00006C48 File Offset: 0x00004E48
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnID = '" + base.modelAreaUser.ColumnID + "'");
			stringBuilder.Append(" and a.TermId = '" + this.model_xkselctcfg.TermId + "'");
			stringBuilder.Append(" and a.GradeId  = '" + this.model_xkselctcfg.GradeId + "'");
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',a.Name)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00006D10 File Offset: 0x00004F10
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_xkcourse.Delete(guid);
					if (this.bll_xkrecord.GetRecordCount("CourseId = '" + guid + "'") > 0)
					{
						this.bll_xkrecord.DeleteByCourseId(guid);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00006E24 File Offset: 0x00005024
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_xkcourse = this.bll_xkcourse.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_xkcourse != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					Label label = (Label)e.Row.FindControl("lblGrade");
					this.modelgrade = this.bllgrade.GetModel(this.model_xkcourse.GradeId);
					if (this.modelgrade != null)
					{
						label.Text = this.modelgrade.GradeName;
					}
				}
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00006EEB File Offset: 0x000050EB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00006EF8 File Offset: 0x000050F8
		protected void btnCheckSubmit_Click(object sender, EventArgs e)
		{
			this.model_xkselctcfg = this.bll_xkselectcfg.GetModel(this.select_config_id);
			if (this.model_xkselctcfg != null)
			{
				if (this.bll_xkcourse.GetRecordCount("GradeId = '" + this.model_xkselctcfg.GradeId + "'") > 0)
				{
					this.bll_xkcourse.DeleteByGradeId(this.model_xkselctcfg.GradeId);
					this.bll_xkrecord.DeleteByGradeId(this.model_xkselctcfg.GradeId, this.model_xkselctcfg.TermId);
				}
				if (this.model_xkselctcfg.IsEnable)
				{
					string[] array = this.model_xkselctcfg.Subjects.Split(new char[]
					{
						','
					});
					if (array.Length > 0)
					{
						for (int i = 0; i < array.Length; i++)
						{
							this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(array[i].ToString(), base.modelAreaUser.ColumnID);
							if (this.model_pksubject != null)
							{
								this.model_xkcourse = new ZBPK.Model.xk_course();
								this.model_xkcourse.Name = this.model_pksubject.SubjectName;
								this.model_xkcourse.MaxNum = new int?(Convert.ToInt32(this.txtMaxNum.Text.ToString()));
								this.model_xkcourse.MinNum = new int?(Convert.ToInt32(this.txtMinNum.Text.Trim()));
								this.model_xkcourse.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
								this.model_xkcourse.ColumnId = new int?(base.modelAreaUser.ColumnID);
								this.model_xkcourse.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_xkcourse.GradeId = this.model_xkselctcfg.GradeId;
								this.model_xkcourse.Subjects = array[i].ToString();
								if (this.bll_xkcourse.Add(this.model_xkcourse))
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('生成成功！',{time: 1000}, function(){ColseWindow(); });</script>");
								}
								else
								{
									base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('生成失败！');</script>");
								}
							}
						}
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该年级未发布选课配置！');</script>");
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该年级未发布选课配置！');</script>");
			}
			this.Bind();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000071C9 File Offset: 0x000053C9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000067 RID: 103
		private ZBPK.Model.xk_course model_xkcourse = new ZBPK.Model.xk_course();

		// Token: 0x04000068 RID: 104
		private ZBPK.BLL.xk_course bll_xkcourse = new ZBPK.BLL.xk_course();

		// Token: 0x04000069 RID: 105
		private ZBPK.Model.pk_subjects model_pksubject = new ZBPK.Model.pk_subjects();

		// Token: 0x0400006A RID: 106
		private ZBPK.BLL.pk_subjects bll_pxsubject = new ZBPK.BLL.pk_subjects();

		// Token: 0x0400006B RID: 107
		private YunEdu.Model.JC_GradeInfos modelgrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400006C RID: 108
		private YunEdu.BLL.JC_GradeInfos bllgrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400006D RID: 109
		private ZBPK.Model.xk_record model_xkrecord = new ZBPK.Model.xk_record();

		// Token: 0x0400006E RID: 110
		private ZBPK.BLL.xk_record bll_xkrecord = new ZBPK.BLL.xk_record();

		// Token: 0x0400006F RID: 111
		private ZBPK.Model.xk_select_config model_xkselctcfg = new ZBPK.Model.xk_select_config();

		// Token: 0x04000070 RID: 112
		private ZBPK.BLL.xk_select_config bll_xkselectcfg = new ZBPK.BLL.xk_select_config();

		// Token: 0x04000071 RID: 113
		public string Name = "";

		// Token: 0x04000072 RID: 114
		public Guid select_config_id = Guid.Empty;

		// Token: 0x04000073 RID: 115
		public string Show = "";

		// Token: 0x04000074 RID: 116
		protected HtmlForm form1;

		// Token: 0x04000075 RID: 117
		protected Panel pnlPage;

		// Token: 0x04000076 RID: 118
		protected Panel Panel1;

		// Token: 0x04000077 RID: 119
		protected TextBox txtSearch;

		// Token: 0x04000078 RID: 120
		protected Button btnSearch;

		// Token: 0x04000079 RID: 121
		protected HtmlInputButton btnAdd;

		// Token: 0x0400007A RID: 122
		protected HtmlInputButton btnGenerate;

		// Token: 0x0400007B RID: 123
		protected Button btnDel;

		// Token: 0x0400007C RID: 124
		protected GridView gvInfo;

		// Token: 0x0400007D RID: 125
		protected AspNetPager AspNetPager1;

		// Token: 0x0400007E RID: 126
		protected TextBox txtMaxNum;

		// Token: 0x0400007F RID: 127
		protected TextBox txtMinNum;

		// Token: 0x04000080 RID: 128
		protected Button btnCheckSubmit;
	}
}
