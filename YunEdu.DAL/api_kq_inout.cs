using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000002 RID: 2
	public class api_kq_inout
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000105C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from api_kq_inout");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000010C4
		public bool Add(api_kq_inout model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into api_kq_inout(");
			stringBuilder.Append("Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CardNo,@UserId,@Name,@IdCardNo,@AttendanceType,@DeviceNo,@Place,@PlaceType,@ReadDateTime,@SendDateTime,@ColumnId,@IsPush,@Company,@ColumnPath,@TeacherNo,@ClassId,@ClassName,@GradeId,@SendResault,@AttendanceStatus,@AttendStage)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 25),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@AttendanceType", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeviceNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceType", SqlDbType.Int, 4),
				new SqlParameter("@ReadDateTime", SqlDbType.DateTime),
				new SqlParameter("@SendDateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@IsPush", SqlDbType.Int, 4),
				new SqlParameter("@Company", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendResault", SqlDbType.NVarChar, 255),
				new SqlParameter("@AttendanceStatus", SqlDbType.Int, 4),
				new SqlParameter("@AttendStage", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CardNo;
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.Name;
			array[4].Value = model.IdCardNo;
			array[5].Value = model.AttendanceType;
			array[6].Value = model.DeviceNo;
			array[7].Value = model.Place;
			array[8].Value = model.PlaceType;
			array[9].Value = model.ReadDateTime;
			array[10].Value = model.SendDateTime;
			array[11].Value = model.ColumnId;
			array[12].Value = model.IsPush;
			array[13].Value = model.Company;
			array[14].Value = model.ColumnPath;
			array[15].Value = model.TeacherNo;
			array[16].Value = Guid.NewGuid();
			array[17].Value = model.ClassName;
			array[18].Value = Guid.NewGuid();
			array[19].Value = model.SendResault;
			array[20].Value = model.AttendanceStatus;
			array[21].Value = model.AttendStage;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002460 File Offset: 0x00001460
		public bool Update(api_kq_inout model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update api_kq_inout set ");
			stringBuilder.Append("CardNo=@CardNo,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("IdCardNo=@IdCardNo,");
			stringBuilder.Append("AttendanceType=@AttendanceType,");
			stringBuilder.Append("DeviceNo=@DeviceNo,");
			stringBuilder.Append("Place=@Place,");
			stringBuilder.Append("PlaceType=@PlaceType,");
			stringBuilder.Append("ReadDateTime=@ReadDateTime,");
			stringBuilder.Append("SendDateTime=@SendDateTime,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("IsPush=@IsPush,");
			stringBuilder.Append("Company=@Company,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ClassName=@ClassName,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("SendResault=@SendResault,");
			stringBuilder.Append("AttendanceStatus=@AttendanceStatus,");
			stringBuilder.Append("AttendStage=@AttendStage");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 25),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@AttendanceType", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeviceNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceType", SqlDbType.Int, 4),
				new SqlParameter("@ReadDateTime", SqlDbType.DateTime),
				new SqlParameter("@SendDateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@IsPush", SqlDbType.Int, 4),
				new SqlParameter("@Company", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendResault", SqlDbType.NVarChar, 255),
				new SqlParameter("@AttendanceStatus", SqlDbType.Int, 4),
				new SqlParameter("@AttendStage", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CardNo;
			array[1].Value = model.UserId;
			array[2].Value = model.Name;
			array[3].Value = model.IdCardNo;
			array[4].Value = model.AttendanceType;
			array[5].Value = model.DeviceNo;
			array[6].Value = model.Place;
			array[7].Value = model.PlaceType;
			array[8].Value = model.ReadDateTime;
			array[9].Value = model.SendDateTime;
			array[10].Value = model.ColumnId;
			array[11].Value = model.IsPush;
			array[12].Value = model.Company;
			array[13].Value = model.ColumnPath;
			array[14].Value = model.TeacherNo;
			array[15].Value = model.ClassId;
			array[16].Value = model.ClassName;
			array[17].Value = model.GradeId;
			array[18].Value = model.SendResault;
			array[19].Value = model.AttendanceStatus;
			array[20].Value = model.AttendStage;
			array[21].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000028E4 File Offset: 0x000018E4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from api_kq_inout ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002964 File Offset: 0x00001964
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from api_kq_inout ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000029C0 File Offset: 0x000019C0
		public api_kq_inout GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage from api_kq_inout ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			api_kq_inout api_kq_inout = new api_kq_inout();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			api_kq_inout result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x00002A78 File Offset: 0x00001A78
		public api_kq_inout DataRowToModel(DataRow row)
		{
			api_kq_inout api_kq_inout = new api_kq_inout();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					api_kq_inout.Id = new Guid(row["Id"].ToString());
				}
				if (row["CardNo"] != null)
				{
					api_kq_inout.CardNo = row["CardNo"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					api_kq_inout.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Name"] != null)
				{
					api_kq_inout.Name = row["Name"].ToString();
				}
				if (row["IdCardNo"] != null)
				{
					api_kq_inout.IdCardNo = row["IdCardNo"].ToString();
				}
				if (row["AttendanceType"] != null)
				{
					api_kq_inout.AttendanceType = row["AttendanceType"].ToString();
				}
				if (row["DeviceNo"] != null)
				{
					api_kq_inout.DeviceNo = row["DeviceNo"].ToString();
				}
				if (row["Place"] != null)
				{
					api_kq_inout.Place = row["Place"].ToString();
				}
				if (row["PlaceType"] != null && row["PlaceType"].ToString() != "")
				{
					api_kq_inout.PlaceType = new int?(int.Parse(row["PlaceType"].ToString()));
				}
				if (row["ReadDateTime"] != null && row["ReadDateTime"].ToString() != "")
				{
					api_kq_inout.ReadDateTime = new DateTime?(DateTime.Parse(row["ReadDateTime"].ToString()));
				}
				if (row["SendDateTime"] != null && row["SendDateTime"].ToString() != "")
				{
					api_kq_inout.SendDateTime = new DateTime?(DateTime.Parse(row["SendDateTime"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					api_kq_inout.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["IsPush"] != null && row["IsPush"].ToString() != "")
				{
					api_kq_inout.IsPush = new int?(int.Parse(row["IsPush"].ToString()));
				}
				if (row["Company"] != null)
				{
					api_kq_inout.Company = row["Company"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					api_kq_inout.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TeacherNo"] != null)
				{
					api_kq_inout.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					api_kq_inout.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["ClassName"] != null)
				{
					api_kq_inout.ClassName = row["ClassName"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					api_kq_inout.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["SendResault"] != null)
				{
					api_kq_inout.SendResault = row["SendResault"].ToString();
				}
				if (row["AttendanceStatus"] != null && row["AttendanceStatus"].ToString() != "")
				{
					api_kq_inout.AttendanceStatus = new int?(int.Parse(row["AttendanceStatus"].ToString()));
				}
				if (row["AttendStage"] != null && row["AttendStage"].ToString() != "")
				{
					api_kq_inout.AttendStage = new int?(int.Parse(row["AttendStage"].ToString()));
				}
			}
			return api_kq_inout;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000300C File Offset: 0x0000200C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage ");
			stringBuilder.Append(" FROM api_kq_inout ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003074 File Offset: 0x00002074
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage ");
			stringBuilder.Append(" FROM api_kq_inout ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003120 File Offset: 0x00002120
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM api_kq_inout ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00003194 File Offset: 0x00002194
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
			stringBuilder.Append(")AS Row, T.*  from api_kq_inout T ");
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
