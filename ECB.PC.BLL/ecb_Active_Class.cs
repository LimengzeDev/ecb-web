using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000006 RID: 6
	public class ecb_Active_Class
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00005BEC File Offset: 0x00003DEC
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

		// Token: 0x06000034 RID: 52 RVA: 0x00005D78 File Offset: 0x00003F78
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

		// Token: 0x06000035 RID: 53 RVA: 0x00005F4C File Offset: 0x0000414C
		public bool Delete()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Active_Class ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005FA4 File Offset: 0x000041A4
		public ecb_Active_Class GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate from ecb_Active_Class ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			ecb_Active_Class ecb_Active_Class = new ecb_Active_Class();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Active_Class result;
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

		// Token: 0x06000037 RID: 55 RVA: 0x00006034 File Offset: 0x00004234
		public ecb_Active_Class DataRowToModel(DataRow row)
		{
			ecb_Active_Class ecb_Active_Class = new ecb_Active_Class();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_Active_Class.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag3)
				{
					ecb_Active_Class.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag4 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag4)
				{
					ecb_Active_Class.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag5 = row["ColumnPath"] != null;
				if (flag5)
				{
					ecb_Active_Class.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag6 = row["ScoreType"] != null && row["ScoreType"].ToString() != "";
				if (flag6)
				{
					ecb_Active_Class.ScoreType = new int?(int.Parse(row["ScoreType"].ToString()));
				}
				bool flag7 = row["Score"] != null && row["Score"].ToString() != "";
				if (flag7)
				{
					ecb_Active_Class.Score = new decimal?(decimal.Parse(row["Score"].ToString()));
				}
				bool flag8 = row["ContinueDays"] != null && row["ContinueDays"].ToString() != "";
				if (flag8)
				{
					ecb_Active_Class.ContinueDays = new int?(int.Parse(row["ContinueDays"].ToString()));
				}
				bool flag9 = row["RecordDate"] != null && row["RecordDate"].ToString() != "";
				if (flag9)
				{
					ecb_Active_Class.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
			}
			return ecb_Active_Class;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000062BC File Offset: 0x000044BC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_Class ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00006320 File Offset: 0x00004520
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_Class ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000063C4 File Offset: 0x000045C4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Active_Class ");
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

		// Token: 0x0600003B RID: 59 RVA: 0x00006434 File Offset: 0x00004634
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Active_Class T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00006500 File Offset: 0x00004700
		public void addActiveScore(ecb_Active_Class model)
		{
			ecb_Active_Class modelByType = this.GetModelByType(model.ClassId, int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate));
			ecb_Active_Class modelByType2 = this.GetModelByType(model.ClassId, int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate).AddDays(-1.0));
			bool flag = modelByType == null;
			if (flag)
			{
				bool flag2 = modelByType2 == null;
				if (flag2)
				{
					this.Add(model);
				}
				else
				{
					int? continueDays = modelByType2.ContinueDays;
					int num = 7;
					bool flag3 = continueDays.GetValueOrDefault() < num & continueDays != null;
					if (flag3)
					{
						model.ContinueDays = modelByType2.ContinueDays + 1;
					}
					else
					{
						model.ContinueDays = new int?(7);
					}
					continueDays = model.ContinueDays;
					model.Score = ((continueDays != null) ? new decimal?(continueDays.GetValueOrDefault() + 1) : null);
					this.Add(model);
				}
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000665C File Offset: 0x0000485C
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
			ecb_Active_School ecb_Active_School = new ecb_Active_School();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Active_Class result;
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
	}
}
