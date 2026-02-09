using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000031 RID: 49
	public class ecb_SchoolStars
	{
		// Token: 0x0600028D RID: 653 RVA: 0x00024E84 File Offset: 0x00023084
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

		// Token: 0x0600028E RID: 654 RVA: 0x00024EE8 File Offset: 0x000230E8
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

		// Token: 0x0600028F RID: 655 RVA: 0x000250E8 File Offset: 0x000232E8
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

		// Token: 0x06000290 RID: 656 RVA: 0x00025348 File Offset: 0x00023548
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

		// Token: 0x06000291 RID: 657 RVA: 0x000253C0 File Offset: 0x000235C0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolStars ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00025418 File Offset: 0x00023618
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_SchoolStars result;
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

		// Token: 0x06000293 RID: 659 RVA: 0x000254C8 File Offset: 0x000236C8
		public ecb_SchoolStars DataRowToModel(DataRow row)
		{
			ecb_SchoolStars ecb_SchoolStars = new ecb_SchoolStars();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_SchoolStars.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_SchoolStars.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_SchoolStars.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TypeId"] != null && row["TypeId"].ToString() != "";
				if (flag5)
				{
					ecb_SchoolStars.TypeId = new Guid(row["TypeId"].ToString());
				}
				bool flag6 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag6)
				{
					ecb_SchoolStars.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag7 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag7)
				{
					ecb_SchoolStars.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag8 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag8)
				{
					ecb_SchoolStars.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				bool flag9 = row["PraiseDesc"] != null;
				if (flag9)
				{
					ecb_SchoolStars.PraiseDesc = row["PraiseDesc"].ToString();
				}
				bool flag10 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag10)
				{
					ecb_SchoolStars.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag11 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag11)
				{
					ecb_SchoolStars.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag12 = row["TermId"] != null && row["TermId"].ToString() != "";
				if (flag12)
				{
					ecb_SchoolStars.TermId = new Guid(row["TermId"].ToString());
				}
			}
			return ecb_SchoolStars;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00025804 File Offset: 0x00023A04
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId ");
			stringBuilder.Append(" FROM ecb_SchoolStars ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00025868 File Offset: 0x00023A68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TypeId,StudentId,CreateUserId,CreateTime,PraiseDesc,ClassId,GradeId,TermId ");
			stringBuilder.Append(" FROM ecb_SchoolStars ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0002590C File Offset: 0x00023B0C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_SchoolStars ");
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

		// Token: 0x06000297 RID: 663 RVA: 0x0002597C File Offset: 0x00023B7C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_SchoolStars T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00025A48 File Offset: 0x00023C48
		public bool ExistsbyType(int columnId, Guid TermId, Guid TypeId, Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolStars");
			stringBuilder.Append(" where ColumnId=@ColumnId and TermId=@TermId and TypeId=@TypeId and Id!=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = columnId;
			array[1].Value = TermId;
			array[2].Value = TypeId;
			array[3].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
