using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.teacher_infos
{
	// Token: 0x020000DE RID: 222
	public class YWDA_TeacherInfo_list : AdminCommonJC
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x000860C4 File Offset: 0x000842C4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DropDownListBind();
				this.InitView();
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000860DC File Offset: 0x000842DC
		private void InitView()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = this.bllInfo.GetRecordCount("DISTINCT [GROUP],UserId,Cname,TermId,RecordDate ", where);
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			DataSet listByPage = this.bllInfo.GetListByPage("YWDA_Info", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "DISTINCT [GROUP],UserId,Cname,TermId,RecordDate ", where, "RecordDate desc");
			this.gvInfo.DataSource = listByPage;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00086170 File Offset: 0x00084370
		private string GetWhere()
		{
			string text = string.Concat(new string[]
			{
				"(ColumnPath='",
				base.modelAreaUser.ColumnPath,
				"' or ColumnPath like '",
				base.modelAreaUser.ColumnPath,
				"|%')"
			});
			string selectedValue;
			if (this.txtKeys.Text.Trim() != "" && (selectedValue = this.ddlKeys.SelectedValue) != null)
			{
				if (!(selectedValue == "1"))
				{
					if (!(selectedValue == "2"))
					{
						if (selectedValue == "3")
						{
							text = text + " and UserId IN (select UserId FROM UserInfos where  UserNo = '" + this.txtKeys.Text.Trim() + "' )";
						}
					}
					else
					{
						text = text + " and UserId IN (select UserId FROM UserInfos where  NewCardId = '" + this.txtKeys.Text.Trim() + "')";
					}
				}
				else
				{
					text = text + " AND CName like '%" + this.txtKeys.Text.Trim() + "%'";
				}
			}
			if (this.ddlProject.SelectedValue != "")
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					" and ProjectId in(select ID from YWDA_Project where Id=",
					this.ddlProject.SelectedValue,
					" or ParentId =",
					this.ddlProject.SelectedValue,
					")"
				});
			}
			if (this.ddlTerm.SelectedValue != "")
			{
				text = text + " and TermId='" + this.ddlTerm.SelectedValue + "'";
			}
			if (this.ddlMonth.SelectedValue != "")
			{
				text = text + " and RecordDate='" + this.ddlMonth.SelectedValue + "'";
			}
			return text;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00086350 File Offset: 0x00084550
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblUserNo");
				Label label2 = (Label)e.Row.FindControl("lblIdCardNo");
				Label label3 = (Label)e.Row.FindControl("lblTermName");
				Label label4 = (Label)e.Row.FindControl("lblContent");
				Label label5 = (Label)e.Row.FindControl("lblProject");
				label5.Text = this.ddlProject.SelectedItem.Text;
				Guid userID;
				if (Guid.TryParse(dataRowView["UserId"].ToString(), out userID))
				{
					this.modelUserInfos = this.bllUserInfos.GetModelByUserId(userID);
					if (this.modelUserInfos != null)
					{
						label.Text = this.modelUserInfos.UserNo;
						label2.Text = this.modelUserInfos.NewCardId;
					}
				}
				ListItem listItem = this.ddlTerm.Items.FindByValue(dataRowView["TermId"].ToString());
				if (listItem != null)
				{
					label3.Text = listItem.Text;
				}
				Guid group;
				if (Guid.TryParse(dataRowView["Group"].ToString(), out group))
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					DataTable dataTable = this.bllInfo.GetListByGroup(group).Tables[0];
					DateTime d;
					if (dataTable.Rows.Count > 0 && DateTime.TryParse(dataTable.Rows[0]["RecordDate"].ToString(), out d) && d != Convert.ToDateTime("1900-01-01"))
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							d.Year,
							"年",
							d.Month,
							"月："
						}));
						stringBuilder2.Append(string.Concat(new object[]
						{
							d.Year,
							"年",
							d.Month,
							"月：<br/>"
						}));
					}
					if (dataTable.Rows.Count > 1)
					{
						int num = 0;
						using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								DataRow dataRow = (DataRow)obj;
								if (num > 0)
								{
									stringBuilder.Append(" &nbsp;");
									stringBuilder2.Append(" &nbsp;");
								}
								stringBuilder.Append(dataRow["ProjectName"].ToString() + "：" + dataRow["ProjectValue"]);
								stringBuilder2.Append(string.Concat(new object[]
								{
									"<span class='span'>",
									dataRow["ProjectName"].ToString(),
									"：",
									dataRow["ProjectValue"],
									"</span>"
								}));
								num++;
							}
							goto IL_3AB;
						}
					}
					if (dataTable.Rows.Count == 1)
					{
						stringBuilder.Append(dataTable.Rows[0]["ProjectValue"]);
						stringBuilder2.Append(dataTable.Rows[0]["ProjectValue"]);
					}
					IL_3AB:
					if (stringBuilder.ToString().Length > 40)
					{
						label4.Text = stringBuilder.ToString().Substring(0, 40) + "...";
						label4.Attributes.Add("tips", stringBuilder2.ToString());
						return;
					}
					label4.Text = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00086770 File Offset: 0x00084970
		private void DropDownListBind()
		{
			this.ddlProject.DataSource = this.bllProject.GetList("ParentId=0 AND IsAuto=0 ").Tables[0];
			this.ddlProject.DataTextField = "Name";
			this.ddlProject.DataValueField = "ID";
			this.ddlProject.DataBind();
			this.ddlTerm.DataSource = GetRecordByPageOrder.GetModel("JC_TermInfos", "ID,SchoolYear+' '+TermName Name", "SchoolColumnId=" + base.modelAreaUser.ColumnID + " ORDER BY CASE WHEN IsCurrentTerm=1 THEN'9'ELSE SchoolYear END DESC,EndDate DESC", null).Tables[0];
			this.ddlTerm.DataTextField = "Name";
			this.ddlTerm.DataValueField = "ID";
			this.ddlTerm.DataBind();
			DataTable dataTable = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.ddlTerm.SelectedValue = dataTable.Rows[0]["ID"].ToString();
				DateTime t = (DateTime)dataTable.Rows[0]["BeginDate"];
				DateTime t2 = (DateTime)dataTable.Rows[0]["EndDate"];
				while (t < t2)
				{
					this.ddlMonth.Items.Add(new ListItem(t.Month + "月", t.ToString("yyyy-MM-dd")));
					t = t.AddMonths(1);
				}
				this.ddlMonth.Items.Insert(0, new ListItem("所有月份", ""));
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00086944 File Offset: 0x00084B44
		protected void ddlTerm_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ddlMonth.Items.Clear();
			this.ddlMonth.Items.Add(new ListItem("所有月份", ""));
			if (!string.IsNullOrEmpty(this.ddlTerm.SelectedValue))
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(this.ddlTerm.SelectedValue));
				if (model != null)
				{
					while (model.BeginDate < model.EndDate)
					{
						this.ddlMonth.Items.Add(new ListItem(model.BeginDate.Month + "月", model.BeginDate.ToString("yyyy-MM-dd")));
						model.BeginDate = model.BeginDate.AddMonths(1);
					}
				}
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00086A22 File Offset: 0x00084C22
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitView();
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00086A2A File Offset: 0x00084C2A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitView();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00086A34 File Offset: 0x00084C34
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < this.gvInfo.Rows.Count; i++)
			{
				Guid id = new Guid(this.gvInfo.DataKeys[i][0].ToString());
				CheckBox checkBox = (CheckBox)this.gvInfo.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked && this.bllInfo.Delete(id))
				{
					num++;
				}
			}
			if (num > 0)
			{
				MessageBox.ResponseScript(this, "layer.alert('删除成功！')");
				this.InitView();
				return;
			}
			MessageBox.ResponseScript(this, "layer.alert('无数据需要删除！')");
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00086AE0 File Offset: 0x00084CE0
		protected void btnDelAll_Click(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < this.gvInfo.Rows.Count; i++)
			{
				Guid guid = new Guid(this.gvInfo.DataKeys[i][0].ToString());
				CheckBox checkBox = (CheckBox)this.gvInfo.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked && this.bllInfo.DeleteList("select ID from YWDA_Info where Userid='" + guid + "'"))
				{
					num++;
				}
			}
			if (num > 0)
			{
				MessageBox.ResponseScript(this, "alert('删除成功！')");
				this.InitView();
				return;
			}
			MessageBox.ResponseScript(this, "layer.alert('无数据需要删除！')");
		}

		// Token: 0x04000C34 RID: 3124
		private YunEdu.BLL.YWDA_Project bllProject = new YunEdu.BLL.YWDA_Project();

		// Token: 0x04000C35 RID: 3125
		private YunEdu.Model.YWDA_Info modelYWDA_Info = new YunEdu.Model.YWDA_Info();

		// Token: 0x04000C36 RID: 3126
		private YunEdu.BLL.YWDA_Info bllInfo = new YunEdu.BLL.YWDA_Info();

		// Token: 0x04000C37 RID: 3127
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000C38 RID: 3128
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000C39 RID: 3129
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000C3A RID: 3130
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000C3B RID: 3131
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000C3C RID: 3132
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000C3D RID: 3133
		protected HtmlForm form1;

		// Token: 0x04000C3E RID: 3134
		protected Panel pnlAdminTop;

		// Token: 0x04000C3F RID: 3135
		protected DropDownList ddlPageSize;

		// Token: 0x04000C40 RID: 3136
		protected DropDownList ddlProject;

		// Token: 0x04000C41 RID: 3137
		protected DropDownList ddlTerm;

		// Token: 0x04000C42 RID: 3138
		protected DropDownList ddlMonth;

		// Token: 0x04000C43 RID: 3139
		protected DropDownList ddlKeys;

		// Token: 0x04000C44 RID: 3140
		protected TextBox txtKeys;

		// Token: 0x04000C45 RID: 3141
		protected Button btnSearch;

		// Token: 0x04000C46 RID: 3142
		protected GridView gvInfo;

		// Token: 0x04000C47 RID: 3143
		protected AspNetPager AspNetPager1;

		// Token: 0x04000C48 RID: 3144
		protected Panel pnlBottom;

		// Token: 0x04000C49 RID: 3145
		protected CheckBox chkAll1;

		// Token: 0x04000C4A RID: 3146
		protected Button btnDel;

		// Token: 0x04000C4B RID: 3147
		protected Button btnImport;

		// Token: 0x04000C4C RID: 3148
		protected Label lblMsg;
	}
}
