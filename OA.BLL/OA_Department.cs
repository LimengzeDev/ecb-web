using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000051 RID: 81
	public class OA_Department
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x00047422 File Offset: 0x00045622
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("DeptID", "OA_Department");
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00047434 File Offset: 0x00045634
		public bool Exists(int DeptID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Department");
			stringBuilder.Append(" where DeptID=@DeptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptID", SqlDbType.Int, 4)
			};
			array[0].Value = DeptID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00047494 File Offset: 0x00045694
		public int Add(OA_Department model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeptDepth", SqlDbType.Int, 4),
				new SqlParameter("@DeptOrder", SqlDbType.Int, 4),
				new SqlParameter("@DeptIntro", SqlDbType.NVarChar, 3000),
				new SqlParameter("@DeptPic", SqlDbType.NVarChar, 50),
				new SqlParameter("@ChildNum", SqlDbType.Int, 4),
				new SqlParameter("@DeptPhone", SqlDbType.VarChar, 50),
				new SqlParameter("@DeptFax", SqlDbType.NVarChar, 50),
				new SqlParameter("@LeaderName", SqlDbType.NVarChar, 20),
				new SqlParameter("@LeaderID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Description", SqlDbType.NVarChar, 255),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ParentID;
			array[1].Value = model.DeptName;
			array[2].Value = model.DeptPath;
			array[3].Value = model.DeptDepth;
			array[4].Value = model.DeptOrder;
			array[5].Value = model.DeptIntro;
			array[6].Value = model.DeptPic;
			array[7].Value = model.ChildNum;
			array[8].Value = model.DeptPhone;
			array[9].Value = model.DeptFax;
			array[10].Value = model.LeaderName;
			array[11].Value = model.LeaderID;
			array[12].Value = model.Description;
			array[13].Value = model.AreaID;
			array[14].Value = model.AreaPath;
			int num;
			return DbHelperSQL.RunProcedure("OA_Department_ADD", array, out num, null);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000476B0 File Offset: 0x000458B0
		public bool Update(OA_Department model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Department set ");
			stringBuilder.Append("DeptName=@DeptName,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("DeptPath=@DeptPath,");
			stringBuilder.Append("DeptDepth=@DeptDepth,");
			stringBuilder.Append("DeptOrder=@DeptOrder,");
			stringBuilder.Append("DeptIntro=@DeptIntro,");
			stringBuilder.Append("ApplicationId=@ApplicationId,");
			stringBuilder.Append("DeptPic=@DeptPic,");
			stringBuilder.Append("ChildNum=@ChildNum,");
			stringBuilder.Append("DeptPhone=@DeptPhone,");
			stringBuilder.Append("DeptFax=@DeptFax,");
			stringBuilder.Append("LeaderName=@LeaderName,");
			stringBuilder.Append("LeaderID=@LeaderID,");
			stringBuilder.Append("Description=@Description");
			stringBuilder.Append(" where DeptID=@DeptID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.VarChar, 500),
				new SqlParameter("@DeptDepth", SqlDbType.Int, 4),
				new SqlParameter("@DeptOrder", SqlDbType.Int, 4),
				new SqlParameter("@DeptIntro", SqlDbType.NVarChar, 1000),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptPic", SqlDbType.VarChar, 100),
				new SqlParameter("@ChildNum", SqlDbType.Int, 4),
				new SqlParameter("@DeptPhone", SqlDbType.VarChar, 50),
				new SqlParameter("@DeptFax", SqlDbType.NVarChar, 50),
				new SqlParameter("@LeaderName", SqlDbType.NVarChar, 20),
				new SqlParameter("@LeaderID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Description", SqlDbType.NVarChar, 255),
				new SqlParameter("@DeptID", SqlDbType.Int, 4)
			};
			array[0].Value = model.DeptName;
			array[1].Value = model.ParentID;
			array[2].Value = model.DeptPath;
			array[3].Value = model.DeptDepth;
			array[4].Value = model.DeptOrder;
			array[5].Value = model.DeptIntro;
			array[6].Value = model.ApplicationId;
			array[7].Value = model.DeptPic;
			array[8].Value = model.ChildNum;
			array[9].Value = model.DeptPhone;
			array[10].Value = model.DeptFax;
			array[11].Value = model.LeaderName;
			array[12].Value = model.LeaderID;
			array[13].Value = model.Description;
			array[14].Value = model.DeptID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000479A4 File Offset: 0x00045BA4
		public bool Delete(int DeptID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Department ");
			stringBuilder.Append(" where DeptID=@DeptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptID", SqlDbType.Int, 4)
			};
			array[0].Value = DeptID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00047A0C File Offset: 0x00045C0C
		public bool DeleteList(string DeptIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Department ");
			stringBuilder.Append(" where DeptID in (" + DeptIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00047A58 File Offset: 0x00045C58
		public OA_Department GetModel(int DeptID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 DeptID,DeptName,ParentID,DeptPath,DeptDepth,DeptOrder,DeptIntro,ApplicationId,DeptPic,ChildNum,DeptPhone,DeptFax,LeaderName,LeaderID,Description from OA_Department ");
			stringBuilder.Append(" where DeptID=@DeptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptID", SqlDbType.Int, 4)
			};
			array[0].Value = DeptID;
			new OA_Department();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00047AF8 File Offset: 0x00045CF8
		public OA_Department DataRowToModel(DataRow row)
		{
			OA_Department oa_Department = new OA_Department();
			if (row != null)
			{
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_Department.DeptID = int.Parse(row["DeptID"].ToString());
				}
				if (row["DeptName"] != null)
				{
					oa_Department.DeptName = row["DeptName"].ToString();
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					oa_Department.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["DeptPath"] != null)
				{
					oa_Department.DeptPath = row["DeptPath"].ToString();
				}
				if (row["DeptDepth"] != null && row["DeptDepth"].ToString() != "")
				{
					oa_Department.DeptDepth = new int?(int.Parse(row["DeptDepth"].ToString()));
				}
				if (row["DeptOrder"] != null && row["DeptOrder"].ToString() != "")
				{
					oa_Department.DeptOrder = new int?(int.Parse(row["DeptOrder"].ToString()));
				}
				if (row["DeptIntro"] != null)
				{
					oa_Department.DeptIntro = row["DeptIntro"].ToString();
				}
				if (row["ApplicationId"] != null && row["ApplicationId"].ToString() != "")
				{
					oa_Department.ApplicationId = new Guid(row["ApplicationId"].ToString());
				}
				if (row["DeptPic"] != null)
				{
					oa_Department.DeptPic = row["DeptPic"].ToString();
				}
				if (row["ChildNum"] != null && row["ChildNum"].ToString() != "")
				{
					oa_Department.ChildNum = new int?(int.Parse(row["ChildNum"].ToString()));
				}
				if (row["DeptPhone"] != null)
				{
					oa_Department.DeptPhone = row["DeptPhone"].ToString();
				}
				if (row["DeptFax"] != null)
				{
					oa_Department.DeptFax = row["DeptFax"].ToString();
				}
				if (row["LeaderName"] != null)
				{
					oa_Department.LeaderName = row["LeaderName"].ToString();
				}
				if (row["LeaderID"] != null && row["LeaderID"].ToString() != "")
				{
					oa_Department.LeaderID = new Guid(row["LeaderID"].ToString());
				}
				if (row["Description"] != null)
				{
					oa_Department.Description = row["Description"].ToString();
				}
			}
			return oa_Department;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00047E1C File Offset: 0x0004601C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DeptID,DeptName,ParentID,DeptPath,DeptDepth,DeptOrder,DeptIntro,ApplicationId,DeptPic,ChildNum,DeptPhone,DeptFax,LeaderName,LeaderID,Description ");
			stringBuilder.Append(" FROM OA_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00047E78 File Offset: 0x00046078
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" DeptID,DeptName,ParentID,DeptPath,DeptDepth,DeptOrder,DeptIntro,ApplicationId,DeptPic,ChildNum,DeptPhone,DeptFax,LeaderName,LeaderID,Description ");
			stringBuilder.Append(" FROM OA_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00047F10 File Offset: 0x00046110
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00047F6C File Offset: 0x0004616C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.DeptID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Department T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00048020 File Offset: 0x00046220
		public string GetUserDeptStr(string deptId, string result)
		{
			if (deptId.Equals("0"))
			{
				return "无部门";
			}
			OA_Department model = this.GetModel(int.Parse(deptId));
			if (model != null && model.ParentID != 0)
			{
				result = result.Insert(0, " - " + model.DeptName);
				result = this.GetUserDeptStr(model.ParentID.ToString(), result);
			}
			else
			{
				result = result.Insert(0, model.DeptName);
			}
			return result;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x000480B8 File Offset: 0x000462B8
		public List<OA_Department> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000480E0 File Offset: 0x000462E0
		public List<OA_Department> DataTableToList(DataTable dt)
		{
			List<OA_Department> list = new List<OA_Department>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_Department oa_Department = this.DataRowToModel(dt.Rows[i]);
					if (oa_Department != null)
					{
						list.Add(oa_Department);
					}
				}
			}
			return list;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00048130 File Offset: 0x00046330
		public int? GetDeptIDByName(string depName)
		{
			List<OA_Department> modelList = this.GetModelList("DeptName='" + depName + "'");
			if (modelList.Count > 0)
			{
				return new int?(modelList[0].DeptID);
			}
			return new int?(0);
		}
	}
}
