using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;
using ZBXT.BLL;
using ZBXT.Model;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000009 RID: 9
	public class School_StandardRule_edit : AdminCommonJC
	{
		// Token: 0x06000026 RID: 38 RVA: 0x000069D9 File Offset: 0x00004BD9
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitPage();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000069EC File Offset: 0x00004BEC
		private void InitPage()
		{
			int columnId;
			if (base.modelAreaUser.ColumnDepth > 1)
			{
				columnId = int.Parse(base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				})[0]);
				this.btnSave.Visible = false;
			}
			else
			{
				columnId = base.modelAreaUser.ColumnID;
				this.btnSave.Visible = true;
			}
			this.modelSRule = this.bllRule.GetModel(columnId, 2);
			if (this.modelSRule != null)
			{
				this.txtSAvgTotalArea.Text = ((this.modelSRule.AvgTotalArea == null) ? "" : this.modelSRule.AvgTotalArea.ToString());
				this.txtSAvgBuildArea.Text = ((this.modelSRule.AvgBuildArea == null) ? "" : this.modelSRule.AvgBuildArea.ToString());
				this.txtSAvgSportArea.Text = ((this.modelSRule.AvgSportArea == null) ? "" : this.modelSRule.AvgSportArea.ToString());
				this.txtSAvgDeviceNum.Text = ((this.modelSRule.AvgDeviceNum == null) ? "" : this.modelSRule.AvgDeviceNum.ToString());
				this.txtSAvgAssistArea.Text = ((this.modelSRule.AvgAssistArea == null) ? "" : this.modelSRule.AvgAssistArea.ToString());
				this.txtSAvgBookNum.Text = ((this.modelSRule.AvgBookNum == null) ? "" : this.modelSRule.AvgBookNum.ToString());
				this.txtSAvgPCNum.Text = ((this.modelSRule.AvgPCNum == null) ? "" : this.modelSRule.AvgPCNum.ToString());
				this.txtSAvgClassNum.Text = ((this.modelSRule.AvgClassNum == null) ? "" : this.modelSRule.AvgClassNum.ToString());
				this.txtSAvgTaskTeaNum.Text = ((this.modelSRule.AvgTaskTeaNum == null) ? "" : this.modelSRule.AvgTaskTeaNum.ToString());
				this.txtSAvgCollegeTeaNum.Text = ((this.modelSRule.AvgCollegeTeaNum == null) ? "" : this.modelSRule.AvgCollegeTeaNum.ToString());
				this.txtSAvgSeniorTeaNum.Text = ((this.modelSRule.AvgSeniorTeaNum == null) ? "" : this.modelSRule.AvgSeniorTeaNum.ToString());
				this.txtSAvgGraduationNum.Text = ((this.modelSRule.AvgGraduationNum == null) ? "" : this.modelSRule.AvgGraduationNum.ToString());
				this.txtSAvgHeathyStuNum.Text = ((this.modelSRule.AvgHeathyStuNum == null) ? "" : this.modelSRule.AvgHeathyStuNum.ToString());
			}
			this.modelMRule = this.bllRule.GetModel(columnId, 3);
			if (this.modelMRule != null)
			{
				this.txtMAvgTotalArea.Text = ((this.modelMRule.AvgTotalArea == null) ? "" : this.modelMRule.AvgTotalArea.ToString());
				this.txtMAvgBuildArea.Text = ((this.modelMRule.AvgBuildArea == null) ? "" : this.modelMRule.AvgBuildArea.ToString());
				this.txtMAvgSportArea.Text = ((this.modelMRule.AvgSportArea == null) ? "" : this.modelMRule.AvgSportArea.ToString());
				this.txtMAvgDeviceNum.Text = ((this.modelMRule.AvgDeviceNum == null) ? "" : this.modelMRule.AvgDeviceNum.ToString());
				this.txtMAvgAssistArea.Text = ((this.modelMRule.AvgAssistArea == null) ? "" : this.modelMRule.AvgAssistArea.ToString());
				this.txtMAvgBookNum.Text = ((this.modelMRule.AvgBookNum == null) ? "" : this.modelMRule.AvgBookNum.ToString());
				this.txtMAvgPCNum.Text = ((this.modelMRule.AvgPCNum == null) ? "" : this.modelMRule.AvgPCNum.ToString());
				this.txtMAvgClassNum.Text = ((this.modelMRule.AvgClassNum == null) ? "" : this.modelMRule.AvgClassNum.ToString());
				this.txtMAvgTaskTeaNum.Text = ((this.modelMRule.AvgTaskTeaNum == null) ? "" : this.modelMRule.AvgTaskTeaNum.ToString());
				this.txtMAvgCollegeTeaNum.Text = ((this.modelMRule.AvgCollegeTeaNum == null) ? "" : this.modelMRule.AvgCollegeTeaNum.ToString());
				this.txtMAvgSeniorTeaNum.Text = ((this.modelMRule.AvgSeniorTeaNum == null) ? "" : this.modelMRule.AvgSeniorTeaNum.ToString());
				this.txtMAvgGraduationNum.Text = ((this.modelMRule.AvgGraduationNum == null) ? "" : this.modelMRule.AvgGraduationNum.ToString());
				this.txtMAvgHeathyStuNum.Text = ((this.modelMRule.AvgHeathyStuNum == null) ? "" : this.modelMRule.AvgHeathyStuNum.ToString());
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00007140 File Offset: 0x00005340
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			this.modelSRule = this.bllRule.GetModel(base.modelAreaUser.ColumnID, 2);
			if (this.modelSRule == null)
			{
				this.modelSRule = new ZBXT.Model.JC_SchoolStandard_Rule();
				this.modelSRule.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelSRule.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelSRule.StageType = new int?(2);
			}
			this.modelSRule.AvgTotalArea = new decimal?(this.ValidateNum(this.txtSAvgTotalArea.Text, 1));
			this.modelSRule.AvgBuildArea = new decimal?(this.ValidateNum(this.txtSAvgBuildArea.Text, 1));
			this.modelSRule.AvgSportArea = new decimal?(this.ValidateNum(this.txtSAvgSportArea.Text, 1));
			this.modelSRule.AvgDeviceNum = new decimal?(this.ValidateNum(this.txtSAvgDeviceNum.Text, 1));
			this.modelSRule.AvgAssistArea = new decimal?(this.ValidateNum(this.txtSAvgAssistArea.Text, 1));
			this.modelSRule.AvgBookNum = new decimal?(this.ValidateNum(this.txtSAvgBookNum.Text, 1));
			this.modelSRule.AvgAssistArea = new decimal?(this.ValidateNum(this.txtSAvgAssistArea.Text, 1));
			this.modelSRule.AvgPCNum = new decimal?(this.ValidateNum(this.txtSAvgPCNum.Text, 1));
			this.modelSRule.AvgClassNum = new decimal?(this.ValidateNum(this.txtSAvgClassNum.Text, 1));
			this.modelSRule.AvgTaskTeaNum = new decimal?(this.ValidateNum(this.txtSAvgTaskTeaNum.Text, 1));
			this.modelSRule.AvgSeniorTeaNum = new decimal?(this.ValidateNum(this.txtSAvgSeniorTeaNum.Text, 1));
			this.modelSRule.AvgGraduationNum = new decimal?(this.ValidateNum(this.txtSAvgGraduationNum.Text, 1));
			this.modelSRule.AvgHeathyStuNum = new decimal?(this.ValidateNum(this.txtSAvgHeathyStuNum.Text, 1));
			if (this.bllRule.GetModel(base.modelAreaUser.ColumnID, 2) == null)
			{
				if (this.bllRule.Add(this.modelSRule))
				{
					flag = true;
				}
			}
			else if (this.bllRule.Update(this.modelSRule))
			{
				flag = true;
			}
			this.modelMRule = this.bllRule.GetModel(base.modelAreaUser.ColumnID, 3);
			if (this.modelMRule == null)
			{
				this.modelMRule = new ZBXT.Model.JC_SchoolStandard_Rule();
				this.modelMRule.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelMRule.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelMRule.StageType = new int?(3);
			}
			this.modelMRule.AvgTotalArea = new decimal?(this.ValidateNum(this.txtMAvgTotalArea.Text, 1));
			this.modelMRule.AvgBuildArea = new decimal?(this.ValidateNum(this.txtMAvgBuildArea.Text, 1));
			this.modelMRule.AvgSportArea = new decimal?(this.ValidateNum(this.txtMAvgSportArea.Text, 1));
			this.modelMRule.AvgDeviceNum = new decimal?(this.ValidateNum(this.txtMAvgDeviceNum.Text, 1));
			this.modelMRule.AvgAssistArea = new decimal?(this.ValidateNum(this.txtMAvgAssistArea.Text, 1));
			this.modelMRule.AvgBookNum = new decimal?(this.ValidateNum(this.txtMAvgBookNum.Text, 1));
			this.modelMRule.AvgAssistArea = new decimal?(this.ValidateNum(this.txtMAvgAssistArea.Text, 1));
			this.modelMRule.AvgPCNum = new decimal?(this.ValidateNum(this.txtMAvgPCNum.Text, 1));
			this.modelMRule.AvgClassNum = new decimal?(this.ValidateNum(this.txtMAvgClassNum.Text, 1));
			this.modelMRule.AvgTaskTeaNum = new decimal?(this.ValidateNum(this.txtMAvgTaskTeaNum.Text, 1));
			this.modelMRule.AvgSeniorTeaNum = new decimal?(this.ValidateNum(this.txtMAvgSeniorTeaNum.Text, 1));
			this.modelMRule.AvgGraduationNum = new decimal?(this.ValidateNum(this.txtMAvgGraduationNum.Text, 1));
			this.modelMRule.AvgHeathyStuNum = new decimal?(this.ValidateNum(this.txtMAvgHeathyStuNum.Text, 1));
			if (this.bllRule.GetModel(base.modelAreaUser.ColumnID, 3) == null)
			{
				if (this.bllRule.Add(this.modelMRule))
				{
					flag = true;
				}
			}
			else if (this.bllRule.Update(this.modelMRule))
			{
				flag = true;
			}
			if (flag)
			{
				MessageBox.Show(this, "操作成功");
				this.InitPage();
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00007648 File Offset: 0x00005848
		private decimal ValidateNum(string num, int type)
		{
			decimal result;
			if (!string.IsNullOrEmpty(num) && decimal.TryParse(num, out result))
			{
				return result;
			}
			return 0m;
		}

		// Token: 0x04000105 RID: 261
		private ZBXT.BLL.JC_SchoolStandard_Rule bllRule = new ZBXT.BLL.JC_SchoolStandard_Rule();

		// Token: 0x04000106 RID: 262
		private ZBXT.Model.JC_SchoolStandard_Rule modelSRule = new ZBXT.Model.JC_SchoolStandard_Rule();

		// Token: 0x04000107 RID: 263
		private ZBXT.Model.JC_SchoolStandard_Rule modelMRule = new ZBXT.Model.JC_SchoolStandard_Rule();

		// Token: 0x04000108 RID: 264
		protected HtmlForm form1;

		// Token: 0x04000109 RID: 265
		protected Literal Literal1;

		// Token: 0x0400010A RID: 266
		protected TextBox txtSAvgTotalArea;

		// Token: 0x0400010B RID: 267
		protected TextBox txtSAvgBuildArea;

		// Token: 0x0400010C RID: 268
		protected TextBox txtSAvgSportArea;

		// Token: 0x0400010D RID: 269
		protected TextBox txtSAvgDeviceNum;

		// Token: 0x0400010E RID: 270
		protected TextBox txtSAvgAssistArea;

		// Token: 0x0400010F RID: 271
		protected TextBox txtSAvgBookNum;

		// Token: 0x04000110 RID: 272
		protected TextBox txtSAvgPCNum;

		// Token: 0x04000111 RID: 273
		protected TextBox txtSAvgClassNum;

		// Token: 0x04000112 RID: 274
		protected TextBox txtSAvgTaskTeaNum;

		// Token: 0x04000113 RID: 275
		protected TextBox txtSAvgCollegeTeaNum;

		// Token: 0x04000114 RID: 276
		protected TextBox txtSAvgSeniorTeaNum;

		// Token: 0x04000115 RID: 277
		protected TextBox txtSAvgGraduationNum;

		// Token: 0x04000116 RID: 278
		protected TextBox txtSAvgHeathyStuNum;

		// Token: 0x04000117 RID: 279
		protected Literal lblSTitle;

		// Token: 0x04000118 RID: 280
		protected TextBox txtMAvgTotalArea;

		// Token: 0x04000119 RID: 281
		protected TextBox txtMAvgBuildArea;

		// Token: 0x0400011A RID: 282
		protected TextBox txtMAvgSportArea;

		// Token: 0x0400011B RID: 283
		protected TextBox txtMAvgDeviceNum;

		// Token: 0x0400011C RID: 284
		protected TextBox txtMAvgAssistArea;

		// Token: 0x0400011D RID: 285
		protected TextBox txtMAvgBookNum;

		// Token: 0x0400011E RID: 286
		protected TextBox txtMAvgPCNum;

		// Token: 0x0400011F RID: 287
		protected TextBox txtMAvgClassNum;

		// Token: 0x04000120 RID: 288
		protected TextBox txtMAvgTaskTeaNum;

		// Token: 0x04000121 RID: 289
		protected TextBox txtMAvgCollegeTeaNum;

		// Token: 0x04000122 RID: 290
		protected TextBox txtMAvgSeniorTeaNum;

		// Token: 0x04000123 RID: 291
		protected TextBox txtMAvgGraduationNum;

		// Token: 0x04000124 RID: 292
		protected TextBox txtMAvgHeathyStuNum;

		// Token: 0x04000125 RID: 293
		protected Button btnSave;
	}
}
