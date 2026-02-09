using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ZBXT.BLL;

namespace ZBXT.Web.zbxt
{
	// Token: 0x0200000A RID: 10
	public class School_Standard_detail : Page
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00007698 File Offset: 0x00005898
		protected void Page_Load(object sender, EventArgs e)
		{
			int columnId;
			int stageType;
			if (int.TryParse(base.Request.QueryString["id"], out columnId) && int.TryParse(base.Request.QueryString["type"], out stageType) && !base.IsPostBack)
			{
				DataTable avg = this.bllExtent.GetAvg(columnId, stageType);
				if (avg.Rows.Count > 0)
				{
					DataRow dataRow = avg.Rows[0];
					this.AvgTotalArea.Text = dataRow["AvgTotalArea"].ToString();
					this.AvgBuildArea.Text = dataRow["AvgBuildArea"].ToString();
					this.AvgSportArea.Text = dataRow["AvgSportArea"].ToString();
					this.AvgAssistArea.Text = dataRow["AvgAssistArea"].ToString();
					this.AvgClassRoomArea.Text = dataRow["AvgClassRoomArea"].ToString();
					this.AvgFunctionNum.Text = dataRow["AvgFunctionNum"].ToString();
					this.AvgFunctionArea.Text = dataRow["AvgFunctionArea"].ToString();
					this.AvgTaskTeaNum.Text = dataRow["AvgTaskTeaNum"].ToString();
					this.AvgClassNum.Text = dataRow["AvgClassNum"].ToString();
					this.AvgPCNum.Text = dataRow["AvgPCNum"].ToString();
					this.AvgBookNum.Text = dataRow["AvgBookNum"].ToString();
					this.AvgDeviceNum.Text = dataRow["AvgDeviceNum"].ToString();
					this.AvgMediaRoomNum.Text = dataRow["AvgMediaRoomNum"].ToString();
					this.AvgCollegeTeaNum.Text = dataRow["AvgCollegeTeaNum"].ToString();
					this.AvgCollegeStu.Text = dataRow["AvgCollegeStu"].ToString();
					this.AvgSeniorTeaNum.Text = dataRow["AvgSeniorTeaNum"].ToString();
					this.AvgSeniorStu.Text = dataRow["AvgSeniorStu"].ToString();
					this.AvgProTeaNum.Text = dataRow["AvgProTeaNum"].ToString();
					this.AvgArtTeaNum.Text = dataRow["AvgArtTeaNum"].ToString();
					this.AvgGraduationNum.Text = dataRow["AvgGraduationNum"].ToString();
					this.AvgHeathyStuNum.Text = dataRow["AvgHeathyStuNum"].ToString();
				}
			}
		}

		// Token: 0x04000126 RID: 294
		private JC_SchoolInfos_Extend bllExtent = new JC_SchoolInfos_Extend();

		// Token: 0x04000127 RID: 295
		protected HtmlForm form1;

		// Token: 0x04000128 RID: 296
		protected Label AvgTotalArea;

		// Token: 0x04000129 RID: 297
		protected Label AvgBuildArea;

		// Token: 0x0400012A RID: 298
		protected Label AvgSportArea;

		// Token: 0x0400012B RID: 299
		protected Label AvgAssistArea;

		// Token: 0x0400012C RID: 300
		protected Label AvgClassRoomArea;

		// Token: 0x0400012D RID: 301
		protected Label AvgFunctionNum;

		// Token: 0x0400012E RID: 302
		protected Label AvgFunctionArea;

		// Token: 0x0400012F RID: 303
		protected Label AvgTaskTeaNum;

		// Token: 0x04000130 RID: 304
		protected Label AvgClassNum;

		// Token: 0x04000131 RID: 305
		protected Label AvgPCNum;

		// Token: 0x04000132 RID: 306
		protected Label AvgBookNum;

		// Token: 0x04000133 RID: 307
		protected Label AvgDeviceNum;

		// Token: 0x04000134 RID: 308
		protected Label AvgMediaRoomNum;

		// Token: 0x04000135 RID: 309
		protected Label AvgCollegeTeaNum;

		// Token: 0x04000136 RID: 310
		protected Label AvgCollegeStu;

		// Token: 0x04000137 RID: 311
		protected Label AvgSeniorTeaNum;

		// Token: 0x04000138 RID: 312
		protected Label AvgSeniorStu;

		// Token: 0x04000139 RID: 313
		protected Label AvgProTeaNum;

		// Token: 0x0400013A RID: 314
		protected Label AvgArtTeaNum;

		// Token: 0x0400013B RID: 315
		protected Label AvgGraduationNum;

		// Token: 0x0400013C RID: 316
		protected Label AvgHeathyStuNum;
	}
}
