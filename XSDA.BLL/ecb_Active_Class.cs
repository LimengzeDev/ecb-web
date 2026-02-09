using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000019 RID: 25
	public class ecb_Active_Class
	{
		// Token: 0x06000138 RID: 312 RVA: 0x000115DC File Offset: 0x0000F7DC
		public bool Add(ecb_Active_Class model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Active_Class(");
			stringBuilder.Append("Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ClassId,@ColumnId,@ColumnPath,@ScoreType,@Score,@ContinueDays,@RecordDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Decimal, 5),
				new SqlParameter("@ContinueDays", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ScoreType;
			array[5].Value = model.Score;
			array[6].Value = model.ContinueDays;
			array[7].Value = model.RecordDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00011750 File Offset: 0x0000F950
		public bool Update(ecb_Active_Class model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Active_Class set ");
			stringBuilder.Append("Id=@Id,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ScoreType=@ScoreType,");
			stringBuilder.Append("Score=@Score,");
			stringBuilder.Append("ContinueDays=@ContinueDays,");
			stringBuilder.Append("RecordDate=@RecordDate");
			stringBuilder.Append(" where ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Decimal, 5),
				new SqlParameter("@ContinueDays", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ClassId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ScoreType;
			array[5].Value = model.Score;
			array[6].Value = model.ContinueDays;
			array[7].Value = model.RecordDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00011910 File Offset: 0x0000FB10
		public bool Delete()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Active_Class ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00011958 File Offset: 0x0000FB58
		public ecb_Active_Class GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate from ecb_Active_Class ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			new ecb_Active_Class();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000119D8 File Offset: 0x0000FBD8
		public ecb_Active_Class DataRowToModel(DataRow row)
		{
			ecb_Active_Class ecb_Active_Class = new ecb_Active_Class();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_Active_Class.Id = new Guid(row["Id"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_Active_Class.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_Active_Class.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_Active_Class.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ScoreType"] != null && row["ScoreType"].ToString() != "")
				{
					ecb_Active_Class.ScoreType = new int?(int.Parse(row["ScoreType"].ToString()));
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					ecb_Active_Class.Score = new decimal?(decimal.Parse(row["Score"].ToString()));
				}
				if (row["ContinueDays"] != null && row["ContinueDays"].ToString() != "")
				{
					ecb_Active_Class.ContinueDays = new int?(int.Parse(row["ContinueDays"].ToString()));
				}
				if (row["RecordDate"] != null && row["RecordDate"].ToString() != "")
				{
					ecb_Active_Class.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
			}
			return ecb_Active_Class;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00011C08 File Offset: 0x0000FE08
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_Class ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00011C64 File Offset: 0x0000FE64
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_Class ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00011CFC File Offset: 0x0000FEFC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Active_Class ");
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

		// Token: 0x06000140 RID: 320 RVA: 0x00011D58 File Offset: 0x0000FF58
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Active_Class T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00011E0C File Offset: 0x0001000C
		public void addActiveScore(ecb_Active_Class model)
		{
			ecb_Active_Class modelByType = this.GetModelByType(model.ClassId, int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate));
			ecb_Active_Class modelByType2 = this.GetModelByType(model.ClassId, int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate).AddDays(-1.0));
			if (modelByType == null)
			{
				if (modelByType2 == null)
				{
					this.Add(model);
					return;
				}
				if (modelByType2.ContinueDays < 7)
				{
					model.ContinueDays = modelByType2.ContinueDays + 1;
				}
				else
				{
					model.ContinueDays = new int?(7);
				}
				int? num = model.ContinueDays + 1;
				model.Score = ((num != null) ? new decimal?(num.GetValueOrDefault()) : null);
				this.Add(model);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00011F68 File Offset: 0x00010168
		public ecb_Active_Class GetModelByType(Guid classId, int ScoreType, DateTime RecordDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_Active_Class ");
			stringBuilder.Append(" where ClassId=@ClassId and ScoreType=@ScoreType and RecordDate=@RecordDate");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = classId;
			array[1].Value = ScoreType;
			array[2].Value = RecordDate;
			new ecb_Active_School();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
