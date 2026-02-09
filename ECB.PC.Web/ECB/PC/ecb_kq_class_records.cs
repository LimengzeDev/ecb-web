using System;
using System.Data;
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
	// Token: 0x02000030 RID: 48
	public class ecb_kq_class_records : AdminCommonJC
	{
		// Token: 0x06000108 RID: 264 RVA: 0x00016130 File Offset: 0x00014330
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				CodeTable.BindDropDownList(this.ddlStauts, typeof(CommonEnum.KQStatus));
				this.ddlStauts.Items.Remove(this.ddlStauts.Items.FindByValue(3.ToString()));
				this.ddlStauts.Items.Insert(0, new ListItem("==所有状态==", ""));
				this.txtBegin.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.txtEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.BindData();
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00016037 File Offset: 0x00014237
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0001620C File Offset: 0x0001440C
		private void BindData()
		{
			string selectedValue = this.ddlType.SelectedValue;
			string a = selectedValue;
			if (!(a == "1"))
			{
				if (a == "2")
				{
					this.BindTeacherRecords();
					this.pnlStudent.Visible = false;
					this.pnlTeacher.Visible = true;
				}
			}
			else
			{
				this.BindStudentRecords();
				this.pnlStudent.Visible = true;
				this.pnlTeacher.Visible = false;
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0001628C File Offset: 0x0001448C
		private void BindStudentRecords()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlCount.SelectedValue);
			string text = this.GetWhere();
			bool flag = !string.IsNullOrEmpty(this.ddlStauts.SelectedValue);
			if (flag)
			{
				bool flag2 = this.ddlStauts.SelectedValue == 4.ToString();
				if (flag2)
				{
					text += " and ISNULL(IsPass,0)<>0";
				}
				else
				{
					text = text + " and a.Status='" + this.ddlStauts.SelectedValue + "'";
				}
			}
			string showField = "a.Id,b.CName,c.ClassName,d.DictText SubjectName,a.SignTime,case when ISNULL(m.IsPass,0)<>0  then 4 else ISNULL(a.Status,3) end Status,a.Photo,a.ClassNum";
			string text2 = "ecb_kq_class_student a LEFT JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.Site_Dictionary d ON a.SubjectCode=d.DictValue AND d.DictTypeId=28 left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1) and e.Weekday=1 and e.Number=a.ClassNum left join JC_Leaves m on a.ColumnId=m.SchoolColumnID and m.UserID=a.UserId and m.BeginTime<=cast(convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(100), e.StartTime,114) as datetime) and m.EndTime>=cast( convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(100), e.EndTime, 114) as datetime) and m.IsPass=1";
			string orderField = "a.SignTime desc,a.ClassNum,b.CName";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text2, text, null);
			DataSet list = GetRecordByPageOrder.GetList(text2, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, text, orderField, null);
			this.gvStudentRecords.DataSource = list;
			this.gvStudentRecords.DataBind();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000163A8 File Offset: 0x000145A8
		private void BindTeacherRecords()
		{
			this.AspNetPager2.PageSize = Convert.ToInt32(this.ddlCount.SelectedValue);
			string str = this.GetWhere();
			bool flag = !string.IsNullOrEmpty(this.ddlStauts.SelectedValue);
			if (flag)
			{
				str = str + " and a.Status='" + this.ddlStauts.SelectedValue + "'";
			}
			string showField = "a.Id,b.CName,c.ClassName,d.DictText SubjectName,a.SignTime,a.Status,a.IsSubstitute,a.Photo,a.ClassNum";
			string text = "ecb_kq_class_teacher a LEFT JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.Site_Dictionary d ON a.SubjectCode=d.DictValue AND d.DictTypeId=28 left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1) and e.Weekday=1 and e.Number=a.ClassNum";
			string orderField = "a.SignTime desc,a.ClassNum,b.CName";
			this.AspNetPager2.RecordCount = GetRecordByPageOrder.GetCount(text, str + " AND a.ClassNum!=0", null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager2.PageSize, this.AspNetPager2.CurrentPageIndex, showField, str + " AND a.ClassNum!=0", orderField, null);
			this.gvTeacherRecords.DataSource = list;
			this.gvTeacherRecords.DataBind();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000164A4 File Offset: 0x000146A4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" Status<>3 ");
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.Area_Class1.CurrentColumnId.Value);
			bool flag = curTerm != null;
			if (flag)
			{
				stringBuilder.AppendFormat(" and  a.SignTime>='{0}'  ", new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.Area_Class1.CurrentColumnId.Value).BeginDate);
				bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
				if (flag2)
				{
					stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
					if (flag3)
					{
						stringBuilder.AppendFormat(" and c.GradeId='{0}'", this.Area_Class1.GradeId);
					}
					else
					{
						bool flag4 = !string.IsNullOrEmpty(this.Area_Class1.CurrentColumnPath);
						if (flag4)
						{
							stringBuilder.AppendFormat(" and a.ColumnId={0}", this.Area_Class1.CurrentColumnId);
						}
						else
						{
							stringBuilder.AppendFormat(" and a.ColumnId={0}", base.modelAreaUser.ColumnID);
						}
					}
				}
				bool flag5 = this.ddlClassNum.SelectedValue != "-1";
				if (flag5)
				{
					stringBuilder.AppendFormat(" and a.ClassNum={0}", this.ddlClassNum.SelectedValue);
				}
				bool flag6 = !string.IsNullOrEmpty(this.txtUserCName.Text.Trim());
				if (flag6)
				{
					stringBuilder.AppendFormat(" and b.CName like '%{0}%'", DataSecurity.FilteSQLStr(this.txtUserCName.Text.Trim()));
				}
				bool flag7 = !string.IsNullOrEmpty(this.txtSubjectName.Text.Trim());
				if (flag7)
				{
					stringBuilder.AppendFormat(" and d.DictText like '%{0}%'", DataSecurity.FilteSQLStr(this.txtSubjectName.Text.Trim()));
				}
				bool flag8 = !string.IsNullOrEmpty(this.txtBegin.Text.Trim());
				if (flag8)
				{
					DateTime minValue = DateTime.MinValue;
					bool flag9 = DateTime.TryParse(this.txtBegin.Text.Trim(), out minValue);
					if (flag9)
					{
						stringBuilder.AppendFormat(" and a.SignTime>=cast('{0}' as DateTime)", minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
					}
				}
				bool flag10 = !string.IsNullOrEmpty(this.txtEnd.Text.Trim());
				if (flag10)
				{
					DateTime minValue2 = DateTime.MinValue;
					bool flag11 = DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2);
					if (flag11)
					{
						stringBuilder.AppendFormat(" and a.SignTime<=cast('{0}' as DateTime)", minValue2.ToString("yyyy-MM-dd 23:59:59"));
					}
				}
				stringBuilder.AppendFormat(" AND a.SignTime<'" + DateTime.Now.ToString() + "'", new object[0]);
			}
			else
			{
				stringBuilder.AppendFormat(" and 1=2", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000167AD File Offset: 0x000149AD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000167AD File Offset: 0x000149AD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000167AD File Offset: 0x000149AD
		protected void AspNetPager2_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000167B8 File Offset: 0x000149B8
		protected void gvStudentRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblStatus");
				string value = dataRowView["Status"].ToString();
				label.Text = EnumDescription.GetDescription((CommonEnum.KQStatus)Enum.Parse(typeof(CommonEnum.KQStatus), value));
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnShow");
				bool flag2 = !string.IsNullOrEmpty(dataRowView["Photo"].ToString());
				if (flag2)
				{
					hyperLink.Visible = true;
				}
				else
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00016888 File Offset: 0x00014A88
		protected void gvTeacherRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblStatus");
				string value = dataRowView["Status"].ToString();
				label.Text = EnumDescription.GetDescription((CommonEnum.KQStatus)Enum.Parse(typeof(CommonEnum.KQStatus), value));
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnShow");
				bool flag2 = !string.IsNullOrEmpty(dataRowView["Photo"].ToString());
				if (flag2)
				{
					hyperLink.Visible = true;
				}
				else
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000167AD File Offset: 0x000149AD
		protected void ddlCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000296 RID: 662
		protected HtmlForm form1;

		// Token: 0x04000297 RID: 663
		protected Panel pnlAdmin;

		// Token: 0x04000298 RID: 664
		protected Area_Class Area_Class1;

		// Token: 0x04000299 RID: 665
		protected DropDownList ddlCount;

		// Token: 0x0400029A RID: 666
		protected DropDownList ddlType;

		// Token: 0x0400029B RID: 667
		protected DropDownList ddlClassNum;

		// Token: 0x0400029C RID: 668
		protected DropDownList ddlStauts;

		// Token: 0x0400029D RID: 669
		protected TextBox txtBegin;

		// Token: 0x0400029E RID: 670
		protected TextBox txtEnd;

		// Token: 0x0400029F RID: 671
		protected TextBox txtUserCName;

		// Token: 0x040002A0 RID: 672
		protected TextBox txtSubjectName;

		// Token: 0x040002A1 RID: 673
		protected Button btnSearch;

		// Token: 0x040002A2 RID: 674
		protected Button btnConfig;

		// Token: 0x040002A3 RID: 675
		protected Button btnUpdate;

		// Token: 0x040002A4 RID: 676
		protected Panel pnlStudent;

		// Token: 0x040002A5 RID: 677
		protected GridView gvStudentRecords;

		// Token: 0x040002A6 RID: 678
		protected Panel pnlPage;

		// Token: 0x040002A7 RID: 679
		protected AspNetPager AspNetPager1;

		// Token: 0x040002A8 RID: 680
		protected Panel pnlTeacher;

		// Token: 0x040002A9 RID: 681
		protected GridView gvTeacherRecords;

		// Token: 0x040002AA RID: 682
		protected Panel Panel2;

		// Token: 0x040002AB RID: 683
		protected AspNetPager AspNetPager2;
	}
}
