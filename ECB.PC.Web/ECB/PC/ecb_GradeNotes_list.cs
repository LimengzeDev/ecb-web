using System;
using System.Collections.Generic;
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
	// Token: 0x02000026 RID: 38
	public class ecb_GradeNotes_list : AdminCommonJC
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00011A0C File Offset: 0x0000FC0C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				this.InitData();
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00011A78 File Offset: 0x0000FC78
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes a", this._strWhere.ToString(), null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes a", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere.ToString(), "NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00011B00 File Offset: 0x0000FD00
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

		// Token: 0x060000D1 RID: 209 RVA: 0x00011B3D File Offset: 0x0000FD3D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00011B3D File Offset: 0x0000FD3D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00011B48 File Offset: 0x0000FD48
		private void GetWhere()
		{
			this._strWhere.Append(" NoteType=4 AND IsEnabled=1 and SchoolColumnID='" + base.modelAreaUser.ColumnID.ToString() + "'");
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
					else
					{
						this._strWhere.AppendFormat("  and CHARINDEX('{0}',Ids)>0 and charindex('3',a.SendArea)>0", this.modelStu.ClassID);
					}
					this.btnDel.Visible = false;
				}
				bool flag4 = base.RoleLevel.Contains(4.ToString());
				if (!flag4)
				{
					bool flag5 = base.RoleLevel.Contains(8.ToString()) && base.RoleLevel.Contains(6.ToString());
					if (flag5)
					{
						this.modelStu = this.bllStu.GetModel(base.StudentId);
						this.modelTer = this.bllTer.GetModelByUserId(new Guid(base.UserId));
						bool flag6 = this.modelStu != null && this.modelTer != null;
						if (flag6)
						{
							HashSet<string> hashSet = new HashSet<string>();
							HashSet<string> hashSet2 = new HashSet<string>();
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
								hashSet.Add(dataRow["ClassID"].ToString());
							}
							DataTable dataTable2 = this.bllSchoolNotes.GetStudentInfosByFamily(" c.UserId='" + base.UserId + "'").Tables[0];
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								hashSet2.Add(dataRow2["ClassID"].ToString());
							}
							string arg = string.Join(",", hashSet);
							string arg2 = string.Join(",", hashSet2);
							this._strWhere.AppendFormat(" and (UserID='{0}' ", base.UserId);
							this._strWhere.Append("OR (exists(");
							this._strWhere.AppendFormat("select ID from JC_ClassInfos where (charindex(cast(ID as nvarchar(256)), ('{0}')) > 0 and charindex(cast(ID as nvarchar(256)), a.Ids) > 0 and charindex('1', a.SendArea) > 0)", arg);
							this._strWhere.AppendFormat(" or (charindex(cast(ID as nvarchar(256)), ('{0}')) > 0 and charindex(cast(ID as nvarchar(256)), a.Ids) > 0 and charindex('2', a.SendArea) > 0)", arg2);
							this._strWhere.Append(" )))");
						}
					}
					else
					{
						bool flag7 = base.RoleLevel.Contains(8.ToString());
						if (flag7)
						{
							string text = "";
							DataTable dataTable3 = this.bllSchoolNotes.GetStudentInfosByFamily(" c.UserId='" + base.UserId + "'").Tables[0];
							bool flag8 = dataTable3.Rows.Count > 0;
							if (flag8)
							{
								foreach (object obj3 in dataTable3.Rows)
								{
									DataRow dataRow3 = (DataRow)obj3;
									text = text + dataRow3["ClassID"].ToString() + ",";
								}
								this._strWhere.AppendFormat(" and exists(select ID from JC_ClassInfos where (charindex( cast(ID as nvarchar(256)),('{0}') )>0 and charindex( cast(ID as nvarchar(256)),a.Ids )>0 and charindex('2',a.SendArea)>0 ))", text);
							}
							else
							{
								this._strWhere.Append(" and 1=2");
							}
						}
						else
						{
							bool flag9 = base.RoleLevel.Contains(6.ToString());
							if (flag9)
							{
								this.modelTer = this.bllTer.GetModelByUserId(new Guid(base.UserId));
								bool flag10 = this.modelTer != null;
								if (flag10)
								{
									string text2 = "";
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
									bool flag11 = dataTable4.Rows.Count > 0;
									if (flag11)
									{
										foreach (object obj4 in dataTable4.Rows)
										{
											DataRow dataRow4 = (DataRow)obj4;
											text2 = text2 + dataRow4["ClassID"].ToString() + ",";
										}
									}
									this._strWhere.AppendFormat(" and (UserID='{0}' OR exists(select ID from JC_ClassInfos where (charindex( cast(ID as nvarchar(256)),('{1}') )>0 and charindex( cast(ID as nvarchar(256)),a.Ids )>0 and charindex('1',a.SendArea)>0 )))", this.modelTer.UserID, text2);
								}
								else
								{
									this._strWhere.Append(" and 1=2");
								}
							}
						}
					}
				}
			}
			bool flag12 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag12)
			{
				this._strWhere.Append(string.Format(" AND CHARINDEX('{0}',Ids)>0", this.Area_Class.ClassId));
			}
			bool flag13 = !string.IsNullOrEmpty(this.txtDes.Text.Trim());
			if (flag13)
			{
				this._strWhere.AppendFormat(" and (CHARINDEX('{0}',NoteTitle)>0  or (CHARINDEX('{0}',NoteContent)>0)", this.txtDes.Text);
			}
			bool flag14 = !string.IsNullOrEmpty(this.txtStartTime.Text);
			if (flag14)
			{
				this._strWhere.AppendFormat(" and NoteDate>='{0}'", this.txtStartTime.Text);
			}
			bool flag15 = !string.IsNullOrEmpty(this.txtEndTime.Text);
			if (flag15)
			{
				this._strWhere.AppendFormat(" and NoteDate<='{0}'", this.txtEndTime.Text);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0001227C File Offset: 0x0001047C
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
						bool flag2 = base.RoleLevel.Contains(4.ToString());
						int recordCount;
						if (flag2)
						{
							recordCount = this.bllSchoolNotes.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'");
						}
						else
						{
							recordCount = this.bllSchoolNotes.GetRecordCount(string.Concat(new string[]
							{
								"ID='",
								this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString(),
								"' and UserID='",
								base.UserId,
								"'"
							}));
						}
						bool flag3 = recordCount != 0;
						if (flag3)
						{
							bool flag4 = this.bllSchoolNotes.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
							if (flag4)
							{
							}
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00012428 File Offset: 0x00010628
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkEdit");
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				bool flag2 = dataRowView["UserID"].ToString() != base.UserId;
				if (flag2)
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x0400020B RID: 523
		private YunEdu.BLL.JC_StudentInfos bllStu = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400020C RID: 524
		private YunEdu.Model.JC_StudentInfos modelStu = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400020D RID: 525
		private ECB.PC.BLL.JC_SchoolNotes bllSchoolNotes = new ECB.PC.BLL.JC_SchoolNotes();

		// Token: 0x0400020E RID: 526
		private YunEdu.Model.UserInfos modelTer = new YunEdu.Model.UserInfos();

		// Token: 0x0400020F RID: 527
		private YunEdu.BLL.UserInfos bllTer = new YunEdu.BLL.UserInfos();

		// Token: 0x04000210 RID: 528
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000211 RID: 529
		private StringBuilder _strWhere = new StringBuilder();

		// Token: 0x04000212 RID: 530
		protected HtmlForm form1;

		// Token: 0x04000213 RID: 531
		protected Panel pnlSearch;

		// Token: 0x04000214 RID: 532
		protected Area_Class Area_Class;

		// Token: 0x04000215 RID: 533
		protected TextBox txtStartTime;

		// Token: 0x04000216 RID: 534
		protected TextBox txtEndTime;

		// Token: 0x04000217 RID: 535
		protected TextBox txtDes;

		// Token: 0x04000218 RID: 536
		protected Button btnSearch;

		// Token: 0x04000219 RID: 537
		protected Button btnDel;

		// Token: 0x0400021A RID: 538
		protected Label btnAdd;

		// Token: 0x0400021B RID: 539
		protected GridView gvInfo;

		// Token: 0x0400021C RID: 540
		protected HiddenField hidSchoolId;

		// Token: 0x0400021D RID: 541
		protected Panel pnlPage;

		// Token: 0x0400021E RID: 542
		protected AspNetPager AspNetPager1;
	}
}
