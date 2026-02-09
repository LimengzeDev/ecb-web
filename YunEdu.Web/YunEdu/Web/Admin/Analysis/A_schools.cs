using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x0200010F RID: 271
	public class A_schools : AdminCommonJC
	{
		// Token: 0x06000731 RID: 1841 RVA: 0x0009B428 File Offset: 0x00099628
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
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			if (!this.hdSchoolId.Value.Equals("0"))
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect != null)
				{
					string[] array = this.modelAreaSelect.ColumnPath.Split(new char[]
					{
						'|'
					});
					if (this.modelAreaSelect.ColumnDepth == 2 && !string.IsNullOrEmpty(array[1]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, "", true, "==选择县区==");
					}
					if (this.modelAreaSelect.ColumnDepth == 3 && !string.IsNullOrEmpty(array[2]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
						bm_Areas = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, "", true, "==选择学校==");
						}
					}
					if (this.modelAreaSelect.ColumnDepth == 4 && !string.IsNullOrEmpty(array[3]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
						bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas2 != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas2.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, array[3], true, "==选择学校==");
						}
					}
					if (this.modelAreaSelect.ColumnDepth >= 5 && !string.IsNullOrEmpty(array[4]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
						bm_Areas3 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas3 != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas3.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, array[4], true, "==选择学校==");
						}
					}
				}
			}
			if (!this.Page.IsPostBack)
			{
				this.InitControls();
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas4 = new YunEdu.Model.BM_Areas();
					bm_Areas4 = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas4 != null)
					{
						if (bm_Areas4.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas4.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas4.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hdSchoolId.Value = bm_Areas4.ColumnID.ToString();
					}
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0009B9D8 File Offset: 0x00099BD8
		private void InitControls()
		{
			switch (base.modelAreaUser.ColumnDepth)
			{
			case 1:
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, "", true, "==选择地市==");
				return;
			case 2:
				this.S1.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, base.modelAreaUser.ColumnID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + base.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
				return;
			case 3:
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, base.modelAreaUser.ParentID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + base.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, base.modelAreaUser.ColumnID.ToString(), true, "请选择县区");
				if (!this.hdSchoolId.Value.Equals(base.modelAreaUser.ColumnID.ToString()))
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "columnpath like '" + base.modelAreaUser.ColumnPath + "|%' and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.S3, this.hdSchoolId.Value, true, "==选择学校==");
					return;
				}
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "columnpath like '" + base.modelAreaUser.ColumnPath + "|%' and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.S3, "", true, "==选择学校==");
				return;
			case 4:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = true;
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = this.bllArea.GetModel(int.Parse(base.modelAreaUser.ParentID.ToString()));
				if (bm_Areas != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas.ParentID.ToString(), true, "==选择地市==");
				}
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, base.modelAreaUser.ParentID.ToString(), true, "请选择县区");
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", string.Concat(new string[]
				{
					"(columnId=",
					base.modelAreaUser.ColumnID.ToString(),
					" or columnpath like '",
					base.modelAreaUser.ColumnPath,
					"|%')  and IsDelete=0"
				}), "customOrderId asc,ColumnOrder asc", this.S3, this.hdSchoolId.Value, false, "==选择学校==");
				return;
			}
			case 5:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				string[] array = base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				});
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
				if (bm_Areas2 != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas2.ParentID.ToString(), true, "==选择地市==");
					this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas2.ParentID.ToString() + " and IsDelete=0 ", 3, this.S2, bm_Areas2.ColumnID.ToString(), true, "请选择县区");
				}
				this.bllArea.BindColumnList("parentId=" + base.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 4, this.S3, base.modelAreaUser.ColumnID.ToString(), true, "请选择学校");
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0009BF20 File Offset: 0x0009A120
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "学校信息统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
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
				text2 = "ParentId=" + this.modelAreaSelect.ColumnID.ToString();
			}
			dataTable.Columns.Add("幼儿园");
			dataTable.Columns.Add("小学");
			dataTable.Columns.Add("小学教学点");
			dataTable.Columns.Add("其他学校附设小学班");
			dataTable.Columns.Add("一贯制学校小学部");
			dataTable.Columns.Add("小学附设特教班");
			dataTable.Columns.Add("初级中学");
			dataTable.Columns.Add("高级中学");
			dataTable.Columns.Add("完全中学");
			dataTable.Columns.Add("职业中学");
			dataTable.Columns.Add("其他学校附设中学班");
			dataTable.Columns.Add("一贯制学校");
			dataTable.Columns.Add("独立设置学前班");
			dataTable.Columns.Add("独立设置的少数民族小");
			dataTable.Columns.Add("独立设置的少数民族幼");
			dataTable.Columns.Add("盲人学校");
			dataTable.Columns.Add("聋人学校");
			dataTable.Columns.Add("弱智学校");
			dataTable.Columns.Add("其他学校");
			dataTable.Columns.Add("其它");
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
			foreach (object obj in this.bllArea.GetList(0, text2, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='幼儿园' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["幼儿园"] = count;
				num2 += count;
				int count2 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='小学' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["小学"] = count2;
				num3 += count2;
				int count3 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='小学教学点'  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["小学教学点"] = count3;
				num4 += count3;
				int count4 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='其他学校附设小学班' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["其他学校附设小学班"] = count4;
				num5 += count4;
				int count5 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='一贯制学校小学部' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["一贯制学校小学部"] = count5;
				num6 += count5;
				int count6 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='小学附设特教班' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["小学附设特教班"] = count6;
				num7 += count6;
				int count7 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='初级中学'  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["初级中学"] = count7;
				num8 += count7;
				int count8 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='高级中学' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["高级中学"] = count8;
				num9 += count8;
				int count9 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='完全中学' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["完全中学"] = count9;
				num10 += count9;
				int count10 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='职业中学' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["职业中学"] = count10;
				num11 += count10;
				int count11 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='其他学校附设中学班' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["其他学校附设中学班"] = count11;
				num12 += count11;
				int count12 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='一贯制学校' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["一贯制学校"] = count12;
				num13 += count12;
				int count13 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='独立设置学前班' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["独立设置学前班"] = count13;
				num14 += count13;
				int count14 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='独立设置的少数民族小' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["独立设置的少数民族小"] = count14;
				num15 += count14;
				int count15 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='独立设置的少数民族幼' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["独立设置的少数民族幼"] = count15;
				num16 += count15;
				int count16 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='盲人学校' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["盲人学校"] = count16;
				num17 += count16;
				int count17 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='聋人学校' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["聋人学校"] = count17;
				num18 += count17;
				int count18 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='弱智学校' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["弱智学校"] = count18;
				num19 += count18;
				int count19 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='其他学校' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["其他学校"] = count19;
				num20 += count19;
				int count20 = GetRecordByPageOrder.GetCount("BM_Areas", string.Concat(new string[]
				{
					"IsSchool=1 and IsDelete=0 and ColumnDepth>=4 and SchoolPeriod='其它' and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["其它"] = count20;
				num21 += count20;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + count12 + count13 + count14 + count15 + count16 + count17 + count18 + count19 + count20;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			num += num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21;
			dataRow3[0] = "合计";
			dataRow3["幼儿园"] = num2;
			dataRow3["小学"] = num3;
			dataRow3["小学教学点"] = num4;
			dataRow3["其他学校附设小学班"] = num5;
			dataRow3["一贯制学校小学部"] = num6;
			dataRow3["小学附设特教班"] = num7;
			dataRow3["初级中学"] = num8;
			dataRow3["高级中学"] = num9;
			dataRow3["完全中学"] = num10;
			dataRow3["职业中学"] = num11;
			dataRow3["其他学校附设中学班"] = num12;
			dataRow3["一贯制学校"] = num13;
			dataRow3["独立设置学前班"] = num14;
			dataRow3["独立设置的少数民族小"] = num15;
			dataRow3["独立设置的少数民族幼"] = num16;
			dataRow3["盲人学校"] = num17;
			dataRow3["聋人学校"] = num18;
			dataRow3["弱智学校"] = num19;
			dataRow3["其他学校"] = num20;
			dataRow3["其它"] = num21;
			dataRow3["小计"] = num;
			dataTable.Rows.Add(dataRow3);
			if (this.chxIsGraphic.Checked)
			{
				if (dataTable.Columns.IndexOf("小计") > 0)
				{
					dataTable.Columns.Remove("小计");
				}
				if (dataTable.Rows[dataTable.Rows.Count - 1]["项目"].ToString() == "合计")
				{
					dataTable.Rows.RemoveAt(dataTable.Rows.Count - 1);
				}
				this.container.Visible = true;
				this.GridView1.Style["display"] = "none";
			}
			else
			{
				this.GridView1.Style["display"] = "table";
				this.container.Visible = false;
			}
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (dataTable.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectory(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.images) + "学校信息统计结果" + DateTime.Now.ToString("yyyyHHddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "学校信息统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0009D050 File Offset: 0x0009B250
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0009D05E File Offset: 0x0009B25E
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0009D066 File Offset: 0x0009B266
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0009D074 File Offset: 0x0009B274
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0009D082 File Offset: 0x0009B282
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0009D090 File Offset: 0x0009B290
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0009D09E File Offset: 0x0009B29E
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0009D0AC File Offset: 0x0009B2AC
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

		// Token: 0x0600073C RID: 1852 RVA: 0x0009D130 File Offset: 0x0009B330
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

		// Token: 0x0600073D RID: 1853 RVA: 0x0009D1EC File Offset: 0x0009B3EC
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

		// Token: 0x0600073E RID: 1854 RVA: 0x0009D2D2 File Offset: 0x0009B4D2
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000D7B RID: 3451
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000D7C RID: 3452
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000D7D RID: 3453
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000D7E RID: 3454
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000D7F RID: 3455
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000D80 RID: 3456
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000D81 RID: 3457
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000D82 RID: 3458
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000D83 RID: 3459
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000D84 RID: 3460
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000D85 RID: 3461
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000D86 RID: 3462
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000D87 RID: 3463
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000D88 RID: 3464
		private string _id = "";

		// Token: 0x04000D89 RID: 3465
		private string _openWebFileServerUrl = "";

		// Token: 0x04000D8A RID: 3466
		private string _areaColumnId = "0";

		// Token: 0x04000D8B RID: 3467
		private string strWhere = "";

		// Token: 0x04000D8C RID: 3468
		protected HtmlForm form1;

		// Token: 0x04000D8D RID: 3469
		protected Panel pnlTips;

		// Token: 0x04000D8E RID: 3470
		protected DropDownList ddlPageSize;

		// Token: 0x04000D8F RID: 3471
		protected DropDownList S1;

		// Token: 0x04000D90 RID: 3472
		protected DropDownList S2;

		// Token: 0x04000D91 RID: 3473
		protected DropDownList S3;

		// Token: 0x04000D92 RID: 3474
		protected HiddenField hdSchoolId;

		// Token: 0x04000D93 RID: 3475
		protected CheckBox chxIsGraphic;

		// Token: 0x04000D94 RID: 3476
		protected Button btnSearch;

		// Token: 0x04000D95 RID: 3477
		protected GridView GridView1;

		// Token: 0x04000D96 RID: 3478
		protected HtmlGenericControl container;

		// Token: 0x04000D97 RID: 3479
		protected HyperLink hlDownload;

		// Token: 0x04000D98 RID: 3480
		protected Label lblMessage;
	}
}
