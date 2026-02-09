using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000153 RID: 339
	public class JC_GradeSubjectConfig_edit : AdminCommonJC
	{
		// Token: 0x06000977 RID: 2423 RVA: 0x000CB203 File Offset: 0x000C9403
		protected void Page_Load(object sender, EventArgs e)
		{
			this._nSchoolId = base.modelAreaUser.ColumnID;
			this._strGradeCode = this.ddlGrade.SelectedValue;
			if (!base.IsPostBack)
			{
				this.InitGrade();
				this.InitData();
			}
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000CB23B File Offset: 0x000C943B
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x000CB244 File Offset: 0x000C9444
		private void InitGrade()
		{
			DataTable dt = GetRecordByPageOrder.GetModel("JC_GradeInfos a left join Site_Dictionary b on b.DictTypeId=40 and a.GradeCode=b.DictValue", "b.DictValue,b.DictText,a.OrderId", string.Format("SchoolColumnID={0} AND SchoolYear IN (SELECT JC_TermInfos.SchoolYear\r\n                                                                          FROM JC_TermInfos WHERE JC_TermInfos.SchoolColumnId={0} AND JC_TermInfos.IsCurrentTerm=1)  order by a.OrderId", base.modelAreaUser.ColumnID), null).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "DictText", "DictValue", "请选择年级", "");
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x000CB2AC File Offset: 0x000C94AC
		private void InitData()
		{
			try
			{
				this.gvInfo.DataSource = this.bllDictionary.GetList("DictTypeId=28 ORDER BY DictTextOrder ");
				this.gvInfo.DataBind();
				foreach (object obj in this.gvInfo.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					DropDownList dropDownList = (DropDownList)gridViewRow.FindControl("dllProperty");
					dropDownList.DataTextField = "DictText";
					dropDownList.DataValueField = "DictValue";
					dropDownList.DataSource = this.bllDictionary.GetList("DictTypeId=48");
					dropDownList.DataBind();
					if (dropDownList.Items.FindByText("同科") != null)
					{
						dropDownList.Items.FindByText("同科").Selected = true;
					}
				}
			}
			catch (Exception)
			{
				throw new Exception("参数初始化失败!");
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x000CB3B0 File Offset: 0x000C95B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ddlGrade.SelectedValue == "")
				{
					this.CleanCheckBox();
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable = this.bllGradeSubjectConfig.GetList(string.Format("ColumnId={0} and GradeCode='{1}'", this._nSchoolId, this._strGradeCode)).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("'");
							stringBuilder.Append(dataRow["ID"]);
							stringBuilder.Append("',");
						}
						string idlist = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
						this.bllGradeSubjectConfig.DeleteList(idlist);
					}
					YunEdu.Model.JC_GradeSubjectConfig jc_GradeSubjectConfig = new YunEdu.Model.JC_GradeSubjectConfig();
					string columnPath = this.bllArea.GetList("ColumnID=" + this._nSchoolId).Tables[0].Rows[0]["ColumnPath"].ToString();
					foreach (object obj2 in this.gvInfo.Rows)
					{
						GridViewRow gridViewRow = (GridViewRow)obj2;
						CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
						if (checkBox.Checked)
						{
							DropDownList dropDownList = (DropDownList)gridViewRow.FindControl("dllProperty");
							jc_GradeSubjectConfig.ID = Guid.NewGuid();
							jc_GradeSubjectConfig.PropertyCode = dropDownList.SelectedItem.Value;
							jc_GradeSubjectConfig.ColumnId = new int?(this._nSchoolId);
							jc_GradeSubjectConfig.ColumnPath = columnPath;
							jc_GradeSubjectConfig.GradeCode = this._strGradeCode;
							jc_GradeSubjectConfig.SubjectCode = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
							this.bllGradeSubjectConfig.Add(jc_GradeSubjectConfig);
						}
					}
					MessageBox.Show(this, "保存成功!");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "保存失败! " + ex.ToString());
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x000CB670 File Offset: 0x000C9870
		protected void dropGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.CleanCheckBox();
			if (base.modelAreaUser.ColumnDepth < 4 || string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				return;
			}
			DataTable dataTable = this.bllGradeSubjectConfig.GetList(string.Format("ColumnId={0} and GradeCode='{1}'", this._nSchoolId, this._strGradeCode)).Tables[0];
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				DropDownList dropDownList = (DropDownList)gridViewRow.FindControl("dllProperty");
				dropDownList.DataTextField = "DictText";
				dropDownList.DataValueField = "DictValue";
				dropDownList.DataSource = this.bllDictionary.GetList("DictTypeId=48");
				dropDownList.DataBind();
				if (dropDownList.Items.FindByText("同科") != null)
				{
					dropDownList.Items.FindByText("同科").Selected = true;
				}
				if (dataTable.Rows.Count > 0)
				{
					DataRow[] array = dataTable.Select("SubjectCode='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'");
					if (array.Length > 0)
					{
						CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
						checkBox.Checked = true;
						dropDownList.SelectedValue = array[0]["PropertyCode"].ToString();
					}
				}
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000CB824 File Offset: 0x000C9A24
		private void CleanCheckBox()
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				checkBox.Checked = false;
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000CB894 File Offset: 0x000C9A94
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				e.Row.Attributes.Add("onmouseover", "c=this.style.backgroundColor;this.style.backgroundColor='#EFF7FF'");
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=c");
				e.Row.Attributes["style"] = "Cursor:default";
			}
		}

		// Token: 0x0400121B RID: 4635
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400121C RID: 4636
		private YunEdu.BLL.JC_GradeSubjectConfig bllGradeSubjectConfig = new YunEdu.BLL.JC_GradeSubjectConfig();

		// Token: 0x0400121D RID: 4637
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400121E RID: 4638
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400121F RID: 4639
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001220 RID: 4640
		private DataSet ds = new DataSet();

		// Token: 0x04001221 RID: 4641
		private int _nSchoolId = 1;

		// Token: 0x04001222 RID: 4642
		private string _strGradeCode = "";

		// Token: 0x04001223 RID: 4643
		protected HtmlForm form1;

		// Token: 0x04001224 RID: 4644
		protected Panel pnlAdminTop;

		// Token: 0x04001225 RID: 4645
		protected DropDownList ddlGrade;

		// Token: 0x04001226 RID: 4646
		protected Button btnSubmit;

		// Token: 0x04001227 RID: 4647
		protected GridView gvInfo;
	}
}
