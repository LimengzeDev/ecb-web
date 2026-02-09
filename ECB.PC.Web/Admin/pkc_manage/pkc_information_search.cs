using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000B4 RID: 180
	public class pkc_information_search : AdminCommonJC
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x0006E7C4 File Offset: 0x0006C9C4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindData();
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0006E7E8 File Offset: 0x0006C9E8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0006E7F4 File Offset: 0x0006C9F4
		private void BindData()
		{
			string where = this.GetWhere();
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("TestId");
			dataTable.Columns.Add("TestTitle");
			dataTable.Columns.Add("PropertyName");
			dataTable.Columns.Add("TestStartDate");
			dataTable.Columns.Add("TestEndDate");
			dataTable.Columns.Add("TicketNumber");
			dataTable.Columns.Add("RoomNum");
			dataTable.Columns.Add("SeatNumber");
			dataTable.Columns.Add("RoomLocation");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_TestUsers", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "TestId,RoomId,TicketNumber,SeatNumber", where, " CreateTime desc ", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modeltests = this.blltests.GetModel(new Guid(dataRow["TestId"].ToString()));
					bool flag = this.modeltests != null;
					if (flag)
					{
						bool isEnabled = this.modeltests.IsEnabled;
						if (isEnabled)
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2["TestId"] = dataRow["TestId"].ToString();
							dataRow2["SeatNumber"] = dataRow["SeatNumber"].ToString();
							dataRow2["TestTitle"] = this.modeltests.TestTitle;
							dataRow2["TestStartDate"] = this.modeltests.TestStartDate;
							dataRow2["TestEndDate"] = this.modeltests.TestEndDate;
							bool flag2 = !string.IsNullOrEmpty(this.modeltests.PropertyCode.ToString());
							if (flag2)
							{
								dataRow2["PropertyName"] = GetRecordByPageOrder.GetModelField("Site_Dictionary", "DictText", "DictTypeId=48 and DictValue=" + this.modeltests.PropertyCode.ToString());
							}
							else
							{
								dataRow2["PropertyName"] = "";
							}
							dataRow2["TicketNumber"] = dataRow["TicketNumber"].ToString();
							this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
							bool flag3 = this.modelrooms != null;
							if (flag3)
							{
								dataRow2["RoomNum"] = this.modelrooms.RoomNum;
								dataRow2["RoomLocation"] = this.modelrooms.RoomLocation;
							}
							else
							{
								dataRow2["RoomNum"] = "";
								dataRow2["RoomLocation"] = "";
							}
							dataTable.Rows.Add(dataRow2);
						}
					}
				}
				catch (Exception)
				{
				}
			}
			this.AspNetPager1.RecordCount = dataTable.Rows.Count;
			this.gvPKCInformation.DataSource = dataTable;
			this.gvPKCInformation.DataBind();
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0006EB9C File Offset: 0x0006CD9C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = base.RoleLevel.Contains(8.ToString());
			if (flag)
			{
				foreach (object obj in this.bllstudentinfos.GetListByParentsUserID(base.UserId).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("UserId='" + dataRow["ID"].ToString() + "'");
				}
			}
			bool flag2 = base.RoleLevel.Contains(7.ToString());
			if (flag2)
			{
				stringBuilder.Append("UserId='" + base.UserId + "'");
			}
			bool flag3 = this.dropType.SelectedValue == "1" && !string.IsNullOrEmpty(this.inputName.Text.Trim());
			if (flag3)
			{
				stringBuilder.Append(" and TestId in(SELECT TestId FROM PKC_Tests WHERE TestTitle LIKE '%" + DataSecurity.FilteSQLStrAll(this.inputName.Text.Trim()) + "%')");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0006E7E8 File Offset: 0x0006C9E8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040009CA RID: 2506
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x040009CB RID: 2507
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x040009CC RID: 2508
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x040009CD RID: 2509
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x040009CE RID: 2510
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x040009CF RID: 2511
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x040009D0 RID: 2512
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040009D1 RID: 2513
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040009D2 RID: 2514
		protected HtmlForm form1;

		// Token: 0x040009D3 RID: 2515
		protected Panel pnlAdminTop;

		// Token: 0x040009D4 RID: 2516
		protected DropDownList dorpShowSize;

		// Token: 0x040009D5 RID: 2517
		protected DropDownList dropType;

		// Token: 0x040009D6 RID: 2518
		protected TextBox inputName;

		// Token: 0x040009D7 RID: 2519
		protected Button btnSearch;

		// Token: 0x040009D8 RID: 2520
		protected GridView gvPKCInformation;

		// Token: 0x040009D9 RID: 2521
		protected AspNetPager AspNetPager1;
	}
}
