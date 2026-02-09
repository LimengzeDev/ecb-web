using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000037 RID: 55
	public class ecb_TimeTable_stu
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x0002A334 File Offset: 0x00028534
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_TimeTable_stu");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0002A398 File Offset: 0x00028598
		public bool Add(ecb_TimeTable_stu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_TimeTable_stu(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermID,@StudentId,@ClassId,@ClassTypeCode,@SubjectNo,@SubjectType,@TeacherId,@Weekday,@Number,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectType", SqlDbType.Int, 4),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.StudentId;
			array[5].Value = model.ClassId;
			array[6].Value = model.ClassTypeCode;
			array[7].Value = model.SubjectNo;
			array[8].Value = model.SubjectType;
			array[9].Value = model.TeacherId;
			array[10].Value = model.Weekday;
			array[11].Value = model.Number;
			array[12].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0002A5D8 File Offset: 0x000287D8
		public bool Update(ecb_TimeTable_stu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_TimeTable_stu set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ClassTypeCode=@ClassTypeCode,");
			stringBuilder.Append("SubjectNo=@SubjectNo,");
			stringBuilder.Append("SubjectType=@SubjectType,");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectType", SqlDbType.Int, 4),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermID;
			array[3].Value = model.StudentId;
			array[4].Value = model.ClassId;
			array[5].Value = model.ClassTypeCode;
			array[6].Value = model.SubjectNo;
			array[7].Value = model.SubjectType;
			array[8].Value = model.TeacherId;
			array[9].Value = model.Weekday;
			array[10].Value = model.Number;
			array[11].Value = model.LastEditTime;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0002A890 File Offset: 0x00028A90
		public bool Delete(Guid Id, Guid TermID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where StudentId=@StudentId and TermID=@TermID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			array[1].Value = TermID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0002A928 File Offset: 0x00028B28
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0002A980 File Offset: 0x00028B80
		public ecb_TimeTable_stu GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime from ecb_TimeTable_stu ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_TimeTable_stu ecb_TimeTable_stu = new ecb_TimeTable_stu();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_TimeTable_stu result;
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

		// Token: 0x060002F6 RID: 758 RVA: 0x0002AA30 File Offset: 0x00028C30
		public ecb_TimeTable_stu DataRowToModel(DataRow row)
		{
			ecb_TimeTable_stu ecb_TimeTable_stu = new ecb_TimeTable_stu();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_TimeTable_stu.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_TimeTable_stu.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_TimeTable_stu.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag5)
				{
					ecb_TimeTable_stu.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag6 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag6)
				{
					ecb_TimeTable_stu.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag7 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag7)
				{
					ecb_TimeTable_stu.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag8 = row["ClassTypeCode"] != null;
				if (flag8)
				{
					ecb_TimeTable_stu.ClassTypeCode = row["ClassTypeCode"].ToString();
				}
				bool flag9 = row["SubjectNo"] != null;
				if (flag9)
				{
					ecb_TimeTable_stu.SubjectNo = row["SubjectNo"].ToString();
				}
				bool flag10 = row["SubjectType"] != null && row["SubjectType"].ToString() != "";
				if (flag10)
				{
					ecb_TimeTable_stu.SubjectType = new int?(int.Parse(row["SubjectType"].ToString()));
				}
				bool flag11 = row["TeacherId"] != null && row["TeacherId"].ToString() != "";
				if (flag11)
				{
					ecb_TimeTable_stu.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				bool flag12 = row["Weekday"] != null && row["Weekday"].ToString() != "";
				if (flag12)
				{
					ecb_TimeTable_stu.Weekday = new int?(int.Parse(row["Weekday"].ToString()));
				}
				bool flag13 = row["Number"] != null && row["Number"].ToString() != "";
				if (flag13)
				{
					ecb_TimeTable_stu.Number = new int?(int.Parse(row["Number"].ToString()));
				}
				bool flag14 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag14)
				{
					ecb_TimeTable_stu.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return ecb_TimeTable_stu;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0002AE00 File Offset: 0x00029000
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime ");
			stringBuilder.Append(" FROM ecb_TimeTable_stu ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0002AE64 File Offset: 0x00029064
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime ");
			stringBuilder.Append(" FROM ecb_TimeTable_stu ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0002AF08 File Offset: 0x00029108
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_TimeTable_stu ");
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

		// Token: 0x060002FA RID: 762 RVA: 0x0002AF78 File Offset: 0x00029178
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
			stringBuilder.Append(")AS Row, T.*  from ecb_TimeTable_stu T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0002B044 File Offset: 0x00029244
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0002B0BC File Offset: 0x000292BC
		public int AddTranList(ArrayList list)
		{
			return DbHelperSQL.ExecuteSqlTran(list, null);
		}
	}
}
