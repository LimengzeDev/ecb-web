using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000AB RID: 171
	public class admin_infomation_change_exam : AdminCommon
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x0004B6DC File Offset: 0x000498DC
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
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (bm_Areas != null)
				{
					string[] array = bm_Areas.ColumnPath.Split(new char[]
					{
						'|'
					});
					if (bm_Areas.ColumnDepth == 2 && !string.IsNullOrEmpty(array[1]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, "", true, "==选择县区==");
					}
					if (bm_Areas.ColumnDepth == 3 && !string.IsNullOrEmpty(array[2]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
						bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas2 != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas2.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, "", true, "==选择学校==");
						}
					}
					if (bm_Areas.ColumnDepth == 4 && !string.IsNullOrEmpty(array[3]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
						bm_Areas3 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas3 != null)
						{
							if (base.modelAreaUser.ColumnDepth <= 3)
							{
								GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas3.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, array[3], false, "==选择学校==");
							}
							else
							{
								GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", string.Concat(new string[]
								{
									"(columnId=",
									base.modelAreaUser.ColumnID.ToString(),
									" or columnpath like '",
									base.modelAreaUser.ColumnPath,
									"|%')"
								}), "CusTomOrderId asc,ColumnOrder asc", this.S3, array[3], false, "==选择学校==");
							}
						}
					}
					if (bm_Areas.ColumnDepth >= 5 && !string.IsNullOrEmpty(array[4]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array[1] + " and IsDelete=0", "columnOrder asc", this.S2, array[2], true, "==选择县区==");
						YunEdu.Model.BM_Areas bm_Areas4 = new YunEdu.Model.BM_Areas();
						bm_Areas4 = this.bllArea.GetModel(int.Parse(array[2]));
						if (bm_Areas4 != null)
						{
							GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,columndepth", "areaName", "columnId", 4, "columndepth", "columnpath like '" + bm_Areas4.ColumnPath + "|%' and IsDelete=0 ", "CusTomOrderId asc,ColumnOrder asc", this.S3, array[4], true, "==选择学校==");
						}
					}
				}
			}
			if (!this.Page.IsPostBack)
			{
				this.InitControls();
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas5 = new YunEdu.Model.BM_Areas();
					bm_Areas5 = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas5 != null)
					{
						if (bm_Areas5.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas5.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas5.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hdSchoolId.Value = bm_Areas5.ColumnID.ToString();
					}
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0004BD0C File Offset: 0x00049F0C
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

		// Token: 0x0600042E RID: 1070 RVA: 0x0004C254 File Offset: 0x0004A454
		private void BindGridview(string strWhere)
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserInfos_History", strWhere, null);
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			DataSet list = GetRecordByPageOrder.GetList("UserInfos_History", "userId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", strWhere, "userno asc", null);
			this.gvData.DataSource = list;
			this.gvData.DataBind();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0004C2DC File Offset: 0x0004A4DC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0004C2EC File Offset: 0x0004A4EC
		private string GetStrWhere()
		{
			if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect != null)
				{
					if (this.modelAreaSelect.ColumnDepth > 3)
					{
						this.strWhere += string.Format(" and updatetype='信息变更' and  (ColumnPath like '{0}|%' or ColumnPath='{0}')", this.modelAreaSelect.ColumnPath);
					}
					else
					{
						this.strWhere = this.strWhere + " and updatetype='信息变更' and   ColumnPath like'" + this.modelAreaSelect.ColumnPath + "|%'";
					}
				}
			}
			string selectedValue;
			if (!this.ddlSearchOption.SelectedValue.Equals("0") && (selectedValue = this.ddlSearchOption.SelectedValue) != null)
			{
				if (!(selectedValue == "1"))
				{
					if (!(selectedValue == "2"))
					{
						if (selectedValue == "3")
						{
							if (this.txtSearchText.Text.Trim() != "")
							{
								this.strWhere = this.strWhere + " and userid in (select userid from userinfos where UserNo like '%" + this.txtSearchText.Text.Trim() + "%')";
							}
						}
					}
					else if (this.txtSearchText.Text.Trim() != "")
					{
						this.strWhere = this.strWhere + " and userid in (select userid from userinfos where  IdCard = '" + DESEncrypt.Encrypt(this.txtSearchText.Text.Trim()) + "')";
					}
				}
				else if (this.txtSearchText.Text.Trim() != "")
				{
					this.strWhere = this.strWhere + " and userid in (select userid from userinfos where TName like '%" + this.txtSearchText.Text.Trim() + "%')";
				}
			}
			if (!this.ddlsaixuan.SelectedValue.Equals("-1"))
			{
				this.strWhere = this.strWhere + " and updateover=" + this.ddlsaixuan.SelectedValue;
			}
			return this.strWhere;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0004C510 File Offset: 0x0004A710
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0004C51E File Offset: 0x0004A71E
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0004C52C File Offset: 0x0004A72C
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0004C53A File Offset: 0x0004A73A
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0004C548 File Offset: 0x0004A748
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0004C558 File Offset: 0x0004A758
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

		// Token: 0x06000437 RID: 1079 RVA: 0x0004C640 File Offset: 0x0004A840
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				if (this.gvData.EditIndex == -1)
				{
					Label label = (Label)e.Row.FindControl("lblSchoolName");
					dataRowView["columnPath"].ToString();
					string[] array = dataRowView["columnPath"].ToString().Split(new char[]
					{
						'|'
					});
					this.modelArea = this.bllArea.GetModel(int.Parse(array[array.Length - 1]));
					if (this.modelArea != null)
					{
						label.Text = this.modelArea.AreaName;
						return;
					}
					label.Text = "<font color=\"red\">原单位不存在！</font>";
				}
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0004C70C File Offset: 0x0004A90C
		protected void Button1_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("CheckBox1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					try
					{
						HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("HiddenField1");
						string value = hiddenField.Value;
						this.modelhistory = this.bllhistory.GetModelList("UserId='" + value + "'")[0];
						bool flag = true;
						if (base.User.IsInRole("SchoolAdmin"))
						{
							if (this.modelhistory.IsPassCounty.Value)
							{
								flag = false;
							}
						}
						else if (base.User.IsInRole("CountyAdmin"))
						{
							if (this.modelhistory.IsPassCity.Value)
							{
								flag = false;
							}
						}
						else if (base.User.IsInRole("CityAdmin") && this.modelhistory.IsPassProvince.Value)
						{
							flag = false;
						}
						if (flag)
						{
							this.blltea_history.Delete(this.modelhistory.UserID);
							this.bllhistory.Delete(this.modelhistory.HistoryID);
						}
						else
						{
							MessageBox.Show(this, "存在已通过上级审核的项,请重新选择");
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show(this, ex.Message);
					}
				}
			}
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0004C8DC File Offset: 0x0004AADC
		protected void Button2_Click(object sender, EventArgs e)
		{
			if (!this.chkAllList.Checked)
			{
				using (IEnumerator enumerator = this.gvData.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridViewRow gridViewRow = (GridViewRow)obj;
						CheckBox checkBox = gridViewRow.FindControl("CheckBox1") as CheckBox;
						if (checkBox != null && checkBox.Checked)
						{
							try
							{
								HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("HiddenField1");
								int num = 0;
								int num2 = 0;
								int num3 = 0;
								string value = hiddenField.Value;
								this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(value), false);
								if (this.modelhistory != null && !bool.Parse(this.modelhistory.UpdateOver.ToString()))
								{
									this.ContrastInfomation(value, out num, out num2, out num3);
									bool flag = false;
									if (base.User.IsInRole("SchoolAdmin"))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.SchoolPassComments = "通过";
										this.modelhistory.SchoolPassTime = new DateTime?(DateTime.Now);
										this.modelhistory.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										flag = true;
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.IsPassCity = new bool?(true);
										this.modelhistory.IsPassProvince = new bool?(true);
										this.modelhistory.UpdateOver = new bool?(true);
										this.ChangeInfomation(value);
										this.sb.Append(string.Concat(new string[]
										{
											"<li>学校级对教师编号：",
											this.modelhistory.UserNo,
											"姓名：",
											this.modelhistory.TName,
											" 新信息更新到原信息成功！</li>"
										}));
									}
									else if (base.User.IsInRole("CountyAdmin"))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										this.modelhistory.CountyPassComments = "通过";
										this.modelhistory.CountyPassTime = new DateTime?(DateTime.Now);
										flag = true;
										this.modelhistory.IsPassCity = new bool?(true);
										this.modelhistory.IsPassProvince = new bool?(true);
										this.modelhistory.UpdateOver = new bool?(true);
										this.ChangeInfomation(value);
										this.sb.Append(string.Concat(new string[]
										{
											"<li>县级对教师编号：",
											this.modelhistory.UserNo,
											"姓名：",
											this.modelhistory.TName,
											" 新信息更新到原信息成功！</li>"
										}));
									}
									else if (base.User.IsInRole("CityAdmin"))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.IsPassCity = new bool?(true);
										this.modelhistory.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										this.modelhistory.CityPassComments = "通过";
										this.modelhistory.CitylPassTime = new DateTime?(DateTime.Now);
										flag = true;
										this.modelhistory.IsPassProvince = new bool?(true);
										this.modelhistory.UpdateOver = new bool?(true);
										this.ChangeInfomation(value);
										this.sb.Append(string.Concat(new string[]
										{
											"<li>市级对教师编号：",
											this.modelhistory.UserNo,
											"姓名：",
											this.modelhistory.TName,
											" 新信息更新到原信息成功！</li>"
										}));
									}
									else if (base.User.IsInRole("ProvinceAdmin") || base.User.IsInRole("Admin"))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.IsPassCity = new bool?(true);
										this.modelhistory.IsPassProvince = new bool?(true);
										this.modelhistory.UpdateOver = new bool?(true);
										this.modelhistory.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										this.modelhistory.ProvincePassComments = "通过";
										this.modelhistory.ProvincePassTime = new DateTime?(DateTime.Now);
										flag = true;
										this.ChangeInfomation(value);
										this.sb.Append(string.Concat(new string[]
										{
											"<li>省级对教师编号：",
											this.modelhistory.UserNo,
											"姓名：",
											this.modelhistory.TName,
											" 新信息更新到原信息成功！</li>"
										}));
									}
									if (flag)
									{
										this.bllhistory.Update(this.modelhistory);
										this.sb.Append(string.Concat(new string[]
										{
											"<li>对教师编号：",
											this.modelhistory.UserNo,
											"姓名：",
											this.modelhistory.TName,
											" 更新记录审核成功！</li>"
										}));
									}
								}
							}
							catch (Exception ex)
							{
								this.sb.Append("<li><font color=\"red\">" + ex.Message + "</font></li>");
								throw;
							}
						}
					}
					goto IL_C86;
				}
			}
			this.GetStrWhere();
			foreach (object obj2 in GetRecordByPageOrder.GetListByVW("UserInfos_History", 0, "userId,HistoryID", this.strWhere, "UserNo asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(dataRow["userid"].ToString()), false);
				if (this.modelhistory != null && !bool.Parse(this.modelhistory.UpdateOver.ToString()))
				{
					try
					{
						int num4 = 0;
						int num5 = 0;
						int num6 = 0;
						string text = dataRow["userid"].ToString();
						this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(text), false);
						if (this.modelhistory != null)
						{
							this.ContrastInfomation(text, out num4, out num5, out num6);
							bool flag2 = false;
							if (base.User.IsInRole("SchoolAdmin"))
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.SchoolPassComments = "通过";
								this.modelhistory.SchoolPassTime = new DateTime?(DateTime.Now);
								this.modelhistory.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
								flag2 = true;
								if (num4 < 2 && num5 < 2 && num5 < 2)
								{
									this.modelhistory.IsPassCounty = new bool?(true);
									this.modelhistory.IsPassCity = new bool?(true);
									this.modelhistory.IsPassProvince = new bool?(true);
									this.modelhistory.UpdateOver = new bool?(true);
									this.ChangeInfomation(text);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>学校级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							else if (base.User.IsInRole("CountyAdmin") && this.modelhistory.IsPassSchool.Value)
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.IsPassCounty = new bool?(true);
								flag2 = true;
								if (num4 < 3 && num5 < 3 && num5 < 3)
								{
									this.modelhistory.IsPassCity = new bool?(true);
									this.modelhistory.IsPassProvince = new bool?(true);
									this.modelhistory.UpdateOver = new bool?(true);
									this.ChangeInfomation(text);
									this.modelhistory.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
									this.modelhistory.CountyPassComments = "通过";
									this.modelhistory.CountyPassTime = new DateTime?(DateTime.Now);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>县级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							else if (base.User.IsInRole("CityAdmin") && this.modelhistory.IsPassSchool.Value)
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.IsPassCounty = new bool?(true);
								this.modelhistory.IsPassCity = new bool?(true);
								flag2 = true;
								if (num4 < 4 && num5 < 4 && num5 < 4)
								{
									this.modelhistory.IsPassProvince = new bool?(true);
									this.modelhistory.UpdateOver = new bool?(true);
									this.ChangeInfomation(text);
									this.modelhistory.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
									this.modelhistory.CityPassComments = "通过";
									this.modelhistory.CitylPassTime = new DateTime?(DateTime.Now);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>市级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							else if (base.User.IsInRole("ProvinceAdmin") || (base.User.IsInRole("admin") && this.modelhistory.IsPassSchool.Value))
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.IsPassCounty = new bool?(true);
								this.modelhistory.IsPassCity = new bool?(true);
								this.modelhistory.IsPassProvince = new bool?(true);
								this.modelhistory.UpdateOver = new bool?(true);
								this.modelhistory.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
								this.modelhistory.ProvincePassComments = "通过";
								this.modelhistory.ProvincePassTime = new DateTime?(DateTime.Now);
								flag2 = true;
								if (num4 < 5 && num5 < 5 && num5 < 5)
								{
									this.ChangeInfomation(text);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>省级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							if (flag2)
							{
								this.bllhistory.Update(this.modelhistory);
								this.sb.Append(string.Concat(new string[]
								{
									"<li>对教师编号：",
									this.modelhistory.UserNo,
									"姓名：",
									this.modelhistory.TName,
									" 更新记录审核成功！</li>"
								}));
							}
						}
					}
					catch (Exception ex2)
					{
						this.sb.Append("<li><font color=\"red\">" + ex2.Message + "</font></li>");
						throw;
					}
				}
			}
			IL_C86:
			this.lblMessage.Text = "";
			this.lblMessage.Text = this.sb.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0004D608 File Offset: 0x0004B808
		protected void Button3_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("CheckBox1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					try
					{
						HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("HiddenField1");
						string value = hiddenField.Value;
						this.modelhistory = this.bllhistory.GetModelList("UserId='" + value + "'")[0];
						bool flag = false;
						if (base.User.IsInRole("SchoolAdmin") && !this.modelhistory.IsPassCounty.Value)
						{
							this.modelhistory.IsPassSchool = new bool?(false);
							flag = true;
						}
						else if (base.User.IsInRole("CountyAdmin") && !this.modelhistory.IsPassCity.Value)
						{
							flag = true;
							this.modelhistory.IsPassCounty = new bool?(false);
							this.modelhistory.IsPassSchool = new bool?(false);
						}
						else if (base.User.IsInRole("CityAdmin") && !this.modelhistory.IsPassProvince.Value)
						{
							flag = true;
							this.modelhistory.IsPassCity = new bool?(false);
							this.modelhistory.IsPassCounty = new bool?(false);
							this.modelhistory.IsPassSchool = new bool?(false);
						}
						else if (base.User.IsInRole("ProvinceAdmin"))
						{
							flag = true;
							this.modelhistory.IsPassProvince = new bool?(false);
							this.modelhistory.IsPassCounty = new bool?(false);
							this.modelhistory.IsPassSchool = new bool?(false);
						}
						if (flag)
						{
							this.bllhistory.Update(this.modelhistory);
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show(this, ex.Message);
					}
				}
			}
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0004D864 File Offset: 0x0004BA64
		private void ChangeInfomation(string userId)
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.BLL.UserInfos_Teacher_History userInfos_Teacher_History = new YunEdu.BLL.UserInfos_Teacher_History();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
			YunEdu.Model.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.Model.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History2 = new YunEdu.Model.UserInfos_Teacher_History();
			userInfos2 = userInfos.GetModelByUserId(new Guid(userId));
			userInfos_History2 = userInfos_History.GetModelByUserId(new Guid(userId), false);
			userInfos_Teacher2 = userInfos_Teacher.GetModel(new Guid(userId));
			userInfos_Teacher_History2 = userInfos_Teacher_History.GetModel(new Guid(userId));
			if (userInfos_History2 != null && userInfos_Teacher_History2 != null && userInfos2 != null && userInfos_Teacher2 != null)
			{
				YunEdu.Model.UserInfos_History userInfos_History3 = new YunEdu.Model.UserInfos_History();
				YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History3 = new YunEdu.Model.UserInfos_Teacher_History();
				userInfos_History3.HistoryID = userInfos_History2.HistoryID;
				userInfos_History3.UserID = userInfos2.UserID;
				userInfos_History3.UserNo = userInfos2.UserNo;
				userInfos_History3.ColumnPath = userInfos2.ColumnPath;
				userInfos_History3.UserPhoto = userInfos2.UserPhoto;
				userInfos_History3.UserPwd = userInfos2.UserPwd;
				userInfos_History3.UserTypeID = new int?(userInfos2.UserTypeID);
				userInfos_History3.TName = userInfos2.TName;
				userInfos_History3.CengYongMing = userInfos2.CengYongMing;
				userInfos_History3.NameQuanPin = userInfos2.NameQuanPin;
				userInfos_History3.Sex = userInfos2.Sex;
				userInfos_History3.Birthday = userInfos2.Birthday;
				userInfos_History3.PoliticalID = new int?(userInfos2.PoliticalID);
				userInfos_History3.NativeID = userInfos2.NativeID;
				userInfos_History3.NationalID = new int?(userInfos2.NationalID);
				userInfos_History3.IdCard = userInfos2.IdCard;
				userInfos_History3.MobilePhone = userInfos2.MobilePhone;
				userInfos_History3.WorkingTime = new DateTime?(userInfos2.WorkingTime.Value);
				userInfos_History3.Telephone = userInfos2.Telephone;
				userInfos_History3.ZGZType = userInfos2.ZGZType;
				userInfos_History3.FirstDegreeID = userInfos2.FirstDegreeID;
				userInfos_History3.GraduateSchool = userInfos2.GraduateSchool;
				userInfos_History3.MajorName = userInfos2.MajorName;
				userInfos_History3.GraduateTime = userInfos2.GraduateTime;
				userInfos_History3.QualificationID = new int?(userInfos2.QualificationID);
				userInfos_History3.OtherQualificationID = userInfos2.OtherQualificationID;
				userInfos_History3.OtherQualificationGetWay = userInfos2.OtherQualificationGetWay;
				userInfos_History3.LastGraduateSchool = userInfos2.LastGraduateSchool;
				userInfos_History3.LastMajorName = userInfos2.LastMajorName;
				userInfos_History3.LastGraduateTime = userInfos2.LastGraduateTime;
				userInfos_History3.StudyQualificationID = userInfos2.StudyQualificationID;
				userInfos_History3.Email = userInfos2.Email;
				userInfos_History3.DegreeID = new int?(userInfos2.DegreeID);
				userInfos_History3.StudyDegreeID = userInfos2.StudyDegreeID;
				userInfos_History3.UserTypeName = userInfos2.UserTypeName;
				userInfos_History3.AsCurrentJobTime = userInfos2.AsCurrentJobTime;
				userInfos_History3.IsGetHeadmasterZGZ = userInfos2.IsGetHeadmasterZGZ;
				userInfos_History3.GetHeadmasterZGZTime = userInfos2.GetHeadmasterZGZTime;
				userInfos_History3.HeadmasterCultivateCollege = userInfos2.HeadmasterCultivateCollege;
				userInfos_History3.IsGetHeadmasterAdvanceCultivateHGZ = userInfos2.IsGetHeadmasterAdvanceCultivateHGZ;
				userInfos_History3.GetHeadmasterAdvanceCultivateHGZTime = userInfos2.GetHeadmasterAdvanceCultivateHGZTime;
				userInfos_History3.HeadmasterAdvanceCultivateCollege = userInfos2.HeadmasterAdvanceCultivateCollege;
				userInfos_History3.IsPassSchool = new bool?(userInfos2.IsPassSchool);
				userInfos_History3.SchoolPassBy = userInfos2.SchoolPassBy;
				userInfos_History3.SchoolPassComments = userInfos2.SchoolPassComments;
				userInfos_History3.SchoolPassTime = userInfos2.SchoolPassTime;
				userInfos_History3.IsPassCounty = new bool?(userInfos2.IsPassCounty);
				userInfos_History3.CountyPassBy = userInfos2.CountyPassBy;
				userInfos_History3.CountyPassComments = userInfos2.CountyPassComments;
				userInfos_History3.CountyPassTime = userInfos2.CountyPassTime;
				userInfos_History3.IsPassCity = new bool?(userInfos2.IsPassCity);
				userInfos_History3.CityPassBy = userInfos2.CityPassBy;
				userInfos_History3.CityPassComments = userInfos2.CityPassComments;
				userInfos_History3.CitylPassTime = userInfos2.CitylPassTime;
				userInfos_History3.IsPassProvince = new bool?(userInfos2.IsPassProvince);
				userInfos_History3.ProvincePassBy = userInfos2.ProvincePassBy;
				userInfos_History3.ProvincePassComments = userInfos2.ProvincePassComments;
				userInfos_History3.ProvincePassTime = userInfos2.ProvincePassTime;
				userInfos_History3.TeachingSubject = userInfos2.TeachingSubject;
				userInfos_History3.SubjectHeader = userInfos2.SubjectHeader;
				userInfos_History3.EliteTeacher = userInfos2.EliteTeacher;
				userInfos_History3.GPNCTeacher = new bool?(userInfos2.GPNCTeacher);
				userInfos_History3.MBZZTeacher = new bool?(userInfos2.MBZZTeacher);
				userInfos_History3.TGTeacher = new bool?(userInfos2.TGTeacher);
				userInfos_History3.IsEnabledEdit = userInfos2.IsEnabledEdit;
				userInfos_History3.UserStatus = userInfos2.UserStatus;
				userInfos_History3.UpdateType = "信息变更";
				userInfos_History3.UpdateTime = new DateTime?(DateTime.Now);
				userInfos_History3.UpdateOver = new bool?(true);
				userInfos_Teacher_History3.HistoryUserID = userInfos_Teacher2.UserID;
				userInfos_Teacher_History3.IsGetZGZ = userInfos_Teacher2.IsGetZGZ;
				userInfos_Teacher_History3.AsHeadteacherTime = userInfos_Teacher2.AsHeadteacherTime;
				if (userInfos_Teacher2.JobEmployTime != null)
				{
					userInfos_Teacher_History3.JobEmployTime = userInfos_Teacher2.JobEmployTime.Value;
				}
				userInfos_Teacher_History3.IsGetZGZ = userInfos_Teacher2.IsGetZGZ;
				userInfos_Teacher_History3.GetZGZTime = userInfos_Teacher2.GetZGZTime;
				userInfos_Teacher_History3.ZGZNo = userInfos_Teacher2.ZGZNo;
				userInfos_Teacher_History3.PinJobTtileId = userInfos_Teacher2.PinJobTtileId;
				userInfos_Teacher_History3.JobTitleID = userInfos_Teacher2.JobTitleID;
				userInfos_Teacher_History3.JobTitleTime = userInfos_Teacher2.JobTitleTime;
				userInfos_Teacher_History3.CurrentTeachingPeriod = userInfos_Teacher2.CurrentTeachingPeriod;
				userInfos_Teacher_History3.IsHeadteacher = userInfos_Teacher2.IsHeadteacher;
				userInfos_Teacher_History3.IsSuperTeacher = userInfos_Teacher2.IsSuperTeacher;
				userInfos_Teacher_History3.AsSuperTeacherTime = userInfos_Teacher2.AsSuperTeacherTime;
				userInfos_Teacher_History3.CurrentTeachingPeriod = userInfos_Teacher2.CurrentTeachingPeriod;
				userInfos_Teacher_History3.MainTeachingSubject = userInfos_Teacher2.MainTeachingSubject;
				userInfos_Teacher_History3.OtherTeachingSubject = userInfos_Teacher2.OtherTeachingSubject;
				userInfos_Teacher_History3.ComputerRank = userInfos_Teacher2.ComputerRank;
				userInfos_Teacher_History3.IsDelete = userInfos_Teacher2.IsDelete;
				userInfos_Teacher_History3.LastEditBy = userInfos_Teacher2.LastEditBy;
				userInfos_Teacher_History3.LastEditDate = userInfos_Teacher2.LastEditDate;
				userInfos_Teacher_History3.PinJobTitleTime = userInfos_Teacher2.PinJobTitleTime;
				userInfos2.TName = userInfos_History2.TName;
				userInfos2.CengYongMing = userInfos_History2.CengYongMing;
				userInfos2.NameQuanPin = userInfos_History2.NameQuanPin;
				userInfos2.Sex = userInfos_History2.Sex;
				userInfos2.Birthday = userInfos_History2.Birthday;
				userInfos2.PoliticalID = userInfos_History2.PoliticalID.Value;
				userInfos2.NativeID = userInfos_History2.NativeID;
				userInfos2.NationalID = userInfos_History2.NationalID.Value;
				userInfos2.UserPhoto = userInfos_History2.UserPhoto;
				userInfos2.IdCard = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos_History2.IdCard).ToUpper());
				userInfos2.NewCardId = DESEncrypt.Decrypt(userInfos_History2.IdCard).ToUpper();
				userInfos2.MobilePhone = userInfos_History2.MobilePhone;
				userInfos2.WorkingTime = new DateTime?(userInfos_History2.WorkingTime.Value);
				userInfos2.Telephone = userInfos_History2.Telephone;
				userInfos2.ZGZType = userInfos_History2.ZGZType;
				userInfos2.FirstDegreeID = userInfos_History2.FirstDegreeID;
				userInfos2.GraduateSchool = userInfos_History2.GraduateSchool;
				userInfos2.MajorName = userInfos_History2.MajorName;
				userInfos2.GraduateTime = userInfos_History2.GraduateTime;
				userInfos2.QualificationID = userInfos_History2.QualificationID.Value;
				userInfos2.LastGraduateSchool = userInfos_History2.LastGraduateSchool;
				userInfos2.LastMajorName = userInfos_History2.LastMajorName;
				userInfos2.LastGraduateTime = userInfos_History2.LastGraduateTime;
				userInfos2.StudyQualificationID = userInfos_History2.StudyQualificationID;
				userInfos2.Email = userInfos_History2.Email;
				userInfos2.DegreeID = userInfos_History2.DegreeID.Value;
				userInfos2.StudyDegreeID = userInfos_History2.StudyDegreeID;
				userInfos2.UserTypeName = userInfos_History2.UserTypeName;
				userInfos2.TeachingSubject = userInfos_History2.TeachingSubject;
				userInfos2.SubjectHeader = userInfos_History2.SubjectHeader;
				userInfos2.EliteTeacher = userInfos_History2.EliteTeacher;
				userInfos2.GPNCTeacher = userInfos_History2.GPNCTeacher.Value;
				userInfos2.MBZZTeacher = userInfos_History2.MBZZTeacher.Value;
				userInfos2.TGTeacher = userInfos_History2.TGTeacher.Value;
				userInfos2.UserStatus = userInfos_History2.UserStatus;
				userInfos_Teacher2.JobEmployTime = new DateTime?(userInfos_Teacher_History2.JobEmployTime);
				userInfos_Teacher2.IsGetZGZ = userInfos_Teacher_History2.IsGetZGZ;
				userInfos_Teacher2.GetZGZTime = userInfos_Teacher_History2.GetZGZTime;
				userInfos_Teacher2.ZGZNo = userInfos_Teacher_History2.ZGZNo;
				userInfos_Teacher2.PinJobTtileId = userInfos_Teacher_History2.PinJobTtileId;
				userInfos_Teacher2.JobTitleID = userInfos_Teacher_History2.JobTitleID;
				userInfos_Teacher2.JobTitleTime = userInfos_Teacher_History2.JobTitleTime;
				userInfos_Teacher2.CurrentTeachingPeriod = userInfos_Teacher_History2.CurrentTeachingPeriod;
				userInfos_Teacher2.IsHeadteacher = userInfos_Teacher_History2.IsHeadteacher;
				userInfos_Teacher2.IsSuperTeacher = userInfos_Teacher_History2.IsSuperTeacher;
				userInfos.UpdateUnique(userInfos2);
				userInfos_Teacher.Update(userInfos_Teacher2);
				userInfos_History.Update(userInfos_History3);
				userInfos_Teacher_History.Update(userInfos_Teacher_History3);
				return;
			}
			userInfos_History2.UpdateOver = new bool?(true);
			userInfos_History2.UpdateType = "信息变更";
			userInfos_History2.UpdateTime = new DateTime?(DateTime.Now);
			userInfos_History.Update(userInfos_History2);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0004E1A0 File Offset: 0x0004C3A0
		private void ContrastInfomation(string userId, out int val1, out int val2, out int val3)
		{
			this.modelhistory = this.bllhistory.GetModelList("UserId='" + userId + "'")[0];
			this.modeltea_history = this.blltea_history.GetModel(new Guid(userId));
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(userId));
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher model = userInfos_Teacher.GetModel(new Guid(userId));
			val1 = 0;
			val2 = 0;
			val3 = 0;
			if (modelByUserId != null)
			{
				if (!this.modelhistory.SubjectHeader.Equals(modelByUserId.SubjectHeader) && !this.modelhistory.SubjectHeader.Equals(modelByUserId.SubjectHeader + ",") && (!this.modelhistory.SubjectHeader.Equals("1,") || (modelByUserId.SubjectHeader != null && !modelByUserId.SubjectHeader.Equals(""))))
				{
					if (this.modelhistory.SubjectHeader.Contains("5"))
					{
						val1 = 1;
					}
					else if (this.modelhistory.SubjectHeader.Contains("4"))
					{
						val1 = 2;
					}
					else if (this.modelhistory.SubjectHeader.Contains("3"))
					{
						val1 = 3;
					}
					else if (this.modelhistory.SubjectHeader.Contains("2"))
					{
						val1 = 4;
					}
					else
					{
						val1 = 0;
					}
				}
				if (!this.modelhistory.EliteTeacher.Equals(modelByUserId.EliteTeacher) && !this.modelhistory.EliteTeacher.Equals(modelByUserId.EliteTeacher + ",") && (!this.modelhistory.EliteTeacher.Equals("1,") || (modelByUserId.EliteTeacher != null && !modelByUserId.EliteTeacher.Equals(""))))
				{
					if (this.modelhistory.EliteTeacher.Contains("5"))
					{
						val2 = 1;
					}
					else if (this.modelhistory.EliteTeacher.Contains("4"))
					{
						val2 = 2;
					}
					else if (this.modelhistory.EliteTeacher.Contains("3"))
					{
						val2 = 3;
					}
					else if (this.modelhistory.EliteTeacher.Contains("2"))
					{
						val2 = 4;
					}
					else
					{
						val2 = 0;
					}
				}
				if (this.modeltea_history.IsSuperTeacher == model.IsSuperTeacher)
				{
					return;
				}
				if (this.modeltea_history.IsSuperTeacher)
				{
					val3 = 4;
				}
			}
		}

		// Token: 0x04000851 RID: 2129
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000852 RID: 2130
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000853 RID: 2131
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000854 RID: 2132
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000855 RID: 2133
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000856 RID: 2134
		private YunEdu.BLL.UserInfos_History bllhistory = new YunEdu.BLL.UserInfos_History();

		// Token: 0x04000857 RID: 2135
		private YunEdu.Model.UserInfos_History modelhistory = new YunEdu.Model.UserInfos_History();

		// Token: 0x04000858 RID: 2136
		private YunEdu.BLL.UserInfos_Teacher_History blltea_history = new YunEdu.BLL.UserInfos_Teacher_History();

		// Token: 0x04000859 RID: 2137
		private YunEdu.Model.UserInfos_Teacher_History modeltea_history = new YunEdu.Model.UserInfos_Teacher_History();

		// Token: 0x0400085A RID: 2138
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x0400085B RID: 2139
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400085C RID: 2140
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x0400085D RID: 2141
		private string _id = "";

		// Token: 0x0400085E RID: 2142
		private string _openWebFileServerUrl = "";

		// Token: 0x0400085F RID: 2143
		private string _areaColumnId = "0";

		// Token: 0x04000860 RID: 2144
		private string strWhere = " 1=1 ";

		// Token: 0x04000861 RID: 2145
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000862 RID: 2146
		protected HtmlForm form1;

		// Token: 0x04000863 RID: 2147
		protected DropDownList ddlPageSize;

		// Token: 0x04000864 RID: 2148
		protected DropDownList S1;

		// Token: 0x04000865 RID: 2149
		protected DropDownList S2;

		// Token: 0x04000866 RID: 2150
		protected DropDownList S3;

		// Token: 0x04000867 RID: 2151
		protected HiddenField hdSchoolId;

		// Token: 0x04000868 RID: 2152
		protected DropDownList ddlsaixuan;

		// Token: 0x04000869 RID: 2153
		protected DropDownList ddlSearchOption;

		// Token: 0x0400086A RID: 2154
		protected TextBox txtSearchText;

		// Token: 0x0400086B RID: 2155
		protected Button btnSearch;

		// Token: 0x0400086C RID: 2156
		protected GridView gvData;

		// Token: 0x0400086D RID: 2157
		protected AspNetPager AspNetPager1;

		// Token: 0x0400086E RID: 2158
		protected CheckBox chkAllList;

		// Token: 0x0400086F RID: 2159
		protected Button Button1;

		// Token: 0x04000870 RID: 2160
		protected Button Button2;

		// Token: 0x04000871 RID: 2161
		protected Button Button3;

		// Token: 0x04000872 RID: 2162
		protected Label lblMessage;
	}
}
