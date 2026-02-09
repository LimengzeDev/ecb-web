using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000011 RID: 17
	public class ecb_attendce_history
	{
		// Token: 0x0600013E RID: 318 RVA: 0x000170B8 File Offset: 0x000152B8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_attendce_history");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00017120 File Offset: 0x00015320
		public bool Add(ecb_attendce_history model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_attendce_history(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@Normal,@Lack,@Leave,@Late,@ALL,@RecordDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Normal", SqlDbType.Int, 4),
				new SqlParameter("@Lack", SqlDbType.Int, 4),
				new SqlParameter("@Leave", SqlDbType.Int, 4),
				new SqlParameter("@Late", SqlDbType.Int, 4),
				new SqlParameter("@ALL", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.Normal;
			array[6].Value = model.Lack;
			array[7].Value = model.Leave;
			array[8].Value = model.Late;
			array[9].Value = model.ALL;
			array[10].Value = model.RecordDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0001732C File Offset: 0x0001552C
		public bool Update(ecb_attendce_history model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_attendce_history set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Normal=@Normal,");
			stringBuilder.Append("Lack=@Lack,");
			stringBuilder.Append("Leave=@Leave,");
			stringBuilder.Append("Late=@Late,");
			stringBuilder.Append("ALL=@ALL,");
			stringBuilder.Append("RecordDate=@RecordDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Normal", SqlDbType.Int, 4),
				new SqlParameter("@Lack", SqlDbType.Int, 4),
				new SqlParameter("@Leave", SqlDbType.Int, 4),
				new SqlParameter("@Late", SqlDbType.Int, 4),
				new SqlParameter("@ALL", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.Normal;
			array[5].Value = model.Lack;
			array[6].Value = model.Leave;
			array[7].Value = model.Late;
			array[8].Value = model.ALL;
			array[9].Value = model.RecordDate;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001759C File Offset: 0x0001579C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_attendce_history ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0001761C File Offset: 0x0001581C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_attendce_history ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00017678 File Offset: 0x00015878
		public ecb_attendce_history GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate from ecb_attendce_history ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_attendce_history ecb_attendce_history = new ecb_attendce_history();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_attendce_history result;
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

		// Token: 0x06000144 RID: 324 RVA: 0x00017730 File Offset: 0x00015930
		public ecb_attendce_history DataRowToModel(DataRow row)
		{
			ecb_attendce_history ecb_attendce_history = new ecb_attendce_history();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_attendce_history.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_attendce_history.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_attendce_history.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					ecb_attendce_history.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_attendce_history.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Normal"] != null && row["Normal"].ToString() != "")
				{
					ecb_attendce_history.Normal = new int?(int.Parse(row["Normal"].ToString()));
				}
				if (row["Lack"] != null && row["Lack"].ToString() != "")
				{
					ecb_attendce_history.Lack = new int?(int.Parse(row["Lack"].ToString()));
				}
				if (row["Leave"] != null && row["Leave"].ToString() != "")
				{
					ecb_attendce_history.Leave = new int?(int.Parse(row["Leave"].ToString()));
				}
				if (row["Late"] != null && row["Late"].ToString() != "")
				{
					ecb_attendce_history.Late = new int?(int.Parse(row["Late"].ToString()));
				}
				if (row["ALL"] != null && row["ALL"].ToString() != "")
				{
					ecb_attendce_history.ALL = new int?(int.Parse(row["ALL"].ToString()));
				}
				if (row["RecordDate"] != null && row["RecordDate"].ToString() != "")
				{
					ecb_attendce_history.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
			}
			return ecb_attendce_history;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00017AC4 File Offset: 0x00015CC4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate ");
			stringBuilder.Append(" FROM ecb_attendce_history ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00017B2C File Offset: 0x00015D2C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate ");
			stringBuilder.Append(" FROM ecb_attendce_history ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00017BD8 File Offset: 0x00015DD8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_attendce_history ");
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

		// Token: 0x06000148 RID: 328 RVA: 0x00017C4C File Offset: 0x00015E4C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_attendce_history T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
