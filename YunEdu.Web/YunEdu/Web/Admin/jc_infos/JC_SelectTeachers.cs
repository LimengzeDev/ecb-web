using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200017B RID: 379
	public class JC_SelectTeachers : Page
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x000E8BA8 File Offset: 0x000E6DA8
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				this._SchoolId = Convert.ToInt32(base.Request.QueryString["id"]);
				this._strGradeCode = base.Request.QueryString["code"].ToString();
				this._strDutyCode = base.Request.QueryString["duty"].ToString();
				if (!base.IsPostBack)
				{
					this.InitData();
				}
			}
			catch (Exception)
			{
				MessageBox.Show(this, "数据初始化失败!");
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000E8C44 File Offset: 0x000E6E44
		private void InitData()
		{
			this.lblSchool.Text = this.bllAreas.GetList(string.Format("ColumnID={0}", this._SchoolId)).Tables[0].Rows[0]["AreaName"].ToString();
			this.lblGrade.Text = this.bllDictionary.GetList(string.Format("DictTypeId=40 and DictValue={0}", this._strGradeCode)).Tables[0].Rows[0]["DictText"].ToString();
			this.lblDuty.Text = this.bllDictionary.GetList(string.Format("DictTypeId=51 and DictValue={0}", this._strDutyCode)).Tables[0].Rows[0]["DictText"].ToString();
			this.ddlDept.DataTextField = "DeptName";
			this.ddlDept.DataValueField = "ID";
			DataTable dataTable = this.bllDepartment.GetList(0, string.Format("ColumnId={0}", this._SchoolId), "OrderId").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.ddlDept.Items.Insert(0, new ListItem("==无职能部门==", "0"));
				return;
			}
			string str = "---";
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = Convert.ToInt32(dataRow["DeptDepth"]) - 1;
				for (int i = 0; i < num; i++)
				{
					dataRow["DeptName"] = str + dataRow["DeptName"].ToString();
				}
			}
			this.ddlDept.DataSource = dataTable;
			this.ddlDept.DataBind();
			if (this.lblDuty.Text.Trim() == "年级组长")
			{
				this.gvTeachers.Columns[0].Visible = false;
			}
			else
			{
				this.gvTeachers.Columns[1].Visible = false;
			}
			this.InitGv();
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000E8EB8 File Offset: 0x000E70B8
		private void InitGv()
		{
			this.gvTeachers.DataSource = GetRecordByPageOrder.GetModel("JC_Department a left join JC_TeacherDept b on a.ID=b.DeptId and a.ColumnId=" + this._SchoolId + " left join \r\n            UserInfos c on b.TeacherNo =c.UserNo", "a.*,b.TeacherNo,c.TName", string.Format("a.ID={0} and c.TName is not null", this.ddlDept.SelectedValue), null);
			this.gvTeachers.DataBind();
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x000E8F15 File Offset: 0x000E7115
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitGv();
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x000E8F20 File Offset: 0x000E7120
		protected void gvTeachers_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				e.Row.Attributes.Add("onmouseover", "c=this.style.backgroundColor;this.style.backgroundColor='#EFF7FF'");
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=c");
				e.Row.Attributes["style"] = "Cursor:default";
			}
		}

		// Token: 0x04001600 RID: 5632
		private int _SchoolId;

		// Token: 0x04001601 RID: 5633
		private string _strGradeCode;

		// Token: 0x04001602 RID: 5634
		private string _strDutyCode;

		// Token: 0x04001603 RID: 5635
		private YunEdu.BLL.JC_SchoolInfos bllSchoolInfos = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04001604 RID: 5636
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001605 RID: 5637
		private YunEdu.Model.JC_GradeInfos modGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001606 RID: 5638
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001607 RID: 5639
		private YunEdu.BLL.JC_GradeLeader bllGradeLeader = new YunEdu.BLL.JC_GradeLeader();

		// Token: 0x04001608 RID: 5640
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001609 RID: 5641
		private YunEdu.BLL.JC_Department bllDepartment = new YunEdu.BLL.JC_Department();

		// Token: 0x0400160A RID: 5642
		private YunEdu.BLL.JC_TeacherDept blTeacherDepart = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x0400160B RID: 5643
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400160C RID: 5644
		protected HtmlForm form1;

		// Token: 0x0400160D RID: 5645
		protected Label lblSchool;

		// Token: 0x0400160E RID: 5646
		protected Label lblGrade;

		// Token: 0x0400160F RID: 5647
		protected Label lblDuty;

		// Token: 0x04001610 RID: 5648
		protected DropDownList ddlDept;

		// Token: 0x04001611 RID: 5649
		protected Button btnSearch;

		// Token: 0x04001612 RID: 5650
		protected GridView gvTeachers;

		// Token: 0x04001613 RID: 5651
		protected HiddenField hidTeacherNo;

		// Token: 0x04001614 RID: 5652
		protected Button btnSelect;

		// Token: 0x04001615 RID: 5653
		protected Button cboxClose;
	}
}
