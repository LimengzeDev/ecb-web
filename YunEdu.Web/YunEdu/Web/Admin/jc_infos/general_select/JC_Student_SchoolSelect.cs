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

namespace YunEdu.Web.Admin.jc_infos.general_select
{
	// Token: 0x020000CD RID: 205
	public class JC_Student_SchoolSelect : AdminCommonJC
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x0007C3A8 File Offset: 0x0007A5A8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (base.Request.QueryString["abnormalType"] != null)
			{
				this.abnormalType = base.Request.QueryString["abnormalType"];
			}
			if (!base.IsPostBack)
			{
				this.ddlField.Items.Add(new ListItem("学籍号", "StuCode"));
				this.ddlField.Items.Add(new ListItem("姓名", "Name"));
				this.ddlField.Items.Add(new ListItem("身份证", "IdCard"));
				this.Show();
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0007C458 File Offset: 0x0007A658
		private void Show()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos LEFT JOIN JC_StudentAbnormal ON UserID=JC_StudentInfos.ID", this.GetWhere(), null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_StudentInfos LEFT JOIN Site_Dictionary ON DictTypeId=27 AND DictValue=Sex", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JC_StudentInfos.*,DictText", this.GetWhere(), "JC_StudentInfos.CreateDate desc", null);
			this.gvData.DataBind();
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0007C4C8 File Offset: 0x0007A6C8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			if (!string.IsNullOrEmpty(this.abnormalType) && this.abnormalType == 5.ToString())
			{
				stringBuilder.AppendFormat(" AND JC_StudentInfos.ID IN (SELECT UserID FROM JC_StudentAbnormal WHERE FromSchool=JC_StudentInfos.ColumnId AND AbnormalType='{0}')", 4.ToString());
			}
			if (!string.IsNullOrEmpty(this.txtValue.Text.Trim()))
			{
				string selectedValue2;
				if (this.chkSearh.Checked)
				{
					string selectedValue;
					if ((selectedValue = this.ddlField.SelectedValue) != null)
					{
						if (!(selectedValue == "StuCode"))
						{
							if (!(selectedValue == "Name"))
							{
								if (selectedValue == "IdCard")
								{
									stringBuilder.AppendFormat(" AND JC_StudentInfos.IdCardNo='{0}'", DataSecurity.FilteSQLStrAll(this.txtValue.Text.Trim()));
								}
							}
							else
							{
								stringBuilder.AppendFormat(" AND JC_StudentInfos.StudentName='{0}'", DataSecurity.FilteSQLStrAll(this.txtValue.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" AND JC_StudentInfos.StudentCode='{0}'", DataSecurity.FilteSQLStrAll(this.txtValue.Text.Trim()));
						}
					}
				}
				else if ((selectedValue2 = this.ddlField.SelectedValue) != null)
				{
					if (!(selectedValue2 == "StuCode"))
					{
						if (!(selectedValue2 == "Name"))
						{
							if (selectedValue2 == "IdCard")
							{
								stringBuilder.AppendFormat(" AND JC_StudentInfos.IdCardNo like'%{0}%'", DataSecurity.FilteSQLStrAll(this.txtValue.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" AND JC_StudentInfos.StudentName like'%{0}%'", DataSecurity.FilteSQLStrAll(this.txtValue.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" AND JC_StudentInfos.StudentCode like'%{0}%'", DataSecurity.FilteSQLStrAll(this.txtValue.Text.Trim()));
					}
				}
			}
			if (!string.IsNullOrEmpty(this.hidClassId.Value))
			{
				stringBuilder.AppendFormat(" AND JC_StudentInfos.ClassID='{0}'", this.hidClassId.Value);
			}
			if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				stringBuilder.AppendFormat(" AND JC_StudentInfos.GradeID='{0}'", this.hidGradeId.Value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0007C6F8 File Offset: 0x0007A8F8
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					return;
				}
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				break;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				break;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				break;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			}
			DataTable dt = this.bllGrade.GetGradeBySchoolYear(this.hidSchoolId.Value, base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "");
			if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				this.ddlGrade.SelectedValue = this.hidGradeId.Value;
				dt = this.bllClass.GetList(string.Format("GradeId='{0}'", this.hidGradeId.Value), "*", "OrderId").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", "");
				if (!string.IsNullOrEmpty(this.hidClassId.Value))
				{
					this.ddlClass.SelectedValue = this.hidClassId.Value;
					return;
				}
			}
			else
			{
				this.ddlClass.Items.Clear();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择班级==", ""));
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0007CBEC File Offset: 0x0007ADEC
		public string GetSchoolName(string strSchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strSchoolId))
			{
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(strSchoolId));
				if (bm_Areas != null)
				{
					result = bm_Areas.AreaName;
				}
			}
			return result;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0007CC2C File Offset: 0x0007AE2C
		public string GetClassName(string strClassId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strClassId))
			{
				YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
				jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(strClassId.ToString()));
				if (jc_ClassInfos != null)
				{
					result = jc_ClassInfos.ClassName;
				}
			}
			return result;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0007CC6E File Offset: 0x0007AE6E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Show();
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0007CC76 File Offset: 0x0007AE76
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Show();
		}

		// Token: 0x04000B26 RID: 2854
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000B27 RID: 2855
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000B28 RID: 2856
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000B29 RID: 2857
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B2A RID: 2858
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000B2B RID: 2859
		private string abnormalType = string.Empty;

		// Token: 0x04000B2C RID: 2860
		protected HtmlForm form1;

		// Token: 0x04000B2D RID: 2861
		protected HtmlGenericControl ClassInfos;

		// Token: 0x04000B2E RID: 2862
		protected Panel pnlAdminTop;

		// Token: 0x04000B2F RID: 2863
		protected DropDownList S1;

		// Token: 0x04000B30 RID: 2864
		protected DropDownList S2;

		// Token: 0x04000B31 RID: 2865
		protected DropDownList S3;

		// Token: 0x04000B32 RID: 2866
		protected DropDownList ddlChildSchool;

		// Token: 0x04000B33 RID: 2867
		protected DropDownList ddlGrade;

		// Token: 0x04000B34 RID: 2868
		protected DropDownList ddlClass;

		// Token: 0x04000B35 RID: 2869
		protected DropDownList ddlField;

		// Token: 0x04000B36 RID: 2870
		protected TextBox txtValue;

		// Token: 0x04000B37 RID: 2871
		protected CheckBox chkSearh;

		// Token: 0x04000B38 RID: 2872
		protected Button btnSearch;

		// Token: 0x04000B39 RID: 2873
		protected HiddenField hidSchoolId;

		// Token: 0x04000B3A RID: 2874
		protected HiddenField hidGradeId;

		// Token: 0x04000B3B RID: 2875
		protected HiddenField hidClassId;

		// Token: 0x04000B3C RID: 2876
		protected GridView gvData;

		// Token: 0x04000B3D RID: 2877
		protected AspNetPager AspNetPager1;
	}
}
