using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Trip.Model;
using YunEdu.DBUtility;

namespace Trip.BLL
{
	// Token: 0x02000007 RID: 7
	public class Trip_list
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00005C4C File Offset: 0x00003E4C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Trip_list");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00005CB4 File Offset: 0x00003EB4
		public bool Add(Trip_list model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Trip_list(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Proposer,Reason,TripBegin,TripEnd,SubstituteTeacher,SubjectNum,StatusCode,CheckFlowCode,CreateTime,FlowGroupId,DeptId,DeptPath,Address,Photo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Proposer,@Reason,@TripBegin,@TripEnd,@SubstituteTeacher,@SubjectNum,@StatusCode,@CheckFlowCode,@CreateTime,@FlowGroupId,@DeptId,@DeptPath,@Address,@Photo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Proposer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 500),
				new SqlParameter("@TripBegin", SqlDbType.DateTime),
				new SqlParameter("@TripEnd", SqlDbType.DateTime),
				new SqlParameter("@SubstituteTeacher", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectNum", SqlDbType.Int, 4),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 1),
				new SqlParameter("@CheckFlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptId", SqlDbType.NVarChar, 10),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 150),
				new SqlParameter("@Address", SqlDbType.NVarChar, 255),
				new SqlParameter("@Photo", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Proposer;
			array[4].Value = model.Reason;
			array[5].Value = model.TripBegin;
			array[6].Value = model.TripEnd;
			array[7].Value = model.SubstituteTeacher;
			array[8].Value = model.SubjectNum;
			array[9].Value = model.StatusCode;
			array[10].Value = model.CheckFlowCode;
			array[11].Value = model.CreateTime;
			if (model.FlowGroupId == Guid.Empty)
			{
				array[12].Value = DBNull.Value;
			}
			else
			{
				array[12].Value = model.FlowGroupId;
			}
			array[13].Value = model.DeptId;
			array[14].Value = model.DeptPath;
			array[15].Value = model.Address;
			array[16].Value = model.Photo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005FC0 File Offset: 0x000041C0
		public bool Update(Trip_list model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Trip_list set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Proposer=@Proposer,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("TripBegin=@TripBegin,");
			stringBuilder.Append("TripEnd=@TripEnd,");
			stringBuilder.Append("SubstituteTeacher=@SubstituteTeacher,");
			stringBuilder.Append("SubjectNum=@SubjectNum,");
			stringBuilder.Append("StatusCode=@StatusCode,");
			stringBuilder.Append("CheckFlowCode=@CheckFlowCode,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("DeptId=@DeptId,");
			stringBuilder.Append("DeptPath=@DeptPath,");
			stringBuilder.Append("Address=@Address,");
			stringBuilder.Append("Photo=@Photo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Proposer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 500),
				new SqlParameter("@TripBegin", SqlDbType.DateTime),
				new SqlParameter("@TripEnd", SqlDbType.DateTime),
				new SqlParameter("@SubstituteTeacher", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectNum", SqlDbType.Int, 4),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 1),
				new SqlParameter("@CheckFlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptId", SqlDbType.NVarChar, 10),
				new SqlParameter("@Deptpath", SqlDbType.NVarChar, 150),
				new SqlParameter("@Address", SqlDbType.NVarChar, 255),
				new SqlParameter("@Photo", SqlDbType.NVarChar, -1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Proposer;
			array[3].Value = model.Reason;
			array[4].Value = model.TripBegin;
			array[5].Value = model.TripEnd;
			array[6].Value = model.SubstituteTeacher;
			array[7].Value = model.SubjectNum;
			array[8].Value = model.StatusCode;
			array[9].Value = model.CheckFlowCode;
			array[10].Value = model.CreateTime;
			if (model.FlowGroupId == Guid.Empty)
			{
				array[11].Value = DBNull.Value;
			}
			else
			{
				array[11].Value = model.FlowGroupId;
			}
			array[12].Value = model.DeptId;
			array[13].Value = model.DeptPath;
			array[14].Value = model.Address;
			array[15].Value = model.Photo;
			array[16].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006374 File Offset: 0x00004574
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_list ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000063F4 File Offset: 0x000045F4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_list ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006450 File Offset: 0x00004650
		public Trip_list GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Trip_list ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Trip_list trip_list = new Trip_list();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Trip_list result;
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

		// Token: 0x06000052 RID: 82 RVA: 0x00006508 File Offset: 0x00004708
		public Trip_list DataRowToModel(DataRow row)
		{
			Trip_list trip_list = new Trip_list();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					trip_list.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					trip_list.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					trip_list.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Proposer"] != null && row["Proposer"].ToString() != "")
				{
					trip_list.Proposer = new Guid(row["Proposer"].ToString());
				}
				if (row["Reason"] != null)
				{
					trip_list.Reason = row["Reason"].ToString();
				}
				if (row["TripBegin"] != null && row["TripBegin"].ToString() != "")
				{
					trip_list.TripBegin = new DateTime?(DateTime.Parse(row["TripBegin"].ToString()));
				}
				if (row["TripEnd"] != null && row["TripEnd"].ToString() != "")
				{
					trip_list.TripEnd = new DateTime?(DateTime.Parse(row["TripEnd"].ToString()));
				}
				if (row["SubstituteTeacher"] != null && row["SubstituteTeacher"].ToString() != "")
				{
					trip_list.SubstituteTeacher = new Guid(row["SubstituteTeacher"].ToString());
				}
				if (row["SubjectNum"] != null && row["SubjectNum"].ToString() != "")
				{
					trip_list.SubjectNum = new int?(int.Parse(row["SubjectNum"].ToString()));
				}
				if (row["StatusCode"] != null)
				{
					trip_list.StatusCode = row["StatusCode"].ToString();
				}
				if (row["CheckFlowCode"] != null)
				{
					trip_list.CheckFlowCode = row["CheckFlowCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					trip_list.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					trip_list.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					trip_list.DeptId = row["DeptId"].ToString();
				}
				if (row["DeptPath"] != null && row["DeptPath"].ToString() != "")
				{
					trip_list.DeptPath = row["DeptPath"].ToString();
				}
				if (row["Address"] != null && row["Address"].ToString() != "")
				{
					trip_list.Address = row["Address"].ToString();
				}
				if (row["Photo"] != null && row["Photo"].ToString() != "")
				{
					trip_list.Photo = row["Photo"].ToString();
				}
			}
			return trip_list;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000069F0 File Offset: 0x00004BF0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Trip_list ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00006A58 File Offset: 0x00004C58
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Trip_list ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00006B04 File Offset: 0x00004D04
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Trip_list ");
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

		// Token: 0x06000056 RID: 86 RVA: 0x00006B78 File Offset: 0x00004D78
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
			stringBuilder.Append(")AS Row, T.*  from Trip_list T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006C3C File Offset: 0x00004E3C
		public DataSet GetExcel(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT U.TName AS 出差人,c.Reason AS 原因,SubjectNum AS 课节数,(SELECT TName FROM dbo.UserInfos WHERE SubstituteTeacher=UserID) AS 代课老师,(Select CONVERT(varchar(100), TripBegin, 20)) AS 开始时间,(Select CONVERT(varchar(100), TripEnd, 20)) AS 结束时间 FROM dbo.Trip_list c");
			stringBuilder.Append(" LEFT JOIN dbo.UserInfos U ON c.Proposer = U.UserID");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00006CA4 File Offset: 0x00004EA4
		public DataSet GetDeptList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.* ,b.DeptName ");
			stringBuilder.Append(" FROM JC_TeacherDept a left join JC_Department b on a.DeptPath = b.DeptPath ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006D0C File Offset: 0x00004F0C
		public DataSet GetFlowList(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.Id,d.CName, b.FlowGroupId,a.FlowCode,a.CheckResult,a.Reason,b.CheckFlowCode,a.LastEditTime   ");
			stringBuilder.Append(" FROM  Trip_check_record a left join Trip_list b on a.TripId = b.Id  left join aspnet_Membership d on a.lastEditor = d.UserId");
			stringBuilder.Append(" where b.id='" + Id + "'");
			stringBuilder.Append(" ORDER BY  a.LastEditTime");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
