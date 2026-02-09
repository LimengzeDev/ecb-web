using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200000F RID: 15
	public class ecb_Active_Class
	{
		// Token: 0x0600011E RID: 286 RVA: 0x000153CC File Offset: 0x000135CC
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

		// Token: 0x0600011F RID: 287 RVA: 0x00015568 File Offset: 0x00013768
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

		// Token: 0x06000120 RID: 288 RVA: 0x0001574C File Offset: 0x0001394C
		public bool Delete()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Active_Class ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000157A8 File Offset: 0x000139A8
		public ecb_Active_Class GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate from ecb_Active_Class ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			ecb_Active_Class ecb_Active_Class = new ecb_Active_Class();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			ecb_Active_Class result;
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

		// Token: 0x06000122 RID: 290 RVA: 0x0001583C File Offset: 0x00013A3C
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

		// Token: 0x06000123 RID: 291 RVA: 0x00015AD4 File Offset: 0x00013CD4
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

		// Token: 0x06000124 RID: 292 RVA: 0x00015B3C File Offset: 0x00013D3C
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

		// Token: 0x06000125 RID: 293 RVA: 0x00015BE8 File Offset: 0x00013DE8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Active_Class ");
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

		// Token: 0x06000126 RID: 294 RVA: 0x00015C5C File Offset: 0x00013E5C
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

		// Token: 0x06000127 RID: 295 RVA: 0x00015D20 File Offset: 0x00013F20
		public DataSet getactiveRank(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("WITH[ClassActiveScore] as( SELECT SUM(a.Score) as totalscore,b.ClassName,a.ColumnId,a.ClassId FROM ecb_Active_Class a ");
			stringBuilder.Append(" LEFT JOIN JC_ClassInfos b ON a.ClassId =b.ID");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" GROUP BY b.ClassName,a.ColumnId,a.ClassId )");
			stringBuilder.AppendLine(" SELECT ClassId,ClassName,totalscore,RANK() OVER(ORDER BY totalscore DESC) sort,ColumnId FROM [ClassActiveScore] where ClassName is not null  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00015D98 File Offset: 0x00013F98
		public DataSet getcontentRank(string ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(count) as total,table1.ClassId,b.ClassName FROM ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" (SELECT COUNT(*) as count,ClassId  FROM DA_XS_FeaturedActivities WHERE ClassId in(select ClassId from ecb_Active_Class LEFT join JC_ClassInfos  ON ecb_Active_Class.ClassId =JC_ClassInfos.ID  where ColumnId='",
				ColumnId,
				"' and JC_ClassInfos.ClassName is not null  ) and SchoolColumnId='",
				ColumnId,
				"' AND DATEDIFF(dd,CreateTime,GETDATE())<=30 GROUP BY ClassId"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" UNION ALL SELECT COUNT(*) as count, ClassID as ClassId from JC_StudentHonors WHERE ClassID in(select ClassId from ecb_Active_Class LEFT join JC_ClassInfos  ON ecb_Active_Class.ClassId =JC_ClassInfos.ID where ColumnId='",
				ColumnId,
				"' and JC_ClassInfos.ClassName is not null) and ColumnId ='",
				ColumnId,
				"' AND DATEDIFF(dd,CreateDate,GETDATE())<=30 GROUP BY ClassId"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" UNION ALL SELECT COUNT(*) as count,ClassId FROM ecb_class_honor WHERE ClassID in(select ClassId from ecb_Active_Class LEFT join JC_ClassInfos  ON ecb_Active_Class.ClassId =JC_ClassInfos.ID where ColumnId='",
				ColumnId,
				"' and JC_ClassInfos.ClassName is not null ) and ColumnID ='",
				ColumnId,
				"' AND DATEDIFF(dd,CreatDate,GETDATE())<=30 GROUP BY ClassId"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" UNION ALL  SELECT COUNT(*) as count,ClassId FROM DA_XS_StudentWorks WHERE  ClassId in(select ClassId from ecb_Active_Class LEFT join JC_ClassInfos  ON ecb_Active_Class.ClassId =JC_ClassInfos.ID where ColumnId='",
				ColumnId,
				"' and JC_ClassInfos.ClassName is not null ) and SchoolColumnID ='",
				ColumnId,
				"' AND DATEDIFF(dd,CreateTime,GETDATE())<=30  GROUP BY ClassId"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" UNION ALL SELECT count(*) as count,ClassId from ecb_Praise WHERE ClassId in(select ClassId from ecb_Active_Class LEFT join JC_ClassInfos  ON ecb_Active_Class.ClassId =JC_ClassInfos.ID where ColumnId='",
				ColumnId,
				"' and JC_ClassInfos.ClassName is not null ) and ColumnId ='",
				ColumnId,
				"' AND DATEDIFF(dd,CreateTime,GETDATE())<=30 GROUP BY ClassId) as table1 "
			}));
			stringBuilder.Append(" LEFT JOIN JC_ClassInfos b ON table1.ClassId =b.ID");
			stringBuilder.Append(" GROUP BY table1.ClassId,b.ClassName");
			stringBuilder.Append(" ORDER by total desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00015EF0 File Offset: 0x000140F0
		public DataSet getschoolcontent(string ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT isnull(Activity,0) 风采,isnull(Honors,0) 荣誉,isnull(Works,0) 作品,isnull(Praise,0) 表扬, s.SchoolId as ColumnId,s.ID as ClassId,s.ClassName  from ");
			stringBuilder.Append(" JC_ClassInfos s");
			stringBuilder.AppendLine(" LEFT JOIN");
			stringBuilder.Append(" (SELECT COUNT(*) as Activity,SchoolColumnId as ColumnId,ClassId FROM DA_XS_FeaturedActivities WHERE DATEDIFF(dd,CreateTime,GETDATE())<=30  GROUP BY SchoolColumnId,ClassId) as tableActivity on s.ID = tableActivity.ClassId");
			stringBuilder.AppendLine(" LEFT JOIN");
			stringBuilder.Append(" (SELECT sum(count2) as Honors,table2.ColumnId,table2.ClassId from (SELECT COUNT(*) as count2,ColumnId,ClassID as ClassId from JC_StudentHonors WHERE  DATEDIFF(dd,CreateDate,GETDATE())<=30  GROUP BY ColumnId,ClassId UNION ALL SELECT COUNT(*) as count2,ColumnId,ClassId FROM ecb_class_honor WHERE  DATEDIFF(dd,CreatDate,GETDATE())<=30  GROUP BY ColumnId,ClassId) as table2 GROUP by table2.ColumnId,table2.ClassId) as tableHonors on s.ID = tableHonors.ClassId");
			stringBuilder.Append(" LEFT JOIN");
			stringBuilder.Append(" ( SELECT COUNT(*) as Works,SchoolColumnId as ColumnId,ClassId FROM DA_XS_StudentWorks WHERE DATEDIFF(dd,CreateTime,GETDATE())<=30   GROUP BY SchoolColumnId,ClassId) as tableWorks on s.ID = tableWorks.ClassId");
			stringBuilder.Append(" LEFT JOIN");
			stringBuilder.Append(" (SELECT count(*) as Praise,ColumnId,ClassId from ecb_Praise WHERE DATEDIFF(dd,CreateTime,GETDATE())<=30  GROUP BY ColumnId,ClassId) as tablePraise on s.ID = tablePraise.ClassId");
			stringBuilder.Append(" WHERE s.ID in (select ClassId from ecb_Active_Class) and  s.SchoolId='" + ColumnId + "' and s.ID is not null");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00015FA4 File Offset: 0x000141A4
		public ecb_Active_Class GetModelByType(Guid ClassId, int ScoreType, DateTime RecordDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ClassId,ColumnId,ColumnPath,ScoreType,Score,ContinueDays,RecordDate from ecb_Active_Class ");
			stringBuilder.Append(" where ClassId=@ClassId and ScoreType=@ScoreType and RecordDate=@RecordDate");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ScoreType", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = ClassId;
			array[1].Value = ScoreType;
			array[2].Value = RecordDate;
			ecb_Active_School ecb_Active_School = new ecb_Active_School();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Active_Class result;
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

		// Token: 0x0600012B RID: 299 RVA: 0x0001609C File Offset: 0x0001429C
		public void addActiveScore(ecb_Active_Class model)
		{
			ecb_Active_Class modelByType = this.GetModelByType(model.ClassId, int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate));
			ecb_Active_Class modelByType2 = this.GetModelByType(model.ClassId, int.Parse(model.ScoreType.ToString()), Convert.ToDateTime(model.RecordDate).AddDays(-1.0));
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
