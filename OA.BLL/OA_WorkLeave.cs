using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200004F RID: 79
	public class OA_WorkLeave
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x00043CB8 File Offset: 0x00041EB8
		public bool Exists(int LeaveID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_WorkLeave");
			stringBuilder.Append(" where LeaveID=@LeaveID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LeaveID", SqlDbType.Int, 4)
			};
			array[0].Value = LeaveID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00043D18 File Offset: 0x00041F18
		public int Add(OA_WorkLeave model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_WorkLeave(");
			stringBuilder.Append("LeaveName,UserID,DeptID,DeptName,LeaveType,CreateTime,LeaveReason,BeginTime,EndTime,IsChecked,CheckUser,Remark,IsOver,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@LeaveName,@UserID,@DeptID,@DeptName,@LeaveType,@CreateTime,@LeaveReason,@BeginTime,@EndTime,@IsChecked,@CheckUser,@Remark,@IsOver,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LeaveName", SqlDbType.VarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 50),
				new SqlParameter("@LeaveType", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 500),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 150),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.LeaveName;
			array[1].Value = model.UserID;
			array[2].Value = model.DeptID;
			array[3].Value = model.DeptName;
			array[4].Value = model.LeaveType;
			array[5].Value = model.CreateTime;
			array[6].Value = model.LeaveReason;
			array[7].Value = model.BeginTime;
			array[8].Value = model.EndTime;
			array[9].Value = model.IsChecked;
			array[10].Value = model.CheckUser;
			array[11].Value = model.Remark;
			array[12].Value = model.IsOver;
			array[13].Value = model.AreaId;
			array[14].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00043F8C File Offset: 0x0004218C
		public bool Update(OA_WorkLeave model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_WorkLeave set ");
			stringBuilder.Append("LeaveName=@LeaveName,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("DeptName=@DeptName,");
			stringBuilder.Append("LeaveType=@LeaveType,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("LeaveReason=@LeaveReason,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where LeaveID=@LeaveID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LeaveName", SqlDbType.VarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 50),
				new SqlParameter("@LeaveType", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LeaveReason", SqlDbType.NVarChar, 500),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 150),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@LeaveID", SqlDbType.Int, 4)
			};
			array[0].Value = model.LeaveName;
			array[1].Value = model.UserID;
			array[2].Value = model.DeptID;
			array[3].Value = model.DeptName;
			array[4].Value = model.LeaveType;
			array[5].Value = model.CreateTime;
			array[6].Value = model.LeaveReason;
			array[7].Value = model.BeginTime;
			array[8].Value = model.EndTime;
			array[9].Value = model.IsChecked;
			array[10].Value = model.CheckUser;
			array[11].Value = model.Remark;
			array[12].Value = model.IsOver;
			array[13].Value = model.AreaId;
			array[14].Value = model.AreaPath;
			array[15].Value = model.LeaveID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000442B0 File Offset: 0x000424B0
		public bool Delete(int LeaveID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_WorkLeave ");
			stringBuilder.Append(" where LeaveID=@LeaveID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LeaveID", SqlDbType.Int, 4)
			};
			array[0].Value = LeaveID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00044318 File Offset: 0x00042518
		public bool DeleteList(string LeaveIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_WorkLeave ");
			stringBuilder.Append(" where LeaveID in (" + LeaveIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00044364 File Offset: 0x00042564
		public OA_WorkLeave GetModel(int LeaveID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 LeaveID,LeaveName,UserID,DeptID,DeptName,LeaveType,CreateTime,LeaveReason,BeginTime,EndTime,IsChecked,CheckUser,Remark,IsOver,AreaId,AreaPath from OA_WorkLeave ");
			stringBuilder.Append(" where LeaveID=@LeaveID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LeaveID", SqlDbType.Int, 4)
			};
			array[0].Value = LeaveID;
			new OA_WorkLeave();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00044404 File Offset: 0x00042604
		public OA_WorkLeave DataRowToModel(DataRow row)
		{
			OA_WorkLeave oa_WorkLeave = new OA_WorkLeave();
			if (row != null)
			{
				if (row["LeaveID"] != null && row["LeaveID"].ToString() != "")
				{
					oa_WorkLeave.LeaveID = int.Parse(row["LeaveID"].ToString());
				}
				if (row["LeaveName"] != null)
				{
					oa_WorkLeave.LeaveName = row["LeaveName"].ToString();
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					oa_WorkLeave.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_WorkLeave.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["DeptName"] != null)
				{
					oa_WorkLeave.DeptName = row["DeptName"].ToString();
				}
				if (row["LeaveType"] != null && row["LeaveType"].ToString() != "")
				{
					oa_WorkLeave.LeaveType = new int?(int.Parse(row["LeaveType"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_WorkLeave.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["LeaveReason"] != null)
				{
					oa_WorkLeave.LeaveReason = row["LeaveReason"].ToString();
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					oa_WorkLeave.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					oa_WorkLeave.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						oa_WorkLeave.IsChecked = true;
					}
					else
					{
						oa_WorkLeave.IsChecked = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_WorkLeave.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["Remark"] != null)
				{
					oa_WorkLeave.Remark = row["Remark"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_WorkLeave.IsOver = true;
					}
					else
					{
						oa_WorkLeave.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_WorkLeave.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_WorkLeave.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_WorkLeave;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0004483C File Offset: 0x00042A3C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select LeaveID,LeaveName,UserID,DeptID,DeptName,LeaveType,CreateTime,LeaveReason,BeginTime,EndTime,IsChecked,CheckUser,Remark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_WorkLeave ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00044898 File Offset: 0x00042A98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" LeaveID,LeaveName,UserID,DeptID,DeptName,LeaveType,CreateTime,LeaveReason,BeginTime,EndTime,IsChecked,CheckUser,Remark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_WorkLeave ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00044930 File Offset: 0x00042B30
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_WorkLeave ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0004498C File Offset: 0x00042B8C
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
				stringBuilder.Append("order by T.LeaveID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_WorkLeave T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00044A40 File Offset: 0x00042C40
		public string GetLeaveType(string p)
		{
			string result = "未知理由";
			if (p != null)
			{
				if (!(p == "1"))
				{
					if (p == "2")
					{
						result = "事假";
					}
				}
				else
				{
					result = "病假";
				}
			}
			return result;
		}
	}
}
