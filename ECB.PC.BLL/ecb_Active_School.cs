using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000007 RID: 7
	public class ecb_Active_School
	{
		// Token: 0x0600003F RID: 63 RVA: 0x0000674C File Offset: 0x0000494C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Active_School");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000067B0 File Offset: 0x000049B0
		public bool Add(ecb_Active_School model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Active_School(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ScoreType,@Score,@ContinueDays,@RecordDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Decimal, 5),
				new SqlParameter("@ContinueDays", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ScoreType;
			array[4].Value = model.Score;
			array[5].Value = model.ContinueDays;
			array[6].Value = model.RecordDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00006918 File Offset: 0x00004B18
		public bool Update(ecb_Active_School model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Active_School set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ScoreType=@ScoreType,");
			stringBuilder.Append("Score=@Score,");
			stringBuilder.Append("ContinueDays=@ContinueDays,");
			stringBuilder.Append("RecordDate=@RecordDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Decimal, 5),
				new SqlParameter("@ContinueDays", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ScoreType;
			array[3].Value = model.Score;
			array[4].Value = model.ContinueDays;
			array[5].Value = model.RecordDate;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006AB0 File Offset: 0x00004CB0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Active_School ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006B28 File Offset: 0x00004D28
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Active_School ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006B80 File Offset: 0x00004D80
		public ecb_Active_School GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate from ecb_Active_School ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_Active_School ecb_Active_School = new ecb_Active_School();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Active_School result;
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

		// Token: 0x06000045 RID: 69 RVA: 0x00006C30 File Offset: 0x00004E30
		public ecb_Active_School DataRowToModel(DataRow row)
		{
			ecb_Active_School ecb_Active_School = new ecb_Active_School();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_Active_School.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_Active_School.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Active_School.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ScoreType"] != null && row["ScoreType"].ToString() != "";
				if (flag5)
				{
					ecb_Active_School.ScoreType = new int?(int.Parse(row["ScoreType"].ToString()));
				}
				bool flag6 = row["Score"] != null && row["Score"].ToString() != "";
				if (flag6)
				{
					ecb_Active_School.Score = new decimal?(decimal.Parse(row["Score"].ToString()));
				}
				bool flag7 = row["ContinueDays"] != null && row["ContinueDays"].ToString() != "";
				if (flag7)
				{
					ecb_Active_School.ContinueDays = new int?(int.Parse(row["ContinueDays"].ToString()));
				}
				bool flag8 = row["RecordDate"] != null && row["RecordDate"].ToString() != "";
				if (flag8)
				{
					ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
			}
			return ecb_Active_School;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006E70 File Offset: 0x00005070
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_School ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00006ED4 File Offset: 0x000050D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_School ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006F78 File Offset: 0x00005178
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Active_School ");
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

		// Token: 0x06000049 RID: 73 RVA: 0x00006FE8 File Offset: 0x000051E8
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Active_School T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000070B4 File Offset: 0x000052B4
		public void addActiveScore(ecb_Active_School model)
		{
			ecb_Active_School modelByType = this.GetModelByType(int.Parse(model.ColumnId.ToString()), int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate));
			ecb_Active_School modelByType2 = this.GetModelByType(int.Parse(model.ColumnId.ToString()), int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate).AddDays(-1.0));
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

		// Token: 0x0600004B RID: 75 RVA: 0x00007234 File Offset: 0x00005434
		public ecb_Active_School GetModelByType(int ColumnId, int ScoreType, DateTime RecordDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate from ecb_Active_School ");
			stringBuilder.Append(" where ColumnId=@ColumnId and ScoreType=@ScoreType and RecordDate=@RecordDate");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = ColumnId;
			array[1].Value = ScoreType;
			array[2].Value = RecordDate;
			ecb_Active_School ecb_Active_School = new ecb_Active_School();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Active_School result;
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
