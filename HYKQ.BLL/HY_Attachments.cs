using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using HYKQ.Model;
using YunEdu.DBUtility;

namespace HYKQ.BLL
{
	// Token: 0x02000002 RID: 2
	public class HY_Attachments
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from HY_Attachments");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(HY_Attachments model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into HY_Attachments(");
			stringBuilder.Append("Id,MeetingId,Attachment,AttachName,CreateDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MeetingId,@Attachment,@AttachName,@CreateDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
				new SqlParameter("@AttachName", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.MeetingId;
			array[2].Value = model.Attachment;
			array[3].Value = model.AttachName;
			array[4].Value = model.CreateDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021EC File Offset: 0x000003EC
		public bool Update(HY_Attachments model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update HY_Attachments set ");
			stringBuilder.Append("MeetingId=@MeetingId,");
			stringBuilder.Append("Attachment=@Attachment,");
			stringBuilder.Append("AttachName=@AttachName,");
			stringBuilder.Append("CreateDate=@CreateDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
				new SqlParameter("@AttachName", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MeetingId;
			array[1].Value = model.Attachment;
			array[2].Value = model.AttachName;
			array[3].Value = model.CreateDate;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002330 File Offset: 0x00000530
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_Attachments ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000023B0 File Offset: 0x000005B0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_Attachments ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000240C File Offset: 0x0000060C
		public HY_Attachments GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MeetingId,Attachment,AttachName,CreateDate from HY_Attachments ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			HY_Attachments hy_Attachments = new HY_Attachments();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			HY_Attachments result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x000024C4 File Offset: 0x000006C4
		public HY_Attachments DataRowToModel(DataRow row)
		{
			HY_Attachments hy_Attachments = new HY_Attachments();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					hy_Attachments.Id = new Guid(row["Id"].ToString());
				}
				if (row["MeetingId"] != null && row["MeetingId"].ToString() != "")
				{
					hy_Attachments.MeetingId = new Guid(row["MeetingId"].ToString());
				}
				if (row["Attachment"] != null)
				{
					hy_Attachments.Attachment = row["Attachment"].ToString();
				}
				if (row["AttachName"] != null)
				{
					hy_Attachments.AttachName = row["AttachName"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					hy_Attachments.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
			}
			return hy_Attachments;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002630 File Offset: 0x00000830
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,MeetingId,Attachment,AttachName,CreateDate ");
			stringBuilder.Append(" FROM HY_Attachments ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002698 File Offset: 0x00000898
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MeetingId,Attachment,AttachName,CreateDate ");
			stringBuilder.Append(" FROM HY_Attachments ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002744 File Offset: 0x00000944
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM HY_Attachments ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x000027B8 File Offset: 0x000009B8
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
			stringBuilder.Append(")AS Row, T.*  from HY_Attachments T ");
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
