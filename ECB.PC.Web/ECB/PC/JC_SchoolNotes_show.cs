using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200008D RID: 141
	public class JC_SchoolNotes_show : AdminCommonJC
	{
		// Token: 0x06000393 RID: 915 RVA: 0x00045CA0 File Offset: 0x00043EA0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.InitData();
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00045CDC File Offset: 0x00043EDC
		private void InitData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "IsEnabled DESC , NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00045D50 File Offset: 0x00043F50
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder("IsEnabled=1 ");
			bool flag = base.modelAreaUser.IsSchool > 0;
			if (flag)
			{
				bool flag2 = base.RoleLevel.Contains(8.ToString());
				if (flag2)
				{
					this.modelStu = this.bllStu.GetModel(base.StudentId);
					bool flag3 = this.modelStu == null;
					if (flag3)
					{
						stringBuilder.Append(" and 1=2");
					}
					stringBuilder.AppendFormat(" and ((CHARINDEX('2',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0') and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('2',SendArea)>0 ))", this.modelStu.GradeID, this.modelStu.ColumnId, this.modelStu.ColumnPath);
				}
				else
				{
					bool flag4 = base.RoleLevel.Contains(7.ToString());
					if (flag4)
					{
						this.modelStu = this.bllStu.GetModel(new Guid(base.UserId));
						bool flag5 = this.modelStu == null;
						if (flag5)
						{
							stringBuilder.Append(" and 1=2");
						}
						stringBuilder.AppendFormat(" and ((CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0')  and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('3',SendArea)>0 ))", this.modelStu.GradeID, this.modelStu.ColumnId, this.modelStu.ColumnPath);
					}
					else
					{
						bool flag6 = base.RoleList.Contains("shouwen");
						if (flag6)
						{
							stringBuilder.AppendFormat(" and (SchoolColumnID='{0}' and SendType='1' and (CHARINDEX('1',SendArea)>0 and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and ((SendType ='3' and  CHARINDEX('1',SendArea)>0 ) or (SendType ='2' and (CHARINDEX('{2}',Ids)>0 or Ids='0')))))", this.Area_Basic1.CurrentColumnId, this.Area_Basic1.CurrentColumnPath, base.UserId);
						}
						else
						{
							stringBuilder.AppendFormat(" and ((SchoolColumnID='{0}' and SendType='1' and CHARINDEX('1',SendArea)>0 and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('1',SendArea)>0 ))", this.Area_Basic1.CurrentColumnId, this.Area_Basic1.CurrentColumnPath, base.UserId);
						}
					}
				}
			}
			else
			{
				stringBuilder.AppendFormat(" and ((SchoolColumnID='{0}' and SendType='1' and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('4',SendArea)>0 ))", this.Area_Basic1.CurrentColumnId, this.Area_Basic1.CurrentColumnPath + "|", base.UserId);
			}
			bool flag7 = !string.IsNullOrEmpty(this.txtDes.Text.Trim());
			if (flag7)
			{
				stringBuilder.AppendFormat(" and (NoteTitle like '%{0}%' or NoteContent like '%{0}%')", this.txtDes.Text.Trim());
			}
			bool flag8 = !string.IsNullOrEmpty(this.ddlNotesType.SelectedValue);
			if (flag8)
			{
				stringBuilder.Append(" and NoteType=" + this.ddlNotesType.SelectedValue);
			}
			bool flag9 = !string.IsNullOrEmpty(this.txtStartTime.Text);
			if (flag9)
			{
				stringBuilder.AppendFormat(" and NoteDate>='{0}'", this.txtStartTime.Text);
			}
			bool flag10 = !string.IsNullOrEmpty(this.txtEndTime.Text);
			if (flag10)
			{
				stringBuilder.AppendFormat(" and NoteDate<='{0}'", this.txtEndTime.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00046036 File Offset: 0x00044236
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00046036 File Offset: 0x00044236
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00046040 File Offset: 0x00044240
		protected void gvInfo_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			bool flag = e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem;
			if (flag)
			{
				HyperLink hyperLink = (HyperLink)e.Item.FindControl("hlkShow");
				AttributeCollection attributes = hyperLink.Attributes;
				string key = "onclick";
				string str = "javascript:Show(this,'";
				object obj = DataBinder.Eval(e.Item.DataItem, "ID");
				attributes.Add(key, str + ((obj != null) ? obj.ToString() : null) + "')");
				bool flag2 = this.AspNetPager1.CurrentPageIndex == 1 && !this.bll_message.IsRead(new Guid(base.UserId), DataBinder.Eval(e.Item.DataItem, "ID").ToString());
				if (flag2)
				{
					Literal literal = (Literal)e.Item.FindControl("lblPic");
					literal.Text = "<div class='new'><img src='/admin/images/new.gif'></div>";
				}
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0004613C File Offset: 0x0004433C
		public string GetArea(object SchoolColumnID)
		{
			string result = "";
			bool flag = SchoolColumnID != null;
			if (flag)
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel((int)SchoolColumnID);
				switch (model.ColumnPath.Split(new char[]
				{
					'|'
				}).Length)
				{
				case 1:
					result = "【省级";
					break;
				case 2:
					result = "【市级";
					break;
				case 3:
					result = "【县区";
					break;
				case 4:
				{
					bool flag2 = model.IsSchool > 0;
					if (flag2)
					{
						result = "【学校";
					}
					else
					{
						result = "【乡镇";
					}
					break;
				}
				default:
					result = "【学校";
					break;
				}
			}
			return result;
		}

		// Token: 0x04000801 RID: 2049
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000802 RID: 2050
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000803 RID: 2051
		private YunEdu.BLL.JC_StudentInfos bllStu = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000804 RID: 2052
		private YunEdu.Model.JC_StudentInfos modelStu = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000805 RID: 2053
		public YunEdu.BLL.JC_Message bll_message = new YunEdu.BLL.JC_Message();

		// Token: 0x04000806 RID: 2054
		protected HtmlForm form1;

		// Token: 0x04000807 RID: 2055
		protected Panel PnlAdminTop;

		// Token: 0x04000808 RID: 2056
		protected Area_Basic Area_Basic1;

		// Token: 0x04000809 RID: 2057
		protected DropDownList ddlNotesType;

		// Token: 0x0400080A RID: 2058
		protected TextBox txtStartTime;

		// Token: 0x0400080B RID: 2059
		protected TextBox txtEndTime;

		// Token: 0x0400080C RID: 2060
		protected TextBox txtDes;

		// Token: 0x0400080D RID: 2061
		protected Button btnSearch;

		// Token: 0x0400080E RID: 2062
		protected Repeater gvInfo;

		// Token: 0x0400080F RID: 2063
		protected Panel pnlPage;

		// Token: 0x04000810 RID: 2064
		protected AspNetPager AspNetPager1;
	}
}
