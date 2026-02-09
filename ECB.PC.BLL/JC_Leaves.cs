using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000049 RID: 73
	public class JC_Leaves
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x00037570 File Offset: 0x00035770
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_Leaves");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000375D4 File Offset: 0x000357D4
		public bool Add(JC_Leaves model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_Leaves(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,UserID,UserTypeCode,LeaveTypeCode,LeaveReason,BeginTime,EndTime,IsPass,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@GradeID,@ClassID,@TermID,@UserID,@UserTypeCode,@LeaveTypeCode,@LeaveReason,@BeginTime,@EndTime,@IsPass,@IsPassBy,@IsPassDate,@IsSmsNote,@IsInnerNote,@SchoolYear)");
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
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000378CC File Offset: 0x00035ACC
		public bool Update(JC_Leaves model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_Leaves set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("GradeID=@GradeID,");
			stringBuilder.Append("ClassID=@ClassID,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("UserTypeCode=@UserTypeCode,");
			stringBuilder.Append("LeaveTypeCode=@LeaveTypeCode,");
			stringBuilder.Append("LeaveReason=@LeaveReason,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("IsPass=@IsPass,");
			stringBuilder.Append("IsPassBy=@IsPassBy,");
			stringBuilder.Append("IsPassDate=@IsPassDate,");
			stringBuilder.Append("IsSmsNote=@IsSmsNote,");
			stringBuilder.Append("IsInnerNote=@IsInnerNote,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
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
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.GradeID;
			array[3].Value = model.ClassID;
			array[4].Value = model.TermID;
			array[5].Value = model.UserID;
			array[6].Value = model.UserTypeCode;
			array[7].Value = model.LeaveTypeCode;
			array[8].Value = model.LeaveReason;
			array[9].Value = model.BeginTime;
			array[10].Value = model.EndTime;
			array[11].Value = model.IsPass;
			array[12].Value = model.IsPassBy;
			array[13].Value = model.IsPassDate;
			array[14].Value = model.IsSmsNote;
			array[15].Value = model.IsInnerNote;
			array[16].Value = model.SchoolYear;
			array[17].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00037C78 File Offset: 0x00035E78
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Leaves ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00037CF0 File Offset: 0x00035EF0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Leaves ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00037D48 File Offset: 0x00035F48
		public JC_Leaves GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,UserID,UserTypeCode,LeaveTypeCode,LeaveReason,BeginTime,EndTime,IsPass,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,SchoolYear from JC_Leaves ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Leaves jc_Leaves = new JC_Leaves();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_Leaves result;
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

		// Token: 0x060003EA RID: 1002 RVA: 0x00037DF8 File Offset: 0x00035FF8
		public JC_Leaves DataRowToModel(DataRow row)
		{
			JC_Leaves jc_Leaves = new JC_Leaves();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_Leaves.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "";
				if (flag3)
				{
					jc_Leaves.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				bool flag4 = row["SchoolColumnPath"] != null;
				if (flag4)
				{
					jc_Leaves.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				bool flag5 = row["GradeID"] != null && row["GradeID"].ToString() != "";
				if (flag5)
				{
					jc_Leaves.GradeID = new Guid(row["GradeID"].ToString());
				}
				bool flag6 = row["ClassID"] != null && row["ClassID"].ToString() != "";
				if (flag6)
				{
					jc_Leaves.ClassID = new Guid(row["ClassID"].ToString());
				}
				bool flag7 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag7)
				{
					jc_Leaves.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag8 = row["UserID"] != null && row["UserID"].ToString() != "";
				if (flag8)
				{
					jc_Leaves.UserID = new Guid(row["UserID"].ToString());
				}
				bool flag9 = row["UserTypeCode"] != null;
				if (flag9)
				{
					jc_Leaves.UserTypeCode = row["UserTypeCode"].ToString();
				}
				bool flag10 = row["LeaveTypeCode"] != null;
				if (flag10)
				{
					jc_Leaves.LeaveTypeCode = row["LeaveTypeCode"].ToString();
				}
				bool flag11 = row["LeaveReason"] != null;
				if (flag11)
				{
					jc_Leaves.LeaveReason = row["LeaveReason"].ToString();
				}
				bool flag12 = row["BeginTime"] != null && row["BeginTime"].ToString() != "";
				if (flag12)
				{
					jc_Leaves.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				bool flag13 = row["EndTime"] != null && row["EndTime"].ToString() != "";
				if (flag13)
				{
					jc_Leaves.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				bool flag14 = row["IsPass"] != null && row["IsPass"].ToString() != "";
				if (flag14)
				{
					bool flag15 = row["IsPass"].ToString() == "1" || row["IsPass"].ToString().ToLower() == "true";
					if (flag15)
					{
						jc_Leaves.IsPass = true;
					}
					else
					{
						jc_Leaves.IsPass = false;
					}
				}
				bool flag16 = row["IsPassBy"] != null && row["IsPassBy"].ToString() != "";
				if (flag16)
				{
					jc_Leaves.IsPassBy = new Guid(row["IsPassBy"].ToString());
				}
				bool flag17 = row["IsPassDate"] != null && row["IsPassDate"].ToString() != "";
				if (flag17)
				{
					jc_Leaves.IsPassDate = new DateTime?(DateTime.Parse(row["IsPassDate"].ToString()));
				}
				bool flag18 = row["IsSmsNote"] != null && row["IsSmsNote"].ToString() != "";
				if (flag18)
				{
					bool flag19 = row["IsSmsNote"].ToString() == "1" || row["IsSmsNote"].ToString().ToLower() == "true";
					if (flag19)
					{
						jc_Leaves.IsSmsNote = true;
					}
					else
					{
						jc_Leaves.IsSmsNote = false;
					}
				}
				bool flag20 = row["IsInnerNote"] != null && row["IsInnerNote"].ToString() != "";
				if (flag20)
				{
					bool flag21 = row["IsInnerNote"].ToString() == "1" || row["IsInnerNote"].ToString().ToLower() == "true";
					if (flag21)
					{
						jc_Leaves.IsInnerNote = true;
					}
					else
					{
						jc_Leaves.IsInnerNote = false;
					}
				}
				bool flag22 = row["SchoolYear"] != null;
				if (flag22)
				{
					jc_Leaves.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Leaves;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000383C4 File Offset: 0x000365C4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,UserID,UserTypeCode,LeaveTypeCode,LeaveReason,BeginTime,EndTime,IsPass,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,SchoolYear ");
			stringBuilder.Append(" FROM JC_Leaves ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00038428 File Offset: 0x00036628
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,UserID,UserTypeCode,LeaveTypeCode,LeaveReason,BeginTime,EndTime,IsPass,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,SchoolYear ");
			stringBuilder.Append(" FROM JC_Leaves ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000384CC File Offset: 0x000366CC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Leaves ");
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

		// Token: 0x060003EE RID: 1006 RVA: 0x0003853C File Offset: 0x0003673C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Leaves T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
