using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000005 RID: 5
	public class aspnet_Feedback
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00004884 File Offset: 0x00003884
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_Feedback");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000048EC File Offset: 0x000038EC
		public bool Add(aspnet_Feedback model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into aspnet_Feedback(");
			stringBuilder.Append("id,AppId,UserId,UserCName,ColumnId,ColumnPath,Content,MobilePhone,QQ,Eamil,PostDate,ReplyContent,ReplyUserId,ReplyUserCName,ReplyDate,status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@AppId,@UserId,@UserCName,@ColumnId,@ColumnPath,@Content,@MobilePhone,@QQ,@Eamil,@PostDate,@ReplyContent,@ReplyUserId,@ReplyUserCName,@ReplyDate,@status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 50),
				new SqlParameter("@Eamil", SqlDbType.NVarChar, 50),
				new SqlParameter("@PostDate", SqlDbType.DateTime),
				new SqlParameter("@ReplyContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@ReplyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReplyUserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ReplyDate", SqlDbType.DateTime),
				new SqlParameter("@status", SqlDbType.Int, 4)
			};
			array[0].Value = model.id;
			array[1].Value = model.AppId;
			array[2].Value = model.UserId;
			array[3].Value = model.UserCName;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.Content;
			array[7].Value = model.MobilePhone;
			array[8].Value = model.QQ;
			array[9].Value = model.Eamil;
			array[10].Value = model.PostDate;
			array[11].Value = model.ReplyContent;
			array[12].Value = model.ReplyUserId;
			array[13].Value = model.ReplyUserCName;
			array[14].Value = model.ReplyDate;
			array[15].Value = model.status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004BA0 File Offset: 0x00003BA0
		public bool Update(aspnet_Feedback model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update aspnet_Feedback set ");
			stringBuilder.Append("AppId=@AppId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UserCName=@UserCName,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("MobilePhone=@MobilePhone,");
			stringBuilder.Append("QQ=@QQ,");
			stringBuilder.Append("Eamil=@Eamil,");
			stringBuilder.Append("PostDate=@PostDate,");
			stringBuilder.Append("ReplyContent=@ReplyContent,");
			stringBuilder.Append("ReplyUserId=@ReplyUserId,");
			stringBuilder.Append("ReplyUserCName=@ReplyUserCName,");
			stringBuilder.Append("ReplyDate=@ReplyDate,");
			stringBuilder.Append("status=@status");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 50),
				new SqlParameter("@Eamil", SqlDbType.NVarChar, 50),
				new SqlParameter("@PostDate", SqlDbType.DateTime),
				new SqlParameter("@ReplyContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@ReplyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReplyUserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ReplyDate", SqlDbType.DateTime),
				new SqlParameter("@status", SqlDbType.Int, 4),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.UserId;
			array[2].Value = model.UserCName;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.Content;
			array[6].Value = model.MobilePhone;
			array[7].Value = model.QQ;
			array[8].Value = model.Eamil;
			array[9].Value = model.PostDate;
			array[10].Value = model.ReplyContent;
			array[11].Value = model.ReplyUserId;
			array[12].Value = model.ReplyUserCName;
			array[13].Value = model.ReplyDate;
			array[14].Value = model.status;
			array[15].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004EF0 File Offset: 0x00003EF0
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Feedback ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004F70 File Offset: 0x00003F70
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Feedback ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004FCC File Offset: 0x00003FCC
		public aspnet_Feedback GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,AppId,UserId,UserCName,ColumnId,ColumnPath,Content,MobilePhone,QQ,Eamil,PostDate,ReplyContent,ReplyUserId,ReplyUserCName,ReplyDate,status from aspnet_Feedback ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			aspnet_Feedback aspnet_Feedback = new aspnet_Feedback();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			aspnet_Feedback result;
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

		// Token: 0x0600002E RID: 46 RVA: 0x00005084 File Offset: 0x00004084
		public aspnet_Feedback DataRowToModel(DataRow row)
		{
			aspnet_Feedback aspnet_Feedback = new aspnet_Feedback();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					aspnet_Feedback.id = new Guid(row["id"].ToString());
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_Feedback.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					aspnet_Feedback.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserCName"] != null)
				{
					aspnet_Feedback.UserCName = row["UserCName"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					aspnet_Feedback.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_Feedback.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Content"] != null)
				{
					aspnet_Feedback.Content = row["Content"].ToString();
				}
				if (row["MobilePhone"] != null)
				{
					aspnet_Feedback.MobilePhone = row["MobilePhone"].ToString();
				}
				if (row["QQ"] != null)
				{
					aspnet_Feedback.QQ = row["QQ"].ToString();
				}
				if (row["Eamil"] != null)
				{
					aspnet_Feedback.Eamil = row["Eamil"].ToString();
				}
				if (row["PostDate"] != null && row["PostDate"].ToString() != "")
				{
					aspnet_Feedback.PostDate = DateTime.Parse(row["PostDate"].ToString());
				}
				if (row["ReplyContent"] != null)
				{
					aspnet_Feedback.ReplyContent = row["ReplyContent"].ToString();
				}
				if (row["ReplyUserId"] != null && row["ReplyUserId"].ToString() != "")
				{
					aspnet_Feedback.ReplyUserId = new Guid(row["ReplyUserId"].ToString());
				}
				if (row["ReplyUserCName"] != null)
				{
					aspnet_Feedback.ReplyUserCName = row["ReplyUserCName"].ToString();
				}
				if (row["ReplyDate"] != null && row["ReplyDate"].ToString() != "")
				{
					aspnet_Feedback.ReplyDate = new DateTime?(DateTime.Parse(row["ReplyDate"].ToString()));
				}
				if (row["status"] != null && row["status"].ToString() != "")
				{
					aspnet_Feedback.status = int.Parse(row["status"].ToString());
				}
			}
			return aspnet_Feedback;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000548C File Offset: 0x0000448C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,AppId,UserId,UserCName,ColumnId,ColumnPath,Content,MobilePhone,QQ,Eamil,PostDate,ReplyContent,ReplyUserId,ReplyUserCName,ReplyDate,status ");
			stringBuilder.Append(" FROM aspnet_Feedback ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000054F4 File Offset: 0x000044F4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,AppId,UserId,UserCName,ColumnId,ColumnPath,Content,MobilePhone,QQ,Eamil,PostDate,ReplyContent,ReplyUserId,ReplyUserCName,ReplyDate,status,case when status=0 then '已提交' else '<span style=\"color:green\">已回复</span>' end  feedbackStatus,b.Description as AppName ");
			stringBuilder.Append(" FROM aspnet_Feedback a left JOIN aspnet_Applications b on a.AppId=b.ApplicationId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000055B8 File Offset: 0x000045B8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Feedback ");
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

		// Token: 0x06000032 RID: 50 RVA: 0x0000562C File Offset: 0x0000462C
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_Feedback T ");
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
