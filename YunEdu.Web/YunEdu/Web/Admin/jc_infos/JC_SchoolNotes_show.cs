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

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000176 RID: 374
	public class JC_SchoolNotes_show : AdminCommonJC
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x000E7ECD File Offset: 0x000E60CD
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000E7EF4 File Offset: 0x000E60F4
		private void InitData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "IsEnabled DESC , NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000E7F64 File Offset: 0x000E6164
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder("IsEnabled=1 ");
			if (base.modelAreaUser.IsSchool > 0)
			{
				if (base.RoleLevel.Contains(8.ToString()))
				{
					this.modelStu = this.bllStu.GetModel(base.StudentId);
					if (this.modelStu == null)
					{
						stringBuilder.Append(" and 1=2");
					}
					stringBuilder.AppendFormat(" and ((CHARINDEX('2',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0') and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('2',SendArea)>0 ))", this.modelStu.GradeID, this.modelStu.ColumnId, this.modelStu.ColumnPath);
				}
				else if (base.RoleLevel.Contains(7.ToString()))
				{
					this.modelStu = this.bllStu.GetModel(new Guid(base.UserId));
					if (this.modelStu == null)
					{
						stringBuilder.Append(" and 1=2");
					}
					stringBuilder.AppendFormat(" and ((CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0')  and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('3',SendArea)>0 ))", this.modelStu.GradeID, this.modelStu.ColumnId, this.modelStu.ColumnPath);
				}
				else if (base.RoleList.Contains("shouwen"))
				{
					stringBuilder.AppendFormat(" and (SchoolColumnID='{0}' and SendType='1' and (CHARINDEX('1',SendArea)>0 and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and ((SendType ='3' and  CHARINDEX('1',SendArea)>0 ) or (SendType ='2' and (CHARINDEX('{2}',Ids)>0 or Ids='0')))))", this.Area_Basic1.CurrentColumnId, this.Area_Basic1.CurrentColumnPath, base.UserId);
				}
				else
				{
					stringBuilder.AppendFormat(" and ((SchoolColumnID='{0}' and SendType='1' and CHARINDEX('1',SendArea)>0 and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('1',SendArea)>0 ))", this.Area_Basic1.CurrentColumnId, this.Area_Basic1.CurrentColumnPath, base.UserId);
				}
			}
			else
			{
				stringBuilder.AppendFormat(" and ((SchoolColumnID='{0}' and SendType='1' and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('4',SendArea)>0 ))", this.Area_Basic1.CurrentColumnId, this.Area_Basic1.CurrentColumnPath + "|", base.UserId);
			}
			if (!string.IsNullOrEmpty(this.txtDes.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (NoteTitle like '%{0}%' or NoteContent like '%{0}%')", this.txtDes.Text.Trim());
			}
			if (!string.IsNullOrEmpty(this.ddlNotesType.SelectedValue))
			{
				stringBuilder.Append(" and NoteType=" + this.ddlNotesType.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtStartTime.Text))
			{
				stringBuilder.AppendFormat(" and NoteDate>='{0}'", this.txtStartTime.Text);
			}
			if (!string.IsNullOrEmpty(this.txtEndTime.Text))
			{
				stringBuilder.AppendFormat(" and NoteDate<='{0}'", this.txtEndTime.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000E81F3 File Offset: 0x000E63F3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000E81FB File Offset: 0x000E63FB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x000E8204 File Offset: 0x000E6404
		protected void gvInfo_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				HyperLink hyperLink = (HyperLink)e.Item.FindControl("hlkShow");
				hyperLink.Attributes.Add("onclick", "javascript:Show(this,'" + DataBinder.Eval(e.Item.DataItem, "ID") + "')");
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000E8278 File Offset: 0x000E6478
		public string GetArea(object SchoolColumnID)
		{
			string result = "";
			if (SchoolColumnID != null)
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
					if (model.IsSchool > 0)
					{
						result = "【学校";
					}
					else
					{
						result = "【乡镇";
					}
					break;
				default:
					result = "【学校";
					break;
				}
			}
			return result;
		}

		// Token: 0x040015D3 RID: 5587
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040015D4 RID: 5588
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040015D5 RID: 5589
		private YunEdu.BLL.JC_StudentInfos bllStu = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040015D6 RID: 5590
		private YunEdu.Model.JC_StudentInfos modelStu = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040015D7 RID: 5591
		public YunEdu.BLL.JC_Message bll_message = new YunEdu.BLL.JC_Message();

		// Token: 0x040015D8 RID: 5592
		protected HtmlForm form1;

		// Token: 0x040015D9 RID: 5593
		protected Panel PnlAdminTop;

		// Token: 0x040015DA RID: 5594
		protected Area_Basic Area_Basic1;

		// Token: 0x040015DB RID: 5595
		protected DropDownList ddlNotesType;

		// Token: 0x040015DC RID: 5596
		protected TextBox txtStartTime;

		// Token: 0x040015DD RID: 5597
		protected TextBox txtEndTime;

		// Token: 0x040015DE RID: 5598
		protected TextBox txtDes;

		// Token: 0x040015DF RID: 5599
		protected Button btnSearch;

		// Token: 0x040015E0 RID: 5600
		protected Repeater gvInfo;

		// Token: 0x040015E1 RID: 5601
		protected Panel pnlPage;

		// Token: 0x040015E2 RID: 5602
		protected AspNetPager AspNetPager1;
	}
}
