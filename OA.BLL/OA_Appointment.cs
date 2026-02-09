using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000035 RID: 53
	public class OA_Appointment
	{
		// Token: 0x060002BF RID: 703 RVA: 0x0003114C File Offset: 0x0002F34C
		public bool Exists(int AppointmentID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Appointment");
			stringBuilder.Append(" where AppointmentID=@AppointmentID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppointmentID", SqlDbType.Int, 4)
			};
			array[0].Value = AppointmentID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000311AC File Offset: 0x0002F3AC
		public int Add(OA_Appointment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Appointment(");
			stringBuilder.Append("LabID,AppointmentName,BeginTime,EndTime,AppointmentContent,AppointmentUser,AppointmentTime,IsCheck,CheckUser,CheckTime,IsOver)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@LabID,@AppointmentName,@BeginTime,@EndTime,@AppointmentContent,@AppointmentUser,@AppointmentTime,@IsCheck,@CheckUser,@CheckTime,@IsOver)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabID", SqlDbType.Int, 4),
				new SqlParameter("@AppointmentName", SqlDbType.NVarChar, 200),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@AppointmentContent", SqlDbType.Text),
				new SqlParameter("@AppointmentUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppointmentTime", SqlDbType.DateTime),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1)
			};
			array[0].Value = model.LabID;
			array[1].Value = model.AppointmentName;
			array[2].Value = model.BeginTime;
			array[3].Value = model.EndTime;
			array[4].Value = model.AppointmentContent;
			array[5].Value = model.AppointmentUser;
			array[6].Value = model.AppointmentTime;
			array[7].Value = model.IsCheck;
			array[8].Value = model.CheckUser;
			array[9].Value = model.CheckTime;
			array[10].Value = model.IsOver;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00031394 File Offset: 0x0002F594
		public bool Update(OA_Appointment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Appointment set ");
			stringBuilder.Append("LabID=@LabID,");
			stringBuilder.Append("AppointmentName=@AppointmentName,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("AppointmentContent=@AppointmentContent,");
			stringBuilder.Append("AppointmentUser=@AppointmentUser,");
			stringBuilder.Append("AppointmentTime=@AppointmentTime,");
			stringBuilder.Append("IsCheck=@IsCheck,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("IsOver=@IsOver");
			stringBuilder.Append(" where AppointmentID=@AppointmentID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabID", SqlDbType.Int, 4),
				new SqlParameter("@AppointmentName", SqlDbType.NVarChar, 200),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@AppointmentContent", SqlDbType.Text),
				new SqlParameter("@AppointmentUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppointmentTime", SqlDbType.DateTime),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AppointmentID", SqlDbType.Int, 4)
			};
			array[0].Value = model.LabID;
			array[1].Value = model.AppointmentName;
			array[2].Value = model.BeginTime;
			array[3].Value = model.EndTime;
			array[4].Value = model.AppointmentContent;
			array[5].Value = model.AppointmentUser;
			array[6].Value = model.AppointmentTime;
			array[7].Value = model.IsCheck;
			array[8].Value = model.CheckUser;
			array[9].Value = model.CheckTime;
			array[10].Value = model.IsOver;
			array[11].Value = model.AppointmentID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000315FC File Offset: 0x0002F7FC
		public bool Delete(int AppointmentID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Appointment ");
			stringBuilder.Append(" where AppointmentID=@AppointmentID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppointmentID", SqlDbType.Int, 4)
			};
			array[0].Value = AppointmentID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00031664 File Offset: 0x0002F864
		public bool DeleteList(string AppointmentIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Appointment ");
			stringBuilder.Append(" where AppointmentID in (" + AppointmentIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000316B0 File Offset: 0x0002F8B0
		public OA_Appointment GetModel(int AppointmentID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 AppointmentID,LabID,AppointmentName,BeginTime,EndTime,AppointmentContent,AppointmentUser,AppointmentTime,IsCheck,CheckUser,CheckTime,IsOver from OA_Appointment ");
			stringBuilder.Append(" where AppointmentID=@AppointmentID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppointmentID", SqlDbType.Int, 4)
			};
			array[0].Value = AppointmentID;
			new OA_Appointment();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00031750 File Offset: 0x0002F950
		public OA_Appointment DataRowToModel(DataRow row)
		{
			OA_Appointment oa_Appointment = new OA_Appointment();
			if (row != null)
			{
				if (row["AppointmentID"] != null && row["AppointmentID"].ToString() != "")
				{
					oa_Appointment.AppointmentID = int.Parse(row["AppointmentID"].ToString());
				}
				if (row["LabID"] != null && row["LabID"].ToString() != "")
				{
					oa_Appointment.LabID = new int?(int.Parse(row["LabID"].ToString()));
				}
				if (row["AppointmentName"] != null)
				{
					oa_Appointment.AppointmentName = row["AppointmentName"].ToString();
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					oa_Appointment.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					oa_Appointment.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["AppointmentContent"] != null)
				{
					oa_Appointment.AppointmentContent = row["AppointmentContent"].ToString();
				}
				if (row["AppointmentUser"] != null && row["AppointmentUser"].ToString() != "")
				{
					oa_Appointment.AppointmentUser = new Guid(row["AppointmentUser"].ToString());
				}
				if (row["AppointmentTime"] != null && row["AppointmentTime"].ToString() != "")
				{
					oa_Appointment.AppointmentTime = new DateTime?(DateTime.Parse(row["AppointmentTime"].ToString()));
				}
				if (row["IsCheck"] != null && row["IsCheck"].ToString() != "")
				{
					if (row["IsCheck"].ToString() == "1" || row["IsCheck"].ToString().ToLower() == "true")
					{
						oa_Appointment.IsCheck = true;
					}
					else
					{
						oa_Appointment.IsCheck = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Appointment.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Appointment.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Appointment.IsOver = true;
					}
					else
					{
						oa_Appointment.IsOver = false;
					}
				}
			}
			return oa_Appointment;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00031AD8 File Offset: 0x0002FCD8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppointmentID,LabID,AppointmentName,BeginTime,EndTime,AppointmentContent,AppointmentUser,AppointmentTime,IsCheck,CheckUser,CheckTime,IsOver ");
			stringBuilder.Append(" FROM OA_Appointment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00031B34 File Offset: 0x0002FD34
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppointmentID,LabID,AppointmentName,BeginTime,EndTime,AppointmentContent,AppointmentUser,AppointmentTime,IsCheck,CheckUser,CheckTime,IsOver ");
			stringBuilder.Append(" FROM OA_Appointment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00031BCC File Offset: 0x0002FDCC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Appointment ");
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

		// Token: 0x060002C9 RID: 713 RVA: 0x00031C28 File Offset: 0x0002FE28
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
				stringBuilder.Append("order by T.AppointmentID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Appointment T ");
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
