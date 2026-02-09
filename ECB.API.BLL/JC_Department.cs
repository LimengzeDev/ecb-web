using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200004A RID: 74
	public class JC_Department
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x000481F0 File Offset: 0x000463F0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ID", "JC_Department");
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00048214 File Offset: 0x00046414
		public bool Exists(int ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Department_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00048274 File Offset: 0x00046474
		public bool Add(JC_Department model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeptDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChildsNum", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.DeptName;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.Columnpath;
			array[5].Value = model.DeptPhone;
			array[6].Value = model.DeptDesc;
			array[7].Value = model.ChildsNum;
			array[8].Value = model.OrderId;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Department_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000483D8 File Offset: 0x000465D8
		public bool Add(JC_Department model, ref int deptId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeptDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChildsNum", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.DeptName;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.Columnpath;
			array[5].Value = model.DeptPhone;
			array[6].Value = model.DeptDesc;
			array[7].Value = model.ChildsNum;
			if (model.OrderId == null)
			{
				model.OrderId = new int?(0);
			}
			array[8].Value = model.OrderId;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Department_ADD", array, out num, null);
			if (array[0].Value != null)
			{
				deptId = int.Parse(array[0].Value.ToString());
			}
			return num > 0;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00048588 File Offset: 0x00046788
		public bool Update(JC_Department model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 10),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeptDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChildsNum", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.DeptName;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.Columnpath;
			array[5].Value = model.DeptPhone;
			array[6].Value = model.DeptDesc;
			array[7].Value = model.ChildsNum;
			array[8].Value = model.OrderId;
			DbHelperSQL.RunProcedure("UP_JC_Department_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000486F8 File Offset: 0x000468F8
		public bool Delete(int ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Department_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00048758 File Offset: 0x00046958
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Department ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000487B4 File Offset: 0x000469B4
		public JC_Department GetModel(int ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			JC_Department jc_Department = new JC_Department();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Department_GetModel", array, "ds", null);
			JC_Department result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00048850 File Offset: 0x00046A50
		public JC_Department DataRowToModel(DataRow row)
		{
			JC_Department jc_Department = new JC_Department();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Department.ID = int.Parse(row["ID"].ToString());
				}
				if (row["DeptName"] != null)
				{
					jc_Department.DeptName = row["DeptName"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					jc_Department.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_Department.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					jc_Department.Columnpath = row["Columnpath"].ToString();
				}
				if (row["DeptPhone"] != null)
				{
					jc_Department.DeptPhone = row["DeptPhone"].ToString();
				}
				if (row["DeptDesc"] != null)
				{
					jc_Department.DeptDesc = row["DeptDesc"].ToString();
				}
				if (row["ChildsNum"] != null && row["ChildsNum"].ToString() != "")
				{
					jc_Department.ChildsNum = new int?(int.Parse(row["ChildsNum"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					jc_Department.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["DeptDepth"] != null && row["DeptDepth"].ToString() != "")
				{
					jc_Department.DeptDepth = new int?(int.Parse(row["DeptDepth"].ToString()));
				}
				if (row["DeptPath"] != null && row["DeptPath"].ToString() != "")
				{
					jc_Department.DeptPath = row["DeptPath"].ToString();
				}
			}
			return jc_Department;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00048B68 File Offset: 0x00046D68
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,DeptName,ParentId,ColumnId,Columnpath,DeptPhone,DeptDesc,ChildsNum,OrderId,DeptDepth,DeptPath ");
			stringBuilder.Append(" FROM JC_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00048BD0 File Offset: 0x00046DD0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,DeptName,ParentId,ColumnId,Columnpath,DeptPhone,DeptDesc,ChildsNum,OrderId,DeptDepth,DeptPath ");
			stringBuilder.Append(" FROM JC_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00048C7C File Offset: 0x00046E7C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Department ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00048CF0 File Offset: 0x00046EF0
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Department T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00048DB4 File Offset: 0x00046FB4
		public List<JC_Department> GetModelByUserId(Guid userId)
		{
			List<JC_Department> list = new List<JC_Department>();
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			stringBuilder.Append("SELECT * FROM JC_Department WHERE id IN (");
			stringBuilder.Append("SELECT ISNULL(deptid,'') deptid FROM BM_Areas WHERE userid=@UserId");
			stringBuilder.Append(" UNION ");
			stringBuilder.Append("SELECT ISNULL(a.deptid,'') deptid FROM JC_TeacherDept a inner JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE b.userid=@UserId");
			stringBuilder.Append(")");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			List<JC_Department> result;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					JC_Department item = this.DataRowToModel(row);
					list.Add(item);
				}
				result = list;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00048F04 File Offset: 0x00047104
		public bool DeleteByColumnId(int columnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@columnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			string sqlstring = "DELETE JC_TeacherDept WHERE DeptId IN (SELECT id FROM JC_Department WHERE ColumnId=@columnId)\r\n            DELETE JC_Department WHERE ColumnId=@columnId";
			DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return true;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00048F50 File Offset: 0x00047150
		public DataSet GetList(int columnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@columnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			string sqlstring = "select ID,DeptName,DeptDepth,DeptPath,ParentId from JC_Department where columnid=@columnId order by orderid";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00048F9C File Offset: 0x0004719C
		public DataSet GetList(int columnId, int parentId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@columnId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = parentId;
			string sqlstring = "select ID,DeptName,DeptDepth,DeptPath,ParentId from JC_Department where columnid=@columnId and ParentId=@ParentId order by orderid";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00049008 File Offset: 0x00047208
		public DataSet GetTeacherDeptList(int columnId, int parentId, string where)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@columnId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = parentId;
			DataSet result;
			if (where != "")
			{
				string sqlstring = "select ID,DeptName,DeptDepth,DeptPath,ParentId from JC_Department where columnid=@columnId and ID IN( SELECT DeptId FROM JC_TeacherDept t LEFT JOIN UserInfos u ON t.TeacherNo = u.UserNo AND t.SchoolColumnPath = u.ColumnPath WHERE SchoolColumnID=@columnId and u.TName like '%" + where + "%') order by orderid";
				DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
				result = dataSet;
			}
			else
			{
				string sqlstring = "select ID,DeptName,DeptDepth,DeptPath,ParentId from JC_Department where columnid=@columnId and ParentId=@ParentId  order by orderid";
				DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
				result = dataSet;
			}
			return result;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x000490A8 File Offset: 0x000472A8
		public DataSet GetListByDepth(int columnId, int depth)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@columnId", SqlDbType.Int, 4),
				new SqlParameter("@DeptDepth", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = depth;
			string sqlstring = "select ID,DeptName,DeptDepth,DeptPath,ParentId from JC_Department where columnid=@columnId and DeptDepth=@DeptDepth order by orderid";
			return DbHelperSQL.Query(sqlstring, array, null);
		}
	}
}
