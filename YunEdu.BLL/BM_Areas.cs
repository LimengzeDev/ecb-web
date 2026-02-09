using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000080 RID: 128
	public class BM_Areas
	{
		// Token: 0x0600088B RID: 2187 RVA: 0x0001FF90 File Offset: 0x0001EF90
		public bool Exists(int ColumnID)
		{
			return this.dal.Exists(ColumnID);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001FFB0 File Offset: 0x0001EFB0
		public int Add(YunEdu.Model.BM_Areas model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001FFD0 File Offset: 0x0001EFD0
		public bool Update(YunEdu.Model.BM_Areas model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001FFF0 File Offset: 0x0001EFF0
		public bool Delete(int ColumnID)
		{
			return this.dal.Delete(ColumnID);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00020010 File Offset: 0x0001F010
		public bool UpdateColumn(YunEdu.Model.BM_Areas model)
		{
			return this.dal.UpdateColumn(model);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00020030 File Offset: 0x0001F030
		public bool DeleteList(string ColumnIDlist)
		{
			return this.dal.DeleteList(ColumnIDlist);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00020050 File Offset: 0x0001F050
		public YunEdu.Model.BM_Areas GetModel(int ColumnID)
		{
			return this.dal.GetModel(ColumnID);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00020070 File Offset: 0x0001F070
		public YunEdu.Model.BM_Areas GetModelByUserName(string UserName)
		{
			return this.dal.GetModelByUserName(UserName);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00020090 File Offset: 0x0001F090
		public YunEdu.Model.BM_Areas GetModelByCache(int ColumnID)
		{
			string cacheKey = "BM_AreasModel-" + ColumnID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ColumnID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.BM_Areas)obj;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0002012C File Offset: 0x0001F12C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0002014C File Offset: 0x0001F14C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002016C File Offset: 0x0001F16C
		public List<YunEdu.Model.BM_Areas> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000201A0 File Offset: 0x0001F1A0
		public List<YunEdu.Model.BM_Areas> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.BM_Areas> list = new List<YunEdu.Model.BM_Areas>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					if (dt.Rows[i]["ColumnID"].ToString() != "")
					{
						bm_Areas.ColumnID = int.Parse(dt.Rows[i]["ColumnID"].ToString());
					}
					bm_Areas.AreaId = dt.Rows[i]["AreaId"].ToString();
					bm_Areas.AreaName = dt.Rows[i]["AreaName"].ToString();
					bm_Areas.UserName = dt.Rows[i]["UserName"].ToString();
					if (dt.Rows[i]["ParentID"].ToString() != "")
					{
						bm_Areas.ParentID = new int?(int.Parse(dt.Rows[i]["ParentID"].ToString()));
					}
					bm_Areas.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					if (dt.Rows[i]["ColumnDepth"].ToString() != "")
					{
						bm_Areas.ColumnDepth = int.Parse(dt.Rows[i]["ColumnDepth"].ToString());
					}
					if (dt.Rows[i]["ColumnOrder"].ToString() != "")
					{
						bm_Areas.ColumnOrder = new int?(int.Parse(dt.Rows[i]["ColumnOrder"].ToString()));
					}
					if (dt.Rows[i]["ChildNum"].ToString() != "")
					{
						bm_Areas.ChildNum = new int?(int.Parse(dt.Rows[i]["ChildNum"].ToString()));
					}
					bm_Areas.AreaComment = dt.Rows[i]["AreaComment"].ToString();
					bm_Areas.AreaPwd = dt.Rows[i]["AreaPwd"].ToString();
					if (dt.Rows[i]["IsSchool"].ToString() != "")
					{
						bm_Areas.IsSchool = int.Parse(dt.Rows[i]["IsSchool"].ToString());
					}
					bm_Areas.HigherDepartments = dt.Rows[i]["HigherDepartments"].ToString();
					if (dt.Rows[i]["IsDirectlyUnder"].ToString() != "")
					{
						if (dt.Rows[i]["IsDirectlyUnder"].ToString() == "1" || dt.Rows[i]["IsDirectlyUnder"].ToString().ToLower() == "true")
						{
							bm_Areas.IsDirectlyUnder = true;
						}
						else
						{
							bm_Areas.IsDirectlyUnder = false;
						}
					}
					bm_Areas.SchoolProperties = dt.Rows[i]["SchoolProperties"].ToString();
					bm_Areas.SchoolPeriod = dt.Rows[i]["SchoolPeriod"].ToString();
					bm_Areas.Location = dt.Rows[i]["Location"].ToString();
					bm_Areas.Address = dt.Rows[i]["Address"].ToString();
					bm_Areas.Postcode = dt.Rows[i]["Postcode"].ToString();
					bm_Areas.Phone = dt.Rows[i]["Phone"].ToString();
					if (dt.Rows[i]["PropeCode"].ToString() != "")
					{
						bm_Areas.PropeCode = int.Parse(dt.Rows[i]["PropeCode"].ToString());
					}
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							bm_Areas.IsDelete = true;
						}
						else
						{
							bm_Areas.IsDelete = false;
						}
					}
					if (dt.Rows[i]["IsMB"].ToString() != "")
					{
						if (dt.Rows[i]["IsMB"].ToString() == "1" || dt.Rows[i]["IsMB"].ToString().ToLower() == "true")
						{
							bm_Areas.IsMB = true;
						}
						else
						{
							bm_Areas.IsMB = false;
						}
					}
					bm_Areas.AreaCode = dt.Rows[i]["AreaCode"].ToString();
					bm_Areas.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					if (dt.Rows[i]["IsSub"].ToString() != "")
					{
						bm_Areas.IsSub = new int?(int.Parse(dt.Rows[i]["IsSub"].ToString()));
					}
					if (dt.Rows[i]["DeptId"].ToString() != "")
					{
						bm_Areas.DeptId = new int?(int.Parse(dt.Rows[i]["DeptId"].ToString()));
					}
					if (dt.Rows[i]["GroupId"] != null)
					{
						bm_Areas.GroupId = dt.Rows[i]["GroupId"].ToString();
					}
					bm_Areas.DeptPath = dt.Rows[i]["DeptPath"].ToString();
					bm_Areas.StageTypeCode = dt.Rows[i]["StageTypeCode"].ToString();
					list.Add(bm_Areas);
				}
			}
			return list;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000209A0 File Offset: 0x0001F9A0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000209C0 File Offset: 0x0001F9C0
		public int GetListCount(string where)
		{
			return this.GetModelList(where).Count;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000209E0 File Offset: 0x0001F9E0
		public YunEdu.Model.BM_Areas GetPropeCode(string type, string PropeCode, YunEdu.Model.BM_Areas areamodel)
		{
			if (type == "ptzx")
			{
				string text = PropeCode.Substring(0, 2);
				switch (text)
				{
				case "21":
					areamodel.SchoolPeriod = "完全中学";
					break;
				case "22":
					areamodel.SchoolPeriod = "高级中学";
					break;
				case "23":
					areamodel.SchoolPeriod = "初级中学";
					break;
				case "24":
					areamodel.SchoolPeriod = "一贯制学校";
					break;
				case "28":
					areamodel.SchoolPeriod = "职业中学";
					break;
				case "29":
					areamodel.SchoolPeriod = "其他学校附设中学班";
					break;
				case "31":
					areamodel.SchoolPeriod = "独立设置的少数民族完全中学";
					break;
				case "32":
					areamodel.SchoolPeriod = "独立设置的少数民族高级中学";
					break;
				case "37":
					areamodel.SchoolPeriod = "其它";
					break;
				}
				text = PropeCode.Substring(2, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (text == "3")
							{
								areamodel.SchoolProperties = "其他部门办";
							}
						}
						else
						{
							areamodel.SchoolProperties = "民办";
						}
					}
					else
					{
						areamodel.SchoolProperties = "教育部门与集体办";
					}
				}
				text = PropeCode.Substring(3, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (text == "4")
								{
									areamodel.Location = "农村";
								}
							}
							else
							{
								areamodel.Location = "乡镇";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "市直";
					}
				}
			}
			else if (type == "xx")
			{
				string text = PropeCode.Substring(0, 2);
				if (text != null)
				{
					if (!(text == "11"))
					{
						if (!(text == "12"))
						{
							if (!(text == "17"))
							{
								if (!(text == "18"))
								{
									if (text == "19")
									{
										areamodel.SchoolPeriod = "其他学校附设小学班";
									}
								}
								else
								{
									areamodel.SchoolPeriod = "小学教学点";
								}
							}
							else
							{
								areamodel.SchoolPeriod = "一贯制学校小学部";
							}
						}
						else
						{
							areamodel.SchoolPeriod = "独立设置的少数民族小学";
						}
					}
					else
					{
						areamodel.SchoolPeriod = "小学";
					}
				}
				text = PropeCode.Substring(2, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (text == "3")
							{
								areamodel.SchoolProperties = "其他部门办";
							}
						}
						else
						{
							areamodel.SchoolProperties = "民办";
						}
					}
					else
					{
						areamodel.SchoolProperties = "教育部门与集体办";
					}
				}
				text = PropeCode.Substring(3, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (text == "4")
								{
									areamodel.Location = "农村";
								}
							}
							else
							{
								areamodel.Location = "乡镇";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "市直";
					}
				}
			}
			else if (type == "yey")
			{
				string text = PropeCode.Substring(0, 2);
				if (text != null)
				{
					if (!(text == "61"))
					{
						if (!(text == "62"))
						{
							if (text == "69")
							{
								areamodel.SchoolPeriod = "独立设置学前班";
							}
						}
						else
						{
							areamodel.SchoolPeriod = "独立设置的少数民族幼儿园";
						}
					}
					else
					{
						areamodel.SchoolPeriod = "幼儿园";
					}
				}
				text = PropeCode.Substring(2, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (text == "4")
								{
									areamodel.SchoolProperties = "其他部门办";
								}
							}
							else
							{
								areamodel.SchoolProperties = "民办";
							}
						}
						else
						{
							areamodel.SchoolProperties = "集体办";
						}
					}
					else
					{
						areamodel.SchoolProperties = "教育部门办";
					}
				}
				text = PropeCode.Substring(3, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (text == "4")
								{
									areamodel.Location = "农村";
								}
							}
							else
							{
								areamodel.Location = "乡镇";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "市直";
					}
				}
			}
			else if (type == "tsjy")
			{
				string text = PropeCode.Substring(0, 2);
				switch (text)
				{
				case "71":
					areamodel.SchoolPeriod = "盲人学校";
					break;
				case "72":
					areamodel.SchoolPeriod = "聋人学校";
					break;
				case "73":
					areamodel.SchoolPeriod = "弱智学校";
					break;
				case "74":
					areamodel.SchoolPeriod = "其他学校";
					break;
				case "78":
					areamodel.SchoolPeriod = "小学附设特教班";
					break;
				case "79":
					areamodel.SchoolPeriod = "初中附设特教班";
					break;
				}
				text = PropeCode.Substring(2, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (text == "4")
								{
									areamodel.SchoolProperties = "其他部门办";
								}
							}
							else
							{
								areamodel.SchoolProperties = "民办";
							}
						}
						else
						{
							areamodel.SchoolProperties = "集体办";
						}
					}
					else
					{
						areamodel.SchoolProperties = "教育部门办";
					}
				}
				text = PropeCode.Substring(3, 1);
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (text == "4")
								{
									areamodel.Location = "农村";
								}
							}
							else
							{
								areamodel.Location = "乡镇";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "市直";
					}
				}
			}
			return areamodel;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0002114C File Offset: 0x0002014C
		public string GetAreaStrWhereByRole(string role, YunEdu.Model.BM_Areas modelarea)
		{
			string text = " and ";
			if (role.Equals("Teacher"))
			{
				text += "1=2";
			}
			else
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					" (ColumnID=",
					modelarea.ColumnID.ToString(),
					" or ColumnPath like '",
					modelarea.ColumnPath,
					"|%')"
				});
			}
			return text;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000211D8 File Offset: 0x000201D8
		public string GetSameSchoolChecker(string schoolName)
		{
			int listCount = this.GetListCount("AreaName='" + schoolName + "'");
			if (listCount > 1)
			{
				DataSet list = this.GetList("AreaName='" + schoolName + "'");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
				}
			}
			return "";
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00021294 File Offset: 0x00020294
		public DataSet GetStatistics(string columnPath)
		{
			return this.dal.GetStatistics(columnPath);
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x000212B4 File Offset: 0x000202B4
		public DataSet SearchByPinYin(int Top, string strWhere, string pinying, string filedOrder)
		{
			Regex regex = new Regex("^[A-Za-z]+$");
			DataSet result;
			if (pinying.Trim() != "" && regex.IsMatch(pinying))
			{
				result = this.dal.SearchBypinYin(Top, strWhere, pinying, filedOrder);
			}
			else
			{
				result = this.dal.SearchBypinYin(Top, strWhere, "", filedOrder);
			}
			return result;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00021320 File Offset: 0x00020320
		public void BindFenPeiColumnList(string strWhere, DropDownList ddlColumnId, string SelectedValue, bool showAll)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("vw_Train_FenPeiOne", 0, "columnid,ColumnName,ColumnPath,ColumnDepth", strWhere, "columnorder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["ColumnName"].ToString();
				string str = "";
				for (int i = 2; i <= Convert.ToInt32(dataRow["ColumnDepth"]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem item = new ListItem(text, dataRow["ColumnId"].ToString());
				ddlColumnId.Items.Add(item);
			}
			if (showAll)
			{
				ListItem item2 = new ListItem("=地区/学校=", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0002147C File Offset: 0x0002047C
		public void BindColumnList(string strWhere, int parentDepth, DropDownList ddlColumnId, string SelectedValue, bool showAll, string showAllText)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnid,AreaName,ColumnPath,childNum,ColumnDepth", strWhere, "columnorder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["AreaName"].ToString();
				string str = "";
				for (int i = parentDepth + 1; i <= Convert.ToInt32(dataRow["ColumnDepth"]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem item = new ListItem(text, dataRow["ColumnId"].ToString());
				ddlColumnId.Items.Add(item);
			}
			if (showAll)
			{
				ListItem item2 = new ListItem("=" + showAllText + "=", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x000215EC File Offset: 0x000205EC
		public void BindAreaDropDown(DropDownList ddlObj, string parentId, bool isPostPack, string selectedValue = "", string defaultText = "请选择", string defaultValue = "", bool isEdit = false)
		{
			ddlObj.Items.Clear();
			if (!string.IsNullOrEmpty(parentId))
			{
				DataSet listByVW = GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnid,AreaName", "ParentID=" + parentId + " and IsDelete=0 and IsSub=0", "columnorder asc", null);
				if (listByVW != null && listByVW.Tables.Count > 0 && listByVW.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in listByVW.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ListItem item = new ListItem(dataRow["AreaName"].ToString(), dataRow["ColumnId"].ToString());
						ddlObj.Items.Add(item);
					}
				}
			}
			ddlObj.Items.Insert(0, new ListItem("==" + defaultText + "==", defaultValue));
			if (!string.IsNullOrEmpty(selectedValue) && !isPostPack)
			{
				if (isEdit)
				{
					ddlObj.Enabled = false;
				}
				else
				{
					ddlObj.Visible = false;
				}
			}
			ddlObj.SelectedValue = selectedValue;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00021770 File Offset: 0x00020770
		public void BindColumnListColumnPath(string strWhere, DropDownList ddlColumnId, string SelectedValue, bool showAll)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnid,AreaName,ColumnPath,childNum,ColumnDepth", strWhere, "columnorder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["AreaName"].ToString();
				string str = "";
				for (int i = 2; i <= Convert.ToInt32(dataRow["ColumnDepth"]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem item = new ListItem(text, dataRow["ColumnPath"].ToString());
				ddlColumnId.Items.Add(item);
			}
			if (showAll)
			{
				ListItem item2 = new ListItem("=地区学校=", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000218CC File Offset: 0x000208CC
		public DataSet GetAreaInfo(Guid UserId, string UserName)
		{
			return this.dal.GetAreaInfo(UserId, UserName);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000218EC File Offset: 0x000208EC
		public DataSet GetAreaInfo(Guid UserId)
		{
			return this.dal.GetAreaInfo(UserId);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0002190C File Offset: 0x0002090C
		public bool DeleteByDeptId(string strColumnId, string strDeptId)
		{
			return this.dal.DeleteByDeptId(strColumnId, strDeptId);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0002192C File Offset: 0x0002092C
		public int AddOrgManage(YunEdu.Model.BM_Areas model)
		{
			return this.dal.AddOrgManage(model);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0002194C File Offset: 0x0002094C
		public DataSet GetOrgUserInfos(int deptId)
		{
			return this.dal.GetOrgUserInfos(deptId);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002196C File Offset: 0x0002096C
		public DataSet GetOrgUserInfos(int columnId, string keywords)
		{
			return this.dal.GetOrgUserInfos(columnId, keywords);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0002198C File Offset: 0x0002098C
		public bool SetGroupSchool(int columnId, string[] groupSchools)
		{
			return this.dal.SetGroupSchool(columnId, groupSchools);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000219AC File Offset: 0x000209AC
		public DataSet GetGroupSchools(int groupId)
		{
			return this.dal.GetGroupSchools(groupId);
		}

		// Token: 0x0400007F RID: 127
		private readonly YunEdu.DAL.BM_Areas dal = new YunEdu.DAL.BM_Areas();
	}
}
