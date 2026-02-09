using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000002 RID: 2
	public class api_kq_inout_list : AdminCommonJC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				this.txtBegin.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.txtEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.BindDDl();
				this.Bind();
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002104 File Offset: 0x00000304
		public void BindDDl()
		{
			DataTable dt = this.bllDevice.GetList("ColumnId=" + this.Area_Class.CurrentColumnId.ToString()).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPlace, dt, "", "Place", "DeviceNo", "全部", "");
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002174 File Offset: 0x00000374
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " dbo.api_kq_inout a  LEFT JOIN dbo.ecb_Device d ON a.DeviceNo=d.DeviceNo  AND a.ColumnId=d.ColumnId";
			string showField = "a.ColumnId,ClassName,a.ID,a.Name,a.IdCardNo,a.ReadDateTime,d.Place,DeviceName";
			string orderField = " ReadDateTime DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021EC File Offset: 0x000003EC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId= '" + this.Area_Class.CurrentColumnId.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag)
			{
				stringBuilder.AppendFormat(" AND ClassID='{0}'", this.Area_Class.ClassId);
			}
			bool flag2 = !string.IsNullOrEmpty(this.ddlAttendanceType.SelectedValue);
			if (flag2)
			{
				stringBuilder.AppendFormat(" AND AttendanceType='{0}'", this.ddlAttendanceType.SelectedValue);
			}
			bool flag3 = !string.IsNullOrEmpty(this.Area_Class.GradeId);
			if (flag3)
			{
				stringBuilder.AppendFormat(" AND GradeId='{0}'", this.Area_Class.GradeId);
			}
			bool flag4 = !string.IsNullOrEmpty(this.ddlPlace.SelectedValue);
			if (flag4)
			{
				stringBuilder.AppendFormat(" and a.DeviceNo='{0}' ", this.ddlPlace.SelectedValue);
			}
			bool flag5 = !string.IsNullOrEmpty(this.ddlAttendanceStatus.SelectedValue);
			if (flag5)
			{
				bool flag6 = this.ddlAttendanceStatus.SelectedValue == "0";
				if (flag6)
				{
					stringBuilder.AppendFormat(" AND AttendanceStatus='{0}'", this.ddlAttendanceStatus.SelectedValue);
				}
				else
				{
					stringBuilder.AppendFormat(" AND AttendanceStatus='1' AND AttendanceType='{0}'", this.ddlAttendanceStatus.SelectedValue);
				}
			}
			bool flag7 = !string.IsNullOrEmpty(this.ddlAttendStage.SelectedValue);
			if (flag7)
			{
				stringBuilder.AppendFormat(" AND AttendStage='{0}'", this.ddlAttendStage.SelectedValue);
			}
			bool flag8 = !string.IsNullOrEmpty(this.txtBegin.Text.Trim());
			if (flag8)
			{
				stringBuilder.AppendFormat(" and ReadDateTime>=cast('{0}' as DateTime)", Convert.ToDateTime(this.txtBegin.Text).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
			}
			bool flag9 = !string.IsNullOrEmpty(this.txtEnd.Text.Trim());
			if (flag9)
			{
				stringBuilder.AppendFormat(" and ReadDateTime<=cast('{0}' as DateTime)", Convert.ToDateTime(this.txtEnd.Text).ToString("yyyy-MM-dd 23:59:59"));
			}
			bool flag10 = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag10)
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',a.Name)>0 OR CHARINDEX('{0}',a.CardNo)>0 OR CHARINDEX('{0}',d.Place)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000247B File Offset: 0x0000067B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002488 File Offset: 0x00000688
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelApiInout = this.bllApiInout.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelApiInout != null;
				if (flag2)
				{
					Label label = (Label)e.Row.FindControl("lblAttendanceType");
					label.Text = CommonEnum.GetAttendanceTypeDescription(this.modelApiInout.AttendanceType);
					Label label2 = (Label)e.Row.FindControl("lblAttendanceStatus");
					bool flag3 = this.modelApiInout.AttendanceStatus == 0;
					if (flag3)
					{
						label2.Text = "正常";
					}
					else
					{
						bool flag4 = this.modelApiInout.AttendanceStatus == 1;
						if (flag4)
						{
							bool flag5 = this.modelApiInout.AttendanceType == "1";
							if (flag5)
							{
								label2.Text = "迟到";
							}
							else
							{
								bool flag6 = this.modelApiInout.AttendanceType == "2";
								if (flag6)
								{
									label2.Text = "早退";
								}
							}
						}
					}
					Label label3 = (Label)e.Row.FindControl("lblPlaceType");
					int? placeType = this.modelApiInout.PlaceType;
					int num = 0;
					bool flag7 = placeType.GetValueOrDefault() == num & placeType != null;
					if (flag7)
					{
						label3.Text = "学校";
					}
					else
					{
						placeType = this.modelApiInout.PlaceType;
						num = 1;
						bool flag8 = placeType.GetValueOrDefault() == num & placeType != null;
						if (flag8)
						{
							label3.Text = "宿舍";
						}
					}
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000247B File Offset: 0x0000067B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000001 RID: 1
		private ECB.PC.Model.api_kq_inout modelApiInout = new ECB.PC.Model.api_kq_inout();

		// Token: 0x04000002 RID: 2
		private ECB.PC.BLL.api_kq_inout bllApiInout = new ECB.PC.BLL.api_kq_inout();

		// Token: 0x04000003 RID: 3
		private ECB.PC.BLL.ecb_Device bllDevice = new ECB.PC.BLL.ecb_Device();

		// Token: 0x04000004 RID: 4
		protected HtmlForm form1;

		// Token: 0x04000005 RID: 5
		protected Panel pnlButtons;

		// Token: 0x04000006 RID: 6
		protected Area_Class Area_Class;

		// Token: 0x04000007 RID: 7
		protected DropDownList ddlAttendanceType;

		// Token: 0x04000008 RID: 8
		protected DropDownList ddlAttendanceStatus;

		// Token: 0x04000009 RID: 9
		protected DropDownList ddlPlace;

		// Token: 0x0400000A RID: 10
		protected DropDownList ddlAttendStage;

		// Token: 0x0400000B RID: 11
		protected TextBox txtBegin;

		// Token: 0x0400000C RID: 12
		protected TextBox txtEnd;

		// Token: 0x0400000D RID: 13
		protected TextBox txtSearch;

		// Token: 0x0400000E RID: 14
		protected Button btnSearch;

		// Token: 0x0400000F RID: 15
		protected GridView gvInfo;

		// Token: 0x04000010 RID: 16
		protected Panel pnlPage;

		// Token: 0x04000011 RID: 17
		protected AspNetPager AspNetPager1;
	}
}
