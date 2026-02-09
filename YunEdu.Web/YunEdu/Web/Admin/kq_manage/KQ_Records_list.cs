using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x020001C2 RID: 450
	public class KQ_Records_list : AdminCommonJC
	{
		// Token: 0x06000D13 RID: 3347 RVA: 0x0011BCA1 File Offset: 0x00119EA1
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!this.Page.IsPostBack)
			{
				this.GetDepts();
				this.BindData();
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0011BCBC File Offset: 0x00119EBC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0011BCC8 File Offset: 0x00119EC8
		private void GetDepts()
		{
			string text = base.modelAreaUser.ColumnID.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
				DataSet list = jc_Department.GetList(0, "ColumnId=" + text, "OrderId");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						for (int i = 1; i < int.Parse(dataRow["DeptDepth"].ToString()); i++)
						{
							dataRow["DeptName"] = "---" + dataRow["DeptName"].ToString();
						}
					}
					GetRecordByPageOrder.BindDropDownList(this.ddlDepts, list.Tables[0], "", "DeptName", "ID", "请选择", "");
				}
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0011BE18 File Offset: 0x0011A018
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (!string.IsNullOrEmpty(this.ddlDepts.SelectedValue))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.DeptId=" + this.ddlDepts.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtBeginDate.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.kq_time >= convert(datetime,'" + this.txtBeginDate.Text.Trim() + "')");
			}
			if (!string.IsNullOrEmpty(this.txtEndDate.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.kq_time <= convert(datetime,'" + this.txtEndDate.Text.Trim() + "')");
			}
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				if (base.modelAreaUser.DeptId != null && base.modelAreaUser.DeptId.Value > 0)
				{
					stringBuilder.Append(" f.AreaName like '" + DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()) + "%'");
				}
				else
				{
					stringBuilder.Append(" f.TName like '" + DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()) + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0011BFF0 File Offset: 0x0011A1F0
		public void BindData()
		{
			string where = this.GetWhere();
			string text = "kq_records a inner join Site_Dictionary b on a.kq_status=b.DictValue and b.DictTypeId=71 inner join Site_Dictionary c on a.kq_typeCode=c.DictValue and c.DictTypeId=69 inner join BM_Areas d on a.ColumnId=d.ColumnId left join JC_Department e on a.DeptId=e.ID";
			if (base.modelAreaUser.DeptId != null && base.modelAreaUser.DeptId.Value > 0)
			{
				text += " left join BM_Areas f on a.UserId=f.UserId";
			}
			else
			{
				text += " left join userinfos f on a.UserId=f.UserId";
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DictText as kq_status_name,c.DictText as kq_type,d.AreaName,e.DeptName", where, "kq_time Desc", null);
			this.gvKQ_Records.DataSource = list;
			this.gvKQ_Records.DataBind();
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0011C0A4 File Offset: 0x0011A2A4
		private string GetWeekId()
		{
			string text = DateTime.Now.DayOfWeek.ToString();
			string result = string.Empty;
			string key;
			switch (key = text)
			{
			case "Monday":
				result = "1";
				break;
			case "Tuesday":
				result = "2";
				break;
			case "Wednesday":
				result = "3";
				break;
			case "Thursday":
				result = "4";
				break;
			case "Friday":
				result = "5";
				break;
			case "Saturday":
				result = "6";
				break;
			case "Sunday":
				result = "7";
				break;
			}
			return result;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0011C1B0 File Offset: 0x0011A3B0
		private bool CompareTime(DateTime firstTime, DateTime secondTime)
		{
			TimeSpan timeSpan = firstTime - secondTime;
			if (timeSpan.Hours < 0)
			{
				return true;
			}
			if (timeSpan.Hours > 0)
			{
				return false;
			}
			if (timeSpan.Hours == 0)
			{
				if (timeSpan.Minutes < 0)
				{
					return true;
				}
				if (timeSpan.Minutes > 0)
				{
					return false;
				}
				if (timeSpan.Minutes == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0011C20C File Offset: 0x0011A40C
		private bool SetKQ_Status(DataTable config, DateTime kq_time, YunEdu.Model.KQ_Records model)
		{
			bool flag = false;
			int num = 0;
			config.DefaultView.RowFilter = "TimeSection=1";
			DataView defaultView = config.DefaultView.ToTable().DefaultView;
			if (defaultView.Count > 0)
			{
				flag = true;
				num++;
			}
			config.DefaultView.RowFilter = "TimeSection=2";
			DataView defaultView2 = config.DefaultView.ToTable().DefaultView;
			if (defaultView2.Count > 0)
			{
				if (!flag)
				{
					return false;
				}
				flag = false;
				num++;
			}
			config.DefaultView.RowFilter = "TimeSection=3";
			DataView defaultView3 = config.DefaultView.ToTable().DefaultView;
			if (defaultView3.Count > 0)
			{
				if (flag)
				{
					return false;
				}
				flag = true;
				num++;
			}
			config.DefaultView.RowFilter = "TimeSection=4";
			DataView defaultView4 = config.DefaultView.ToTable().DefaultView;
			if (defaultView4.Count > 0)
			{
				if (!flag)
				{
					return false;
				}
				flag = false;
				num++;
			}
			config.DefaultView.RowFilter = "TimeSection=5";
			DataView defaultView5 = config.DefaultView.ToTable().DefaultView;
			if (defaultView5.Count > 0)
			{
				if (flag)
				{
					return false;
				}
				flag = true;
				num++;
			}
			config.DefaultView.RowFilter = "TimeSection=6";
			DataView defaultView6 = config.DefaultView.ToTable().DefaultView;
			if (defaultView6.Count > 0)
			{
				if (!flag)
				{
					return false;
				}
				num++;
			}
			if (num % 2 != 0)
			{
				return false;
			}
			DateTime d = DateTime.MinValue;
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			DateTime minValue = DateTime.MinValue;
			if (defaultView.Count > 0)
			{
				model.ColumnId = new int?(int.Parse(defaultView[0]["ColumnId"].ToString()));
				model.ColumnPath = defaultView[0]["ColumnPath"].ToString();
				if (defaultView[0]["DeptId"] != null && !string.IsNullOrEmpty(defaultView[0]["DeptId"].ToString()))
				{
					model.DeptId = new int?(int.Parse(defaultView[0]["DeptId"].ToString()));
					model.DeptPath = defaultView[0]["DeptPath"].ToString();
				}
				DateTime dateTime3 = DateTime.Parse(DateTime.Parse(defaultView[0]["StartTime"].ToString()).ToShortTimeString());
				d = dateTime3;
				DateTime dateTime4 = DateTime.Parse(DateTime.Parse(defaultView[0]["EndTime"].ToString()).ToShortTimeString());
				dateTime = dateTime4;
				if (kq_time <= dateTime4)
				{
					model.KQ_TypeCode = "1";
					model.KQ_Status = "1";
					return true;
				}
			}
			if (defaultView2.Count > 0 && d != DateTime.MinValue && dateTime != DateTime.MinValue && kq_time > dateTime)
			{
				DateTime t = DateTime.Parse(DateTime.Parse(defaultView2[0]["StartTime"].ToString()).ToShortTimeString());
				DateTime dateTime5 = DateTime.Parse(DateTime.Parse(defaultView2[0]["EndTime"].ToString()).ToShortTimeString());
				if (kq_time <= dateTime5)
				{
					if (this.bllRecords.GetRecordCount(string.Format("kq_time< convert(datetime,'{0}') and UserId='{1}' and kq_typecode=1", kq_time.ToString(), base.UserId)) == 0)
					{
						model.KQ_TypeCode = "1";
						model.KQ_Status = "2";
						return true;
					}
					if (kq_time >= t)
					{
						model.KQ_TypeCode = "2";
						model.KQ_Status = "1";
						return true;
					}
					model.KQ_TypeCode = "2";
					model.KQ_Status = "3";
					return true;
				}
				else
				{
					dateTime2 = dateTime5;
					model.KQ_TypeCode = "2";
					model.KQ_Status = "1";
				}
			}
			if (defaultView3.Count > 0)
			{
				model.KQ_TypeCode = null;
				model.KQ_Status = null;
				model.ColumnId = new int?(int.Parse(defaultView3[0]["ColumnId"].ToString()));
				model.ColumnPath = defaultView3[0]["ColumnPath"].ToString();
				if (defaultView3[0]["DeptId"] != null && !string.IsNullOrEmpty(defaultView[0]["DeptId"].ToString()))
				{
					model.DeptId = new int?(int.Parse(defaultView3[0]["DeptId"].ToString()));
					model.DeptPath = defaultView3[0]["DeptPath"].ToString();
				}
				DateTime dateTime6 = DateTime.Parse(DateTime.Parse(defaultView3[0]["StartTime"].ToString()).ToShortTimeString());
				d = dateTime6;
				DateTime dateTime7 = DateTime.Parse(DateTime.Parse(defaultView3[0]["EndTime"].ToString()).ToShortTimeString());
				dateTime = dateTime7;
				if (kq_time >= dateTime6 && kq_time <= dateTime7)
				{
					model.KQ_TypeCode = "1";
					model.KQ_Status = "1";
					return true;
				}
				if (kq_time >= dateTime2 && kq_time <= dateTime7)
				{
					if (dateTime2 != DateTime.MinValue && defaultView.Count > 0)
					{
						if (this.bllRecords.GetRecordCount(string.Format("kq_time between convert(datetime,'{0}') and convert(datetime,'{1}') and UserId='{2}' and kq_typecode=1", DateTime.Parse(DateTime.Now.ToShortDateString()), dateTime2, base.UserId)) == 0)
						{
							model.KQ_TypeCode = "1";
							model.KQ_Status = "1";
							return true;
						}
						model.KQ_TypeCode = "2";
						model.KQ_Status = "1";
						return true;
					}
					else
					{
						if (defaultView.Count > 0 && defaultView2.Count == 0)
						{
							return false;
						}
						model.KQ_TypeCode = "1";
						model.KQ_Status = "1";
						return true;
					}
				}
			}
			if (defaultView4.Count > 0 && d != DateTime.MinValue && dateTime != DateTime.MinValue)
			{
				DateTime t2 = DateTime.Parse(DateTime.Parse(defaultView4[0]["StartTime"].ToString()).ToShortTimeString());
				DateTime dateTime8 = DateTime.Parse(DateTime.Parse(defaultView4[0]["EndTime"].ToString()).ToShortTimeString());
				if (kq_time > dateTime)
				{
					if (kq_time <= dateTime8)
					{
						int recordCount;
						if (defaultView3.Count > 0 && defaultView.Count > 0)
						{
							recordCount = this.bllRecords.GetRecordCount(string.Format("kq_time between convert(datetime,'{0}') and convert(datetime,'{1}') and UserId='{2}' and kq_typecode=1", dateTime2, kq_time.ToString(), base.UserId));
						}
						else
						{
							recordCount = this.bllRecords.GetRecordCount(string.Format("kq_time < convert(datetime,'{0}') and UserId='{1}' and kq_typecode=1", kq_time.ToString(), base.UserId));
						}
						if (recordCount == 0)
						{
							model.KQ_TypeCode = "1";
							model.KQ_Status = "2";
							return true;
						}
						if (kq_time >= t2)
						{
							model.KQ_TypeCode = "2";
							model.KQ_Status = "1";
							return true;
						}
						model.KQ_TypeCode = "2";
						model.KQ_Status = "3";
						return true;
					}
					else
					{
						dateTime2 = dateTime8;
						model.KQ_TypeCode = "2";
						model.KQ_Status = "1";
					}
				}
				else if (dateTime2 == DateTime.MinValue)
				{
					model.KQ_TypeCode = "1";
					model.KQ_Status = "1";
					return true;
				}
			}
			if (defaultView5.Count > 0)
			{
				model.KQ_TypeCode = null;
				model.KQ_Status = null;
				model.ColumnId = new int?(int.Parse(defaultView5[0]["ColumnId"].ToString()));
				model.ColumnPath = defaultView5[0]["ColumnPath"].ToString();
				if (defaultView5[0]["DeptId"] != null && !string.IsNullOrEmpty(defaultView[0]["DeptId"].ToString()))
				{
					model.DeptId = new int?(int.Parse(defaultView5[0]["DeptId"].ToString()));
					model.DeptPath = defaultView5[0]["DeptPath"].ToString();
				}
				DateTime dateTime9 = DateTime.Parse(DateTime.Parse(defaultView5[0]["StartTime"].ToString()).ToShortTimeString());
				d = dateTime9;
				DateTime dateTime10 = DateTime.Parse(DateTime.Parse(defaultView5[0]["EndTime"].ToString()).ToShortTimeString());
				dateTime = dateTime10;
				if (kq_time >= dateTime9 && kq_time <= dateTime10)
				{
					model.KQ_TypeCode = "1";
					model.KQ_Status = "1";
					return true;
				}
				if (kq_time >= dateTime2 && kq_time <= dateTime10)
				{
					if (dateTime2 != DateTime.MinValue)
					{
						if (defaultView2.Count > 0)
						{
							DateTime dateTime11 = DateTime.Parse(DateTime.Parse(defaultView2[0]["EndTime"].ToString()).ToShortTimeString());
							DataSet list = this.bllRecords.GetList(0, string.Format("kq_time between convert(datetime,'{0}') and convert(datetime,'{1}') and UserId='{2}' and kq_typecode=1", dateTime11, kq_time, base.UserId), "kq_time desc");
							if (list == null || list.Tables.Count == 0 || list.Tables[0].Rows.Count == 0)
							{
								model.KQ_TypeCode = "1";
								model.KQ_Status = "1";
								return true;
							}
							model.KQ_TypeCode = "2";
							model.KQ_Status = "1";
							return true;
						}
						else
						{
							if (defaultView4.Count <= 0)
							{
								model.KQ_TypeCode = "1";
								model.KQ_Status = "1";
								return true;
							}
							DateTime.Parse(DateTime.Parse(defaultView4[0]["EndTime"].ToString()).ToShortTimeString());
							DataSet list2 = this.bllRecords.GetList(0, string.Format("kq_time between convert(datetime,'{0}') and convert(datetime,'{1}') and UserId='{2}' and kq_typecode=1", DateTime.Parse(DateTime.Now.ToShortDateString()), kq_time, base.UserId), "kq_time desc");
							if (list2 == null || list2.Tables.Count == 0 || list2.Tables[0].Rows.Count == 0)
							{
								model.KQ_TypeCode = "1";
								model.KQ_Status = "1";
								return true;
							}
							model.KQ_TypeCode = "2";
							model.KQ_Status = "1";
							return true;
						}
					}
					else
					{
						if (defaultView.Count > 0 && defaultView2.Count == 0 && defaultView4.Count == 0)
						{
							return false;
						}
						if (defaultView3.Count > 0 && defaultView4.Count == 0)
						{
							return false;
						}
						model.KQ_TypeCode = "1";
						model.KQ_Status = "1";
						return true;
					}
				}
			}
			if (defaultView6.Count > 0 && d != DateTime.MinValue && dateTime != DateTime.MinValue)
			{
				DateTime t3 = DateTime.Parse(DateTime.Parse(defaultView6[0]["StartTime"].ToString()).ToShortTimeString());
				DateTime t4 = DateTime.Parse(DateTime.Parse(defaultView6[0]["EndTime"].ToString()).ToShortTimeString());
				if (kq_time > dateTime)
				{
					if (kq_time <= t4)
					{
						int recordCount;
						if (defaultView5.Count > 0 && defaultView3.Count > 0)
						{
							recordCount = this.bllRecords.GetRecordCount(string.Format("kq_time between convert(datetime,'{0}') and convert(datetime,'{1}') and UserId='{2}' and kq_typecode=1", dateTime2, kq_time.ToString(), base.UserId));
						}
						else
						{
							recordCount = this.bllRecords.GetRecordCount(string.Format("kq_time < convert(datetime,'{0}') and UserId='{1}' and kq_typecode=1", kq_time.ToString(), base.UserId));
						}
						if (recordCount == 0)
						{
							model.KQ_TypeCode = "1";
							model.KQ_Status = "2";
							return true;
						}
						if (kq_time >= t3)
						{
							model.KQ_TypeCode = "2";
							model.KQ_Status = "1";
							return true;
						}
						model.KQ_TypeCode = "2";
						model.KQ_Status = "3";
						return true;
					}
					else
					{
						model.KQ_TypeCode = "2";
						model.KQ_Status = "1";
					}
				}
				else if (dateTime2 != DateTime.MinValue)
				{
					model.KQ_TypeCode = "1";
					model.KQ_Status = "1";
					return true;
				}
			}
			return true;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0011CF0C File Offset: 0x0011B10C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.KQ_Records kq_Records = new YunEdu.BLL.KQ_Records();
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvKQ_Records.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!kq_Records.Delete(new Guid(this.gvKQ_Records.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的项目！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0011CFFC File Offset: 0x0011B1FC
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.BindData();
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0011D00C File Offset: 0x0011B20C
		private void AddRecords(DateTime kq_time)
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			YunEdu.Model.KQ_Records kq_Records = new YunEdu.Model.KQ_Records();
			kq_Records.KQ_Time = new DateTime?(kq_time);
			kq_Records.UserId = new Guid(base.UserId);
			kq_Records.SchoolYear = jc_TermInfos.SchoolYear;
			kq_Records.TermID = jc_TermInfos.ID;
			string weekId = this.GetWeekId();
			int num = 0;
			DataSet list = this.bllConfigs.GetList("UserID='" + base.UserId + "' and WeekId=" + weekId);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				if (this.SetKQ_Status(list.Tables[0], kq_time, kq_Records) && !string.IsNullOrEmpty(kq_Records.KQ_Status) && this.bllRecords.Add(kq_Records))
				{
					num++;
				}
			}
			else
			{
				YunEdu.Model.BM_Areas modelByUserName = this.bllArea.GetModelByUserName(base.UserName);
				if (modelByUserName.DeptId != null && modelByUserName.DeptId.Value > 0)
				{
					list = this.bllConfigs.GetList(string.Concat(new object[]
					{
						"DeptId='",
						modelByUserName.DeptId,
						"' and WeekId=",
						weekId
					}));
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						if (this.SetKQ_Status(list.Tables[0], kq_time, kq_Records) && !string.IsNullOrEmpty(kq_Records.KQ_Status) && this.bllRecords.Add(kq_Records))
						{
							num++;
						}
					}
					else
					{
						list = this.bllConfigs.GetList("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and WeekId=" + weekId);
						if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0 && this.SetKQ_Status(list.Tables[0], kq_time, kq_Records) && !string.IsNullOrEmpty(kq_Records.KQ_Status) && this.bllRecords.Add(kq_Records))
						{
							num++;
						}
					}
				}
				else
				{
					YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
					DataSet list2 = jc_TeacherDept.GetList("TeacherNo='" + base.UserName + "'");
					if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
					{
						int num2 = 0;
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list = this.bllConfigs.GetList(string.Concat(new object[]
							{
								"DeptId='",
								dataRow["ID"],
								"' and WeekId=",
								weekId
							}));
							if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0 && this.SetKQ_Status(list.Tables[0], kq_time, kq_Records) && !string.IsNullOrEmpty(kq_Records.KQ_Status) && this.bllRecords.Add(kq_Records))
							{
								num++;
							}
						}
						if (num2 == 0)
						{
							list = this.bllConfigs.GetList("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and WeekId=" + weekId);
							if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0 && this.SetKQ_Status(list.Tables[0], kq_time, kq_Records) && !string.IsNullOrEmpty(kq_Records.KQ_Status) && this.bllRecords.Add(kq_Records))
							{
								num++;
							}
						}
					}
					else
					{
						if (base.modelAreaUser.IsSub != null && base.modelAreaUser.IsSub.Value == 1)
						{
							list = this.bllConfigs.GetList("ColumnId='" + base.modelAreaUser.ParentID.ToString() + "' and WeekId=" + weekId);
						}
						else
						{
							list = this.bllConfigs.GetList("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and WeekId=" + weekId);
						}
						if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0 && this.SetKQ_Status(list.Tables[0], kq_time, kq_Records) && !string.IsNullOrEmpty(kq_Records.KQ_Status) && this.bllRecords.Add(kq_Records))
						{
							num++;
						}
					}
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this, "考勤配置错误，请前往考勤配置管理进行确认！");
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0011D5C8 File Offset: 0x0011B7C8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0011D5D0 File Offset: 0x0011B7D0
		protected void gvKQ_Records_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblName") as Label;
				if (dataRowView != null && dataRowView["UserId"] != null && !string.IsNullOrEmpty(dataRowView["UserId"].ToString()))
				{
					label.Text = this.bllUsers.GetCName(new Guid(dataRowView["UserId"].ToString()));
				}
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0011D65F File Offset: 0x0011B85F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04001C36 RID: 7222
		private YunEdu.BLL.KQ_Records bllRecords = new YunEdu.BLL.KQ_Records();

		// Token: 0x04001C37 RID: 7223
		private YunEdu.BLL.KQ_Configs bllConfigs = new YunEdu.BLL.KQ_Configs();

		// Token: 0x04001C38 RID: 7224
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001C39 RID: 7225
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001C3A RID: 7226
		protected HtmlForm form1;

		// Token: 0x04001C3B RID: 7227
		protected Panel pnlButtons;

		// Token: 0x04001C3C RID: 7228
		protected Button btnOpen;

		// Token: 0x04001C3D RID: 7229
		protected Button btnDel;

		// Token: 0x04001C3E RID: 7230
		protected Button btnAdd;

		// Token: 0x04001C3F RID: 7231
		protected Panel pnlSearch;

		// Token: 0x04001C40 RID: 7232
		protected DropDownList ddlDepts;

		// Token: 0x04001C41 RID: 7233
		protected TextBox txtBeginDate;

		// Token: 0x04001C42 RID: 7234
		protected TextBox txtEndDate;

		// Token: 0x04001C43 RID: 7235
		protected TextBox txtName;

		// Token: 0x04001C44 RID: 7236
		protected Button btnSearch;

		// Token: 0x04001C45 RID: 7237
		protected GridView gvKQ_Records;

		// Token: 0x04001C46 RID: 7238
		protected Panel pnlPage;

		// Token: 0x04001C47 RID: 7239
		protected AspNetPager AspNetPager1;
	}
}
