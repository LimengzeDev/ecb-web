using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;

namespace YunEdu.DAL
{
	// Token: 0x0200000D RID: 13
	public class Interface_User
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0000E994 File Offset: 0x0000D994
		public bool Add(string YunEdu_TableID, string OtherID, string OtherStudentID = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Interface_User(YunEdu_TableId,OtherID,OtherStudentID)");
			stringBuilder.Append("values(@YunEdu_TableId,@OtherID,@OtherStudentID)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableId", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherStudentID", SqlDbType.NVarChar, 255)
			};
			array[0].Value = YunEdu_TableID;
			array[1].Value = OtherID;
			array[2].Value = OtherStudentID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000EA50 File Offset: 0x0000DA50
		public bool Add(string YunEdu_TableID, string OtherID, string OtherPwd, string OtherUserName, string OtherStudentID = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Interface_User where OtherID=@OtherID;");
			stringBuilder.Append("insert into Interface_User(YunEdu_TableId,OtherID,OtherStudentID,OtherPwd,OtherUserName)");
			stringBuilder.Append("values(@YunEdu_TableId,@OtherID,@OtherStudentID,@OtherPwd,@OtherUserName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableId", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherStudentID", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherPwd", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherUserName", SqlDbType.NVarChar, 255)
			};
			array[0].Value = YunEdu_TableID;
			array[1].Value = OtherID;
			array[2].Value = OtherStudentID;
			array[3].Value = OtherPwd;
			array[4].Value = OtherUserName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000EB58 File Offset: 0x0000DB58
		public bool Update(string YunEdu_TableID, string OtherID, string OtherPwd, string OtherUserName, string OtherStudentID = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Interface_User set OtherStudentID=@OtherStudentID,OtherPwd=@OtherPwd,OtherUserName=@OtherUserName ");
			stringBuilder.Append("where YunEdu_TableId=@YunEdu_TableId and OtherID=@OtherID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableId", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherStudentID", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherPwd", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherUserName", SqlDbType.NVarChar, 255)
			};
			array[0].Value = YunEdu_TableID;
			array[1].Value = OtherID;
			array[2].Value = OtherStudentID;
			array[3].Value = OtherPwd;
			array[4].Value = OtherUserName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000EC54 File Offset: 0x0000DC54
		public Guid GetYunEduTableID(string OtherID, string OtherStudentID = "")
		{
			Guid empty = Guid.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select top 1 YunEdu_TableID from Interface_User ");
			stringBuilder.Append(" WHERE OtherID=@OtherID AND OtherStudentID=@OtherStudentID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherStudentID", SqlDbType.NVarChar, 255)
			};
			array[0].Value = OtherID;
			array[1].Value = OtherStudentID;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				Guid.TryParse(dataSet.Tables[0].Rows[0]["YunEdu_TableID"].ToString(), out empty);
			}
			return empty;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000ED38 File Offset: 0x0000DD38
		public bool Delete(string YunEdu_TableID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete Interface_User WHERE YunEdu_TableId='" + YunEdu_TableID + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000ED88 File Offset: 0x0000DD88
		public bool Delete(string YunEdu_TableID, string OtherStudentID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Delete Interface_User WHERE YunEdu_TableId=@YunEdu_TableId and OtherStudentID=@OtherStudentID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableId", SqlDbType.NVarChar, 255),
				new SqlParameter("@OtherStudentID", SqlDbType.NVarChar, 255)
			};
			array[0].Value = YunEdu_TableID;
			array[1].Value = OtherStudentID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000EE18 File Offset: 0x0000DE18
		public DataTable GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * FROM Interface_User ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000EE80 File Offset: 0x0000DE80
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Interface_User ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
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
	}
}
