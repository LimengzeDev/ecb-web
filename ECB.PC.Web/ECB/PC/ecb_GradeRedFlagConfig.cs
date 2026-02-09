using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using JsonHelper;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000027 RID: 39
	public class ecb_GradeRedFlagConfig : AdminCommonJC
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00012500 File Offset: 0x00010700
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0001253C File Offset: 0x0001073C
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder("<tr><th>年级</th><th>名次</th></tr>");
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				DataTable dataTable = this.bllGradeFlag.GetListByGrade(string.Concat(new string[]
				{
					"ColumnId='",
					base.modelAreaUser.ColumnID.ToString(),
					"'  AND SchoolYear='",
					curTerm.SchoolYear,
					"'"
				})).Tables[0];
				bool flag2 = dataTable.Rows.Count > 0;
				if (flag2)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(string.Concat(new string[]
						{
							"<tr><td><span>",
							dataRow["GradeName"].ToString(),
							"</span></td><td><input name='txtredfalg' autocomplete='off' style='width: 30px;text-align: center;' type='text' value='",
							dataRow["FlagCount"].ToString(),
							"' id='",
							dataRow["GradeID"].ToString(),
							"' onkeydown='return checkNumber(event);' /> </td></tr>"
						}));
					}
				}
				else
				{
					DataTable dataTable2 = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", curTerm.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder.Append(string.Concat(new string[]
						{
							"<tr><td><span>",
							dataRow2["GradeName"].ToString(),
							"</span></td><td> <input  name='txtredfalg' autocomplete='off' style='width: 30px;text-align: center;' type='text' value='0' id='",
							dataRow2["ID"].ToString(),
							"' onkeydown='return checkNumber(event);' /></td></tr>"
						}));
					}
				}
			}
			this.lraContent.Text = stringBuilder.ToString();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000127A4 File Offset: 0x000109A4
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.bllGradeFlag.Delete(base.modelAreaUser.ColumnID);
			DataTable dataTable = Json.JsonToDataTable(this.hidValue.Value);
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.modelGradeFlag = new ECB.PC.Model.ecb_GradeRedFlagConfig();
				this.modelGradeFlag.ColumnId = base.modelAreaUser.ColumnID;
				this.modelGradeFlag.ColumnPtah = base.modelAreaUser.ColumnPath;
				this.modelGradeFlag.GradeId = new Guid(dataRow["gradeId"].ToString());
				this.modelGradeFlag.FlagCount = Convert.ToInt32(dataRow["count"].ToString());
				this.bllGradeFlag.Add(this.modelGradeFlag);
			}
			MessageBox.ResponseScript(this, "layer.msg('保存成功！')");
			this.Bind();
		}

		// Token: 0x0400021F RID: 543
		private ECB.PC.BLL.ecb_GradeRedFlagConfig bllGradeFlag = new ECB.PC.BLL.ecb_GradeRedFlagConfig();

		// Token: 0x04000220 RID: 544
		private ECB.PC.Model.ecb_GradeRedFlagConfig modelGradeFlag = new ECB.PC.Model.ecb_GradeRedFlagConfig();

		// Token: 0x04000221 RID: 545
		protected HtmlForm form1;

		// Token: 0x04000222 RID: 546
		protected Panel pnlButtons;

		// Token: 0x04000223 RID: 547
		protected Area_Basic Area_Basic;

		// Token: 0x04000224 RID: 548
		protected Button btnSave;

		// Token: 0x04000225 RID: 549
		protected Literal lraContent;

		// Token: 0x04000226 RID: 550
		protected HiddenField hidValue;
	}
}
