using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000025 RID: 37
	public class ecb_kq_exam
	{
		// Token: 0x060002BC RID: 700 RVA: 0x0002BE40 File Offset: 0x0002A040
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_kq_exam");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0002BEA8 File Offset: 0x0002A0A8
		public bool Add(ecb_kq_exam model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_exam(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status,SignInPhoto,SignOutPhoto)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TestId,@PlaceId,@SubjectCode,@UserId,@SignInTime,@SignOutTime,@Status,@SignInPhoto,@SignOutPhoto)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@SignInPhoto", SqlDbType.NVarChar, 255),
				new SqlParameter("@SignOutPhoto", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TestId;
			array[4].Value = model.PlaceId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.UserId;
			array[7].Value = model.SignInTime;
			array[8].Value = model.SignOutTime;
			array[9].Value = model.Status;
			array[10].Value = model.SignInPhoto;
			array[11].Value = model.SignOutPhoto;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0002C0D8 File Offset: 0x0002A2D8
		public bool Update(ecb_kq_exam model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_kq_exam set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignInTime=@SignInTime,");
			stringBuilder.Append("SignOutTime=@SignOutTime,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("SignInPhoto=@SignInPhoto,");
			stringBuilder.Append("SignOutPhoto=@SignOutPhoto");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignInPhoto", SqlDbType.NVarChar, 255),
				new SqlParameter("@SignOutPhoto", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TestId;
			array[3].Value = model.PlaceId;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.UserId;
			array[6].Value = model.SignInTime;
			array[7].Value = model.SignOutTime;
			array[8].Value = model.Status;
			array[9].Value = model.Id;
			array[10].Value = model.SignInPhoto;
			array[11].Value = model.SignOutPhoto;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0002C374 File Offset: 0x0002A574
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_exam ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0002C3F4 File Offset: 0x0002A5F4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_exam ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0002C450 File Offset: 0x0002A650
		public ecb_kq_exam GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status,SignInPhoto,SignOutPhoto from ecb_kq_exam ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_exam ecb_kq_exam = new ecb_kq_exam();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_kq_exam result;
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

		// Token: 0x060002C2 RID: 706 RVA: 0x0002C508 File Offset: 0x0002A708
		public ecb_kq_exam DataRowToModel(DataRow row)
		{
			ecb_kq_exam ecb_kq_exam = new ecb_kq_exam();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_kq_exam.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_kq_exam.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_kq_exam.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					ecb_kq_exam.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_kq_exam.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_kq_exam.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_kq_exam.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignInTime"] != null && row["SignInTime"].ToString() != "")
				{
					ecb_kq_exam.SignInTime = new DateTime?(DateTime.Parse(row["SignInTime"].ToString()));
				}
				if (row["SignOutTime"] != null && row["SignOutTime"].ToString() != "")
				{
					ecb_kq_exam.SignOutTime = new DateTime?(DateTime.Parse(row["SignOutTime"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					ecb_kq_exam.Status = int.Parse(row["Status"].ToString());
				}
				if (row["SignInPhoto"] != null)
				{
					ecb_kq_exam.SignInPhoto = row["SignInPhoto"].ToString();
				}
				if (row["SignOutPhoto"] != null)
				{
					ecb_kq_exam.SignOutPhoto = row["SignOutPhoto"].ToString();
				}
			}
			return ecb_kq_exam;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0002C864 File Offset: 0x0002AA64
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status,SignInPhoto,SignOutPhoto ");
			stringBuilder.Append(" FROM ecb_kq_exam ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0002C8CC File Offset: 0x0002AACC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status,SignInPhoto,SignOutPhoto ");
			stringBuilder.Append(" FROM ecb_kq_exam ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0002C978 File Offset: 0x0002AB78
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_exam ");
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

		// Token: 0x060002C6 RID: 710 RVA: 0x0002C9EC File Offset: 0x0002ABEC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_exam T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0002CAB0 File Offset: 0x0002ACB0
		public DataTable getKqStudent(string strwhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("SELECT b.StudentName FROM (SELECT UserId \r\n                 from ecb_kq_exam WHERE {0} ) a LEFT JOIN JC_StudentInfos b ON a.UserId=b.ID ", strwhere));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0002CAF4 File Offset: 0x0002ACF4
		public DataTable getLackStudent(Guid TestId, Guid RoomId, string SubjectNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("SELECT c.StudentName\r\n          FROM (SELECT userid FROM PKC_TestUsers WHERE TestId='{0}' AND RoomId='{1}')a LEFT JOIN ecb_kq_exam b ON a.UserId=b.UserId AND b.SubjectCode='{2}' and b.TestId='{0}' LEFT JOIN JC_StudentInfos c ON a.UserId=c.ID WHERE b.UserId IS null ", TestId, RoomId, SubjectNo));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0002CB44 File Offset: 0x0002AD44
		public DataTable getKqList(Guid TestId, Guid RoomId, string SubjectNo)
		{
			string text = string.Format("select a.*,b.StudentName CName from(\r\n            select userid,SignInTime SignTime,[Status] from ecb_kq_exam \r\n            where TestId ='{0}' AND  SubjectCode='{2}' and PlaceId='{1}' union\r\n            select userid,SignOutTime SignTime,'3'[Status] from ecb_kq_exam \r\n            where  TestId ='{0}' AND  SubjectCode='{2}' and PlaceId='{1}' and SignOutPhoto is not null)a\r\n            left join JC_StudentInfos b on a.userid=b.ID order by a.SignTime desc", TestId, RoomId, SubjectNo);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}
	}
}
