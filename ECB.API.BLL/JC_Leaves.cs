using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000052 RID: 82
	public class JC_Leaves
	{
		// Token: 0x06000572 RID: 1394 RVA: 0x000500D8 File Offset: 0x0004E2D8
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Leaves_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0005013C File Offset: 0x0004E33C
		public bool Add(JC_Leaves model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassDate", SqlDbType.DateTime),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.UserID;
			array[7].Value = model.UserTypeCode;
			array[8].Value = model.LeaveTypeCode;
			array[9].Value = model.LeaveReason;
			array[10].Value = model.BeginTime;
			array[11].Value = model.EndTime;
			array[12].Value = model.IsPass;
			array[13].Value = model.IsPassBy;
			array[14].Value = model.IsPassDate;
			array[15].Value = model.IsSmsNote;
			array[16].Value = model.IsInnerNote;
			array[17].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Leaves_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00050400 File Offset: 0x0004E600
		public bool Update(JC_Leaves model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassDate", SqlDbType.DateTime),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.UserID;
			array[7].Value = model.UserTypeCode;
			array[8].Value = model.LeaveTypeCode;
			array[9].Value = model.LeaveReason;
			array[10].Value = model.BeginTime;
			array[11].Value = model.EndTime;
			array[12].Value = model.IsPass;
			if (model.IsPassBy == Guid.Empty)
			{
				array[13].Value = DBNull.Value;
			}
			else
			{
				array[13].Value = model.IsPassBy;
			}
			if (model.IsPassDate == DateTime.MinValue)
			{
				array[14].Value = DBNull.Value;
			}
			else
			{
				array[14].Value = model.IsPassDate;
			}
			array[15].Value = model.IsSmsNote;
			array[16].Value = model.IsInnerNote;
			array[17].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Leaves_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0005073C File Offset: 0x0004E93C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Leaves_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0005079C File Offset: 0x0004E99C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Leaves ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x000507F8 File Offset: 0x0004E9F8
		public JC_Leaves GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Leaves jc_Leaves = new JC_Leaves();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Leaves_GetModel", array, "ds", null);
			JC_Leaves result;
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

		// Token: 0x06000578 RID: 1400 RVA: 0x00050894 File Offset: 0x0004EA94
		public JC_Leaves DataRowToModel(DataRow row)
		{
			JC_Leaves jc_Leaves = new JC_Leaves();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Leaves.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_Leaves.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_Leaves.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Leaves.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Leaves.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Leaves.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_Leaves.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["UserTypeCode"] != null)
				{
					jc_Leaves.UserTypeCode = row["UserTypeCode"].ToString();
				}
				if (row["LeaveTypeCode"] != null)
				{
					jc_Leaves.LeaveTypeCode = row["LeaveTypeCode"].ToString();
				}
				if (row["LeaveReason"] != null)
				{
					jc_Leaves.LeaveReason = row["LeaveReason"].ToString();
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					jc_Leaves.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					jc_Leaves.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["IsPass"] != null && row["IsPass"].ToString() != "")
				{
					if (row["IsPass"].ToString() == "1" || row["IsPass"].ToString().ToLower() == "true")
					{
						jc_Leaves.IsPass = true;
					}
					else
					{
						jc_Leaves.IsPass = false;
					}
				}
				if (row["IsPassBy"] != null && row["IsPassBy"].ToString() != "")
				{
					jc_Leaves.IsPassBy = new Guid(row["IsPassBy"].ToString());
				}
				if (row["IsPassDate"] != null && row["IsPassDate"].ToString() != "")
				{
					jc_Leaves.IsPassDate = new DateTime?(DateTime.Parse(row["IsPassDate"].ToString()));
				}
				if (row["IsSmsNote"] != null && row["IsSmsNote"].ToString() != "")
				{
					if (row["IsSmsNote"].ToString() == "1" || row["IsSmsNote"].ToString().ToLower() == "true")
					{
						jc_Leaves.IsSmsNote = true;
					}
					else
					{
						jc_Leaves.IsSmsNote = false;
					}
				}
				if (row["IsInnerNote"] != null && row["IsInnerNote"].ToString() != "")
				{
					if (row["IsInnerNote"].ToString() == "1" || row["IsInnerNote"].ToString().ToLower() == "true")
					{
						jc_Leaves.IsInnerNote = true;
					}
					else
					{
						jc_Leaves.IsInnerNote = false;
					}
				}
				if (row["SchoolYear"] != null)
				{
					jc_Leaves.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Leaves;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00050E74 File Offset: 0x0004F074
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,UserID,UserTypeCode,LeaveTypeCode,LeaveReason,BeginTime,EndTime,IsPass,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,SchoolYear ");
			stringBuilder.Append(" FROM JC_Leaves ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00050EDC File Offset: 0x0004F0DC
		public DataSet GetList(string filed, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + filed);
			stringBuilder.Append(" FROM JC_Leaves a LEFT JOIN aspnet_Membership b ON a.UserID=b.UserId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00050F4C File Offset: 0x0004F14C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,UserID,UserTypeCode,LeaveTypeCode,LeaveReason,BeginTime,EndTime,IsPass,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,SchoolYear ");
			stringBuilder.Append(" FROM JC_Leaves ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00050FF8 File Offset: 0x0004F1F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Leaves ");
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

		// Token: 0x0600057D RID: 1405 RVA: 0x0005106C File Offset: 0x0004F26C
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
			stringBuilder.Append(")AS Row, T.*  from JC_Leaves T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00051130 File Offset: 0x0004F330
		public bool AddStudent(JC_Leaves model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassDate", SqlDbType.DateTime),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.UserID;
			array[7].Value = model.UserTypeCode;
			array[8].Value = model.LeaveTypeCode;
			array[9].Value = model.LeaveReason;
			array[10].Value = model.BeginTime;
			array[11].Value = model.EndTime;
			array[12].Value = model.IsPass;
			array[13].Value = DBNull.Value;
			array[14].Value = DBNull.Value;
			array[15].Value = model.IsSmsNote;
			array[16].Value = model.IsInnerNote;
			array[17].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Leaves_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000513E8 File Offset: 0x0004F5E8
		public bool AddTeacher(JC_Leaves model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassDate", SqlDbType.DateTime),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = DBNull.Value;
			array[4].Value = DBNull.Value;
			array[5].Value = model.TermID;
			array[6].Value = model.UserID;
			array[7].Value = model.UserTypeCode;
			array[8].Value = model.LeaveTypeCode;
			array[9].Value = model.LeaveReason;
			array[10].Value = model.BeginTime;
			array[11].Value = model.EndTime;
			array[12].Value = model.IsPass;
			array[13].Value = DBNull.Value;
			array[14].Value = DBNull.Value;
			array[15].Value = model.IsSmsNote;
			array[16].Value = model.IsInnerNote;
			array[17].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Leaves_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00051694 File Offset: 0x0004F894
		public bool UpdateLeaves(JC_Leaves model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassDate", SqlDbType.DateTime),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			if (model.GradeID == default(Guid))
			{
				array[3].Value = DBNull.Value;
			}
			else
			{
				array[3].Value = model.GradeID;
			}
			if (model.ClassID == default(Guid))
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.ClassID;
			}
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.UserID;
			array[7].Value = model.UserTypeCode;
			array[8].Value = model.LeaveTypeCode;
			array[9].Value = model.LeaveReason;
			array[10].Value = model.BeginTime;
			array[11].Value = model.EndTime;
			array[12].Value = model.IsPass;
			if (model.IsPassBy == default(Guid))
			{
				array[13].Value = DBNull.Value;
			}
			else
			{
				array[13].Value = model.IsPassBy;
			}
			array[14].Value = model.IsPassDate;
			array[15].Value = model.IsSmsNote;
			array[16].Value = model.IsInnerNote;
			array[17].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Leaves_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00051A08 File Offset: 0x0004FC08
		public DataSet GetStudentLeaves(Guid classId, DateTime begin, DateTime end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName,b.Photo from aspnet_Membership b where b.UserId in (");
			stringBuilder.Append(" select UserID from JC_Leaves a where a.ClassID=@ClassId AND a.UserTypeCode=4 AND");
			stringBuilder.Append(" ((@begin>a.BeginTime and @begin<a.EndTime) or (@end>a.BeginTime and @end<a.EndTime))");
			stringBuilder.Append(" AND IsPass=1)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@begin", SqlDbType.DateTime),
				new SqlParameter("@end", SqlDbType.DateTime)
			};
			array[0].Value = classId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00051AC0 File Offset: 0x0004FCC0
		public int GetAttendanceLeaveCount(Guid classId, DateTime begin)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_Membership b where b.UserId in (");
			stringBuilder.Append(" select UserID from JC_Leaves a where a.UserTypeCode=4");
			stringBuilder.Append(" AND BeginTime<=@begin AND  EndTime>=@begin ");
			stringBuilder.Append(" AND IsPass=1)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@begin", SqlDbType.DateTime)
			};
			array[0].Value = classId;
			array[1].Value = begin;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = int.Parse(single.ToString());
			}
			return result;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00051B80 File Offset: 0x0004FD80
		public DataSet getJanitorLeaveList(int columnId, string date, int Status)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Id as passId,b.Photo,b.SignTime,c.Photo as StudentPhoto,c.StudentName,d.ClassName from ");
			stringBuilder.Append(" (select a.* from JC_Leaves a ");
			stringBuilder.Append(" inner join ecb_kq_class_student b on a.UserID=b.UserId and a.BeginTime<=b.SignTime and a.EndTime>=b.SignTime and b.Status<>" + Status + " and a.SchoolColumnID=b.ColumnId ");
			stringBuilder.Append(" where a.SchoolColumnID=" + columnId + " ");
			if (date != "")
			{
				stringBuilder.Append("and CONVERT(varchar(10),b.SignTime,23)='" + date + "' ");
			}
			stringBuilder.Append(" ) a ");
			stringBuilder.Append(" left join ecb_kq_class_student b on a.UserID=b.UserId and a.BeginTime<=b.SignTime and a.EndTime>=b.SignTime and Status=" + Status + " ");
			stringBuilder.Append(" left join JC_StudentInfos c on a.UserID=c.ID ");
			stringBuilder.Append(" left join JC_ClassInfos d on a.ClassID=d.ID ");
			stringBuilder.Append(" where a.EndTime>GETDATE()");
			stringBuilder.Append(" order by BeginTime");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00051C78 File Offset: 0x0004FE78
		public int GetRecordCountByUserId(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT  COUNT(1) FROM ( select count(1) _count FROM JC_Leaves ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("  GROUP BY UserID  ) _table");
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
	}
}
