using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200000A RID: 10
	public class BM_Areas
	{
		// Token: 0x06000080 RID: 128 RVA: 0x0000836C File Offset: 0x0000656C
		public BM_Areas()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._YunEduConnection[0] = connectionString;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000083AC File Offset: 0x000065AC
		public bool Exists(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("BM_Areas_Exists", array, out num2, this._YunEduConnection);
			return num == 1;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000083FC File Offset: 0x000065FC
		public int Add(BM_Areas model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AreaComment", SqlDbType.NVarChar, 1000),
				new SqlParameter("@AreaPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@IsSchool", SqlDbType.Bit, 1),
				new SqlParameter("@HigherDepartments", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsDirectlyUnder", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolProperties", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolPeriod", SqlDbType.NVarChar, 10),
				new SqlParameter("@Location", SqlDbType.NVarChar, 10),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 15),
				new SqlParameter("@PropeCode", SqlDbType.Int, 4),
				new SqlParameter("@cId", SqlDbType.Int, 4),
				new SqlParameter("@IsMB", SqlDbType.Bit, 1),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 20),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsSub", SqlDbType.Int, 4),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.AreaId;
			array[1].Value = model.AreaName;
			array[2].Value = model.ParentID;
			array[3].Value = model.AreaComment;
			array[4].Value = model.AreaPwd;
			array[5].Value = model.IsSchool;
			array[6].Value = model.HigherDepartments;
			array[7].Value = model.IsDirectlyUnder;
			array[8].Value = model.SchoolProperties;
			array[9].Value = model.SchoolPeriod;
			array[10].Value = model.Location;
			array[11].Value = model.Address;
			array[12].Value = model.Postcode;
			array[13].Value = model.Phone;
			array[14].Value = model.PropeCode;
			array[15].Direction = ParameterDirection.Output;
			array[16].Value = model.IsMB;
			array[17].Value = model.UserName;
			array[18].Value = model.UserId;
			array[19].Value = model.IsSub;
			array[20].Value = model.DeptId;
			array[21].Value = model.DeptPath;
			int num;
			DbHelperSQL.RunProcedure("UP_BM_Areas_ADD", array, out num, this._YunEduConnection);
			return (int)((array[15].Value == "") ? 0 : array[15].Value);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00008728 File Offset: 0x00006928
		public bool Update(BM_Areas model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4),
				new SqlParameter("@ColumnOrder", SqlDbType.Int, 4),
				new SqlParameter("@ChildNum", SqlDbType.Int, 4),
				new SqlParameter("@AreaComment", SqlDbType.NVarChar, 1000),
				new SqlParameter("@AreaPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@IsSchool", SqlDbType.Bit, 1),
				new SqlParameter("@HigherDepartments", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsDirectlyUnder", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolProperties", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolPeriod", SqlDbType.NVarChar, 10),
				new SqlParameter("@Location", SqlDbType.NVarChar, 10),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 15),
				new SqlParameter("@PropeCode", SqlDbType.Int, 4),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsMB", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsSub", SqlDbType.Int, 4),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.AreaId;
			array[2].Value = model.AreaName;
			array[3].Value = model.ParentID;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ColumnDepth;
			array[6].Value = model.ColumnOrder;
			array[7].Value = model.ChildNum;
			array[8].Value = model.AreaComment;
			array[9].Value = model.AreaPwd;
			array[10].Value = model.IsSchool;
			array[11].Value = model.HigherDepartments;
			array[12].Value = model.IsDirectlyUnder;
			array[13].Value = model.SchoolProperties;
			array[14].Value = model.SchoolPeriod;
			array[15].Value = model.Location;
			array[16].Value = model.Address;
			array[17].Value = model.Postcode;
			array[18].Value = model.Phone;
			array[19].Value = model.PropeCode;
			array[20].Value = model.UserName;
			array[21].Value = model.IsMB;
			array[22].Value = model.IsDelete;
			array[23].Value = model.UserId;
			array[24].Value = model.IsSub;
			array[25].Value = model.DeptId;
			array[26].Value = model.DeptPath;
			DbHelperSQL.RunProcedure("BM_Areas_Update", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00008AF4 File Offset: 0x00006CF4
		public bool UpdateColumn(BM_Areas model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AreaComment", SqlDbType.NVarChar, 1000),
				new SqlParameter("@ColumnOrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.AreaId;
			array[1].Value = model.AreaName;
			array[2].Value = model.ColumnID;
			array[3].Value = model.ParentID;
			array[4].Value = model.AreaComment;
			array[5].Value = model.ColumnOrderId;
			DbHelperSQL.RunProcedure("UP_BM_Areas_Update", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00008BF0 File Offset: 0x00006DF0
		public bool Delete(int ColumnID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			DbHelperSQL.RunProcedure("BM_Areas_Delete", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00008C40 File Offset: 0x00006E40
		public bool DeleteList(string ColumnIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BM_Areas ");
			stringBuilder.Append(" where ColumnID in (" + ColumnIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00008C90 File Offset: 0x00006E90
		public BM_Areas GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			BM_Areas bm_Areas = new BM_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("BM_Areas_GetModel", array, "ds", this._YunEduConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					bm_Areas.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				bm_Areas.AreaId = dataSet.Tables[0].Rows[0]["AreaId"].ToString();
				bm_Areas.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				bm_Areas.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					bm_Areas.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				bm_Areas.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					bm_Areas.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					bm_Areas.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					bm_Areas.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				bm_Areas.AreaComment = dataSet.Tables[0].Rows[0]["AreaComment"].ToString();
				bm_Areas.AreaPwd = dataSet.Tables[0].Rows[0]["AreaPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						bm_Areas.IsSchool = true;
					}
					else
					{
						bm_Areas.IsSchool = false;
					}
				}
				bm_Areas.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						bm_Areas.IsDirectlyUnder = true;
					}
					else
					{
						bm_Areas.IsDirectlyUnder = false;
					}
				}
				bm_Areas.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				bm_Areas.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				bm_Areas.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				bm_Areas.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				bm_Areas.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				bm_Areas.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				bm_Areas.AreaCode = dataSet.Tables[0].Rows[0]["AreaCode"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropeCode"].ToString() != "")
				{
					bm_Areas.PropeCode = int.Parse(dataSet.Tables[0].Rows[0]["PropeCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						bm_Areas.IsDelete = true;
					}
					else
					{
						bm_Areas.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMB"].ToString().ToLower() == "true")
					{
						bm_Areas.IsMB = true;
					}
					else
					{
						bm_Areas.IsMB = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					bm_Areas.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsSub"] != null && dataSet.Tables[0].Rows[0]["IsSub"].ToString() != "")
				{
					bm_Areas.IsSub = new int?(int.Parse(dataSet.Tables[0].Rows[0]["IsSub"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DeptId"] != null && dataSet.Tables[0].Rows[0]["DeptId"].ToString() != "")
				{
					bm_Areas.DeptId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["DeptId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DeptPath"] != null)
				{
					bm_Areas.DeptPath = dataSet.Tables[0].Rows[0]["DeptPath"].ToString();
				}
				return bm_Areas;
			}
			return null;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00009644 File Offset: 0x00007844
		public List<BM_Areas> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000966C File Offset: 0x0000786C
		public List<BM_Areas> DataTableToList(DataTable dt)
		{
			List<BM_Areas> list = new List<BM_Areas>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					BM_Areas bm_Areas = new BM_Areas();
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
						bm_Areas.ColumnDepth = new int?(int.Parse(dt.Rows[i]["ColumnDepth"].ToString()));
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
						if (dt.Rows[i]["IsSchool"].ToString() == "1" || dt.Rows[i]["IsSchool"].ToString().ToLower() == "true")
						{
							bm_Areas.IsSchool = true;
						}
						else
						{
							bm_Areas.IsSchool = false;
						}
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
					bm_Areas.DeptPath = dt.Rows[i]["DeptPath"].ToString();
					list.Add(bm_Areas);
				}
			}
			return list;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00009D78 File Offset: 0x00007F78
		public BM_Areas GetModelByUserName(string UserName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.VarChar, 20)
			};
			array[0].Value = UserName;
			BM_Areas bm_Areas = new BM_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("BM_Areas_GetModelByUserName", array, "ds", this._YunEduConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					bm_Areas.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				bm_Areas.AreaId = dataSet.Tables[0].Rows[0]["AreaId"].ToString();
				bm_Areas.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				bm_Areas.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					bm_Areas.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				bm_Areas.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					bm_Areas.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					bm_Areas.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					bm_Areas.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				bm_Areas.AreaComment = dataSet.Tables[0].Rows[0]["AreaComment"].ToString();
				bm_Areas.AreaPwd = dataSet.Tables[0].Rows[0]["AreaPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						bm_Areas.IsSchool = true;
					}
					else
					{
						bm_Areas.IsSchool = false;
					}
				}
				bm_Areas.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						bm_Areas.IsDirectlyUnder = true;
					}
					else
					{
						bm_Areas.IsDirectlyUnder = false;
					}
				}
				bm_Areas.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				bm_Areas.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				bm_Areas.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				bm_Areas.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				bm_Areas.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				bm_Areas.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				bm_Areas.AreaCode = dataSet.Tables[0].Rows[0]["AreaCode"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropeCode"].ToString() != "")
				{
					bm_Areas.PropeCode = int.Parse(dataSet.Tables[0].Rows[0]["PropeCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						bm_Areas.IsDelete = true;
					}
					else
					{
						bm_Areas.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMB"].ToString().ToLower() == "true")
					{
						bm_Areas.IsMB = true;
					}
					else
					{
						bm_Areas.IsMB = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					bm_Areas.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsSub"] != null && dataSet.Tables[0].Rows[0]["IsSub"].ToString() != "")
				{
					bm_Areas.IsSub = new int?(int.Parse(dataSet.Tables[0].Rows[0]["IsSub"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DeptId"] != null && dataSet.Tables[0].Rows[0]["DeptId"].ToString() != "")
				{
					bm_Areas.DeptId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["DeptId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DeptPath"] != null)
				{
					bm_Areas.DeptPath = dataSet.Tables[0].Rows[0]["DeptPath"].ToString();
				}
				return bm_Areas;
			}
			return null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000A728 File Offset: 0x00008928
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM BM_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000A788 File Offset: 0x00008988
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM BM_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000A824 File Offset: 0x00008A24
		public DataSet SearchBypinYin(int Top, string strWhere, string pinying, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM BM_Areas ");
			stringBuilder.Append(" where 1=1 ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and " + strWhere);
			}
			if (pinying.Trim() != "")
			{
				stringBuilder.Append(" and dbo.fun_getPY(AreaName) like N'" + pinying.Trim() + "%' ");
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000A8FC File Offset: 0x00008AFC
		public DataSet GetStatistics(string ColumnPath)
		{
			return DbHelperSQL.RunProcedure("BM_Areas_admin_statistics", new SqlParameter[]
			{
				new SqlParameter("@columnPath", ColumnPath)
			}, "ds", this._YunEduConnection);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000A934 File Offset: 0x00008B34
		public DataSet GetAreaInfo(Guid UserId, string UserName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = UserId;
			array[1].Value = UserName;
			return DbHelperSQL.RunProcedure("UP_GetAreaInfo", array, "ds", this._YunEduConnection);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000A99C File Offset: 0x00008B9C
		public DataSet GetAreaInfo(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			return DbHelperSQL.RunProcedure("UP_GetAreaInfoByUserId", array, "ds", this._YunEduConnection);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000A9E8 File Offset: 0x00008BE8
		public bool DeleteByDeptId(string strColumnId, string strDeptId)
		{
			string sqlstring = "delete from  BM_Areas where ColumnID=" + strColumnId + " and DeptId=" + strDeptId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000AA20 File Offset: 0x00008C20
		public int AddOrgManage(BM_Areas model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AreaComment", SqlDbType.NVarChar, 1000),
				new SqlParameter("@AreaPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@IsSchool", SqlDbType.Bit, 1),
				new SqlParameter("@HigherDepartments", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsDirectlyUnder", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolProperties", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolPeriod", SqlDbType.NVarChar, 10),
				new SqlParameter("@Location", SqlDbType.NVarChar, 10),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 15),
				new SqlParameter("@PropeCode", SqlDbType.Int, 4),
				new SqlParameter("@cId", SqlDbType.Int, 4),
				new SqlParameter("@IsMB", SqlDbType.Bit, 1),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 20),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsSub", SqlDbType.Int, 4),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.AreaId;
			array[1].Value = model.AreaName;
			array[2].Value = model.ParentID;
			array[3].Value = model.AreaComment;
			array[4].Value = model.AreaPwd;
			array[5].Value = model.IsSchool;
			array[6].Value = model.HigherDepartments;
			array[7].Value = model.IsDirectlyUnder;
			array[8].Value = model.SchoolProperties;
			array[9].Value = model.SchoolPeriod;
			array[10].Value = model.Location;
			array[11].Value = model.Address;
			array[12].Value = model.Postcode;
			array[13].Value = model.Phone;
			array[14].Value = model.PropeCode;
			array[15].Direction = ParameterDirection.Output;
			array[16].Value = model.IsMB;
			array[17].Value = model.UserName;
			array[18].Value = model.UserId;
			array[19].Value = model.IsSub;
			array[20].Value = model.DeptId;
			array[21].Value = model.DeptPath;
			int num;
			DbHelperSQL.RunProcedure("UP_BM_Areas_AddOrgManage", array, out num, this._YunEduConnection);
			return (int)((array[15].Value == "") ? 0 : array[15].Value);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000AD4B File Offset: 0x00008F4B
		public int GetListCount(string where)
		{
			return this.GetModelList(where).Count;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000AD5C File Offset: 0x00008F5C
		public void BindColumnList(string strWhere, int parentDepth, DropDownList ddlColumnId, string SelectedValue, bool showAll, string showAllText)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnid,AreaName,ColumnPath,childNum,ColumnDepth", strWhere, "columnorder asc", this._YunEduConnection).Tables[0].Rows)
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

		// Token: 0x06000095 RID: 149 RVA: 0x0000AEA0 File Offset: 0x000090A0
		public BM_Areas GetPropeCode(string type, string PropeCode, BM_Areas areamodel)
		{
			if (type == "ptzx")
			{
				string key;
				switch (key = PropeCode.Substring(0, 2))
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
				string a;
				if ((a = PropeCode.Substring(2, 1)) != null)
				{
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							if (a == "3")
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
				string a2;
				if ((a2 = PropeCode.Substring(3, 1)) != null)
				{
					if (!(a2 == "1"))
					{
						if (!(a2 == "2"))
						{
							if (a2 == "3")
							{
								areamodel.Location = "农村";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "城市";
					}
				}
			}
			else if (type == "xx")
			{
				string a3;
				if ((a3 = PropeCode.Substring(0, 2)) != null)
				{
					if (!(a3 == "11"))
					{
						if (!(a3 == "12"))
						{
							if (!(a3 == "17"))
							{
								if (!(a3 == "18"))
								{
									if (a3 == "19")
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
				string a4;
				if ((a4 = PropeCode.Substring(2, 1)) != null)
				{
					if (!(a4 == "1"))
					{
						if (!(a4 == "2"))
						{
							if (a4 == "3")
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
				string a5;
				if ((a5 = PropeCode.Substring(3, 1)) != null)
				{
					if (!(a5 == "1"))
					{
						if (!(a5 == "2"))
						{
							if (a5 == "3")
							{
								areamodel.Location = "农村";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "城市";
					}
				}
			}
			else if (type == "yey")
			{
				string a6;
				if ((a6 = PropeCode.Substring(0, 2)) != null)
				{
					if (!(a6 == "61"))
					{
						if (!(a6 == "62"))
						{
							if (a6 == "69")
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
				string a7;
				if ((a7 = PropeCode.Substring(2, 1)) != null)
				{
					if (!(a7 == "1"))
					{
						if (!(a7 == "2"))
						{
							if (a7 == "3")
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
				string a8;
				if ((a8 = PropeCode.Substring(3, 1)) != null)
				{
					if (!(a8 == "1"))
					{
						if (!(a8 == "2"))
						{
							if (a8 == "3")
							{
								areamodel.Location = "农村";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "城市";
					}
				}
			}
			else if (type == "tsjy")
			{
				string key2;
				switch (key2 = PropeCode.Substring(0, 2))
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
				string a9;
				if ((a9 = PropeCode.Substring(2, 1)) != null)
				{
					if (!(a9 == "1"))
					{
						if (!(a9 == "2"))
						{
							if (a9 == "3")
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
				string a10;
				if ((a10 = PropeCode.Substring(3, 1)) != null)
				{
					if (!(a10 == "1"))
					{
						if (!(a10 == "2"))
						{
							if (a10 == "3")
							{
								areamodel.Location = "农村";
							}
						}
						else
						{
							areamodel.Location = "县城";
						}
					}
					else
					{
						areamodel.Location = "城市";
					}
				}
			}
			return areamodel;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000B530 File Offset: 0x00009730
		public string GetAreaStrWhereByRole(string role, BM_Areas modelarea)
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

		// Token: 0x06000097 RID: 151 RVA: 0x0000B5A8 File Offset: 0x000097A8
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

		// Token: 0x06000098 RID: 152 RVA: 0x0000B63C File Offset: 0x0000983C
		public void BindAreaDropDown(DropDownList ddlObj, string parentId, bool isPostPack, string selectedValue = "", string defaultText = "请选择", string defaultValue = "", bool isEdit = false)
		{
			ddlObj.Items.Clear();
			if (!string.IsNullOrEmpty(parentId))
			{
				DataSet listByVW = GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnid,AreaName", "ParentID=" + parentId + " and IsDelete=0 and IsSub=0", "columnorder asc", this._YunEduConnection);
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

		// Token: 0x04000001 RID: 1
		private string[] _YunEduConnection = new string[1];
	}
}
