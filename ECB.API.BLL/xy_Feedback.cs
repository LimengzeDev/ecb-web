using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000092 RID: 146
	public class xy_Feedback
	{
		// Token: 0x0600098A RID: 2442 RVA: 0x000A037C File Offset: 0x0009E57C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_Feedback");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000A03E4 File Offset: 0x0009E5E4
		public bool Add(xy_Feedback model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_Feedback(");
			stringBuilder.Append("Id,deviceInfo,content,contact,CreatTime,Score,CreatUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@deviceInfo,@content,@contact,@CreatTime,@Score,@CreatUser)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@deviceInfo", SqlDbType.NVarChar, -1),
				new SqlParameter("@content", SqlDbType.NVarChar, -1),
				new SqlParameter("@contact", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@CreatUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.deviceInfo;
			array[2].Value = model.content;
			array[3].Value = model.contact;
			array[4].Value = model.CreatTime;
			array[5].Value = model.Score;
			array[6].Value = model.CreatUser;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x000A054C File Offset: 0x0009E74C
		public bool Update(xy_Feedback model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_Feedback set ");
			stringBuilder.Append("deviceInfo=@deviceInfo,");
			stringBuilder.Append("content=@content,");
			stringBuilder.Append("contact=@contact,");
			stringBuilder.Append("CreatTime=@CreatTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@deviceInfo", SqlDbType.NVarChar, -1),
				new SqlParameter("@content", SqlDbType.NVarChar, -1),
				new SqlParameter("@contact", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.deviceInfo;
			array[1].Value = model.content;
			array[2].Value = model.contact;
			array[3].Value = model.CreatTime;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000A0684 File Offset: 0x0009E884
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_Feedback ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000A0704 File Offset: 0x0009E904
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_Feedback ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000A0760 File Offset: 0x0009E960
		public xy_Feedback GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,deviceInfo,content,contact,CreatTime,Score,CreatUser from xy_Feedback ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			xy_Feedback xy_Feedback = new xy_Feedback();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xy_Feedback result;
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

		// Token: 0x06000990 RID: 2448 RVA: 0x000A0818 File Offset: 0x0009EA18
		public xy_Feedback DataRowToModel(DataRow row)
		{
			xy_Feedback xy_Feedback = new xy_Feedback();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xy_Feedback.Id = new Guid(row["Id"].ToString());
				}
				if (row["deviceInfo"] != null)
				{
					xy_Feedback.deviceInfo = row["deviceInfo"].ToString();
				}
				if (row["content"] != null)
				{
					xy_Feedback.content = row["content"].ToString();
				}
				if (row["contact"] != null)
				{
					xy_Feedback.contact = row["contact"].ToString();
				}
				if (row["CreatTime"] != null && row["CreatTime"].ToString() != "")
				{
					xy_Feedback.CreatTime = new DateTime?(DateTime.Parse(row["CreatTime"].ToString()));
				}
				if (row["Score"] != null)
				{
					xy_Feedback.Score = int.Parse(row["Score"].ToString());
				}
				if (row["CreatUser"] != null && row["CreatUser"].ToString() != "")
				{
					xy_Feedback.CreatUser = new Guid(row["CreatUser"].ToString());
				}
			}
			return xy_Feedback;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000A09E4 File Offset: 0x0009EBE4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,deviceInfo,content,contact,CreatTime,Score,CreatUser");
			stringBuilder.Append(" FROM xy_Feedback ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000A0A4C File Offset: 0x0009EC4C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,deviceInfo,content,contact,CreatTime,Score,CreatUser ");
			stringBuilder.Append(" FROM xy_Feedback ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000A0AF8 File Offset: 0x0009ECF8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_Feedback ");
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

		// Token: 0x06000994 RID: 2452 RVA: 0x000A0B6C File Offset: 0x0009ED6C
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
			stringBuilder.Append(")AS Row, T.*  from xy_Feedback T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000A0C30 File Offset: 0x0009EE30
		public bool Add(xy_Feedback model, List<AttachmentFile> fileList)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(string.Format("delete from xy_Attachments where DailyId='{0}'", model.Id));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_Feedback(");
			stringBuilder.Append("Id,deviceInfo,content,contact,CreatTime,Score,CreatUser)");
			stringBuilder.AppendFormat(" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", new object[]
			{
				model.Id,
				model.deviceInfo,
				model.content,
				model.contact,
				model.CreatTime,
				model.Score,
				model.CreatUser
			});
			arrayList.Add(stringBuilder);
			foreach (AttachmentFile attachmentFile in fileList)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("insert into xy_Attachments(");
				stringBuilder2.Append("Id,DailyId,FileName,Attachment,CreateDate,CreateUserId)");
				stringBuilder2.AppendFormat(" values ('{0}','{1}','{2}','{3}','{4}','{5}')", new object[]
				{
					Guid.NewGuid(),
					model.Id,
					attachmentFile.Name,
					attachmentFile.Path,
					DateTime.Now,
					model.CreatUser
				});
				arrayList.Add(stringBuilder2.ToString());
			}
			return DbHelperSQL.ExecuteSqlTran(arrayList, null) > 0;
		}
	}
}
