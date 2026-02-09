using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000007 RID: 7
	public class pk_subjects
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00005D3C File Offset: 0x00003F3C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_subjects");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00005DA4 File Offset: 0x00003FA4
		public bool Add(pk_subjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into pk_subjects(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,SubjectCode,SubjectName,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@SubjectCode,@SubjectName,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SubjectCode;
			array[4].Value = model.SubjectName;
			array[5].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00005EEC File Offset: 0x000040EC
		public bool Update(pk_subjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update pk_subjects set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("SubjectName=@SubjectName,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SubjectCode;
			array[3].Value = model.SubjectName;
			array[4].Value = model.OrderId;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006058 File Offset: 0x00004258
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_subjects ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000060D8 File Offset: 0x000042D8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_subjects ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006134 File Offset: 0x00004334
		public pk_subjects GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * FROM pk_subjects");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			pk_subjects pk_subjects = new pk_subjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_subjects result;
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

		// Token: 0x0600005C RID: 92 RVA: 0x000061EC File Offset: 0x000043EC
		public pk_subjects DataRowToModel(DataRow row)
		{
			pk_subjects pk_subjects = new pk_subjects();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					pk_subjects.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pk_subjects.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					pk_subjects.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SubjectCode"] != null)
				{
					pk_subjects.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["SubjectName"] != null)
				{
					pk_subjects.SubjectName = row["SubjectName"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					pk_subjects.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return pk_subjects;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00006384 File Offset: 0x00004584
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM pk_subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000063EC File Offset: 0x000045EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM pk_subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006498 File Offset: 0x00004698
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM pk_subjects ");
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

		// Token: 0x06000060 RID: 96 RVA: 0x0000650C File Offset: 0x0000470C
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
			stringBuilder.Append(")AS Row, T.*  from pk_subjects T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000065D0 File Offset: 0x000047D0
		public bool Exists(Guid Id, string SubjectCode, string SubjectName, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_subjects");
			stringBuilder.Append(" where Id!=@Id and (SubjectCode=@SubjectCode or SubjectName=@SubjectName) and ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			array[1].Value = SubjectCode;
			array[2].Value = SubjectName;
			array[3].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000668C File Offset: 0x0000488C
		public bool ExistsBySubjectCode(string SubjectCode, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_subjects");
			stringBuilder.Append(" where  SubjectCode=@SubjectCode and ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = SubjectCode;
			array[1].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000670C File Offset: 0x0000490C
		public pk_subjects GetModelBySubjectCode(string SubjectCode, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from pk_subjects ");
			stringBuilder.Append(" where SubjectCode=@SubjectCode and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = SubjectCode;
			array[1].Value = ColumnId;
			pk_subjects pk_subjects = new pk_subjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_subjects result;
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

		// Token: 0x06000064 RID: 100 RVA: 0x000067E0 File Offset: 0x000049E0
		public pk_subjects GetModelBySubjectName(string SubjectName, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from pk_subjects ");
			stringBuilder.Append(" where SubjectName=@SubjectName and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 20),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = SubjectName;
			array[1].Value = ColumnId;
			pk_subjects pk_subjects = new pk_subjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_subjects result;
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
