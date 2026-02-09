using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200001A RID: 26
	public class ecb_GradeRedFlagConfig
	{
		// Token: 0x0600014C RID: 332 RVA: 0x00014BA4 File Offset: 0x00012DA4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_GradeRedFlagConfig");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00014C08 File Offset: 0x00012E08
		public bool Add(ecb_GradeRedFlagConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_GradeRedFlagConfig(");
			stringBuilder.Append("Id,ColumnId,ColumnPtah,GradeId,FlagCount)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPtah,@GradeId,@FlagCount)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPtah", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlagCount", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPtah;
			array[3].Value = model.GradeId;
			array[4].Value = model.FlagCount;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00014D2C File Offset: 0x00012F2C
		public bool Update(ecb_GradeRedFlagConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_GradeRedFlagConfig set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPtah=@ColumnPtah,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("FlagCount=@FlagCount");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPtah", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlagCount", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPtah;
			array[2].Value = model.GradeId;
			array[3].Value = model.FlagCount;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00014E68 File Offset: 0x00013068
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GradeRedFlagConfig ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00014EE0 File Offset: 0x000130E0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GradeRedFlagConfig ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00014F38 File Offset: 0x00013138
		public ecb_GradeRedFlagConfig GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPtah,GradeId,FlagCount from ecb_GradeRedFlagConfig ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_GradeRedFlagConfig ecb_GradeRedFlagConfig = new ecb_GradeRedFlagConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_GradeRedFlagConfig result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00014FE8 File Offset: 0x000131E8
		public ecb_GradeRedFlagConfig DataRowToModel(DataRow row)
		{
			ecb_GradeRedFlagConfig ecb_GradeRedFlagConfig = new ecb_GradeRedFlagConfig();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_GradeRedFlagConfig.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_GradeRedFlagConfig.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPtah"] != null;
				if (flag4)
				{
					ecb_GradeRedFlagConfig.ColumnPtah = row["ColumnPtah"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					ecb_GradeRedFlagConfig.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["FlagCount"] != null && row["FlagCount"].ToString() != "";
				if (flag6)
				{
					ecb_GradeRedFlagConfig.FlagCount = int.Parse(row["FlagCount"].ToString());
				}
			}
			return ecb_GradeRedFlagConfig;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00015174 File Offset: 0x00013374
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPtah,GradeId,FlagCount ");
			stringBuilder.Append(" FROM ecb_GradeRedFlagConfig ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000151D8 File Offset: 0x000133D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPtah,GradeId,FlagCount ");
			stringBuilder.Append(" FROM ecb_GradeRedFlagConfig ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001527C File Offset: 0x0001347C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_GradeRedFlagConfig ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000152EC File Offset: 0x000134EC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_GradeRedFlagConfig T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000153B8 File Offset: 0x000135B8
		public DataSet GetListByGrade(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.GradeName ");
			stringBuilder.Append(" FROM ecb_GradeRedFlagConfig  a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" ORDER BY OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00015428 File Offset: 0x00013628
		public bool Delete(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GradeRedFlagConfig ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
