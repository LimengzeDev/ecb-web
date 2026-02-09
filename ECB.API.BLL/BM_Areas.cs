using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200000A RID: 10
	public class BM_Areas
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x0000F034 File Offset: 0x0000D234
		public bool Exists(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("BM_Areas_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000F094 File Offset: 0x0000D294
		public int Add(BM_Areas model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AreaComment", SqlDbType.NVarChar, 1000),
				new SqlParameter("@AreaPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@IsSchool", SqlDbType.Int, 4),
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
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@StageTypeCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@GroupId", SqlDbType.NVarChar, 20)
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
			array[22].Value = model.StageTypeCode;
			array[23].Value = model.GroupId;
			int num;
			DbHelperSQL.RunProcedure("UP_BM_Areas_ADD", array, out num, null);
			return (int)((array[15].Value.ToString() == "") ? 0 : array[15].Value);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000F424 File Offset: 0x0000D624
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
				new SqlParameter("@IsSchool", SqlDbType.Int, 4),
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
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@StageTypeCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@GroupId", SqlDbType.NVarChar, 20)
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
			array[27].Value = model.StageTypeCode;
			array[28].Value = model.OrderId;
			array[29].Value = model.GroupId;
			DbHelperSQL.RunProcedure("BM_Areas_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000F884 File Offset: 0x0000DA84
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
			DbHelperSQL.RunProcedure("UP_BM_Areas_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000F990 File Offset: 0x0000DB90
		public bool Delete(int ColumnID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			DbHelperSQL.RunProcedure("BM_Areas_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		public bool DeleteList(string ColumnIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BM_Areas ");
			stringBuilder.Append(" where ColumnID in (" + ColumnIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000FA4C File Offset: 0x0000DC4C
		public BM_Areas GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			BM_Areas bm_Areas = new BM_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("BM_Areas_GetModel", array, "ds", null);
			BM_Areas result;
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
					bm_Areas.ColumnDepth = int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString());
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
					bm_Areas.IsSchool = int.Parse(dataSet.Tables[0].Rows[0]["IsSchool"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["StageTypeCode"] != null)
				{
					bm_Areas.StageTypeCode = dataSet.Tables[0].Rows[0]["StageTypeCode"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrderId"] != null && dataSet.Tables[0].Rows[0]["OrderId"].ToString() != "")
				{
					bm_Areas.OrderId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["OrderId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["GroupId"] != null)
				{
					bm_Areas.GroupId = dataSet.Tables[0].Rows[0]["GroupId"].ToString();
				}
				result = bm_Areas;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000105E8 File Offset: 0x0000E7E8
		public BM_Areas GetModelByUserName(string UserName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.VarChar, 20)
			};
			array[0].Value = UserName;
			BM_Areas bm_Areas = new BM_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("BM_Areas_GetModelByUserName", array, "ds", null);
			BM_Areas result;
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
					bm_Areas.ColumnDepth = int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString());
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
					bm_Areas.IsSchool = int.Parse(dataSet.Tables[0].Rows[0]["IsSchool"].ToString());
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
				if (dataSet.Tables[0].Rows[0]["StageTypeCode"] != null)
				{
					bm_Areas.StageTypeCode = dataSet.Tables[0].Rows[0]["StageTypeCode"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["GroupId"] != null)
				{
					bm_Areas.GroupId = dataSet.Tables[0].Rows[0]["GroupId"].ToString();
				}
				result = bm_Areas;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000110E8 File Offset: 0x0000F2E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM BM_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00011150 File Offset: 0x0000F350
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
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00011214 File Offset: 0x0000F414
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
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00011300 File Offset: 0x0000F500
		public DataSet GetStatistics(string ColumnPath)
		{
			return DbHelperSQL.RunProcedure("BM_Areas_admin_statistics", new SqlParameter[]
			{
				new SqlParameter("@columnPath", ColumnPath)
			}, "ds", null);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00011338 File Offset: 0x0000F538
		public DataSet GetAreaInfo(Guid UserId, string UserName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = UserId;
			array[1].Value = UserName;
			return DbHelperSQL.RunProcedure("UP_GetAreaInfo", array, "ds", null);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000113A0 File Offset: 0x0000F5A0
		public DataSet GetAreaInfo(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			return DbHelperSQL.RunProcedure("UP_GetAreaInfoByUserId", array, "ds", null);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000113EC File Offset: 0x0000F5EC
		public bool DeleteByDeptId(string strColumnId, string strDeptId)
		{
			string sqlstring = "delete from  BM_Areas where ColumnID=" + strColumnId + " and DeptId=" + strDeptId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return num > 0;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0001142C File Offset: 0x0000F62C
		public int AddOrgManage(BM_Areas model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@AreaComment", SqlDbType.NVarChar, 1000),
				new SqlParameter("@AreaPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@IsSchool", SqlDbType.Int, 4),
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
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@GroupId", SqlDbType.NVarChar, 20)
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
			array[22].Value = model.OrderId;
			array[23].Value = model.GroupId;
			int num;
			DbHelperSQL.RunProcedure("UP_BM_Areas_AddOrgManage", array, out num, null);
			return (int)((array[15].Value == "") ? 0 : array[15].Value);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000117B8 File Offset: 0x0000F9B8
		public DataSet GetOrgUserInfos(int deptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.UserID,c.DeptName,a.TName CName,a.Telephone Phone\r\n            FROM   (\r\n                       SELECT *\r\n                       FROM   UserInfos\r\n                       WHERE  isorg = 1 \r\n                   ) a\r\n                   LEFT JOIN JC_TeacherDept b\r\n                        ON  a.UserNo = b.TeacherNo\r\n                   LEFT JOIN JC_Department c\r\n                        ON  b.DeptId = c.ID\r\n            WHERE b.DeptId=@DeptId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptId", SqlDbType.Int, 4)
			};
			array[0].Value = deptId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00011810 File Offset: 0x0000FA10
		public DataSet GetOrgUserInfos(int columnId, string keywords)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.UserID,c.DeptName,a.TName CName,a.Telephone Phone\r\n            FROM   (\r\n                       SELECT *\r\n                       FROM   UserInfos\r\n                       WHERE  isorg = 1 AND ColumnId=@ColumnId and TName like @keyword+'%'\r\n                   ) a\r\n                   LEFT JOIN JC_TeacherDept b\r\n                        ON  a.UserNo = b.TeacherNo\r\n                   LEFT JOIN JC_Department c\r\n                        ON  b.DeptId = c.ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@keyword", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = keywords;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00011884 File Offset: 0x0000FA84
		public bool SetGroupSchool(int columnId, string[] groupSchools)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add("update BM_Areas set GroupId='' where GroupId='" + columnId + "'");
			if (groupSchools != null && groupSchools.Length > 0)
			{
				arrayList.Add(string.Concat(new object[]
				{
					" update BM_Areas set GroupId='",
					columnId,
					"' where ColumnID in (",
					string.Join(",", groupSchools),
					")"
				}));
			}
			int num = DbHelperSQL.ExecuteSqlTran(arrayList, null);
			return num > 0;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00011924 File Offset: 0x0000FB24
		public DataSet GetGroupSchools(int groupId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM BM_Areas ");
			stringBuilder.Append(" where GroupId='" + groupId + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0001197C File Offset: 0x0000FB7C
		public DataSet GetSchools(string columnPath, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnID,AreaName FROM BM_Areas where IsSchool>0 and ColumnPath+'|' like @ColumnPath+'|%' and AreaName like @Name+'%'");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnPath;
			array[1].Value = name;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000119F0 File Offset: 0x0000FBF0
		public DataSet GetAreas(string columnPath, string name, string ids = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnID,AreaName,IsSchool FROM BM_Areas where isSub=0 and ColumnPath+'|' like @ColumnPath+'|%' and AreaName like @Name+'%'");
			if (!string.IsNullOrEmpty(ids))
			{
				stringBuilder.Append(" and ColumnID in (" + ids + ")");
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnPath;
			array[1].Value = name;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
