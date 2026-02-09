using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Common;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x0200000A RID: 10
	public class xk_record_list : AdminCommonJC
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00007278 File Offset: 0x00005478
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.config_id);
			}
			this.model_xkcfg = this.bll_xkcfg.GetModel(this.config_id);
			if (this.model_xkcfg != null)
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_xkcfg.GradeId);
				if (model != null)
				{
					this.Name = model.EnterSchoolYear + model.GradeName + " 选课项目 (选课结果)";
				}
				this.validity = (this.model_xkcfg.IsEnable && DateTime.Now <= this.model_xkcfg.EndTime && DateTime.Now >= this.model_xkcfg.BeginTime);
			}
			if (this.config_id != Guid.Empty)
			{
				if (!base.IsPostBack)
				{
					this.BindClass();
					this.BindDdl();
					this.Bind();
				}
				return;
			}
			throw new Exception("请先发布选课信息！");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000073E8 File Offset: 0x000055E8
		private void BindDdl()
		{
			this.model_xkcfg = this.bll_xkcfg.GetModel(this.config_id);
			if (this.model_xkcfg != null)
			{
				string[] t = this.model_xkcfg.Subjects.Split(new char[]
				{
					','
				});
				List<string[]> combination = ZBPK.Common.PermutationAndCombination<string>.GetCombination(t, 1);
				this.ddlsubjects.Items.Insert(0, new ListItem("==全部==", ""));
				foreach (string[] array in combination)
				{
					foreach (string text in array)
					{
						this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(text.ToString(), base.modelAreaUser.ColumnID);
						if (this.model_pksubject != null)
						{
							int num = 1;
							this.ddlsubjects.Items.Insert(num, new ListItem("==" + this.model_pksubject.SubjectName + "==", this.model_pksubject.SubjectCode ?? ""));
							num++;
						}
					}
				}
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00007564 File Offset: 0x00005764
		private void Bind()
		{
			this.model_xkcfg = this.bll_xkcfg.GetModel(this.config_id);
			if (this.model_xkcfg != null)
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_xkcfg.GradeId);
				if (model != null)
				{
					this.Name = model.EnterSchoolYear + model.GradeName + " 选课项目 (选课结果)";
				}
				if (this.model_xkcfg.Subjects.Length > 0)
				{
					string[] array = this.model_xkcfg.Subjects.Split(new char[]
					{
						','
					});
					this.lbltotalcount.Text = array.Length.ToString();
					this.lblyxcount.Text = this.bll_xkrecord.GetRecordCountbyGrade(this.model_xkcfg.GradeId).ToString();
					this.lblwxcount.Text = (this.bll_fbstu.GetRecordCount("GradeId ='" + this.model_xkcfg.GradeId + "'") - this.bll_xkrecord.GetRecordCountbyGrade(this.model_xkcfg.GradeId)).ToString();
					string where = this.GetWhere();
					int num = 0;
					List<string[]> combination = ZBPK.BLL.PermutationAndCombination<string>.GetCombination(array, 1);
					this.LabelCount2.Text = combination.Count.ToString();
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<table class='table table-striped table-hover no-margin'><tr><th>序号</th><th>科目</th><th>选课人数</th></tr>");
					foreach (string[] array2 in combination)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						StringBuilder stringBuilder3 = new StringBuilder();
						StringBuilder stringBuilder4 = new StringBuilder();
						foreach (string text in array2)
						{
							this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(text.ToString(), base.modelAreaUser.ColumnID);
							if (this.model_pksubject != null)
							{
								stringBuilder3.Append(this.model_pksubject.SubjectName.ToString() ?? "");
							}
							else
							{
								stringBuilder3.Append("");
							}
							stringBuilder2.Append(text.ToString() + ",");
							stringBuilder4.Append(" like '%" + text.ToString() + "%'");
						}
						num++;
						string text2 = stringBuilder3.ToString().TrimEnd(new char[]
						{
							'、'
						});
						string text3 = this.bll_xkrecord.GetRecordCountAndSigle(where, stringBuilder4.ToString()).ToString();
						stringBuilder.Append(string.Concat(new object[]
						{
							"<tr><td>",
							num,
							"</td><td>",
							text2,
							"</td><td><a class='table-btn ' href='javascript:void(0);' onclick='getsiglestu(",
							stringBuilder2.ToString().TrimEnd(new char[]
							{
								','
							}),
							");'>",
							text3,
							"</a></td></tr>"
						}));
					}
					stringBuilder.Append("</table>");
					this.flowlist.InnerHtml = stringBuilder.ToString();
					List<string[]> combination2 = ZBPK.BLL.PermutationAndCombination<string>.GetCombination(array, 2);
					int num2 = 0;
					this.LabelCount2.Text = combination2.Count.ToString();
					StringBuilder stringBuilder5 = new StringBuilder();
					stringBuilder5.Append("<table class='table table-striped table-hover no-margin'><tr><th>序号</th><th>科目</th><th>选课人数</th></tr>");
					foreach (string[] array2 in combination2)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						StringBuilder stringBuilder3 = new StringBuilder();
						StringBuilder stringBuilder6 = new StringBuilder("like '%");
						foreach (string text in array2)
						{
							this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(text.ToString(), base.modelAreaUser.ColumnID);
							if (this.model_pksubject != null)
							{
								stringBuilder3.Append(this.model_pksubject.SubjectName.ToString() + "、");
							}
							else
							{
								stringBuilder3.Append("");
							}
							stringBuilder2.Append(text.ToString() + ",");
							stringBuilder6.Append(text.ToString().Trim() + "%");
						}
						stringBuilder6.Append("'");
						num2++;
						string text2 = stringBuilder3.ToString().TrimEnd(new char[]
						{
							'、'
						});
						string text3 = this.bll_xkrecord.GetRecordCountAndSigle(where, stringBuilder6.ToString()).ToString();
						stringBuilder5.Append(string.Concat(new object[]
						{
							"<tr><td>",
							num2,
							"</td><td>",
							text2,
							"</td><td><a  class='table-btn '  href='javascript:void(0);' onclick='getdoblestu(",
							stringBuilder2.ToString().TrimEnd(new char[]
							{
								','
							}),
							")'>",
							text3,
							"</a></td></tr>"
						}));
					}
					stringBuilder5.Append("</table>");
					this.flow.InnerHtml = stringBuilder5.ToString();
					int num3 = 0;
					List<string[]> combination3 = ZBPK.BLL.PermutationAndCombination<string>.GetCombination(array, 3);
					this.LabelCount3.Text = combination3.Count.ToString();
					StringBuilder stringBuilder7 = new StringBuilder();
					stringBuilder7.Append("<table class='table table-striped table-hover no-margin'><tr><th>序号</th><th>科目</th><th>选课人数</th></tr>");
					foreach (string[] array2 in combination3)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						StringBuilder stringBuilder3 = new StringBuilder();
						StringBuilder stringBuilder8 = new StringBuilder("like '%");
						foreach (string text in array2)
						{
							this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(text.ToString(), base.modelAreaUser.ColumnID);
							if (this.model_pksubject != null)
							{
								stringBuilder3.Append(this.model_pksubject.SubjectName.ToString() + "、");
							}
							else
							{
								stringBuilder3.Append("");
							}
							stringBuilder2.Append(text.ToString() + ",");
							stringBuilder8.Append(text.ToString().Trim() + "%");
						}
						stringBuilder8.Append("'");
						num3++;
						string text2 = stringBuilder3.ToString().TrimEnd(new char[]
						{
							'、'
						});
						string text3 = this.bll_xkrecord.GetRecordCountAndSigle(where, stringBuilder8.ToString()).ToString();
						stringBuilder7.Append(string.Concat(new object[]
						{
							"<tr><td>",
							num3,
							"</td><td>",
							text2,
							"</td><td><a  class='table-btn '  href='javascript:void(0);' onclick='gettrelestu(",
							stringBuilder2.ToString().TrimEnd(new char[]
							{
								','
							}),
							");'>",
							text3,
							"</a></td></tr>"
						}));
					}
					stringBuilder7.Append("</table>");
					this.flow_list.InnerHtml = stringBuilder7.ToString();
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('没有设置开课科目！');</script>");
				}
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnID = '" + base.modelAreaUser.ColumnID + "'");
			if (this.ddlClass.SelectedValue != "")
			{
				stringBuilder.Append(" and ClassId = '" + this.ddlClass.SelectedValue + " '");
			}
			else
			{
				this.model_xkcfg = this.bll_xkcfg.GetModel(this.config_id);
				if (this.model_xkcfg != null)
				{
					stringBuilder.Append(" and GradeId = '" + this.model_xkcfg.GradeId + "' ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00007EC4 File Offset: 0x000060C4
		private void BindClass()
		{
			this.model_xkcfg = this.bll_xkcfg.GetModel(this.config_id);
			if (this.model_xkcfg != null)
			{
				this.ddlClass.DataSource = this.bllclass.GetClass(base.modelAreaUser.ColumnID, base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, this.model_xkcfg.GradeId);
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "Id";
				this.ddlClass.DataBind();
				this.ddlClass.Items.Insert(0, new ListItem("==全部==", ""));
				this.ddlClass1.DataSource = this.bllclass.GetClass(base.modelAreaUser.ColumnID, base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, this.model_xkcfg.GradeId);
				this.ddlClass1.DataTextField = "ClassName";
				this.ddlClass1.DataValueField = "Id";
				this.ddlClass1.DataBind();
				this.ddlClass1.Items.Insert(0, new ListItem("==全部==", ""));
				this.ddlClass2.DataSource = this.bllclass.GetClass(base.modelAreaUser.ColumnID, base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, this.model_xkcfg.GradeId);
				this.ddlClass2.DataTextField = "ClassName";
				this.ddlClass2.DataValueField = "Id";
				this.ddlClass2.DataBind();
				this.ddlClass2.Items.Insert(0, new ListItem("==全部==", ""));
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000080C9 File Offset: 0x000062C9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000081 RID: 129
		private ZBPK.Model.xk_select_config model_xkcfg = new ZBPK.Model.xk_select_config();

		// Token: 0x04000082 RID: 130
		private ZBPK.BLL.xk_select_config bll_xkcfg = new ZBPK.BLL.xk_select_config();

		// Token: 0x04000083 RID: 131
		private ZBPK.Model.fb_class modelclass = new ZBPK.Model.fb_class();

		// Token: 0x04000084 RID: 132
		private ZBPK.BLL.fb_class bllclass = new ZBPK.BLL.fb_class();

		// Token: 0x04000085 RID: 133
		private ZBPK.Model.xk_record model_xkrecord = new ZBPK.Model.xk_record();

		// Token: 0x04000086 RID: 134
		private ZBPK.BLL.xk_record bll_xkrecord = new ZBPK.BLL.xk_record();

		// Token: 0x04000087 RID: 135
		private ZBPK.Model.fb_students model_fbstu = new ZBPK.Model.fb_students();

		// Token: 0x04000088 RID: 136
		private ZBPK.BLL.fb_students bll_fbstu = new ZBPK.BLL.fb_students();

		// Token: 0x04000089 RID: 137
		private ZBPK.Model.pk_subjects model_pksubject = new ZBPK.Model.pk_subjects();

		// Token: 0x0400008A RID: 138
		private ZBPK.BLL.pk_subjects bll_pxsubject = new ZBPK.BLL.pk_subjects();

		// Token: 0x0400008B RID: 139
		private ZBPK.Model.xk_course model_course = new ZBPK.Model.xk_course();

		// Token: 0x0400008C RID: 140
		private ZBPK.BLL.xk_course bll_course = new ZBPK.BLL.xk_course();

		// Token: 0x0400008D RID: 141
		public Guid config_id = Guid.Empty;

		// Token: 0x0400008E RID: 142
		public string Name = "";

		// Token: 0x0400008F RID: 143
		public bool validity;

		// Token: 0x04000090 RID: 144
		protected HtmlForm form1;

		// Token: 0x04000091 RID: 145
		protected Label lblyxcount;

		// Token: 0x04000092 RID: 146
		protected Label lblwxcount;

		// Token: 0x04000093 RID: 147
		protected Panel pnlPage;

		// Token: 0x04000094 RID: 148
		protected Panel Panel1;

		// Token: 0x04000095 RID: 149
		protected DropDownList ddlClass;

		// Token: 0x04000096 RID: 150
		protected Button btnSearch;

		// Token: 0x04000097 RID: 151
		protected Label lbltotalcount;

		// Token: 0x04000098 RID: 152
		protected HtmlGenericControl flowlist;

		// Token: 0x04000099 RID: 153
		protected Label LabelCount2;

		// Token: 0x0400009A RID: 154
		protected HtmlGenericControl flow;

		// Token: 0x0400009B RID: 155
		protected Label LabelCount3;

		// Token: 0x0400009C RID: 156
		protected HtmlGenericControl flow_list;

		// Token: 0x0400009D RID: 157
		protected Panel Panel2;

		// Token: 0x0400009E RID: 158
		protected Panel Panel3;

		// Token: 0x0400009F RID: 159
		protected DropDownList ddlClass1;

		// Token: 0x040000A0 RID: 160
		protected TextBox txtIdCard;

		// Token: 0x040000A1 RID: 161
		protected DropDownList ddlSex;

		// Token: 0x040000A2 RID: 162
		protected DropDownList ddlsubjects;

		// Token: 0x040000A3 RID: 163
		protected HtmlGenericControl getstuxk;

		// Token: 0x040000A4 RID: 164
		protected Panel Panel4;

		// Token: 0x040000A5 RID: 165
		protected Panel Panel5;

		// Token: 0x040000A6 RID: 166
		protected DropDownList ddlClass2;

		// Token: 0x040000A7 RID: 167
		protected TextBox txtIdCard1;

		// Token: 0x040000A8 RID: 168
		protected DropDownList ddlSex1;

		// Token: 0x040000A9 RID: 169
		protected HtmlGenericControl getstuwx;
	}
}
