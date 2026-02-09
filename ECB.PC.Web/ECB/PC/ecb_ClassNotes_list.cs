using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200000F RID: 15
	public class ecb_ClassNotes_list : AdminCommonJC
	{
		// Token: 0x06000043 RID: 67 RVA: 0x0000737C File Offset: 0x0000557C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				base.CheckIsHistory(this.Area_Class.IsHistory);
				this.InitData();
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000073FC File Offset: 0x000055FC
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes", this._strWhere.ToString(), null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere.ToString(), "NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00007484 File Offset: 0x00005684
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(strUserId);
			if (flag)
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000074C1 File Offset: 0x000056C1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000074C1 File Offset: 0x000056C1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000074CC File Offset: 0x000056CC
		private void GetWhere()
		{
			this._strWhere.Append(" NoteType=3 and SchoolColumnID='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = base.modelAreaUser.IsSchool > 0;
			if (flag)
			{
				bool flag2 = base.RoleLevel.Contains(7.ToString());
				if (flag2)
				{
					this.modelStu = this.bllStu.GetModel(new Guid(base.UserId));
					bool flag3 = this.modelStu == null;
					if (flag3)
					{
						this._strWhere.Append(" and 1=2");
					}
					this._strWhere.AppendFormat("  and (CHARINDEX('{0}',Ids)>0 and (SendArea='3' OR SendArea like '%|3%') AND IsEnabled=1)", this.modelStu.ClassID);
					this.btnDel.Visible = false;
				}
				bool flag4 = base.RoleLevel.Contains(8.ToString()) && base.RoleLevel.Contains(6.ToString());
				if (flag4)
				{
					this.modelStu = this.bllStu.GetModel(base.StudentId);
					this.modelTer = this.bllTer.GetModelByUserId(new Guid(base.UserId));
					bool flag5 = this.modelStu != null && this.modelTer != null;
					if (flag5)
					{
						string text = "";
						DataTable dataTable = new YunEdu.BLL.JC_Subjects().GetList(string.Concat(new string[]
						{
							" TermID='",
							new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.modelTer.ColumnId).ID.ToString(),
							"' AND ColumnId='",
							this.modelTer.ColumnId.ToString(),
							"' AND TeacherNo='",
							this.modelTer.UserNo,
							"'"
						})).Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							text = text + dataRow["ClassID"].ToString() + ",";
						}
						string text2 = "";
						DataTable dataTable2 = this.bllSchoolNotes.GetStudentInfosByFamily(" c.UserId='" + base.UserId + "'").Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							text2 = text2 + dataRow2["ClassID"].ToString() + ",";
						}
						this._strWhere.AppendFormat("  and (UserID='{0}' OR ((CHARINDEX('{0}',Ids)>0 OR CHARINDEX('{1}',Ids)>0) and (SendArea='1' OR SendArea like '1|%') AND IsEnabled=1)) OR (CHARINDEX('{2}',Ids)>0 and (SendArea='2' OR SendArea like '%|2|%') AND IsEnabled=1) ", base.UserId, text, text2);
					}
				}
				else
				{
					bool flag6 = base.RoleLevel.Contains(8.ToString());
					if (flag6)
					{
						string text3 = "";
						DataTable dataTable3 = this.bllSchoolNotes.GetStudentInfosByFamily(" c.UserId='" + base.UserId + "'").Tables[0];
						bool flag7 = dataTable3.Rows.Count > 0;
						if (flag7)
						{
							foreach (object obj3 in dataTable3.Rows)
							{
								DataRow dataRow3 = (DataRow)obj3;
								text3 = text3 + dataRow3["ClassID"].ToString() + ",";
							}
							this._strWhere.AppendFormat(" and  (CHARINDEX('{0}',Ids)>0 and (SendArea='2' OR SendArea like '%|2|%') AND IsEnabled=1)", text3);
						}
						else
						{
							this._strWhere.Append(" and 1=2");
						}
					}
					else
					{
						bool flag8 = base.RoleLevel.Contains(6.ToString());
						if (flag8)
						{
							this.modelTer = this.bllTer.GetModelByUserId(new Guid(base.UserId));
							bool flag9 = this.modelTer != null;
							if (flag9)
							{
								string text4 = "";
								DataTable dataTable4 = new YunEdu.BLL.JC_Subjects().GetList(string.Concat(new string[]
								{
									" TermID='",
									new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.modelTer.ColumnId).ID.ToString(),
									"' AND ColumnId='",
									this.modelTer.ColumnId.ToString(),
									"' AND TeacherNo='",
									this.modelTer.UserNo,
									"'"
								})).Tables[0];
								bool flag10 = dataTable4.Rows.Count > 0;
								if (flag10)
								{
									foreach (object obj4 in dataTable4.Rows)
									{
										DataRow dataRow4 = (DataRow)obj4;
										text4 = text4 + dataRow4["ClassID"].ToString() + ",";
									}
								}
								this._strWhere.AppendFormat(" and (UserID='{0}' OR ((CHARINDEX('{0}',Ids)>0 OR CHARINDEX('{1}',Ids)>0) and (SendArea='1' OR SendArea like '1|%') AND IsEnabled=1)) ", this.modelTer.UserID, text4);
							}
							else
							{
								this._strWhere.Append(" and 1=2");
							}
						}
					}
				}
			}
			bool flag11 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag11)
			{
				this._strWhere.Append(string.Format(" AND CHARINDEX('{0}',Ids)>0", this.Area_Class.ClassId));
			}
			bool flag12 = !string.IsNullOrEmpty(this.txtDes.Text.Trim());
			if (flag12)
			{
				this._strWhere.AppendFormat(" and (CHARINDEX('{0}',NoteTitle)>0  or (CHARINDEX('{0}',NoteContent)>0)", this.txtDes.Text);
			}
			bool flag13 = !string.IsNullOrEmpty(this.txtStartTime.Text);
			if (flag13)
			{
				this._strWhere.AppendFormat(" and NoteDate>='{0}'", this.txtStartTime.Text);
			}
			bool flag14 = !string.IsNullOrEmpty(this.txtEndTime.Text);
			if (flag14)
			{
				this._strWhere.AppendFormat(" and NoteDate<='{0}'", this.txtEndTime.Text);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00007B88 File Offset: 0x00005D88
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						bool flag2 = this.bllSchoolNotes.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
						if (flag2)
						{
							bool flag3 = this.bllSchoolNotes.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
							if (flag3)
							{
							}
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00007CB0 File Offset: 0x00005EB0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkShow");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("lnkEdit");
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				bool flag2 = dataRowView["UserID"].ToString() != base.UserId || dataRowView["IsEnabled"].ToString().ToLower() == "true";
				if (flag2)
				{
					hyperLink2.Visible = false;
				}
			}
		}

		// Token: 0x040000BC RID: 188
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000BD RID: 189
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000BE RID: 190
		private YunEdu.BLL.JC_StudentInfos bllStu = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000BF RID: 191
		private YunEdu.Model.JC_StudentInfos modelStu = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000C0 RID: 192
		private ECB.PC.BLL.JC_SchoolNotes bllSchoolNotes = new ECB.PC.BLL.JC_SchoolNotes();

		// Token: 0x040000C1 RID: 193
		private YunEdu.Model.UserInfos modelTer = new YunEdu.Model.UserInfos();

		// Token: 0x040000C2 RID: 194
		private YunEdu.BLL.UserInfos bllTer = new YunEdu.BLL.UserInfos();

		// Token: 0x040000C3 RID: 195
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040000C4 RID: 196
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040000C5 RID: 197
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x040000C6 RID: 198
		private StringBuilder _strWhere = new StringBuilder();

		// Token: 0x040000C7 RID: 199
		protected HtmlForm form1;

		// Token: 0x040000C8 RID: 200
		protected Panel pnlSearch;

		// Token: 0x040000C9 RID: 201
		protected Area_Class Area_Class;

		// Token: 0x040000CA RID: 202
		protected TextBox txtStartTime;

		// Token: 0x040000CB RID: 203
		protected TextBox txtEndTime;

		// Token: 0x040000CC RID: 204
		protected TextBox txtDes;

		// Token: 0x040000CD RID: 205
		protected Button btnSearch;

		// Token: 0x040000CE RID: 206
		protected Button btnDel;

		// Token: 0x040000CF RID: 207
		protected Label btnAdd;

		// Token: 0x040000D0 RID: 208
		protected GridView gvInfo;

		// Token: 0x040000D1 RID: 209
		protected HiddenField hidSchoolId;

		// Token: 0x040000D2 RID: 210
		protected Panel pnlPage;

		// Token: 0x040000D3 RID: 211
		protected AspNetPager AspNetPager1;
	}
}
