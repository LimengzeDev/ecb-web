using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000124 RID: 292
	public class A_teacher_research_levelYear : AdminCommonJC
	{
		// Token: 0x060007CC RID: 1996 RVA: 0x000AD354 File Offset: 0x000AB554
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["Id"] != null)
			{
				this._id = base.Request.QueryString["Id"].ToString();
			}
			if (base.Request.QueryString["areaColumnId"] != null)
			{
				this._areaColumnId = base.Request.QueryString["areaColumnId"].ToString();
				this.hdSchoolId.Value = this._areaColumnId;
			}
			if (this.hdSchoolId.Value.Equals("0"))
			{
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					bm_Areas = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas != null)
					{
						if (bm_Areas.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hdSchoolId.Value = bm_Areas.ColumnID.ToString();
					}
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000AD614 File Offset: 0x000AB814
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = base.modelAreaUser;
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

		// Token: 0x060007CE RID: 1998 RVA: 0x000ADAA0 File Offset: 0x000ABCA0
		private void BindGridview(string strWhere)
		{
			if (this.modelAreaSelect.ColumnPath != null)
			{
				string text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "科研年度统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				string text2 = base.Server.MapPath(text);
				if (File.Exists(text2) && strWhere.Equals("") && this.modelAreaSelect.ColumnID == base.modelAreaUser.ColumnID)
				{
					int num = 0;
					DataTable excelData = DataToExcel.getExcelData(text2, out num);
					this.GridView1.DataSource = excelData;
					this.GridView1.DataBind();
					this.hlDownload.Text = "科研年度统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
					this.hlDownload.NavigateUrl = text;
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("项目");
				string text3 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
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
				int num22 = 0;
				if (this.bllArea.GetList(text3).Tables[0].Rows.Count == 1)
				{
					if (this.bllArea.GetList("ColumnId=" + this.hdSchoolId.Value).Tables[0].Rows.Count < 1)
					{
						return;
					}
					DataRow dataRow = this.bllArea.GetList("ColumnId=" + this.hdSchoolId.Value).Tables[0].Rows[0];
					DataSet model = GetRecordByPageOrder.GetModel("JC_TeacherResearchs", "DISTINCT year(AwardsDate) as AwardsYear", string.Concat(new string[]
					{
						"(columnId=",
						dataRow["columnId"].ToString(),
						" or columnPath like '",
						dataRow["columnPath"].ToString(),
						"|%')  and AwardsDate is not null ",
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
							int count = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='10' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["国家级"] = count;
							num3 += count;
							int count2 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='20' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["省、部委级"] = count2;
							num4 += count2;
							int count3 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='21' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["教育部"] = count3;
							num5 += count3;
							int count4 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='22' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["中央其他部委"] = count4;
							num6 += count4;
							int count5 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='23' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								"and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["省（自治区、直辖市）级"] = count5;
							num7 += count5;
							int count6 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='30' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["省部门级、地（市、州）级"] = count6;
							num8 += count6;
							int count7 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='31' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["省级教育行政部门"] = count7;
							num9 += count7;
							int count8 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='32' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["省级其他部门"] = count8;
							num10 += count8;
							int count9 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='33' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["地（市、州）级"] = count9;
							num11 += count9;
							int count10 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='40' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["地（市、州）部门级、县（区、旗）级"] = count10;
							num12 += count10;
							int count11 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='41' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["地级教育行政部门"] = count11;
							num13 += count11;
							int count12 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								"LeveCode='42' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								"  and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["地级其他部门"] = count12;
							num14 += count12;
							int count13 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='43' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["县级"] = count13;
							num15 += count13;
							int count14 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='50' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["县部门级、乡（镇）级"] = count14;
							num16 += count14;
							int count15 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='51' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["县级教育行政部门"] = count15;
							num17 += count15;
							int count16 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='52' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["县级其他部门"] = count16;
							num18 += count16;
							int count17 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='53' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["乡（镇）级"] = count17;
							num19 += count17;
							int count18 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='60' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["学校级"] = count18;
							num20 += count18;
							int count19 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='70' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["国际"] = count19;
							num21 += count19;
							int count20 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new object[]
							{
								" LeveCode='99' and year(AwardsDate)=",
								dataRow2["AwardsYear"],
								" and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
							dataRow3["其他"] = count20;
							num22 += count20;
							dataRow3["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
							dataTable.Rows.Add(dataRow3);
						}
						goto IL_1BE0;
					}
				}
				foreach (object obj2 in this.bllArea.GetList(0, text3, "columnOrder asc").Tables[0].Rows)
				{
					DataRow dataRow4 = (DataRow)obj2;
					DataRow dataRow5 = dataTable.NewRow();
					dataRow5[0] = dataRow4["areaname"].ToString();
					int count = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='10' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["国家级"] = count;
					num3 += count;
					int count2 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='20' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["省、部委级"] = count2;
					num4 += count2;
					int count3 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='21' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["教育部"] = count3;
					num5 += count3;
					int count4 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='22' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["中央其他部委"] = count4;
					num6 += count4;
					int count5 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='23' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["省（自治区、直辖市）级"] = count5;
					num7 += count5;
					int count6 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='30' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["省部门级、地（市、州）级"] = count6;
					num8 += count6;
					int count7 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='31' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["省级教育行政部门"] = count7;
					num9 += count7;
					int count8 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='32' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["省级其他部门"] = count8;
					num10 += count8;
					int count9 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='33' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["地（市、州）级"] = count9;
					num11 += count9;
					int count10 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='40' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["地（市、州）部门级、县（区、旗）级"] = count10;
					num12 += count10;
					int count11 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='41' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["地级教育行政部门"] = count11;
					num13 += count11;
					int count12 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						"LeveCode='42' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["地级其他部门"] = count12;
					num14 += count12;
					int count13 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='43' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["县级"] = count13;
					num15 += count13;
					int count14 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='50' and  (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["县部门级、乡（镇）级"] = count14;
					num16 += count14;
					int count15 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='51' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["县级教育行政部门"] = count15;
					num17 += count15;
					int count16 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='52' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["县级其他部门"] = count16;
					num18 += count16;
					int count17 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='53' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["乡（镇）级"] = count17;
					num19 += count17;
					int count18 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='60' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["学校级"] = count18;
					num20 += count18;
					int count19 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='70' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["国际"] = count19;
					num21 += count19;
					int count20 = GetRecordByPageOrder.GetCount("JC_TeacherResearchs", string.Concat(new string[]
					{
						" LeveCode='99' and (columnId=",
						dataRow4["columnId"].ToString(),
						" or columnPath like '",
						dataRow4["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow5["其他"] = count20;
					num22 += count20;
					dataRow5["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
					dataTable.Rows.Add(dataRow5);
				}
				IL_1BE0:
				DataRow dataRow6 = dataTable.NewRow();
				num2 += num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21 + num22;
				dataRow6[0] = "合计";
				dataRow6["国家级"] = num3;
				dataRow6["省、部委级"] = num4;
				dataRow6["教育部"] = num5;
				dataRow6["中央其他部委"] = num6;
				dataRow6["省（自治区、直辖市）级"] = num7;
				dataRow6["省部门级、地（市、州）级"] = num8;
				dataRow6["省级教育行政部门"] = num9;
				dataRow6["省级其他部门"] = num10;
				dataRow6["地（市、州）级"] = num11;
				dataRow6["地（市、州）部门级、县（区、旗）级"] = num12;
				dataRow6["地级教育行政部门"] = num13;
				dataRow6["地级其他部门"] = num14;
				dataRow6["县级"] = num15;
				dataRow6["县部门级、乡（镇）级"] = num16;
				dataRow6["县级教育行政部门"] = num17;
				dataRow6["县级其他部门"] = num18;
				dataRow6["乡（镇）级"] = num19;
				dataRow6["学校级"] = num20;
				dataRow6["国际"] = num21;
				dataRow6["其他"] = num22;
				dataRow6["小计"] = num2;
				dataTable.Rows.Add(dataRow6);
				this.GridView1.DataSource = dataTable;
				this.GridView1.DataBind();
				if (dataTable.Rows.Count > 0)
				{
					if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
					{
						text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "科研级别统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
					}
					dataTable = dataTable.DefaultView.ToTable();
					string rootPath = base.Server.MapPath("/");
					DataToExcel.ExportEasy(dataTable, "", text, rootPath);
					this.hlDownload.Text = "科研级别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
					this.hlDownload.NavigateUrl = text;
				}
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000AF988 File Offset: 0x000ADB88
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x000AF996 File Offset: 0x000ADB96
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000AF99E File Offset: 0x000ADB9E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x000AF9AC File Offset: 0x000ADBAC
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000AF9BA File Offset: 0x000ADBBA
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x000AF9C8 File Offset: 0x000ADBC8
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000AF9D6 File Offset: 0x000ADBD6
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x000AF9E4 File Offset: 0x000ADBE4
		protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"admin_UserInfo_show.aspx?id=",
				this.GridView1.DataKeys[e.NewEditIndex].Value.ToString(),
				"&returnurl=",
				base.Request.Url.ToString(),
				"&strwhere=",
				DESEncrypt.Encrypt(this.GetStrWhere())
			}));
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000AFA68 File Offset: 0x000ADC68
		private string GetUserRole()
		{
			string result = "";
			if (base.User.IsInRole("Visitors"))
			{
				result = "Visitors";
			}
			if (base.User.IsInRole("Teacher"))
			{
				result = "Teacher";
			}
			if (base.User.IsInRole("SchoolAdmin"))
			{
				result = "SchoolAdmin";
			}
			if (base.User.IsInRole("CountyAdmin"))
			{
				result = "CountyAdmin";
			}
			if (base.User.IsInRole("CityAdmin"))
			{
				result = "CityAdmin";
			}
			if (base.User.IsInRole("ProvinceAdmin"))
			{
				result = "ProvinceAdmin";
			}
			if (base.User.IsInRole("Administrator"))
			{
				result = "Administrator";
			}
			return result;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x000AFB24 File Offset: 0x000ADD24
		public bool CheckLabelDisplay(string role, string depth)
		{
			if (role.Equals("SchoolAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return false;
					}
				}
				return false;
			}
			if (role.Equals("CountyAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				return false;
			}
			if (role.Equals("CityAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return true;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				return false;
			}
			return !role.Equals("Teacher");
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000AFC0A File Offset: 0x000ADE0A
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000EBF RID: 3775
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000EC0 RID: 3776
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000EC1 RID: 3777
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000EC2 RID: 3778
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000EC3 RID: 3779
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000EC4 RID: 3780
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000EC5 RID: 3781
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000EC6 RID: 3782
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000EC7 RID: 3783
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000EC8 RID: 3784
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000EC9 RID: 3785
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000ECA RID: 3786
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000ECB RID: 3787
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000ECC RID: 3788
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000ECD RID: 3789
		private string _id = "";

		// Token: 0x04000ECE RID: 3790
		private string _openWebFileServerUrl = "";

		// Token: 0x04000ECF RID: 3791
		private string _areaColumnId = "0";

		// Token: 0x04000ED0 RID: 3792
		private string strWhere = "";

		// Token: 0x04000ED1 RID: 3793
		protected HtmlForm form1;

		// Token: 0x04000ED2 RID: 3794
		protected DropDownList ddlPageSize;

		// Token: 0x04000ED3 RID: 3795
		protected DropDownList S1;

		// Token: 0x04000ED4 RID: 3796
		protected DropDownList S2;

		// Token: 0x04000ED5 RID: 3797
		protected DropDownList S3;

		// Token: 0x04000ED6 RID: 3798
		protected DropDownList ddlChildSchool;

		// Token: 0x04000ED7 RID: 3799
		protected Button btnSearch;

		// Token: 0x04000ED8 RID: 3800
		protected HiddenField hdSchoolId;

		// Token: 0x04000ED9 RID: 3801
		protected GridView GridView1;

		// Token: 0x04000EDA RID: 3802
		protected HyperLink hlDownload;

		// Token: 0x04000EDB RID: 3803
		protected Label lblMessage;
	}
}
