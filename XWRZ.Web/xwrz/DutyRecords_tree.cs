using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using XWRZ.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XWRZ.Web.xwrz
{
	// Token: 0x02000004 RID: 4
	public class DutyRecords_tree : Page
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002510 File Offset: 0x00000710
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002520 File Offset: 0x00000720
		private void Bind()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = this._ac.ModelTermInfos(this._ac.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				DateTime now = DateTime.Now;
				DataTable dataTable = new xwrz_duty_info().GetList(1, string.Concat(new object[]
				{
					"TermId='",
					jc_TermInfos.ID,
					"'AND StartTime<='",
					now,
					"'AND EndTime>='",
					now,
					"'"
				}), "WeekNum").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.sbData.Append(string.Concat(new object[]
					{
						"{id:\"",
						dataTable.Rows[0]["Id"],
						"\",name:\"第",
						dataTable.Rows[0]["WeekNum"],
						"周\",open:true,curType:\"Week\"},"
					}));
					DataTable dataTable2 = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						"id in(select gradeId from xwrz_duty_info where TermId='",
						jc_TermInfos.ID,
						"'AND StartTime<='",
						now,
						"'AND EndTime>='",
						now,
						"')"
					}), "OrderId").Tables[0];
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.sbData.Append(string.Concat(new object[]
						{
							"{id:\"",
							dataRow["ID"],
							"\",pId:",
							dataTable.Rows[0]["Id"],
							",name:\"",
							dataRow["GradeName"],
							"\"",
							(dataTable2.Rows.Count == 1) ? ",open:true" : "",
							",curType:\"Grade\"},"
						}));
					}
					DataTable dataTable3 = new YunEdu.BLL.JC_ClassInfos().GetList(0, string.Concat(new object[]
					{
						"gradeId in(select gradeId from xwrz_duty_info where TermId='",
						jc_TermInfos.ID,
						"'AND StartTime<='",
						now,
						"'AND EndTime>='",
						now,
						"')"
					}), "OrderId").Tables[0];
					using (IEnumerator enumerator2 = dataTable3.Rows.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							DataRow dataRow2 = (DataRow)obj2;
							this.sbData.Append(string.Concat(new object[]
							{
								"{id:\"",
								dataRow2["ID"],
								"\",pId:\"",
								dataRow2["GradeId"],
								"\",name:\"",
								dataRow2["ClassName"],
								"\",curType:\"Class\"},"
							}));
						}
						goto IL_3A8;
					}
				}
				this.sbData.Append("{id:0,name:\"本周暂无值周年级\",curType:\"Week\"},");
			}
			IL_3A8:
			if (this.sbData.Length > 0)
			{
				this.sbData.Remove(this.sbData.Length - 1, 1);
			}
		}

		// Token: 0x0400000F RID: 15
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000010 RID: 16
		public StringBuilder sbData = new StringBuilder();

		// Token: 0x04000011 RID: 17
		protected HtmlForm form1;
	}
}
