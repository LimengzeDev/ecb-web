using System;
using System.Data;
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
	// Token: 0x020000B5 RID: 181
	public class pkc_invigilation_search : AdminCommonJC
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x0006ED74 File Offset: 0x0006CF74
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindData();
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0006ED98 File Offset: 0x0006CF98
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0006EDA4 File Offset: 0x0006CFA4
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", where, null);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("TestId");
			dataTable.Columns.Add("TestTitle");
			dataTable.Columns.Add("SubjectName");
			dataTable.Columns.Add("StartTime");
			dataTable.Columns.Add("EndTime");
			dataTable.Columns.Add("RoomNum");
			dataTable.Columns.Add("Position");
			dataTable.Columns.Add("RoomLocation");
			dataTable.Columns.Add("InvigilatorNum");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_TeacherSubjects", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, " CreateTime desc ", null).Tables[0].Rows)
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
							dataRow2["TestTitle"] = this.modeltests.TestTitle;
							dataRow2["InvigilatorNum"] = this.modeltests.InvigilatorNum;
							this.modelsubjects = this.bllsubjects.GetModel(new Guid(dataRow["SubjectId"].ToString()));
							bool flag2 = this.modelsubjects != null;
							if (flag2)
							{
								dataRow2["StartTime"] = this.modelsubjects.StartTime;
								dataRow2["EndTime"] = this.modelsubjects.EndTime;
								dataRow2["SubjectName"] = this.modelsubjects.SubjectName;
							}
							this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
							bool flag3 = this.modelrooms != null;
							if (flag3)
							{
								dataRow2["RoomNum"] = this.modelrooms.RoomNum;
								dataRow2["RoomLocation"] = this.modelrooms.RoomLocation;
							}
							string modelField = GetRecordByPageOrder.GetModelField("PKC_TestTeachers", "Position", string.Concat(new string[]
							{
								"TestId='",
								dataRow["TestId"].ToString(),
								"'and UserId='",
								base.UserId,
								"'"
							}));
							dataRow2["Position"] = GetRecordByPageOrder.GetModelField("Site_Dictionary", "DictText", "DictTypeId=78 and DictValue='" + modelField + "'");
							dataTable.Rows.Add(dataRow2);
						}
					}
				}
				catch (Exception)
				{
				}
			}
			this.gvPKCInvigilation.DataSource = dataTable;
			this.gvPKCInvigilation.DataBind();
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0006F168 File Offset: 0x0006D368
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TeacherId='" + base.UserId + "'");
			return stringBuilder.ToString();
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0006ED98 File Offset: 0x0006CF98
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040009DA RID: 2522
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x040009DB RID: 2523
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x040009DC RID: 2524
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x040009DD RID: 2525
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x040009DE RID: 2526
		private YunEdu.BLL.PKC_Subjects bllsubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x040009DF RID: 2527
		private YunEdu.Model.PKC_Subjects modelsubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x040009E0 RID: 2528
		private YunEdu.BLL.PKC_TestTeachers blltestteachers = new YunEdu.BLL.PKC_TestTeachers();

		// Token: 0x040009E1 RID: 2529
		private YunEdu.Model.PKC_TestTeachers modeltestteachers = new YunEdu.Model.PKC_TestTeachers();

		// Token: 0x040009E2 RID: 2530
		private YunEdu.BLL.UserInfos blluserinfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040009E3 RID: 2531
		private YunEdu.Model.UserInfos modeluserinfos = new YunEdu.Model.UserInfos();

		// Token: 0x040009E4 RID: 2532
		protected HtmlForm form1;

		// Token: 0x040009E5 RID: 2533
		protected Panel pnlAdminTop;

		// Token: 0x040009E6 RID: 2534
		protected DropDownList dorpShowSize;

		// Token: 0x040009E7 RID: 2535
		protected DropDownList dropType;

		// Token: 0x040009E8 RID: 2536
		protected TextBox inputName;

		// Token: 0x040009E9 RID: 2537
		protected Button btnSearch;

		// Token: 0x040009EA RID: 2538
		protected GridView gvPKCInvigilation;

		// Token: 0x040009EB RID: 2539
		protected AspNetPager AspNetPager1;
	}
}
