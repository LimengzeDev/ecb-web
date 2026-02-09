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
	// Token: 0x02000088 RID: 136
	public class JC_Leaves_list : AdminCommonJC
	{
		// Token: 0x06000371 RID: 881 RVA: 0x00042E9C File Offset: 0x0004109C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._isStudent = base.RoleLevel.Contains(7.ToString());
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.BindData();
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00042F18 File Offset: 0x00041118
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Leaves a", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_Leaves a left join\r\n                JC_StudentInfos b on a.UserID=b.ID left join\r\n                Site_Dictionary c on a.UserTypeCode=c.DictValue and c.DictTypeId=8 left join \r\n                Site_Dictionary d on a.LeaveTypeCode=d.DictValue and d.DictTypeId=64", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.StudentName as Name,c.DictText as UserType,d.DictText as LeaveType", where, "ISNULL(IsPassDate,'2099') desc,begintime desc  ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00042F90 File Offset: 0x00041190
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.UserTypeCode='4'");
			bool flag = base.RoleLevel.Contains(7.ToString());
			if (flag)
			{
				stringBuilder.AppendFormat(" and a.UserID='{0}'", base.UserId);
			}
			bool flag2 = base.RoleLevel.Contains(8.ToString()) && base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString());
			if (flag2)
			{
				stringBuilder.AppendFormat(" and (a.UserID='{2}' OR a.ClassID in (SELECT ClassID FROM  JC_Subjects WHERE TeacherNo='{0}' AND ColumnId={1} AND StatusCode=1 AND TermID='{3}') )", new object[]
				{
					base.UserName,
					base.modelAreaUser.ColumnID,
					base.StudentId,
					this.Area_Class.TermId
				});
			}
			else
			{
				bool flag3 = base.RoleLevel.Contains(8.ToString());
				if (flag3)
				{
					stringBuilder.AppendFormat(" and a.UserID='{0}'", base.StudentId);
				}
				else
				{
					bool flag4 = base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString());
					if (flag4)
					{
						stringBuilder.AppendFormat(" and a.ClassID in (SELECT ClassID FROM  JC_Subjects WHERE TeacherNo='{0}' AND ColumnId={1} AND StatusCode=1 AND TermID='{2}')", base.UserName, base.modelAreaUser.ColumnID, this.Area_Class.TermId);
					}
				}
			}
			bool flag5 = this.txtBeginDate.Text.Trim() != "";
			if (flag5)
			{
				stringBuilder.AppendFormat(" and BeginTime>='{0}'", Convert.ToDateTime(this.txtBeginDate.Text).ToString("yyyy-MM-dd 00:00"));
			}
			bool flag6 = this.txtEndDate.Text.Trim() != "";
			if (flag6)
			{
				stringBuilder.AppendFormat(" and EndTime<='{0}'", Convert.ToDateTime(this.txtEndDate.Text).ToString("yyyy-MM-dd 23:59"));
			}
			bool flag7 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag7)
			{
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", this.Area_Class.ClassId);
			}
			else
			{
				bool flag8 = !string.IsNullOrEmpty(this.Area_Class.GradeId);
				if (flag8)
				{
					stringBuilder.AppendFormat(" and a.GradeID='{0}'", this.Area_Class.GradeId);
				}
				else
				{
					bool flag9 = !string.IsNullOrEmpty(this.Area_Class.CurrentColumnPath);
					if (flag9)
					{
						stringBuilder.AppendFormat(" and a.SchoolColumnID={0}", this.Area_Class.CurrentColumnId.Value.ToString());
					}
					else
					{
						stringBuilder.AppendFormat(" and a.SchoolColumnID={0}", base.modelAreaUser.ColumnID.ToString());
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00043281 File Offset: 0x00041481
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00043281 File Offset: 0x00041481
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0004328C File Offset: 0x0004148C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			bool flag = this.gvInfo.Rows.Count < 1;
			if (flag)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			else
			{
				int num = 0;
				int num2 = 0;
				foreach (object obj in this.gvInfo.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					bool flag2 = checkBox != null;
					if (flag2)
					{
						bool flag3 = checkBox.Checked && this.gvInfo.DataKeys[gridViewRow.RowIndex].Values["IsPass"].ToString() == "True";
						if (flag3)
						{
							num2++;
						}
						else
						{
							bool @checked = checkBox.Checked;
							if (@checked)
							{
								num++;
								bool flag4 = this.bllLeaves.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
								if (flag4)
								{
									bool flag5 = this.bllLeaves.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
									if (flag5)
									{
										this.bllMsg.DeleteMessage(CodeTable.MessageType.qing_jia, this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
									}
								}
							}
						}
					}
				}
				bool flag6 = num == 0 && num2 == 0;
				if (flag6)
				{
					Type type2 = base.GetType();
					base.ClientScript.RegisterStartupScript(type2, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				}
				bool flag7 = num2 != 0;
				if (flag7)
				{
					Type type3 = base.GetType();
					base.ClientScript.RegisterStartupScript(type3, "No choose Error", "<script language=JavaScript>alert('审批通过的信息不能删除!');</script>");
				}
				this.BindData();
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000434E4 File Offset: 0x000416E4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkPass");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("lnkEdit");
				Label label = (Label)e.Row.FindControl("lblResult");
				hyperLink.Visible = false;
				hyperLink2.Visible = false;
				bool flag2 = dataRowView["IsPassDate"].ToString() != "";
				if (flag2)
				{
					bool flag3 = dataRowView["IsPass"].ToString().ToLower().Equals("true");
					if (flag3)
					{
						label.Text = "通过";
					}
					else
					{
						label.Text = "不通过";
					}
				}
				bool flag4 = base.RoleLevel.Contains(7.ToString());
				if (flag4)
				{
					this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, dataRowView["ID"].ToString(), new Guid(base.UserId));
					bool flag5 = dataRowView["IsPassDate"].ToString() == "";
					if (flag5)
					{
						hyperLink2.Visible = true;
					}
				}
				else
				{
					bool flag6 = base.RoleLevel.Contains(6.ToString());
					if (flag6)
					{
						bool flag7 = dataRowView["IsPassDate"].ToString() == "";
						if (flag7)
						{
							YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(dataRowView["ClassID"].ToString()));
							bool flag8 = model != null && model.TeacherNo == base.UserName;
							if (flag8)
							{
								hyperLink.Visible = true;
							}
							else
							{
								hyperLink.Visible = false;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000436E0 File Offset: 0x000418E0
		public string GetCName(object userId)
		{
			bool flag = userId != null && !string.IsNullOrEmpty(userId.ToString());
			string result;
			if (flag)
			{
				result = this.bllUsers.GetCName(new Guid(userId.ToString()));
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x04000785 RID: 1925
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000786 RID: 1926
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x04000787 RID: 1927
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x04000788 RID: 1928
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000789 RID: 1929
		private ECB.PC.BLL.JC_Leaves bllLeaves = new ECB.PC.BLL.JC_Leaves();

		// Token: 0x0400078A RID: 1930
		protected bool _isStudent = false;

		// Token: 0x0400078B RID: 1931
		protected HtmlForm form1;

		// Token: 0x0400078C RID: 1932
		protected Panel pnlButtons;

		// Token: 0x0400078D RID: 1933
		protected Area_Class Area_Class;

		// Token: 0x0400078E RID: 1934
		protected TextBox txtBeginDate;

		// Token: 0x0400078F RID: 1935
		protected TextBox txtEndDate;

		// Token: 0x04000790 RID: 1936
		protected Button btnSearch;

		// Token: 0x04000791 RID: 1937
		protected Button btnDel;

		// Token: 0x04000792 RID: 1938
		protected Button btnAdd;

		// Token: 0x04000793 RID: 1939
		protected GridView gvInfo;

		// Token: 0x04000794 RID: 1940
		protected Panel pnlPage;

		// Token: 0x04000795 RID: 1941
		protected AspNetPager AspNetPager1;
	}
}
