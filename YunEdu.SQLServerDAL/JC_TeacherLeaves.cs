using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000037 RID: 55
	public class JC_TeacherLeaves : IJC_TeacherLeaves
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00031B68 File Offset: 0x0002FD68
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_TeacherLeaves");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00031BD0 File Offset: 0x0002FDD0
		public bool Add(JC_TeacherLeaves model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_TeacherLeaves(");
			stringBuilder.Append("Id,UserId,SubjectId,LeaveReason,BeginTime,EndTime,ReplaceUserId,CourseNum,Status,GroupPassBy,GroupPassTime,HeadPassBy,HeadPassTime,MasterPassBy,MasterPassTime,BackTime,MarkTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@UserId,@SubjectId,@LeaveReason,@BeginTime,@EndTime,@ReplaceUserId,@CourseNum,@Status,@GroupPassBy,@GroupPassTime,@HeadPassBy,@HeadPassTime,@MasterPassBy,@MasterPassTime,@BackTime,@MarkTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectId", SqlDbType.NVarChar, 2),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ReplaceUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseNum", SqlDbType.Int, 4),
				new SqlParameter("@Status", SqlDbType.NVarChar, 2),
				new SqlParameter("@GroupPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GroupPassTime", SqlDbType.DateTime),
				new SqlParameter("@HeadPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HeadPassTime", SqlDbType.DateTime),
				new SqlParameter("@MasterPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MasterPassTime", SqlDbType.DateTime),
				new SqlParameter("@BackTime", SqlDbType.DateTime),
				new SqlParameter("@MarkTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserId;
			array[2].Value = model.SubjectId;
			array[3].Value = model.LeaveReason;
			array[4].Value = model.BeginTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.ReplaceUserId;
			array[7].Value = model.CourseNum;
			array[8].Value = model.Status;
			array[9].Value = model.GroupPassBy;
			array[10].Value = model.GroupPassTime;
			array[11].Value = model.HeadPassBy;
			array[12].Value = model.HeadPassTime;
			array[13].Value = model.MasterPassBy;
			array[14].Value = model.MasterPassTime;
			array[15].Value = model.BackTime;
			array[16].Value = model.MarkTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00031EB4 File Offset: 0x000300B4
		public bool Update(JC_TeacherLeaves model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_TeacherLeaves set ");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SubjectId=@SubjectId,");
			stringBuilder.Append("LeaveReason=@LeaveReason,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("ReplaceUserId=@ReplaceUserId,");
			stringBuilder.Append("CourseNum=@CourseNum,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("GroupPassBy=@GroupPassBy,");
			stringBuilder.Append("GroupPassTime=@GroupPassTime,");
			stringBuilder.Append("HeadPassBy=@HeadPassBy,");
			stringBuilder.Append("HeadPassTime=@HeadPassTime,");
			stringBuilder.Append("MasterPassBy=@MasterPassBy,");
			stringBuilder.Append("MasterPassTime=@MasterPassTime,");
			stringBuilder.Append("BackTime=@BackTime,");
			stringBuilder.Append("MarkTime=@MarkTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectId", SqlDbType.NVarChar, 2),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ReplaceUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseNum", SqlDbType.Int, 4),
				new SqlParameter("@Status", SqlDbType.NVarChar, 2),
				new SqlParameter("@GroupPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GroupPassTime", SqlDbType.DateTime),
				new SqlParameter("@HeadPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HeadPassTime", SqlDbType.DateTime),
				new SqlParameter("@MasterPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MasterPassTime", SqlDbType.DateTime),
				new SqlParameter("@BackTime", SqlDbType.DateTime),
				new SqlParameter("@MarkTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.SubjectId;
			array[2].Value = model.LeaveReason;
			array[3].Value = model.BeginTime;
			array[4].Value = model.EndTime;
			array[5].Value = model.ReplaceUserId;
			array[6].Value = model.CourseNum;
			array[7].Value = model.Status;
			array[8].Value = model.GroupPassBy;
			array[9].Value = model.GroupPassTime;
			array[10].Value = model.HeadPassBy;
			array[11].Value = model.HeadPassTime;
			array[12].Value = model.MasterPassBy;
			array[13].Value = model.MasterPassTime;
			array[14].Value = model.BackTime;
			array[15].Value = model.MarkTime;
			array[16].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00032240 File Offset: 0x00030440
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherLeaves ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000322C0 File Offset: 0x000304C0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherLeaves ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0003231C File Offset: 0x0003051C
		public JC_TeacherLeaves GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,UserId,SubjectId,LeaveReason,BeginTime,EndTime,ReplaceUserId,CourseNum,Status,GroupPassBy,GroupPassTime,HeadPassBy,HeadPassTime,MasterPassBy,MasterPassTime,BackTime,MarkTime from JC_TeacherLeaves ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_TeacherLeaves jc_TeacherLeaves = new JC_TeacherLeaves();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TeacherLeaves result;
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

		// Token: 0x06000303 RID: 771 RVA: 0x000323D4 File Offset: 0x000305D4
		public JC_TeacherLeaves DataRowToModel(DataRow row)
		{
			JC_TeacherLeaves jc_TeacherLeaves = new JC_TeacherLeaves();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_TeacherLeaves.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_TeacherLeaves.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SubjectId"] != null)
				{
					jc_TeacherLeaves.SubjectId = row["SubjectId"].ToString();
				}
				if (row["LeaveReason"] != null)
				{
					jc_TeacherLeaves.LeaveReason = row["LeaveReason"].ToString();
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					jc_TeacherLeaves.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					jc_TeacherLeaves.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["ReplaceUserId"] != null && row["ReplaceUserId"].ToString() != "")
				{
					jc_TeacherLeaves.ReplaceUserId = new Guid(row["ReplaceUserId"].ToString());
				}
				if (row["CourseNum"] != null && row["CourseNum"].ToString() != "")
				{
					jc_TeacherLeaves.CourseNum = new int?(int.Parse(row["CourseNum"].ToString()));
				}
				if (row["Status"] != null)
				{
					jc_TeacherLeaves.Status = row["Status"].ToString();
				}
				if (row["GroupPassBy"] != null && row["GroupPassBy"].ToString() != "")
				{
					jc_TeacherLeaves.GroupPassBy = new Guid(row["GroupPassBy"].ToString());
				}
				if (row["GroupPassTime"] != null && row["GroupPassTime"].ToString() != "")
				{
					jc_TeacherLeaves.GroupPassTime = new DateTime?(DateTime.Parse(row["GroupPassTime"].ToString()));
				}
				if (row["HeadPassBy"] != null && row["HeadPassBy"].ToString() != "")
				{
					jc_TeacherLeaves.HeadPassBy = new Guid(row["HeadPassBy"].ToString());
				}
				if (row["HeadPassTime"] != null && row["HeadPassTime"].ToString() != "")
				{
					jc_TeacherLeaves.HeadPassTime = new DateTime?(DateTime.Parse(row["HeadPassTime"].ToString()));
				}
				if (row["MasterPassBy"] != null && row["MasterPassBy"].ToString() != "")
				{
					jc_TeacherLeaves.MasterPassBy = new Guid(row["MasterPassBy"].ToString());
				}
				if (row["MasterPassTime"] != null && row["MasterPassTime"].ToString() != "")
				{
					jc_TeacherLeaves.MasterPassTime = new DateTime?(DateTime.Parse(row["MasterPassTime"].ToString()));
				}
				if (row["BackTime"] != null && row["BackTime"].ToString() != "")
				{
					jc_TeacherLeaves.BackTime = new DateTime?(DateTime.Parse(row["BackTime"].ToString()));
				}
				if (row["MarkTime"] != null && row["MarkTime"].ToString() != "")
				{
					jc_TeacherLeaves.MarkTime = new DateTime?(DateTime.Parse(row["MarkTime"].ToString()));
				}
			}
			return jc_TeacherLeaves;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00032904 File Offset: 0x00030B04
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserId,SubjectId,LeaveReason,BeginTime,EndTime,ReplaceUserId,CourseNum,Status,GroupPassBy,GroupPassTime,HeadPassBy,HeadPassTime,MasterPassBy,MasterPassTime,BackTime,MarkTime ");
			stringBuilder.Append(" FROM JC_TeacherLeaves ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0003296C File Offset: 0x00030B6C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserId,SubjectId,LeaveReason,BeginTime,EndTime,ReplaceUserId,CourseNum,Status,GroupPassBy,GroupPassTime,HeadPassBy,HeadPassTime,MasterPassBy,MasterPassTime,BackTime,MarkTime ");
			stringBuilder.Append(" FROM JC_TeacherLeaves ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00032A18 File Offset: 0x00030C18
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherLeaves ");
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

		// Token: 0x06000307 RID: 775 RVA: 0x00032A8C File Offset: 0x00030C8C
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
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherLeaves T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
