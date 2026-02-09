using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000050 RID: 80
	public class OA_Areas
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x00044A8C File Offset: 0x00042C8C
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

		// Token: 0x06000439 RID: 1081 RVA: 0x00044AD8 File Offset: 0x00042CD8
		public int Add(OA_Areas model)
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
				new SqlParameter("@ColumnID", SqlDbType.Int)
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
			array[18].Value = model.ColumnID;
			int num;
			DbHelperSQL.RunProcedure("UP_OA_Areas_ADD", array, out num, null);
			return (int)((array[15].Value == "") ? 0 : array[15].Value);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00044D94 File Offset: 0x00042F94
		public bool Update(OA_Areas model)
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
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1)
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
			DbHelperSQL.RunProcedure("OA_Areas_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000450CC File Offset: 0x000432CC
		public bool UpdateColumn(OA_Areas model)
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
			DbHelperSQL.RunProcedure("UP_OA_Areas_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000451C0 File Offset: 0x000433C0
		public bool Delete(int ColumnID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			DbHelperSQL.RunProcedure("OA_Areas_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0004520C File Offset: 0x0004340C
		public bool DeleteList(string ColumnIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BM_Areas ");
			stringBuilder.Append(" where ColumnID in (" + ColumnIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00045258 File Offset: 0x00043458
		public OA_Areas GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			OA_Areas oa_Areas = new OA_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("OA_Areas_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					oa_Areas.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				oa_Areas.AreaId = dataSet.Tables[0].Rows[0]["AreaId"].ToString();
				oa_Areas.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				oa_Areas.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					oa_Areas.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				oa_Areas.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					oa_Areas.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					oa_Areas.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					oa_Areas.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				oa_Areas.AreaComment = dataSet.Tables[0].Rows[0]["AreaComment"].ToString();
				oa_Areas.AreaPwd = dataSet.Tables[0].Rows[0]["AreaPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						oa_Areas.IsSchool = true;
					}
					else
					{
						oa_Areas.IsSchool = false;
					}
				}
				oa_Areas.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDirectlyUnder = true;
					}
					else
					{
						oa_Areas.IsDirectlyUnder = false;
					}
				}
				oa_Areas.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				oa_Areas.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				oa_Areas.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				oa_Areas.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				oa_Areas.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				oa_Areas.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropeCode"].ToString() != "")
				{
					oa_Areas.PropeCode = int.Parse(dataSet.Tables[0].Rows[0]["PropeCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDelete = true;
					}
					else
					{
						oa_Areas.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMB"].ToString().ToLower() == "true")
					{
						oa_Areas.IsMB = true;
					}
					else
					{
						oa_Areas.IsMB = false;
					}
				}
				return oa_Areas;
			}
			return null;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00045A10 File Offset: 0x00043C10
		public OA_Areas GetModelByUserName(string UserName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.VarChar, 20)
			};
			array[0].Value = UserName;
			OA_Areas oa_Areas = new OA_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("OA_Areas_GetModelByUserName", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					oa_Areas.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				oa_Areas.AreaId = dataSet.Tables[0].Rows[0]["AreaId"].ToString();
				oa_Areas.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				oa_Areas.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					oa_Areas.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				oa_Areas.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					oa_Areas.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					oa_Areas.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					oa_Areas.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				oa_Areas.AreaComment = dataSet.Tables[0].Rows[0]["AreaComment"].ToString();
				oa_Areas.AreaPwd = dataSet.Tables[0].Rows[0]["AreaPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						oa_Areas.IsSchool = true;
					}
					else
					{
						oa_Areas.IsSchool = false;
					}
				}
				oa_Areas.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDirectlyUnder = true;
					}
					else
					{
						oa_Areas.IsDirectlyUnder = false;
					}
				}
				oa_Areas.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				oa_Areas.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				oa_Areas.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				oa_Areas.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				oa_Areas.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				oa_Areas.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropeCode"].ToString() != "")
				{
					oa_Areas.PropeCode = int.Parse(dataSet.Tables[0].Rows[0]["PropeCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDelete = true;
					}
					else
					{
						oa_Areas.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMB"].ToString().ToLower() == "true")
					{
						oa_Areas.IsMB = true;
					}
					else
					{
						oa_Areas.IsMB = false;
					}
				}
				return oa_Areas;
			}
			return null;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000461C8 File Offset: 0x000443C8
		public OA_Areas GetModelByAreaName(string areaName, int columnDepth)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Areaname", SqlDbType.VarChar, 20),
				new SqlParameter("@columnDepth", SqlDbType.Int)
			};
			array[0].Value = areaName;
			array[1].Value = columnDepth;
			OA_Areas oa_Areas = new OA_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_OA_Areas_GetModelByAreaName", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					oa_Areas.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				oa_Areas.AreaId = dataSet.Tables[0].Rows[0]["AreaId"].ToString();
				oa_Areas.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				oa_Areas.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					oa_Areas.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				oa_Areas.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					oa_Areas.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					oa_Areas.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					oa_Areas.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				oa_Areas.AreaComment = dataSet.Tables[0].Rows[0]["AreaComment"].ToString();
				oa_Areas.AreaPwd = dataSet.Tables[0].Rows[0]["AreaPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						oa_Areas.IsSchool = true;
					}
					else
					{
						oa_Areas.IsSchool = false;
					}
				}
				oa_Areas.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDirectlyUnder = true;
					}
					else
					{
						oa_Areas.IsDirectlyUnder = false;
					}
				}
				oa_Areas.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				oa_Areas.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				oa_Areas.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				oa_Areas.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				oa_Areas.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				oa_Areas.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropeCode"].ToString() != "")
				{
					oa_Areas.PropeCode = int.Parse(dataSet.Tables[0].Rows[0]["PropeCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDelete = true;
					}
					else
					{
						oa_Areas.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMB"].ToString().ToLower() == "true")
					{
						oa_Areas.IsMB = true;
					}
					else
					{
						oa_Areas.IsMB = false;
					}
				}
				return oa_Areas;
			}
			return null;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0004699C File Offset: 0x00044B9C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM OA_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000469F8 File Offset: 0x00044BF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM OA_Areas ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00046A90 File Offset: 0x00044C90
		public DataSet SearchBypinYin(int Top, string strWhere, string pinying, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM OA_Areas ");
			stringBuilder.Append(" where 1=1 ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and " + strWhere);
			}
			if (pinying.Trim() != "")
			{
				stringBuilder.Append(" and dbo.fun_getPY(AreaName) like N'%" + pinying.Trim() + "%' ");
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00046B60 File Offset: 0x00044D60
		public DataSet GetStatistics(string ColumnPath)
		{
			return DbHelperSQL.RunProcedure("OA_Areas_admin_statistics", new SqlParameter[]
			{
				new SqlParameter("@columnPath", ColumnPath)
			}, "ds", null);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00046B94 File Offset: 0x00044D94
		public OA_Areas GetModel(string AreaId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.VarChar, 20)
			};
			array[0].Value = AreaId;
			OA_Areas oa_Areas = new OA_Areas();
			DataSet dataSet = DbHelperSQL.RunProcedure("OA_Areas_GetModelByAreaId", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					oa_Areas.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				oa_Areas.AreaId = dataSet.Tables[0].Rows[0]["AreaId"].ToString();
				oa_Areas.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				oa_Areas.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					oa_Areas.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				oa_Areas.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					oa_Areas.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					oa_Areas.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					oa_Areas.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				oa_Areas.AreaComment = dataSet.Tables[0].Rows[0]["AreaComment"].ToString();
				oa_Areas.AreaPwd = dataSet.Tables[0].Rows[0]["AreaPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						oa_Areas.IsSchool = true;
					}
					else
					{
						oa_Areas.IsSchool = false;
					}
				}
				oa_Areas.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDirectlyUnder = true;
					}
					else
					{
						oa_Areas.IsDirectlyUnder = false;
					}
				}
				oa_Areas.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				oa_Areas.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				oa_Areas.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				oa_Areas.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				oa_Areas.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				oa_Areas.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropeCode"].ToString() != "")
				{
					oa_Areas.PropeCode = int.Parse(dataSet.Tables[0].Rows[0]["PropeCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Areas.IsDelete = true;
					}
					else
					{
						oa_Areas.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsMB"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsMB"].ToString().ToLower() == "true")
					{
						oa_Areas.IsMB = true;
					}
					else
					{
						oa_Areas.IsMB = false;
					}
				}
				return oa_Areas;
			}
			return null;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0004734C File Offset: 0x0004554C
		public string GetAreaNameByPath(string columnPath)
		{
			string text = "";
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			for (int i = 0; i < array.Length; i++)
			{
				int columnID = int.Parse(array[i]);
				OA_Areas model = this.GetModel(columnID);
				if (model != null)
				{
					text = text + model.AreaName + " - ";
				}
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 2);
			}
			return text;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000473CC File Offset: 0x000455CC
		public DataSet SearchByPinYin(int Top, string strWhere, string pinying, string filedOrder)
		{
			Regex regex = new Regex("^[A-Za-z]+$");
			if (pinying.Trim() != "" && regex.IsMatch(pinying))
			{
				return this.SearchBypinYin(Top, strWhere, pinying, filedOrder);
			}
			return this.SearchBypinYin(Top, strWhere, "", filedOrder);
		}
	}
}
