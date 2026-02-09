using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200002F RID: 47
	public class ecb_ProminentTeacher
	{
		// Token: 0x06000347 RID: 839 RVA: 0x0003379C File Offset: 0x0003199C
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ProminentTeacher");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00033804 File Offset: 0x00031A04
		public bool Add(ecb_ProminentTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ProminentTeacher(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@TeacherID,@TeacherName,@CreateUserId,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherName", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TeacherID;
			array[4].Value = model.TeacherName;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0003397C File Offset: 0x00031B7C
		public bool Update(ecb_ProminentTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ProminentTeacher set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TeacherID=@TeacherID,");
			stringBuilder.Append("TeacherName=@TeacherName,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherName", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TeacherID;
			array[3].Value = model.TeacherName;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00033B24 File Offset: 0x00031D24
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ProminentTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00033BA4 File Offset: 0x00031DA4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ProminentTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00033C00 File Offset: 0x00031E00
		public ecb_ProminentTeacher GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime from ecb_ProminentTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ProminentTeacher ecb_ProminentTeacher = new ecb_ProminentTeacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_ProminentTeacher result;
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

		// Token: 0x0600034D RID: 845 RVA: 0x00033CB8 File Offset: 0x00031EB8
		public ecb_ProminentTeacher DataRowToModel(DataRow row)
		{
			ecb_ProminentTeacher ecb_ProminentTeacher = new ecb_ProminentTeacher();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_ProminentTeacher.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_ProminentTeacher.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_ProminentTeacher.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TeacherID"] != null && row["TeacherID"].ToString() != "")
				{
					ecb_ProminentTeacher.TeacherID = new Guid(row["TeacherID"].ToString());
				}
				if (row["TeacherName"] != null)
				{
					ecb_ProminentTeacher.TeacherName = row["TeacherName"].ToString();
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_ProminentTeacher.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_ProminentTeacher.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_ProminentTeacher;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00033EC4 File Offset: 0x000320C4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_ProminentTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00033F2C File Offset: 0x0003212C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_ProminentTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00033FD8 File Offset: 0x000321D8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ProminentTeacher ");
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

		// Token: 0x06000351 RID: 849 RVA: 0x0003404C File Offset: 0x0003224C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_ProminentTeacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00034110 File Offset: 0x00032310
		public DataSet GetList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.ID,a.ColumnId,a.ColumnPath,a.TeacherID,a.TeacherName,a.CreateUserId,a.CreateTime,b.Photo ");
			stringBuilder.Append(" FROM ecb_ProminentTeacher a left join aspnet_Membership b on a.TeacherID=b.UserId where a.ColumnId=@ColumnId");
			stringBuilder.Append(" order by a.CreateTime desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00034180 File Offset: 0x00032380
		public DataSet GetProminentTeacherList(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from( ");
			stringBuilder.Append(" select t.*,ROW_NUMBER() OVER (partition by TeacherID order by SubjectCode) as row from ( ");
			stringBuilder.Append(" select a.TeacherName,a.TeacherID,c.SubjectCode,d.DictText,a.CreateTime,b.Photo ");
			stringBuilder.Append(" from ecb_ProminentTeacher a ");
			stringBuilder.Append(" left join aspnet_Membership b on a.TeacherID=b.UserId ");
			stringBuilder.Append(" left join JC_Subjects c on b.TeacherNo=c.TeacherNo ");
			stringBuilder.Append(" and c.StatusCode=1 and c.TermID=(select ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=" + ColumnId + ") ");
			stringBuilder.Append(" left join Site_Dictionary d on d.DictTypeId=28 and c.SubjectCode=d.DictValue  where a.ColumnId='" + ColumnId + "' ");
			stringBuilder.Append(" ) t ) tt where tt.row=1 order by CreateTime desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00034230 File Offset: 0x00032430
		public DataTable GetTeacherDate(int columnId)
		{
			string sqlstring = "SELECT DISTINCT CONVERT(varchar(7),CreateTime, 120 ) AS date  FROM dbo.ecb_ProminentTeacher where ColumnId=@ColumnId ORDER BY date DESC";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(sqlstring, array, null).Tables[0];
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00034284 File Offset: 0x00032484
		public DataTable GetPTeacherbyDate(int columnId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.ID,a.TeacherID,a.TeacherName,b.Photo");
			stringBuilder.Append(" FROM ecb_ProminentTeacher a left join aspnet_Membership b on a.TeacherID=b.UserId ");
			stringBuilder.Append(" where a.ColumnId=@ColumnId and datediff(month,a.CreateTime,@Date)=0  ORDER BY a.CreateTime desc");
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
