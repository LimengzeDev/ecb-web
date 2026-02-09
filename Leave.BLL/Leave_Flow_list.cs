using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Leave.Model;
using YunEdu.DBUtility;

namespace Leave.BLL
{
	// Token: 0x02000006 RID: 6
	public class Leave_Flow_list
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00005048 File Offset: 0x00003248
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_Flow_list");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000050B0 File Offset: 0x000032B0
		public bool Add(Leave_Flow_list model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Leave_Flow_list(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,FlowGroupId,FlowName,FlowCode,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@FlowGroupId,@FlowName,@FlowCode,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowName", SqlDbType.NVarChar, 100),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.FlowGroupId;
			array[4].Value = model.FlowName;
			array[5].Value = model.FlowCode;
			array[6].Value = model.LastEditor;
			array[7].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005240 File Offset: 0x00003440
		public bool Update(Leave_Flow_list model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Leave_Flow_list set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("FlowName=@FlowName,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowName", SqlDbType.NVarChar, 100),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.FlowGroupId;
			array[3].Value = model.FlowName;
			array[4].Value = model.FlowCode;
			array[5].Value = model.LastEditor;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000540C File Offset: 0x0000360C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_Flow_list ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000548C File Offset: 0x0000368C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_Flow_list ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000054E8 File Offset: 0x000036E8
		public Leave_Flow_list GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Leave_Flow_list ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Leave_Flow_list leave_Flow_list = new Leave_Flow_list();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Leave_Flow_list result;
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

		// Token: 0x06000043 RID: 67 RVA: 0x000055A0 File Offset: 0x000037A0
		public Leave_Flow_list DataRowToModel(DataRow row)
		{
			Leave_Flow_list leave_Flow_list = new Leave_Flow_list();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					leave_Flow_list.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					leave_Flow_list.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					leave_Flow_list.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					leave_Flow_list.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["FlowName"] != null)
				{
					leave_Flow_list.FlowName = row["FlowName"].ToString();
				}
				if (row["FlowCode"] != null)
				{
					leave_Flow_list.FlowCode = row["FlowCode"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					leave_Flow_list.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					leave_Flow_list.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return leave_Flow_list;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000057E4 File Offset: 0x000039E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Leave_Flow_list ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000584C File Offset: 0x00003A4C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Leave_Flow_list ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000058F8 File Offset: 0x00003AF8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Leave_Flow_list ");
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

		// Token: 0x06000047 RID: 71 RVA: 0x0000596C File Offset: 0x00003B6C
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
			stringBuilder.Append(")AS Row, T.*  from Leave_Flow_list T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005A30 File Offset: 0x00003C30
		public int GetMaxFlowCode(Guid FlowGroupId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ISNULL(MAX(FlowCode),200) ");
			stringBuilder.Append(" FROM Leave_Flow_list ");
			stringBuilder.Append(" where FlowGroupId='" + FlowGroupId + "'AND SUBSTRING(FlowCode,1,1)=2");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			int result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = int.Parse(dataSet.Tables[0].Rows[0][0].ToString());
			}
			else
			{
				result = 200;
			}
			return result;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00005ADC File Offset: 0x00003CDC
		public Leave_Flow_list GetModel(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Leave_Flow_list ");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId AND FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			Leave_Flow_list leave_Flow_list = new Leave_Flow_list();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Leave_Flow_list result;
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

		// Token: 0x0600004A RID: 74 RVA: 0x00005BB0 File Offset: 0x00003DB0
		public bool ExistsFlowCode(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_Flow_list");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId AND  FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005C30 File Offset: 0x00003E30
		public bool Exists(Guid FlowGroupId, string FlowCode)
		{
			FlowCode = Convert.ToString(Convert.ToInt32(FlowCode) + 1);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_Flow_list");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId AND  FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
