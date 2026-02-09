using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x0200001D RID: 29
	public class zb_class : AdminCommonJC
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00018710 File Offset: 0x00016910
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00018770 File Offset: 0x00016970
		public void Bind()
		{
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.ID);
			if (model != null)
			{
				this.RuleCode = model.RuleCode.ToString();
				this.ddlType.Items.Add(new ListItem("待调整", "-1"));
				this.ddlType.Items.Add(new ListItem("未分班", "-2"));
				if (this.RuleCode == "1")
				{
					List<string> list = new List<string>();
					string[] source = model.Subjects.Split(new char[]
					{
						','
					});
					List<string> list2 = new List<string>();
					list2 = source.ToList<string>();
					int i = 0;
					while (i < list2.Count)
					{
						List<string> list3 = new List<string>();
						for (int j = 0; j < list2.Count; j++)
						{
							if (list2[i] != list2[j])
							{
								for (int k = 0; k < list2.Count; k++)
								{
									if (list2[j] != list2[k] && list2[i] != list2[k] && !list3.Contains(list2[k]))
									{
										list.Add(string.Concat(new string[]
										{
											list2[i],
											",",
											list2[j],
											",",
											list2[k]
										}));
									}
								}
								list3.Add(list2[j]);
							}
						}
						list2.Remove(list2[i]);
					}
					foreach (string text in list)
					{
						string[] array = text.Split(new char[]
						{
							','
						});
						StringBuilder stringBuilder = new StringBuilder();
						foreach (string subjectCode in array)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(subjectCode, Convert.ToInt32(base.modelAreaUser.ColumnID));
							if (this.model_Subject != null)
							{
								stringBuilder.Append(this.model_Subject.SubjectName.Substring(0, 1) ?? "");
							}
						}
						this.ddlType.Items.Add(new ListItem(stringBuilder.ToString(), text));
					}
				}
				DataTable dataTable = this.bll_Class.GetList(string.Concat(new object[]
				{
					"ColumnId ='",
					base.modelAreaUser.ColumnID,
					"' AND GradeId='",
					model.GradeId,
					"' Order By OrderId"
				})).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					this.ddlClass.DataSource = dataTable;
					this.ddlClass.DataValueField = "Id";
					this.ddlClass.DataTextField = "ClassName";
					this.ddlClass.DataBind();
				}
				else
				{
					this.ddlClass.Items.Insert(0, new ListItem("暂无班级", ""));
				}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00018B78 File Offset: 0x00016D78
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.ID);
			if (model != null)
			{
				DataTable dataTable = this.bll_Class.GetList(string.Concat(new object[]
				{
					"ColumnId ='",
					base.modelAreaUser.ColumnID,
					"' AND GradeId='",
					model.GradeId,
					"' Order By OrderId Desc"
				})).Tables[0];
				this.ddlClass.SelectedValue = dataTable.Rows[0]["Id"].ToString();
			}
		}

		// Token: 0x040001B1 RID: 433
		private new Guid ID = Guid.Empty;

		// Token: 0x040001B2 RID: 434
		private ZBPK.BLL.xk_course bll_Course = new ZBPK.BLL.xk_course();

		// Token: 0x040001B3 RID: 435
		private ZBPK.BLL.fb_class bll_Class = new ZBPK.BLL.fb_class();

		// Token: 0x040001B4 RID: 436
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x040001B5 RID: 437
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();

		// Token: 0x040001B6 RID: 438
		public string RuleCode = "";

		// Token: 0x040001B7 RID: 439
		protected HtmlForm form1;

		// Token: 0x040001B8 RID: 440
		protected DropDownList ddlType;

		// Token: 0x040001B9 RID: 441
		protected DropDownList ddlClass;

		// Token: 0x040001BA RID: 442
		protected Button btnSearch;
	}
}
