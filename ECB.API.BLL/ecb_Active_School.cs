using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000010 RID: 16
	public class ecb_Active_School
	{
		// Token: 0x0600012D RID: 301 RVA: 0x00016230 File Offset: 0x00014430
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

		// Token: 0x0600012E RID: 302 RVA: 0x00016298 File Offset: 0x00014498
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

		// Token: 0x0600012F RID: 303 RVA: 0x0001640C File Offset: 0x0001460C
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

		// Token: 0x06000130 RID: 304 RVA: 0x000165B0 File Offset: 0x000147B0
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

		// Token: 0x06000131 RID: 305 RVA: 0x00016630 File Offset: 0x00014830
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Active_School ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001668C File Offset: 0x0001488C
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
			ecb_Active_School result;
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

		// Token: 0x06000133 RID: 307 RVA: 0x00016744 File Offset: 0x00014944
		public ecb_Active_School DataRowToModel(DataRow row)
		{
			ecb_Active_School ecb_Active_School = new ecb_Active_School();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_Active_School.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_Active_School.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_Active_School.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ScoreType"] != null && row["ScoreType"].ToString() != "")
				{
					ecb_Active_School.ScoreType = new int?(int.Parse(row["ScoreType"].ToString()));
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					ecb_Active_School.Score = new decimal?(decimal.Parse(row["Score"].ToString()));
				}
				if (row["ContinueDays"] != null && row["ContinueDays"].ToString() != "")
				{
					ecb_Active_School.ContinueDays = new int?(int.Parse(row["ContinueDays"].ToString()));
				}
				if (row["RecordDate"] != null && row["RecordDate"].ToString() != "")
				{
					ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
			}
			return ecb_Active_School;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00016990 File Offset: 0x00014B90
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_School ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000169F8 File Offset: 0x00014BF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate ");
			stringBuilder.Append(" FROM ecb_Active_School ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00016AA4 File Offset: 0x00014CA4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Active_School ");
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

		// Token: 0x06000137 RID: 311 RVA: 0x00016B18 File Offset: 0x00014D18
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Active_School T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00016BDC File Offset: 0x00014DDC
		public DataSet getactiveRank(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("WITH[SchoolActiveScore] as( SELECT SUM(a.Score) as totalscore,b.AreaName as SchoolName,a.ColumnId FROM ecb_Active_School a ");
			stringBuilder.Append(" LEFT JOIN BM_Areas b ON a.ColumnId =b.ColumnID");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" GROUP BY b.AreaName,a.ColumnId  )");
			stringBuilder.AppendLine(" SELECT SchoolName,totalscore,RANK() OVER(ORDER BY totalscore DESC) sort,ColumnId FROM [SchoolActiveScore]");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00016C54 File Offset: 0x00014E54
		public DataSet getcontentRank(string schoolIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(count) as total,table1.ColumnId,b.AreaName as SchoolName FROM ");
			stringBuilder.Append(" (SELECT COUNT(*) as count,ColumnId FROM ecb_SchoolActivity WHERE ColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreateTime,GETDATE())=0  GROUP BY ColumnId");
			stringBuilder.Append(" UNION ALL SELECT COUNT(*) as count,SchoolColumnId as ColumnId FROM DA_XS_FeaturedActivities WHERE SchoolColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreateTime,GETDATE())=0 GROUP BY SchoolColumnId");
			stringBuilder.Append(" UNION ALL SELECT COUNT(*) as count,ColumnId FROM JC_TeacherHonors WHERE ColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreateDate,GETDATE())=0 GROUP BY ColumnId");
			stringBuilder.Append(" UNION ALL SELECT COUNT(*) as count,ColumnId from JC_StudentHonors WHERE ColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreateDate,GETDATE())=0 GROUP BY ColumnId");
			stringBuilder.Append(" UNION ALL SELECT COUNT(*) as count,ColumnId FROM ecb_class_honor WHERE ColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreatDate,GETDATE())=0 GROUP BY ColumnId");
			stringBuilder.Append(" UNION ALL SELECT COUNT(*) as count,ColumnId FROM ecb_teacher_works WHERE ColumnId IN (" + schoolIds + ") AND DATEDIFF(month,UploadTime,GETDATE())=0 GROUP BY ColumnId");
			stringBuilder.Append(" UNION ALL SELECT COUNT(*) as count,SchoolColumnId as ColumnId FROM DA_XS_StudentWorks WHERE SchoolColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreateTime,GETDATE())=0  GROUP BY SchoolColumnId");
			stringBuilder.Append(" UNION ALL SELECT count(*) as count,ColumnId from ecb_Praise WHERE ColumnId IN (" + schoolIds + ") AND DATEDIFF(month,CreateTime,GETDATE())=0 GROUP BY ColumnId) as table1 ");
			stringBuilder.Append(" LEFT JOIN BM_Areas b ON table1.ColumnId =b.ColumnID");
			stringBuilder.Append(" GROUP BY table1.ColumnId,b.AreaName");
			stringBuilder.Append(" ORDER by total desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00016D60 File Offset: 0x00014F60
		public DataSet getschoolcontent(string schoolIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT isnull(Activity,0) 风采,isnull(Honors,0) 荣誉,isnull(Works,0) 作品,isnull(Praise,0) 表扬,s.ColumnId,s.ColumnPath,s.AreaName as SchoolName  from  ");
			stringBuilder.Append(" BM_Areas s  LEFT JOIN ");
			stringBuilder.Append(" (SELECT sum(count1) as Activity,table1.ColumnId,table1.ColumnPath from (SELECT COUNT(*) as count1,ColumnId,ColumnPath FROM ecb_SchoolActivity WHERE DATEDIFF(month,CreateTime,GETDATE())=0  GROUP BY ColumnId,ColumnPath UNION ALL SELECT COUNT(*) as count1,SchoolColumnId as ColumnId,SchoolColumnPath as ColumnPath FROM DA_XS_FeaturedActivities WHERE  DATEDIFF(month,CreateTime,GETDATE())=0 GROUP BY SchoolColumnId,SchoolColumnPath) as table1 GROUP by table1.ColumnId,table1.ColumnPath) as tableActivity on tableActivity.ColumnId = s.ColumnId");
			stringBuilder.AppendLine(" LEFT JOIN");
			stringBuilder.Append(" (SELECT sum(count2) as Honors,table2.ColumnId from (SELECT COUNT(*) as count2,ColumnId FROM JC_TeacherHonors WHERE  DATEDIFF(month,CreateDate,GETDATE())=0 GROUP BY ColumnId UNION ALL SELECT COUNT(*) as count2,ColumnId from JC_StudentHonors WHERE  DATEDIFF(month,CreateDate,GETDATE())=0 GROUP BY ColumnId UNION ALL SELECT COUNT(*) as count2,ColumnId FROM ecb_class_honor WHERE  DATEDIFF(month,CreatDate,GETDATE())=0 GROUP BY ColumnId) as table2 GROUP by table2.ColumnId) as tableHonors on s.ColumnId = tableHonors.ColumnId");
			stringBuilder.Append(" LEFT JOIN");
			stringBuilder.Append(" (SELECT sum(count3) as Works,table3.ColumnId from(SELECT COUNT(*) as count3,ColumnId FROM ecb_teacher_works WHERE  DATEDIFF(month,UploadTime,GETDATE())=0 GROUP BY ColumnId UNION ALL SELECT COUNT(*) as count3,SchoolColumnId as ColumnId FROM DA_XS_StudentWorks WHERE  DATEDIFF(month,CreateTime,GETDATE())=0  GROUP BY SchoolColumnId) as table3 GROUP by table3.ColumnId) as tableWorks on s.ColumnId = tableWorks.ColumnId");
			stringBuilder.Append(" LEFT JOIN");
			stringBuilder.Append(" (SELECT count(*) as Praise,ColumnId from ecb_Praise WHERE  DATEDIFF(month,CreateTime,GETDATE())=0 GROUP BY ColumnId) as tablePraise on s.ColumnId = tablePraise.ColumnId");
			stringBuilder.Append(" WHERE  s.ColumnId IN (" + schoolIds + ") and s.ColumnId is not null");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00016E08 File Offset: 0x00015008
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
			ecb_Active_School result;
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

		// Token: 0x0600013C RID: 316 RVA: 0x00016F00 File Offset: 0x00015100
		public void addActiveScore(ecb_Active_School model)
		{
			ecb_Active_School modelByType = this.GetModelByType(int.Parse(model.ColumnId.ToString()), int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate));
			ecb_Active_School modelByType2 = this.GetModelByType(int.Parse(model.ColumnId.ToString()), int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate).AddDays(-1.0));
			if (modelByType == null)
			{
				if (modelByType2 == null)
				{
					this.Add(model);
				}
				else
				{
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
		}
	}
}
