using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;
using ZBXT.BLL;

namespace ZBXT.Web.zbxt
{
	// Token: 0x0200000B RID: 11
	public class School_Standard_list : AdminCommonJC
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00007968 File Offset: 0x00005B68
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00007990 File Offset: 0x00005B90
		private void InitData()
		{
			try
			{
				this.AspNetPager1.PageSize = 15;
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolInfos_Extend a LEFT JOIN BM_Areas c ON a.ColumnId=c.ColumnID", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_SchoolInfos_Extend a \r\n                LEFT JOIN BM_Areas c ON a.ColumnId=c.ColumnID \r\n                LEFT JOIN (SELECT SUM(e.StageType) [ORDER],e.ColumnId\r\n                FROM JC_SchoolInfos_Extend e GROUP BY e.ColumnId)f ON a.ColumnId=f.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "c.AreaName,CAST(TotalArea/StuNum AS decimal(20,2)) AvgTotalArea\r\n                ,CAST(BuildArea/StuNum AS decimal(20,2)) AvgBuildArea\r\n                ,CAST(SportArea/StuNum AS decimal(20,2)) AvgSportArea\r\n                ,CAST(CAST(DeviceNum AS decimal(20,2))/StuNum AS decimal(20,1)) AvgDeviceNum\r\n                ,CAST(AssistArea/StuNum AS decimal(20,2)) AvgAssistArea\r\n                ,CAST( CAST(BookNum AS decimal(20,2))/StuNum AS decimal(20,1)) AvgBookNum\r\n                ,CAST(CASE PCNum when 0 THEN 0 else CAST( CAST(StuNum AS decimal(20,2))/PCNum AS decimal(20,1)) END AS NVARCHAR(20))+':1' AvgPCNum\r\n                ,CASE ClassNum when 0 THEN 0 else CAST( CAST(StuNum AS decimal(20,2))/ClassNum AS decimal(20,1)) END  AvgClassNum\r\n                ,'1:'+CAST(CASE TaskTeaNum when 0 THEN 0 else CAST( CAST(StuNum AS decimal(20,2))/TaskTeaNum AS decimal(20,1)) end as NVARCHAR(20)) AvgTaskTeaNum\r\n                ,CASE TeaNum when 0 THEN 0 else CAST(CAST(CollegeTeaNum AS decimal(20,2))/TeaNum AS decimal(20,2))*100 end AvgCollegeTeaNum\r\n                ,CASE TeaNum when 0 THEN 0 else CAST(CAST(SeniorTeaNum AS decimal(20,2))/TeaNum AS decimal(20,2))*100 end AvgSeniorTeaNum\r\n                ,CASE EnrolStuNum when 0 THEN 0 else CAST(CAST(GraduationNum AS decimal(20,2))/EnrolStuNum AS decimal(20,2))*100 end AvgGraduationNum\r\n                ,CAST(CAST(HeathyStuNum AS decimal(20,2))/StuNum AS decimal(20,2))*100 AvgHeathyStuNum,a.ColumnId,a.ColumnPath,StageType ", where, "f.[ORDER] ,a.ColumnId", null);
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00007A2C File Offset: 0x00005C2C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Format("(a.ColumnPath like '{0}|%' or a.ColumnPath='{0}') and StuNum>0", this.Area_Basic.CurrentColumnPath));
			return stringBuilder.ToString();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00007A5A File Offset: 0x00005C5A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00007A64 File Offset: 0x00005C64
		protected void gvData_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				Label label = (Label)e.Item.FindControl("lblAreaName");
				if (this.bllSchool.GetRecordCount("ColumnPath='" + dataRowView["ColumnPath"] + "'") > 1)
				{
					if (dataRowView["StageType"].ToString() == "2")
					{
						label.Text += "小学部";
					}
					else if (dataRowView["StageType"].ToString() == "3")
					{
						label.Text += "初中部";
					}
				}
				label.Attributes.Add("onclick", string.Concat(new object[]
				{
					"Detail('",
					dataRowView["ColumnId"],
					"','",
					label.Text,
					"','",
					dataRowView["StageType"].ToString(),
					"')"
				}));
				DataTable dataTable = this.bllRule.GetList(1, string.Format("('{0}' like ColumnPath+'|%' or ColumnPath='{0}') and StageType={1}", dataRowView["ColumnPath"].ToString(), dataRowView["StageType"].ToString()), "ColumnId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					Literal literal = (Literal)e.Item.FindControl("AvgTotalArea");
					literal.Text = dataRow["AvgTotalArea"].ToString();
					Literal literal2 = (Literal)e.Item.FindControl("AvgBuildArea");
					literal2.Text = dataRow["AvgBuildArea"].ToString();
					Literal literal3 = (Literal)e.Item.FindControl("AvgSportArea");
					literal3.Text = dataRow["AvgSportArea"].ToString();
					Literal literal4 = (Literal)e.Item.FindControl("AvgDeviceNum");
					if (dataRow["AvgDeviceNum"].ToString() != "")
					{
						literal4.Text = dataRow["AvgDeviceNum"].ToString();
					}
					Literal literal5 = (Literal)e.Item.FindControl("AvgAssistArea");
					literal5.Text = dataRow["AvgAssistArea"].ToString();
					Literal literal6 = (Literal)e.Item.FindControl("AvgBookNum");
					if (dataRow["AvgBookNum"].ToString() != "")
					{
						literal6.Text = dataRow["AvgBookNum"].ToString();
					}
					Literal literal7 = (Literal)e.Item.FindControl("AvgPCNum");
					if (dataRow["AvgPCNum"].ToString() != "")
					{
						literal7.Text = dataRow["AvgPCNum"].ToString() + ":1";
					}
					Literal literal8 = (Literal)e.Item.FindControl("AvgClassNum");
					if (dataRow["AvgClassNum"].ToString() != "")
					{
						literal8.Text = dataRow["AvgClassNum"].ToString();
					}
					Literal literal9 = (Literal)e.Item.FindControl("AvgTaskTeaNum");
					if (dataRow["AvgTaskTeaNum"].ToString() != "")
					{
						literal9.Text = "1:" + dataRow["AvgTaskTeaNum"].ToString();
					}
					Literal literal10 = (Literal)e.Item.FindControl("AvgCollegeTeaNum");
					literal10.Text = dataRow["AvgCollegeTeaNum"].ToString();
					Literal literal11 = (Literal)e.Item.FindControl("AvgSeniorTeaNum");
					literal11.Text = dataRow["AvgSeniorTeaNum"].ToString();
					Literal literal12 = (Literal)e.Item.FindControl("AvgGraduationNum");
					literal12.Text = dataRow["AvgGraduationNum"].ToString();
					Literal literal13 = (Literal)e.Item.FindControl("AvgHeathyStuNum");
					literal13.Text = dataRow["AvgHeathyStuNum"].ToString();
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00007F10 File Offset: 0x00006110
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0400013D RID: 317
		private JC_SchoolInfos_Extend bllSchool = new JC_SchoolInfos_Extend();

		// Token: 0x0400013E RID: 318
		private JC_SchoolStandard_Rule bllRule = new JC_SchoolStandard_Rule();

		// Token: 0x0400013F RID: 319
		protected HtmlForm form1;

		// Token: 0x04000140 RID: 320
		protected Area_Basic Area_Basic;

		// Token: 0x04000141 RID: 321
		protected Button btnSearch;

		// Token: 0x04000142 RID: 322
		protected Repeater gvData;

		// Token: 0x04000143 RID: 323
		protected Panel pnlPage;

		// Token: 0x04000144 RID: 324
		protected AspNetPager AspNetPager1;
	}
}
