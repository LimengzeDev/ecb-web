using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
	// Token: 0x020000BB RID: 187
	public class pkc_subjects_list : AdminCommonJC
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x0007B808 File Offset: 0x00079A08
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = base.Request.QueryString["tp"] != null;
			if (flag2)
			{
				this.tp = base.Request.QueryString["tp"].ToString();
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.BindData();
				this.lblShowMessage.Text = "注：场次序号是指各科的考试顺序，同科科目场次序号必须唯一，文理科目场次序号要相对应，例：前3场为同科科目语、数、外则场次序号分别为1、2、3，第4场文科考政治理科考物理，则考试序号同为4。";
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0007B8BC File Offset: 0x00079ABC
		private string GetWhere()
		{
			string str = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TestId='" + this.id + "'");
			bool flag = this.tp.Equals("search");
			if (flag)
			{
				bool flag2 = base.RoleList.Contains("Parents");
				if (flag2)
				{
					foreach (object obj in this.bllstudentinfos.GetListByParentsUserID(base.UserId).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						str = dataRow["ID"].ToString();
					}
				}
				bool flag3 = base.RoleList.Contains("Students");
				if (flag3)
				{
					str = base.UserId;
				}
				string modelField = GetRecordByPageOrder.GetModelField("JC_ClassInfos a left join JC_StudentInfos b on a.ID=b.ClassID", "ClassPropertyCode", "b.ID='" + str + "'");
				stringBuilder.Append("and (PropertyCode='3' or PropertyCode='" + modelField + "')");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0007BA04 File Offset: 0x00079C04
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_Subjects", where, null);
			this.AspNetPager1.PageSize = 15;
			DataSet list = GetRecordByPageOrder.GetList("PKC_Subjects", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "PropertyCode desc", null);
			this.gvSubjectsList.DataSource = list;
			this.gvSubjectsList.DataBind();
			string text = this.tp;
			string a = text;
			if (!(a == "search"))
			{
				if (a == "set")
				{
					this.gvSubjectsList.Columns[3].Visible = false;
					this.gvSubjectsList.Columns[8].Visible = false;
					this.gvSubjectsList.Columns[7].Visible = false;
				}
			}
			else
			{
				this.pnlBtn.Visible = false;
				this.pnlMessage.Visible = false;
				this.gvSubjectsList.Columns[0].Visible = false;
				this.gvSubjectsList.Columns[4].Visible = false;
				this.gvSubjectsList.Columns[5].Visible = false;
				this.gvSubjectsList.Columns[6].Visible = false;
			}
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			DateTime value = this.modeltests.TestStartDate.Value;
			DateTime value2 = this.modeltests.TestEndDate.Value;
			this.hidStartTime.Value = value.ToString();
			this.hidEndTime.Value = value2.ToString();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0007BBE8 File Offset: 0x00079DE8
		protected void btnBack_Click(object sender, EventArgs e)
		{
			string text = this.tp;
			string a = text;
			if (!(a == "search"))
			{
				if (a == "set")
				{
					base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
			else
			{
				base.Response.Redirect("pkc_information_search.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0007BC75 File Offset: 0x00079E75
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0007BC80 File Offset: 0x00079E80
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvSubjectsList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						this.bllteachersubjects.DeleteBySubject(new Guid(this.id), new Guid(this.gvSubjectsList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						num2++;
						bool flag2 = !this.bllPKC_Subjects.Delete(new Guid(this.gvSubjectsList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (flag2)
						{
							num++;
						}
					}
				}
			}
			bool flag3 = num2 == 0;
			if (flag3)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
			}
			else
			{
				bool flag4 = num == 0;
				if (flag4)
				{
					MessageBox.Show(this, "删除成功！");
				}
				else
				{
					MessageBox.Show(this, "删除失败！");
				}
				this.BindData();
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0007BDE8 File Offset: 0x00079FE8
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = this.gvSubjectsList.Rows.Count < 1;
			if (!flag)
			{
				bool flag2 = false;
				int num = 0;
				foreach (object obj in this.gvSubjectsList.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					string g = this.gvSubjectsList.DataKeys[gridViewRow.RowIndex][0].ToString();
					this.modelPKC_Subjects = this.bllPKC_Subjects.GetModel(new Guid(g));
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					bool flag3 = ((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim() == string.Empty;
					int value;
					if (flag3)
					{
						value = 0;
					}
					else
					{
						bool flag4 = !int.TryParse(((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim(), out value);
						if (flag4)
						{
							value = 99;
						}
					}
					this.modelPKC_Subjects.OrderNum = new int?(value);
					bool flag5 = ((TextBox)gridViewRow.FindControl("txtBeginDate")).Text.Trim() != string.Empty && ((TextBox)gridViewRow.FindControl("txtEndDate")).Text.Trim() != string.Empty;
					if (flag5)
					{
						DateTime value2 = this.modeltests.TestEndDate.Value;
						bool flag6 = this.modeltests.TestStartDate <= DateTime.Parse(((TextBox)gridViewRow.FindControl("txtBeginDate")).Text) && DateTime.Parse(((TextBox)gridViewRow.FindControl("txtBeginDate")).Text) <= value2.AddDays(1.0) && this.modeltests.TestStartDate <= DateTime.Parse(((TextBox)gridViewRow.FindControl("txtEndDate")).Text) && DateTime.Parse(((TextBox)gridViewRow.FindControl("txtEndDate")).Text) <= value2.AddDays(1.0) && DateTime.Parse(((TextBox)gridViewRow.FindControl("txtBeginDate")).Text) <= DateTime.Parse(((TextBox)gridViewRow.FindControl("txtEndDate")).Text);
						if (flag6)
						{
							this.modelPKC_Subjects.StartTime = new DateTime?(DateTime.Parse(((TextBox)gridViewRow.FindControl("txtBeginDate")).Text));
							this.modelPKC_Subjects.EndTime = new DateTime?(DateTime.Parse(((TextBox)gridViewRow.FindControl("txtEndDate")).Text));
						}
						else
						{
							num++;
						}
					}
					flag2 = this.bllPKC_Subjects.Update(this.modelPKC_Subjects);
				}
				bool flag7 = num == 0;
				if (flag7)
				{
					bool flag8 = flag2;
					if (flag8)
					{
						MessageBox.Show(this, "设置成功!所有科目设置完成后请进入第3步：考生管理！");
					}
					else
					{
						MessageBox.Show(this, "保存设置失败！");
					}
				}
				else
				{
					MessageBox.Show(this, "保存设置失败！存在科目时间不符合规范，结束时间必须晚与开始时间，且各科时间必须在本次考试时间段内");
				}
				this.BindData();
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0007C1B0 File Offset: 0x0007A3B0
		private void ExportSubjectToWordByXmls(string docPath)
		{
			WordMLHelper wordMLHelper = new WordMLHelper();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/subject.xml");
			wordMLHelper.CreateXmlDom(xmlPath);
			wordMLHelper2.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 1.ToString(), null);
			int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 2.ToString(), null);
			bool flag = count != 0 && count2 != 0;
			if (flag)
			{
				for (int i = 1; i <= 2; i++)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					Dictionary<string, WordMLHelper.WordTable> dictionary2 = new Dictionary<string, WordMLHelper.WordTable>();
					wordMLHelper2.CreateXmlDom(xmlPath);
					dictionary.Clear();
					bool flag2 = i == 1;
					if (flag2)
					{
						dictionary.Add("PropertyName", "文科科目表");
					}
					else
					{
						dictionary.Add("PropertyName", "理科科目表");
					}
					wordMLHelper2.ReplaceNodeText(dictionary);
					DataTable dataTable = GetRecordByPageOrder.GetListByVW("PKC_Subjects", 0, "OrderNum 场次序号,SubjectName 考试科目,StartTime 开始时间,EndTime 结束时间", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and (PropertyCode=3 or PropertyCode=",
						i.ToString(),
						")"
					}), "OrderNum", null).Tables[0];
					dictionary2.Clear();
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					foreach (object obj in dataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						dictionary3.Add(dataColumn.ColumnName, dataColumn.ColumnName);
					}
					wordMLHelper2.ReplaceNodeTable(dataTable, dictionary3);
					arrayList.Add(wordMLHelper2.GetDocSection());
				}
			}
			else
			{
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordTable> dictionary5 = new Dictionary<string, WordMLHelper.WordTable>();
				wordMLHelper2.CreateXmlDom(xmlPath);
				dictionary4.Clear();
				dictionary4.Add("PropertyName", "科目表");
				wordMLHelper2.ReplaceNodeText(dictionary4);
				DataTable dataTable2 = GetRecordByPageOrder.GetListByVW("PKC_Subjects", 0, "OrderNum 场次序号,SubjectName 考试科目,StartTime 开始时间,EndTime 结束时间", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=2 or PropertyCode=1)", "OrderNum", null).Tables[0];
				dictionary5.Clear();
				Dictionary<string, string> dictionary6 = new Dictionary<string, string>();
				foreach (object obj2 in dataTable2.Columns)
				{
					DataColumn dataColumn2 = (DataColumn)obj2;
					dictionary6.Add(dataColumn2.ColumnName, dataColumn2.ColumnName);
				}
				wordMLHelper2.ReplaceNodeTable(dataTable2, dictionary6);
				arrayList.Add(wordMLHelper2.GetDocSection());
			}
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0007C4D8 File Offset: 0x0007A6D8
		protected void btnExport_Click(object sender, EventArgs e)
		{
			YunEdu.Model.PKC_Tests pkc_Tests = new YunEdu.Model.PKC_Tests();
			YunEdu.BLL.PKC_Tests pkc_Tests2 = new YunEdu.BLL.PKC_Tests();
			pkc_Tests = pkc_Tests2.GetModel(new Guid(this.id));
			DataSet model = GetRecordByPageOrder.GetModel("PKC_TestUsers", "UserId", "TestId='" + pkc_Tests.TestId.ToString() + "'", null);
			bool flag = model.Tables[0].Rows.Count > 0;
			if (flag)
			{
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(model.Tables[0].Rows[0]["UserId"].ToString()));
				string str = base.Server.MapPath(CodeTable.GetDirectoryTemp(this.modelstudentinfos.ColumnPath, base.UserName, CodeTable.FileType.files));
				string text = str + pkc_Tests.TestTitle;
				bool flag2 = !Directory.Exists(text);
				if (flag2)
				{
					Directory.CreateDirectory(text);
				}
				string text2 = string.Concat(new string[]
				{
					text,
					"\\",
					pkc_Tests.TestTitle,
					"科目表",
					DateTime.Now.ToString("yyyyMMddHHmmssfff"),
					".doc"
				});
				this.ExportSubjectToWordByXmls(text2);
				base.Response.Clear();
				base.Response.ContentType = "application/ms-word";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(pkc_Tests.TestTitle + "科目表.doc"));
				base.Response.TransmitFile(text2);
			}
			else
			{
				MessageBox.Show(this, "导出失败，没有排考场用户");
			}
		}

		// Token: 0x04000A7D RID: 2685
		private string id;

		// Token: 0x04000A7E RID: 2686
		private string tp;

		// Token: 0x04000A7F RID: 2687
		private YunEdu.BLL.PKC_Subjects bllPKC_Subjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04000A80 RID: 2688
		private YunEdu.Model.PKC_Subjects modelPKC_Subjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04000A81 RID: 2689
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000A82 RID: 2690
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000A83 RID: 2691
		private YunEdu.BLL.PKC_TeacherSubjects bllteachersubjects = new YunEdu.BLL.PKC_TeacherSubjects();

		// Token: 0x04000A84 RID: 2692
		private YunEdu.Model.PKC_TeacherSubjects modelteachersubjects = new YunEdu.Model.PKC_TeacherSubjects();

		// Token: 0x04000A85 RID: 2693
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000A86 RID: 2694
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000A87 RID: 2695
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000A88 RID: 2696
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000A89 RID: 2697
		protected HtmlForm form1;

		// Token: 0x04000A8A RID: 2698
		protected GridView gvSubjectsList;

		// Token: 0x04000A8B RID: 2699
		protected AspNetPager AspNetPager1;

		// Token: 0x04000A8C RID: 2700
		protected Panel pnlButtons;

		// Token: 0x04000A8D RID: 2701
		protected Panel pnlBtn;

		// Token: 0x04000A8E RID: 2702
		protected CheckBox chkAll1;

		// Token: 0x04000A8F RID: 2703
		protected Button btnSort;

		// Token: 0x04000A90 RID: 2704
		protected Button btnExport;

		// Token: 0x04000A91 RID: 2705
		protected Button btnDel;

		// Token: 0x04000A92 RID: 2706
		protected Button btnBack;

		// Token: 0x04000A93 RID: 2707
		protected Panel pnlMessage;

		// Token: 0x04000A94 RID: 2708
		protected Label lblShowMessage;

		// Token: 0x04000A95 RID: 2709
		protected HiddenField hidStartTime;

		// Token: 0x04000A96 RID: 2710
		protected HiddenField hidEndTime;
	}
}
