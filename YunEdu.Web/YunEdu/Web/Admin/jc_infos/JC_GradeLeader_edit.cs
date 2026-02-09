using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000152 RID: 338
	public class JC_GradeLeader_edit : AdminCommonJC
	{
		// Token: 0x0600096E RID: 2414 RVA: 0x000CA808 File Offset: 0x000C8A08
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]) && !string.IsNullOrEmpty(base.Request.QueryString["MenuId"]))
			{
				this._MenuId = base.Request.QueryString["MenuId"];
				this._id = new Guid(base.Request.QueryString["id"].ToString());
				if (!base.IsPostBack)
				{
					this.ShowData();
				}
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000CA89C File Offset: 0x000C8A9C
		private void ShowData()
		{
			this.modGradeInfos = this.bllGradeInfos.GetModel(this._id);
			if (this.modGradeInfos.SchoolColumnId == null || string.IsNullOrEmpty(this.modGradeInfos.GradeCode))
			{
				MessageBox.Show(this, "数据初始化错误");
				this.btnSelect.Enabled = false;
				return;
			}
			this._SchoolId = this.modGradeInfos.SchoolColumnId.Value;
			this.hidSchoolId.Value = this._SchoolId.ToString();
			this.hidGradeCode.Value = this.modGradeInfos.GradeCode;
			this.lblSchool.Text = this.bllAreas.GetList(string.Format("ColumnID={0}", this._SchoolId)).Tables[0].Rows[0]["AreaName"].ToString();
			this.lblGrade.Text = this.bllDictionary.GetList(string.Format("DictTypeId=40 and DictValue={0}", this.modGradeInfos.GradeCode)).Tables[0].Rows[0]["DictText"].ToString();
			this.ddlDuty.DataValueField = "DictValue";
			this.ddlDuty.DataTextField = "DictText";
			try
			{
				this.ddlDuty.DataSource = this.bllDictionary.GetList("DictTypeId=51").Tables[0];
				this.ddlDuty.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString());
			}
			this.ddlStatus.DataValueField = "DictValue";
			this.ddlStatus.DataTextField = "DictText";
			try
			{
				this.ddlStatus.DataSource = this.bllDictionary.GetList("DictTypeId=52").Tables[0];
				this.ddlStatus.DataBind();
			}
			catch (Exception ex2)
			{
				MessageBox.Show(this, ex2.ToString());
			}
			DataTable dataTable = GetRecordByPageOrder.GetModel("JC_GradeLeader a left join Site_Dictionary b on a.DutyTypeCode=b.DictValue and b.DictTypeId=51 left join\r\nSite_Dictionary c on a.StatusCode=c.DictValue and c.DictTypeId=52 left join UserInfos d on a.GradeLeaderId =d.UserID", "a.DutyTypeCode,b.DictText as Duty,c.DictText as Status,d.TName as UserName ,d.UserNo as TeacherNo", string.Format("GradeID='{0}'", this._id), null).Tables[0];
			if (dataTable.Rows.Count != 0)
			{
				DataView defaultView = dataTable.DefaultView;
				defaultView.Sort = "DutyTypeCode";
				dataTable = defaultView.ToTable();
			}
			this.ViewState["dtSource"] = dataTable;
			this.gvInfo.DataSource = dataTable;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000CAB48 File Offset: 0x000C8D48
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			DataTable dataTable = (DataTable)this.ViewState["dtSource"];
			try
			{
				List<YunEdu.Model.JC_GradeLeader> modelList = this.bllGradeLeader.GetModelList(string.Format("GradeID='{0}'", this._id));
				if (modelList != null && modelList.Count != 0)
				{
					string text = "";
					foreach (YunEdu.Model.JC_GradeLeader jc_GradeLeader in modelList)
					{
						text = string.Concat(new object[]
						{
							text,
							"'",
							jc_GradeLeader.ID,
							"',"
						});
					}
					text = text.Substring(0, text.Length - 1);
					this.bllGradeLeader.DeleteList(text);
				}
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.modGradeLeader.GradeID = this._id;
					this.modGradeLeader.GradeLeaderId = new Guid(this.bllUserInfos.GetList(string.Format("UserNo='{0}'", dataRow["TeacherNo"].ToString())).Tables[0].Rows[0]["UserID"].ToString());
					this.modGradeLeader.DutyTypeCode = this.bllDictionary.GetList(string.Format("DictTypeId=51 and DictText='{0}'", dataRow["Duty"])).Tables[0].Rows[0]["DictValue"].ToString();
					this.modGradeLeader.StatusCode = this.bllDictionary.GetList(string.Format("DictTypeId=52 and DictText='{0}'", dataRow["Status"].ToString())).Tables[0].Rows[0]["DictValue"].ToString();
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this._id);
					if (model != null)
					{
						this.modGradeLeader.SchoolColumnID = model.SchoolColumnId;
						this.modGradeLeader.SchoolColumnPath = model.SchoolColumnPath;
					}
					this.modGradeLeader.SchoolYear = base.ModelTermInfos(model.SchoolColumnId.ToString()).SchoolYear;
					this.bllGradeLeader.Add(this.modGradeLeader);
				}
				MessageBox.Show(this, "提交成功!");
			}
			catch (Exception)
			{
				MessageBox.Show(this, "提交失败!");
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x000CAE58 File Offset: 0x000C9058
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidTeacherNo.Value) || string.IsNullOrEmpty(base.Request.Form["txtTName"]))
			{
				MessageBox.Show(this, "请添加教师信息!");
			}
			DataTable dataTable = (DataTable)this.ViewState["dtSource"];
			string[] array = base.Request.Form["txtTName"].Split(new string[]
			{
				","
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = this.hidTeacherNo.Value.Split(new string[]
			{
				","
			}, StringSplitOptions.RemoveEmptyEntries);
			if (this.ddlDuty.SelectedItem.Text == "年级组长")
			{
				if (this.ExistGradeLeader())
				{
					MessageBox.Show(this, "已经存在年级组长!");
					return;
				}
				if (array.Length > 1)
				{
					MessageBox.Show(this, "不能添加多个年级组长!!");
					return;
				}
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (dataTable.Select(string.Format("TeacherNo='{0}' and Duty='{1}'", array2[i], this.ddlDuty.SelectedItem.Text)).Length == 0)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Duty"] = this.ddlDuty.SelectedItem.Text;
					dataRow["UserName"] = array[i];
					dataRow["Status"] = this.ddlStatus.SelectedItem.Text;
					dataRow["TeacherNo"] = array2[i];
					dataTable.Rows.Add(dataRow);
				}
			}
			this.ViewState["dtSource"] = dataTable;
			this.gvInfo.DataSource = dataTable;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000CB018 File Offset: 0x000C9218
		private bool ExistGradeLeader()
		{
			DataTable dataTable = (DataTable)this.ViewState["dtSource"];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["Duty"].ToString() == "年级组长")
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000CB0A8 File Offset: 0x000C92A8
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			DataTable dataTable = (DataTable)this.ViewState["dtSource"];
			int index = Convert.ToInt32(e.CommandArgument);
			if (e.CommandName == "btnDelete")
			{
				if (dataTable == null || dataTable.Rows.Count == 0)
				{
					return;
				}
				dataTable.Rows.RemoveAt(index);
				this.ViewState["dtSource"] = dataTable;
				this.gvInfo.DataSource = dataTable;
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000CB130 File Offset: 0x000C9330
		protected void gvInfo_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbtnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000CB18F File Offset: 0x000C938F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04001203 RID: 4611
		private YunEdu.BLL.JC_SchoolInfos bllSchoolInfos = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04001204 RID: 4612
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001205 RID: 4613
		private YunEdu.Model.JC_GradeInfos modGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001206 RID: 4614
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001207 RID: 4615
		private YunEdu.BLL.JC_GradeLeader bllGradeLeader = new YunEdu.BLL.JC_GradeLeader();

		// Token: 0x04001208 RID: 4616
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001209 RID: 4617
		private YunEdu.Model.JC_GradeLeader modGradeLeader = new YunEdu.Model.JC_GradeLeader();

		// Token: 0x0400120A RID: 4618
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400120B RID: 4619
		private int _SchoolId;

		// Token: 0x0400120C RID: 4620
		private Guid _id;

		// Token: 0x0400120D RID: 4621
		public string _MenuId;

		// Token: 0x0400120E RID: 4622
		protected HtmlForm form1;

		// Token: 0x0400120F RID: 4623
		protected Label lblSchool;

		// Token: 0x04001210 RID: 4624
		protected HiddenField hidSchoolId;

		// Token: 0x04001211 RID: 4625
		protected Label lblGrade;

		// Token: 0x04001212 RID: 4626
		protected HiddenField hidGradeCode;

		// Token: 0x04001213 RID: 4627
		protected DropDownList ddlDuty;

		// Token: 0x04001214 RID: 4628
		protected DropDownList ddlStatus;

		// Token: 0x04001215 RID: 4629
		protected TextBox txtTName;

		// Token: 0x04001216 RID: 4630
		protected Button btnSelect;

		// Token: 0x04001217 RID: 4631
		protected HiddenField hidTeacherNo;

		// Token: 0x04001218 RID: 4632
		protected Button btnAdd;

		// Token: 0x04001219 RID: 4633
		protected GridView gvInfo;

		// Token: 0x0400121A RID: 4634
		protected Button btnSubmit;
	}
}
