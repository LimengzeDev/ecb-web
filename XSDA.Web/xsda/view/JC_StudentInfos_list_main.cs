using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.view
{
	// Token: 0x0200003B RID: 59
	public class JC_StudentInfos_list_main : AdminCommonJC
	{
		// Token: 0x0600016C RID: 364 RVA: 0x00016BAC File Offset: 0x00014DAC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._selectType = base.Request.QueryString["selectType"];
			this._id = base.Request.QueryString["selectId"];
			this._schoolId = base.Request.QueryString["schoolId"];
			this._gradeId = base.Request.QueryString["gradeId"];
			this._classId = base.Request.QueryString["classId"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			this._module = base.Request.QueryString["module"];
			if (string.IsNullOrEmpty(this._schoolId))
			{
				this._schoolId = "1";
			}
			this.hidSchool.Value = this._schoolId;
			if (!base.IsPostBack)
			{
				this.BindDropDownData();
				this._isFristLoad = !string.IsNullOrEmpty(base.Request.QueryString["firstLoad"]);
				this.BindData(this._isFristLoad);
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00016CF7 File Offset: 0x00014EF7
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00016D00 File Offset: 0x00014F00
		private void BindDropDownData()
		{
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId IN (62,33,42,27)");
			if (list != null && list.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlAttendSchoolCode, list.Tables[0], 62, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlPoliticsCode, list.Tables[0], 33, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlToSchoolCode, list.Tables[0], 42, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlSex, list.Tables[0], 27, "全部", "");
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00016DC0 File Offset: 0x00014FC0
		private void BindData(bool firstLoad = false)
		{
			string where = this.GetWhere(firstLoad);
			DataSet dataSource = new DataSet();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos a", where, null);
			dataSource = GetRecordByPageOrder.GetList("JC_StudentInfos a left join Site_Dictionary b on b.DictTypeId=27 and a.Sex=b.DictValue\r\n                 left join Site_Dictionary d on d.DictTypeId=29 and a.NationCode=d.DictValue\r\n                 left join Site_Dictionary e on e.DictTypeId=45 and a.NationalityCode=e.DictValue\r\n                 left join Site_Dictionary f on f.DictTypeId=31 and a.CardTypeCode=f.DictValue\r\n                 left join Site_Dictionary g on g.DictTypeId=33 and a.PoliticsCode=g.DictValue\r\n                 left join Site_Dictionary h on h.DictTypeId=62 and a.AttendSchoolCode=h.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.ColumnId,a.GradeID,a.ClassID,a.StudentCode,a.StudentName,b.DictText Sex,a.BirthDay,a.TelPhone,a.Native,h.DictText AttendSchoolCode,\r\n                 d.DictText NationCode,e.DictText NationalityCode,f.DictText CardTypeCode,a.IdCardNo,g.DictText PoliticsCode,a.RegisteredPlace,a.ToSchoolYear,CASE WHEN a.RegisterDate IS NOT NULL THEN 'true' ELSE 'false' END AS 'pass'", where, "ID desc", null);
			this.gvStudents.DataSource = dataSource;
			this.gvStudents.DataBind();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00016E38 File Offset: 0x00015038
		private string GetWhere(bool firstLoad)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string classByRoles = this.GetClassByRoles();
			if (!firstLoad)
			{
				string text = string.Empty;
				string selectType;
				if ((selectType = this._selectType) != null)
				{
					if (!(selectType == "School"))
					{
						if (!(selectType == "Grade"))
						{
							if (selectType == "Class")
							{
								text = "ClassID";
							}
						}
						else
						{
							text = "GradeID";
						}
					}
					else
					{
						text = "ColumnId";
					}
				}
				if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
				{
					stringBuilder.AppendFormat("StudentName like '{0}%'", this.txtName.Text.Trim());
				}
				if (!string.IsNullOrEmpty(this.txtStudentCode.Text.Trim()))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" StudentCode='{0}'", this.txtStudentCode.Text.Trim());
				}
				if (!string.IsNullOrEmpty(this.txtIdCardNo.Text.Trim()))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" IdCardNo='{0}'", this.txtIdCardNo.Text.Trim());
				}
				if (!string.IsNullOrEmpty(this.ddlAttendSchoolCode.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" AttendSchoolCode='{0}'", this.ddlAttendSchoolCode.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlPoliticsCode.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" PoliticsCode='{0}'", this.ddlPoliticsCode.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlSex.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" Sex='{0}'", this.ddlSex.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlToSchoolCode.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" ToSchoolCode='{0}'", this.ddlToSchoolCode.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlIsOnlyChild.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" IsOnlyChild={0}", this.ddlIsOnlyChild.SelectedValue);
				}
				if (stringBuilder.Length > 0)
				{
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(this._id))
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							" and a.",
							text,
							"='",
							this._id,
							"'"
						}));
					}
				}
				else if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(this._id))
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" a.",
						text,
						"='",
						this._id,
						"'"
					}));
				}
				if (!string.IsNullOrEmpty(classByRoles) && classByRoles != "'" + Guid.Empty.ToString() + "'")
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" ClassID in (" + classByRoles + ")");
				}
				else
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(string.Format(" a.ColumnPath like '{0}%'", base.modelAreaUser.ColumnPath));
				}
			}
			else if (!string.IsNullOrEmpty(classByRoles))
			{
				stringBuilder.Append("ClassID in (" + classByRoles + ")");
			}
			else
			{
				stringBuilder.Append(string.Format(" a.ColumnPath like '{0}%'", base.modelAreaUser.ColumnPath));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00017234 File Offset: 0x00015434
		private string GetClassByRoles()
		{
			string text = string.Empty;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.model_student = this.bll_student.GetModel(new Guid(base.UserId));
				if (this.model_student != null)
				{
					text = "'" + this.model_student.ClassID.ToString() + "'";
				}
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				if (this._module.ToLower().Equals("teacher"))
				{
					DataSet teachClass = this.bllSubjects.GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, "");
					if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in teachClass.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							text = text + "'" + dataRow["ID"].ToString() + "',";
						}
						if (!string.IsNullOrEmpty(text))
						{
							text = text.Substring(0, text.LastIndexOf(","));
						}
					}
					else
					{
						text = "'" + Guid.Empty.ToString() + "'";
					}
				}
				else if (!base.RoleLevel.Contains(4.ToString()))
				{
					text = "'" + Guid.Empty.ToString() + "'";
				}
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text2 = base.UserName;
				text2 = text2.Substring(0, text2.Length - 1);
				this.model_student = this.bll_student.GetModelByUserName(text2);
				if (this.model_student != null)
				{
					text = "'" + this.model_student.ClassID.ToString() + "'";
				}
				else
				{
					text = "'" + Guid.Empty.ToString() + "'";
				}
			}
			return text;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000174E0 File Offset: 0x000156E0
		public string GetLetter(Random rnd)
		{
			int num = rnd.Next(65, 123);
			char c = (char)num;
			if (char.IsLetter(c))
			{
				return c.ToString();
			}
			return this.GetLetter(rnd);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00017512 File Offset: 0x00015712
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001751B File Offset: 0x0001571B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00017524 File Offset: 0x00015724
		protected void btnCreateCatalog_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvStudents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid studentId = new Guid(this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_catalog.CreateCatalog(studentId);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				return;
			}
			MessageBox.Show(this, "创建成功！");
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00017608 File Offset: 0x00015808
		protected void btnBatchCreateCatalog_Click(object sender, EventArgs e)
		{
			string where = this.GetWhere(this._isFristLoad);
			DataSet accountList = this.bll_student.GetAccountList(0, where, "");
			foreach (object obj in accountList.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.bll_catalog.CreateCatalog(new Guid(dataRow["ID"].ToString()));
			}
			MessageBox.Show(this, "创建成功！");
		}

		// Token: 0x040002F7 RID: 759
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x040002F8 RID: 760
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040002F9 RID: 761
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040002FA RID: 762
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040002FB RID: 763
		private YunEdu.BLL.Site_Dictionary bll_dict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040002FC RID: 764
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040002FD RID: 765
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040002FE RID: 766
		private DA_Catalog bll_catalog = new DA_Catalog();

		// Token: 0x040002FF RID: 767
		public string _selectType = string.Empty;

		// Token: 0x04000300 RID: 768
		public string _id = string.Empty;

		// Token: 0x04000301 RID: 769
		private string _schoolId = string.Empty;

		// Token: 0x04000302 RID: 770
		private string _gradeId = string.Empty;

		// Token: 0x04000303 RID: 771
		private string _classId = string.Empty;

		// Token: 0x04000304 RID: 772
		public string _purl = string.Empty;

		// Token: 0x04000305 RID: 773
		public string _menuId = string.Empty;

		// Token: 0x04000306 RID: 774
		public string _module = string.Empty;

		// Token: 0x04000307 RID: 775
		private bool _isFristLoad;

		// Token: 0x04000308 RID: 776
		protected HtmlForm form1;

		// Token: 0x04000309 RID: 777
		protected Panel pnlSearch;

		// Token: 0x0400030A RID: 778
		protected TextBox txtName;

		// Token: 0x0400030B RID: 779
		protected TextBox txtStudentCode;

		// Token: 0x0400030C RID: 780
		protected TextBox txtIdCardNo;

		// Token: 0x0400030D RID: 781
		protected DropDownList ddlAttendSchoolCode;

		// Token: 0x0400030E RID: 782
		protected DropDownList ddlPoliticsCode;

		// Token: 0x0400030F RID: 783
		protected DropDownList ddlSex;

		// Token: 0x04000310 RID: 784
		protected DropDownList ddlToSchoolCode;

		// Token: 0x04000311 RID: 785
		protected DropDownList ddlIsOnlyChild;

		// Token: 0x04000312 RID: 786
		protected Button btnSearch;

		// Token: 0x04000313 RID: 787
		protected GridView gvStudents;

		// Token: 0x04000314 RID: 788
		protected AspNetPager AspNetPager1;

		// Token: 0x04000315 RID: 789
		protected Panel pnlButtons;

		// Token: 0x04000316 RID: 790
		protected Button btnCreateCatalog;

		// Token: 0x04000317 RID: 791
		protected Button btnBatchCreateCatalog;

		// Token: 0x04000318 RID: 792
		protected Label lblMessage;

		// Token: 0x04000319 RID: 793
		protected HiddenField hidSchool;
	}
}
