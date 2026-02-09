using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200001A RID: 26
	public class JC_Leaves : IJC_Leaves
	{
		// Token: 0x06000168 RID: 360 RVA: 0x00016004 File Offset: 0x00014204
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

		// Token: 0x06000169 RID: 361 RVA: 0x00016068 File Offset: 0x00014268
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

		// Token: 0x0600016A RID: 362 RVA: 0x0001632C File Offset: 0x0001452C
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

		// Token: 0x0600016B RID: 363 RVA: 0x00016668 File Offset: 0x00014868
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

		// Token: 0x0600016C RID: 364 RVA: 0x000166C8 File Offset: 0x000148C8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Leaves ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00016724 File Offset: 0x00014924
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

		// Token: 0x0600016E RID: 366 RVA: 0x000167C0 File Offset: 0x000149C0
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

		// Token: 0x0600016F RID: 367 RVA: 0x00016DA0 File Offset: 0x00014FA0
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

		// Token: 0x06000170 RID: 368 RVA: 0x00016E08 File Offset: 0x00015008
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

		// Token: 0x06000171 RID: 369 RVA: 0x00016EB4 File Offset: 0x000150B4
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

		// Token: 0x06000172 RID: 370 RVA: 0x00016F28 File Offset: 0x00015128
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

		// Token: 0x06000173 RID: 371 RVA: 0x00016FEC File Offset: 0x000151EC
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

		// Token: 0x06000174 RID: 372 RVA: 0x000172A4 File Offset: 0x000154A4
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

		// Token: 0x06000175 RID: 373 RVA: 0x00017550 File Offset: 0x00015750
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
	}
}
