using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200000F RID: 15
	public class JC_Department : IJC_Department
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x0000DAD0 File Offset: 0x0000BCD0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ID", "JC_Department");
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000DAF4 File Offset: 0x0000BCF4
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

		// Token: 0x060000C8 RID: 200 RVA: 0x0000DB54 File Offset: 0x0000BD54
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

		// Token: 0x060000C9 RID: 201 RVA: 0x0000DCB8 File Offset: 0x0000BEB8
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

		// Token: 0x060000CA RID: 202 RVA: 0x0000DE68 File Offset: 0x0000C068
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

		// Token: 0x060000CB RID: 203 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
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

		// Token: 0x060000CC RID: 204 RVA: 0x0000E038 File Offset: 0x0000C238
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Department ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000E094 File Offset: 0x0000C294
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

		// Token: 0x060000CE RID: 206 RVA: 0x0000E130 File Offset: 0x0000C330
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

		// Token: 0x060000CF RID: 207 RVA: 0x0000E448 File Offset: 0x0000C648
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

		// Token: 0x060000D0 RID: 208 RVA: 0x0000E4B0 File Offset: 0x0000C6B0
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

		// Token: 0x060000D1 RID: 209 RVA: 0x0000E55C File Offset: 0x0000C75C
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

		// Token: 0x060000D2 RID: 210 RVA: 0x0000E5D0 File Offset: 0x0000C7D0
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

		// Token: 0x060000D3 RID: 211 RVA: 0x0000E694 File Offset: 0x0000C894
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

		// Token: 0x060000D4 RID: 212 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
		public DataSet GetList(int columnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@columnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			string sqlstring = "select ID,DeptName from JC_Department where columnid=@columnId order by orderid";
			return DbHelperSQL.Query(sqlstring, array, null);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000E72C File Offset: 0x0000C92C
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

		// Token: 0x060000D6 RID: 214 RVA: 0x0000E798 File Offset: 0x0000C998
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
