using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;
using ZBXT.BLL;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000006 RID: 6
	public class School_Balance : AdminCommonJC
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00005477 File Offset: 0x00003677
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.modelAreaUser.IsSchool == 0 && base.modelAreaUser.ColumnDepth == 3)
				{
					this.InitData();
					return;
				}
				MessageBox.Show(this, "县级专属页面,无权访问");
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000054B0 File Offset: 0x000036B0
		private void InitData()
		{
			double num = double.Parse(this.bllExtend.GetSingle("cast(sum(SportArea)/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSSportArea.Text = num.ToString();
			double num2 = double.Parse(this.bllExtend.GetSingle("cast(sum(AssistArea)/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSAssistArea.Text = num2.ToString();
			double num3 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(DeviceNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSDeviceNum.Text = num3.ToString();
			double num4 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(PCNum)*100 as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSPCNum.Text = num4.ToString();
			double num5 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(BookNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSBookNum.Text = num5.ToString();
			double num6 = double.Parse(this.bllExtend.GetSingle(" CAST( CAST(TaskTeaNum AS decimal(20,2))/StuNum AS decimal(20,2))  ", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSAvgTaskTeaNum.Text = num6.ToString();
			double num7 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(CollegeTeaNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSCollegeTeaNum.Text = num7.ToString();
			double num8 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(SeniorTeaNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=2"));
			this.lblSSeniorTeaNum.Text = num8.ToString();
			this.lblSTotal.Text = "";
			DataTable avgDiff = this.bllExtend.GetAvgDiff(base.modelAreaUser.ColumnPath, 2);
			double num9 = School_Balance.CalculateStdDev(avgDiff, "AvgSportArea");
			this.lblSSportArea_diff.Text = string.Format("{0:F}", num9);
			double num10 = School_Balance.CalculateStdDev(avgDiff, "AvgAssistArea");
			this.lblSAssistArea_diff.Text = string.Format("{0:F}", num10);
			double num11 = School_Balance.CalculateStdDev(avgDiff, "AvgDeviceNum");
			this.lblSDeviceNum_diff.Text = string.Format("{0:F}", num11);
			double num12 = School_Balance.CalculateStdDev(avgDiff, "AvgPCNum");
			this.lblSPCNum_diff.Text = string.Format("{0:F}", num12);
			double num13 = School_Balance.CalculateStdDev(avgDiff, "AvgBookNum");
			this.lblSBookNum_diff.Text = string.Format("{0:F}", num13);
			double num14 = School_Balance.CalculateStdDev(avgDiff, "AvgTaskTeaNum");
			this.lblSAvgTaskTeaNum_diff.Text = string.Format("{0:F}", num14);
			double num15 = School_Balance.CalculateStdDev(avgDiff, "AvgCollegeTeaNum");
			this.lblSCollegeTeaNum_diff.Text = string.Format("{0:F}", num15);
			double num16 = School_Balance.CalculateStdDev(avgDiff, "AvgSeniorStu");
			this.lblSSeniorTeaNum_diff.Text = string.Format("{0:F}", num16);
			this.lblSTotal_diff.Text = string.Format("{0:F}", (num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16) / 8.0);
			double num17 = double.Parse(this.bllExtend.GetSingle("cast(sum(SportArea)/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMSportArea.Text = num17.ToString();
			double num18 = double.Parse(this.bllExtend.GetSingle("cast(sum(AssistArea)/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMAssistArea.Text = num18.ToString();
			double num19 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(DeviceNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMDeviceNum.Text = num19.ToString();
			double num20 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(PCNum)*100 as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMPCNum.Text = num20.ToString();
			double num21 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(BookNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMBookNum.Text = num21.ToString();
			double num22 = double.Parse(this.bllExtend.GetSingle(" CAST( CAST(TaskTeaNum AS decimal(20,2))/StuNum AS decimal(20,2))  ", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMAvgTaskTeaNum.Text = num22.ToString();
			double num23 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(CollegeTeaNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMCollegeTeaNum.Text = num23.ToString();
			double num24 = double.Parse(this.bllExtend.GetSingle("cast(cast(sum(SeniorTeaNum) as decimal(20,2))/sum(StuNum) as decimal(20,2))", "ColumnPath like '" + base.modelAreaUser.ColumnPath + "|%' and StageType=3"));
			this.lblMSeniorTeaNum.Text = num24.ToString();
			this.lblMTotal.Text = "";
			DataTable avgDiff2 = this.bllExtend.GetAvgDiff(base.modelAreaUser.ColumnPath, 3);
			double num25 = School_Balance.CalculateStdDev(avgDiff2, "AvgSportArea");
			this.lblMSportArea_diff.Text = string.Format("{0:F}", num25);
			double num26 = School_Balance.CalculateStdDev(avgDiff2, "AvgAssistArea");
			this.lblMAssistArea_diff.Text = string.Format("{0:F}", num26);
			double num27 = School_Balance.CalculateStdDev(avgDiff2, "AvgDeviceNum");
			this.lblMDeviceNum_diff.Text = string.Format("{0:F}", num27);
			double num28 = School_Balance.CalculateStdDev(avgDiff2, "AvgPCNum");
			this.lblMPCNum_diff.Text = string.Format("{0:F}", num28);
			double num29 = School_Balance.CalculateStdDev(avgDiff2, "AvgBookNum");
			this.lblMBookNum_diff.Text = string.Format("{0:F}", num29);
			double num30 = School_Balance.CalculateStdDev(avgDiff2, "AvgTaskTeaNum");
			this.lblMAvgTaskTeaNum_diff.Text = string.Format("{0:F}", num30);
			double num31 = School_Balance.CalculateStdDev(avgDiff2, "AvgCollegeTeaNum");
			this.lblMCollegeTeaNum_diff.Text = string.Format("{0:F}", num31);
			double num32 = School_Balance.CalculateStdDev(avgDiff2, "AvgSeniorStu");
			this.lblMSeniorTeaNum_diff.Text = string.Format("{0:F}", num32);
			this.lblMTotal_diff.Text = string.Format("{0:F}", (num25 + num26 + num27 + num28 + num29 + num30 + num31 + num32) / 8.0);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00005C74 File Offset: 0x00003E74
		private static double CalculateStdDev(DataTable dtDiff, string Filed)
		{
			List<double> list = new List<double>();
			foreach (object obj in dtDiff.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				double item = 0.0;
				if (!double.TryParse(dataRow[Filed].ToString(), out item))
				{
					item = 0.0;
				}
				list.Add(item);
			}
			double num = 0.0;
			if (list.Count<double>() > 0)
			{
				double avg = list.Average();
				double num2 = list.Sum((double d) => Math.Pow(d - avg, 2.0));
				num = Math.Sqrt(num2 / (double)list.Count<double>());
				if (avg == 0.0)
				{
					num = 0.0;
				}
				else
				{
					num /= avg;
				}
			}
			return num;
		}

		// Token: 0x040000B3 RID: 179
		private JC_SchoolInfos_Extend bllExtend = new JC_SchoolInfos_Extend();

		// Token: 0x040000B4 RID: 180
		protected HtmlForm form1;

		// Token: 0x040000B5 RID: 181
		protected HyperLink lblSSportArea;

		// Token: 0x040000B6 RID: 182
		protected HyperLink lblSAssistArea;

		// Token: 0x040000B7 RID: 183
		protected HyperLink lblSDeviceNum;

		// Token: 0x040000B8 RID: 184
		protected HyperLink lblSPCNum;

		// Token: 0x040000B9 RID: 185
		protected HyperLink lblSBookNum;

		// Token: 0x040000BA RID: 186
		protected HyperLink lblSAvgTaskTeaNum;

		// Token: 0x040000BB RID: 187
		protected HyperLink lblSCollegeTeaNum;

		// Token: 0x040000BC RID: 188
		protected HyperLink lblSSeniorTeaNum;

		// Token: 0x040000BD RID: 189
		protected HyperLink lblSTotal;

		// Token: 0x040000BE RID: 190
		protected HyperLink lblSSportArea_diff;

		// Token: 0x040000BF RID: 191
		protected HyperLink lblSAssistArea_diff;

		// Token: 0x040000C0 RID: 192
		protected HyperLink lblSDeviceNum_diff;

		// Token: 0x040000C1 RID: 193
		protected HyperLink lblSPCNum_diff;

		// Token: 0x040000C2 RID: 194
		protected HyperLink lblSBookNum_diff;

		// Token: 0x040000C3 RID: 195
		protected HyperLink lblSAvgTaskTeaNum_diff;

		// Token: 0x040000C4 RID: 196
		protected HyperLink lblSCollegeTeaNum_diff;

		// Token: 0x040000C5 RID: 197
		protected HyperLink lblSSeniorTeaNum_diff;

		// Token: 0x040000C6 RID: 198
		protected HyperLink lblSTotal_diff;

		// Token: 0x040000C7 RID: 199
		protected HyperLink lblMSportArea;

		// Token: 0x040000C8 RID: 200
		protected HyperLink lblMAssistArea;

		// Token: 0x040000C9 RID: 201
		protected HyperLink lblMDeviceNum;

		// Token: 0x040000CA RID: 202
		protected HyperLink lblMPCNum;

		// Token: 0x040000CB RID: 203
		protected HyperLink lblMBookNum;

		// Token: 0x040000CC RID: 204
		protected HyperLink lblMAvgTaskTeaNum;

		// Token: 0x040000CD RID: 205
		protected HyperLink lblMCollegeTeaNum;

		// Token: 0x040000CE RID: 206
		protected HyperLink lblMSeniorTeaNum;

		// Token: 0x040000CF RID: 207
		protected HyperLink lblMTotal;

		// Token: 0x040000D0 RID: 208
		protected HyperLink lblMSportArea_diff;

		// Token: 0x040000D1 RID: 209
		protected HyperLink lblMAssistArea_diff;

		// Token: 0x040000D2 RID: 210
		protected HyperLink lblMDeviceNum_diff;

		// Token: 0x040000D3 RID: 211
		protected HyperLink lblMPCNum_diff;

		// Token: 0x040000D4 RID: 212
		protected HyperLink lblMBookNum_diff;

		// Token: 0x040000D5 RID: 213
		protected HyperLink lblMAvgTaskTeaNum_diff;

		// Token: 0x040000D6 RID: 214
		protected HyperLink lblMCollegeTeaNum_diff;

		// Token: 0x040000D7 RID: 215
		protected HyperLink lblMSeniorTeaNum_diff;

		// Token: 0x040000D8 RID: 216
		protected HyperLink lblMTotal_diff;
	}
}
