using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000037 RID: 55
	public class ecb_SchoolStars
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x00039170 File Offset: 0x00037370
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolStars");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000391D8 File Offset: 0x000373D8
		public bool Add(ecb_SchoolStars model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_SchoolStars(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TypeId,@StudentId,@CreateUserId,@CreateTime,@PraiseDesc,@ClassId,@GradeId,@TermId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PraiseDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TypeId;
			array[4].Value = model.StudentId;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.PraiseDesc;
			array[8].Value = model.ClassId;
			array[9].Value = model.GradeId;
			array[10].Value = model.TermId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000393E8 File Offset: 0x000375E8
		public bool Update(ecb_SchoolStars model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_SchoolStars set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("PraiseDesc=@PraiseDesc,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("TermId=@TermId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PraiseDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TypeId;
			array[3].Value = model.StudentId;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.PraiseDesc;
			array[7].Value = model.ClassId;
			array[8].Value = model.GradeId;
			array[9].Value = model.TermId;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00039658 File Offset: 0x00037858
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolStars ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000396D8 File Offset: 0x000378D8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolStars ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00039734 File Offset: 0x00037934
		public ecb_SchoolStars GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId from ecb_SchoolStars ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_SchoolStars ecb_SchoolStars = new ecb_SchoolStars();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_SchoolStars result;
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

		// Token: 0x060003BE RID: 958 RVA: 0x000397EC File Offset: 0x000379EC
		public ecb_SchoolStars DataRowToModel(DataRow row)
		{
			ecb_SchoolStars ecb_SchoolStars = new ecb_SchoolStars();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_SchoolStars.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_SchoolStars.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_SchoolStars.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					ecb_SchoolStars.TypeId = new Guid(row["TypeId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					ecb_SchoolStars.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_SchoolStars.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_SchoolStars.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["PraiseDesc"] != null)
				{
					ecb_SchoolStars.PraiseDesc = row["PraiseDesc"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_SchoolStars.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					ecb_SchoolStars.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					ecb_SchoolStars.TermId = new Guid(row["TermId"].ToString());
				}
			}
			return ecb_SchoolStars;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00039B38 File Offset: 0x00037D38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId ");
			stringBuilder.Append(" FROM ecb_SchoolStars ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00039BA0 File Offset: 0x00037DA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId ");
			stringBuilder.Append(" FROM ecb_SchoolStars ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00039C4C File Offset: 0x00037E4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_SchoolStars ");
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

		// Token: 0x060003C2 RID: 962 RVA: 0x00039CC0 File Offset: 0x00037EC0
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
			stringBuilder.Append(")AS Row, T.*  from ecb_SchoolStars T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00039D84 File Offset: 0x00037F84
		public ecb_SchoolStars GetModel(int columnId, Guid typeId, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId from ecb_SchoolStars ");
			stringBuilder.Append(" where ColumnId=@ColumnId and TypeId=@TypeId and TermId=@TermId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = typeId;
			array[2].Value = termId;
			ecb_SchoolStars ecb_SchoolStars = new ecb_SchoolStars();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_SchoolStars result;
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

		// Token: 0x060003C4 RID: 964 RVA: 0x00039E7C File Offset: 0x0003807C
		public bool ExistsRecord(Guid typeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolStars");
			stringBuilder.Append(" where TypeId=@TypeId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = typeId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00039EE4 File Offset: 0x000380E4
		public DataSet GetList(int columnId, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Name StarType,c.CName,c.Photo from ");
			stringBuilder.Append("ecb_SchoolStars a left join ecb_SchoolStarsType b on a.TypeId=b.ID left join aspnet_Membership c on a.StudentId=c.UserId ");
			stringBuilder.Append("where a.ColumnId=@ColumnId and a.TermId=@TermId ORDER BY CreateTime desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = termId;
			ecb_SchoolStars ecb_SchoolStars = new ecb_SchoolStars();
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00039F80 File Offset: 0x00038180
		public DataTable GetDetail(Guid Id)
		{
			string sqlstring = "SELECT a.*,b.Name,c.ClassName,d.Photo,d.CName FROM [ecb_SchoolStars] a LEFT JOIN ecb_SchoolStarsType b ON a.TypeId=b.ID LEFT JOIN JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN aspnet_Membership d ON a.StudentId=d.UserId WHERE a.id=@Id";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Query(sqlstring, array, null).Tables[0];
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00039FD4 File Offset: 0x000381D4
		public DataTable GetStarsDate(int columnId)
		{
			string sqlstring = "SELECT DISTINCT CONVERT(varchar(7),CreateTime, 120 ) AS date  FROM dbo.ecb_SchoolStars where ColumnId=@ColumnId ORDER BY date DESC";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(sqlstring, array, null).Tables[0];
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0003A028 File Offset: 0x00038228
		public DataTable GetStarsList(int columnId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Name StarType,c.CName,c.Photo from ");
			stringBuilder.Append("ecb_SchoolStars a left join ecb_SchoolStarsType b on a.TypeId=b.ID left join aspnet_Membership c on a.StudentId=c.UserId ");
			stringBuilder.Append("where a.ColumnId=@ColumnId and datediff(month,a.CreateTime,@Date)=0  ORDER BY CreateTime desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("ColumnId", SqlDbType.Int, 4),
				new SqlParameter("Date", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null).Tables[0];
		}
	}
}
