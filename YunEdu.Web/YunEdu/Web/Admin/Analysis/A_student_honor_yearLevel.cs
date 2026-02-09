using System;
using System.Collections;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000C9 RID: 201
	public class A_student_honor_yearLevel : AdminCommonJC
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x000767B6 File Offset: 0x000749B6
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000767D8 File Offset: 0x000749D8
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = base.modelAreaUser;
			}
			else if (string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect == null)
				{
					return;
				}
				columnPath = this.modelAreaSelect.ColumnPath;
			}
			this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hdSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00076C84 File Offset: 0x00074E84
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "获奖级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text2;
			if (this.modelAreaSelect.ChildNum == 0)
			{
				text2 = "columnId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			else
			{
				text2 = "IsSub=0 and ParentId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			dataTable.Columns.Add("国家级");
			dataTable.Columns.Add("省、部委级");
			dataTable.Columns.Add("教育部");
			dataTable.Columns.Add("中央其他部委");
			dataTable.Columns.Add("省（自治区、直辖市）级");
			dataTable.Columns.Add("省部门级、地（市、州）级");
			dataTable.Columns.Add("省级教育行政部门");
			dataTable.Columns.Add("省级其他部门");
			dataTable.Columns.Add("地（市、州）级");
			dataTable.Columns.Add("地（市、州）部门级、县（区、旗）级");
			dataTable.Columns.Add("地级教育行政部门");
			dataTable.Columns.Add("地级其他部门");
			dataTable.Columns.Add("县级");
			dataTable.Columns.Add("县部门级、乡（镇）级");
			dataTable.Columns.Add("县级教育行政部门");
			dataTable.Columns.Add("县级其他部门");
			dataTable.Columns.Add("乡（镇）级");
			dataTable.Columns.Add("学校级");
			dataTable.Columns.Add("国际");
			dataTable.Columns.Add("其他");
			dataTable.Columns.Add("小计");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			int num19 = 0;
			int num20 = 0;
			int num21 = 0;
			if (this.bllArea.GetList(text2).Tables[0].Rows.Count == 1)
			{
				if (this.bllArea.GetList("ColumnId=" + this.hdSchoolId.Value).Tables[0].Rows.Count < 1)
				{
					return;
				}
				DataRow dataRow = this.bllArea.GetList("ColumnId=" + this.hdSchoolId.Value).Tables[0].Rows[0];
				DataSet model = GetRecordByPageOrder.GetModel("JC_StudentHonors", "DISTINCT year(AwardsDate) as AwardsYear", string.Concat(new string[]
				{
					"(columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%') and AwardsDate is not null ",
					strWhere,
					"order by year(AwardsDate) "
				}), null);
				if (model.Tables[0].Rows.Count < 1)
				{
					this.GridView1.DataSource = dataTable;
					this.GridView1.DataBind();
					return;
				}
				using (IEnumerator enumerator = model.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow2 = (DataRow)obj;
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3[0] = dataRow2["AwardsYear"].ToString() + "年";
						int count = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=10 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["国家级"] = count;
						num2 += count;
						int count2 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=20 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["省、部委级"] = count2;
						num3 += count2;
						int count3 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=21 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["教育部"] = count3;
						num4 += count3;
						int count4 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=22 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["中央其他部委"] = count4;
						num5 += count4;
						int count5 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=23 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["省（自治区、直辖市）级"] = count5;
						num6 += count5;
						int count6 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=30 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and  (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["省部门级、地（市、州）级"] = count6;
						num7 += count6;
						int count7 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=31 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["省级教育行政部门"] = count7;
						num8 += count7;
						int count8 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=32 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["省级其他部门"] = count8;
						num9 += count8;
						int count9 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=33 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["地（市、州）级"] = count9;
						num10 += count9;
						int count10 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=40 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["地（市、州）部门级、县（区、旗）级"] = count10;
						num11 += count10;
						int count11 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=41 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["地（市、州）部门级、县（区、旗）级"] = count11;
						num12 += count11;
						int count12 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=42 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["地级其他部门"] = count12;
						num13 += count12;
						int count13 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=43 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["县级"] = count13;
						num14 += count13;
						int count14 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=44 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["县部门级、乡（镇）级"] = count14;
						num15 += count14;
						int count15 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=51 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["县级教育行政部门"] = count15;
						num16 += count15;
						int count16 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=52 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["县级其他部门"] = count16;
						num17 += count16;
						int count17 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=53 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["乡（镇）级"] = count17;
						num18 += count17;
						int count18 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=60 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["学校级"] = count18;
						num19 += count18;
						int count19 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=70 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["国际"] = count19;
						num20 += count19;
						int count20 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new object[]
						{
							"LeveCode=99 and year(AwardsDate)=",
							dataRow2["AwardsYear"],
							" and (columnId=",
							dataRow["columnId"].ToString(),
							" or columnPath like '",
							dataRow["columnPath"].ToString(),
							"|%')",
							strWhere
						}), null);
						dataRow3["其他"] = count20;
						num21 += count20;
						dataRow3["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
						dataTable.Rows.Add(dataRow3);
					}
					goto IL_1B80;
				}
			}
			foreach (object obj2 in this.bllArea.GetList(text2).Tables[0].Rows)
			{
				DataRow dataRow4 = (DataRow)obj2;
				DataRow dataRow5 = dataTable.NewRow();
				dataRow5[0] = dataRow4["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=10 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["国家级"] = count;
				num2 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=20 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["省、部委级"] = count2;
				num3 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=21 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["教育部"] = count3;
				num4 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=22 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["中央其他部委"] = count4;
				num5 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=23 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["省（自治区、直辖市）级"] = count5;
				num6 += count5;
				int count6 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=30 and  (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["省部门级、地（市、州）级"] = count6;
				num7 += count6;
				int count7 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=31 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["省级教育行政部门"] = count7;
				num8 += count7;
				int count8 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=32 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["省级其他部门"] = count8;
				num9 += count8;
				int count9 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=33 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["地（市、州）级"] = count9;
				num10 += count9;
				int count10 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=40 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["地（市、州）部门级、县（区、旗）级"] = count10;
				num11 += count10;
				int count11 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=41 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["地（市、州）部门级、县（区、旗）级"] = count11;
				num12 += count11;
				int count12 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=42 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["地级其他部门"] = count12;
				num13 += count12;
				int count13 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=43 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["县级"] = count13;
				num14 += count13;
				int count14 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=44 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["县部门级、乡（镇）级"] = count14;
				num15 += count14;
				int count15 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=51 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["县级教育行政部门"] = count15;
				num16 += count15;
				int count16 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=52 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["县级其他部门"] = count16;
				num17 += count16;
				int count17 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=53 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["乡（镇）级"] = count17;
				num18 += count17;
				int count18 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=60 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["学校级"] = count18;
				num19 += count18;
				int count19 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=70 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["国际"] = count19;
				num20 += count19;
				int count20 = GetRecordByPageOrder.GetCount("JC_StudentHonors", string.Concat(new string[]
				{
					"LeveCode=99 and (columnId=",
					dataRow4["columnId"].ToString(),
					" or columnPath like '",
					dataRow4["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow5["其他"] = count20;
				num21 += count20;
				dataRow5["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
				dataTable.Rows.Add(dataRow5);
			}
			IL_1B80:
			DataRow dataRow6 = dataTable.NewRow();
			num += num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21;
			dataRow6[0] = "合计";
			dataRow6["国家级"] = num2;
			dataRow6["省、部委级"] = num3;
			dataRow6["教育部"] = num4;
			dataRow6["中央其他部委"] = num5;
			dataRow6["省（自治区、直辖市）级"] = num6;
			dataRow6["省部门级、地（市、州）级"] = num7;
			dataRow6["省级教育行政部门"] = num8;
			dataRow6["省级其他部门"] = num9;
			dataRow6["地（市、州）级"] = num10;
			dataRow6["地（市、州）部门级、县（区、旗）级"] = num11;
			dataRow6["地级教育行政部门"] = num12;
			dataRow6["地级其他部门"] = num13;
			dataRow6["县级"] = num14;
			dataRow6["县部门级、乡（镇）级"] = num15;
			dataRow6["县级教育行政部门"] = num16;
			dataRow6["县级其他部门"] = num17;
			dataRow6["乡（镇）级"] = num18;
			dataRow6["学校级"] = num19;
			dataRow6["国际"] = num20;
			dataRow6["其他"] = num21;
			dataRow6["小计"] = num;
			dataTable.Rows.Add(dataRow6);
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (dataTable.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "获奖级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "获奖级别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00078B1C File Offset: 0x00076D1C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00078B2A File Offset: 0x00076D2A
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00078B32 File Offset: 0x00076D32
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x04000AFB RID: 2811
		private YunEdu.Model.BM_Areas modelAreaSelect;

		// Token: 0x04000AFC RID: 2812
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000AFD RID: 2813
		private string strWhere = "";

		// Token: 0x04000AFE RID: 2814
		protected HtmlForm form1;

		// Token: 0x04000AFF RID: 2815
		protected Panel pnlTips;

		// Token: 0x04000B00 RID: 2816
		protected DropDownList S1;

		// Token: 0x04000B01 RID: 2817
		protected DropDownList S2;

		// Token: 0x04000B02 RID: 2818
		protected DropDownList S3;

		// Token: 0x04000B03 RID: 2819
		protected DropDownList ddlChildSchool;

		// Token: 0x04000B04 RID: 2820
		protected Button btnSearch;

		// Token: 0x04000B05 RID: 2821
		protected HiddenField hdSchoolId;

		// Token: 0x04000B06 RID: 2822
		protected GridView GridView1;

		// Token: 0x04000B07 RID: 2823
		protected HyperLink hlDownload;

		// Token: 0x04000B08 RID: 2824
		protected Label lblMessage;
	}
}
