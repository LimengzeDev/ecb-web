using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Leave.Model;
using YunEdu.DBUtility;

namespace Leave.BLL
{
	// Token: 0x02000002 RID: 2
	public class Leave_check_range
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_check_range");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(Leave_check_range model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Leave_check_range(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,FlowGroupId,DeptId,LastEditor,LastEditTime,DeptPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@FlowGroupId,@DeptId,@LastEditor,@LastEditTime,@DeptPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptId", SqlDbType.NVarChar, 10),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 150)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.FlowGroupId;
			array[4].Value = model.DeptId;
			array[5].Value = model.LastEditor;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.DeptPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002258 File Offset: 0x00000458
		public bool Update(Leave_check_range model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Leave_check_range set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("DeptId=@DeptId,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("DeptPath=@DeptPath");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptId", SqlDbType.NVarChar, 10),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 150),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.FlowGroupId;
			array[3].Value = model.DeptId;
			array[4].Value = model.LastEditor;
			array[5].Value = model.LastEditTime;
			array[6].Value = model.DeptPath;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002428 File Offset: 0x00000628
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_check_range ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000024A8 File Offset: 0x000006A8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_check_range ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002504 File Offset: 0x00000704
		public Leave_check_range GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Leave_check_range ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Leave_check_range leave_check_range = new Leave_check_range();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Leave_check_range result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x000025BC File Offset: 0x000007BC
		public Leave_check_range DataRowToModel(DataRow row)
		{
			Leave_check_range leave_check_range = new Leave_check_range();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					leave_check_range.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					leave_check_range.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					leave_check_range.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					leave_check_range.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["DeptId"] != null)
				{
					leave_check_range.DeptId = row["DeptId"].ToString();
				}
				if (row["DeptPath"] != null)
				{
					leave_check_range.DeptPath = row["DeptPath"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					leave_check_range.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					leave_check_range.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return leave_check_range;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002800 File Offset: 0x00000A00
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Leave_check_range ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002868 File Offset: 0x00000A68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Leave_check_range ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002914 File Offset: 0x00000B14
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Leave_check_range ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002988 File Offset: 0x00000B88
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Leave_check_range T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002A4C File Offset: 0x00000C4C
		public bool DeleteByFlow(Guid FlowGroupId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_check_range ");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FlowGroupId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002ACC File Offset: 0x00000CCC
		public bool ExistsDept(string DeptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_check_range");
			stringBuilder.Append(" where DeptId=@DeptId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptId", SqlDbType.NVarChar, 10)
			};
			array[0].Value = DeptId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002B30 File Offset: 0x00000D30
		public Leave_check_range GetModelBDeptIdy(string DeptId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Leave_check_range ");
			stringBuilder.Append(" where  DeptId=@DeptId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeptId", SqlDbType.NVarChar, 10)
			};
			array[0].Value = DeptId;
			Leave_check_range leave_check_range = new Leave_check_range();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Leave_check_range result;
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
	}
}
