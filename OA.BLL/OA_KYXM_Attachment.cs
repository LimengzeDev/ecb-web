using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200003C RID: 60
	public class OA_KYXM_Attachment
	{
		// Token: 0x06000328 RID: 808 RVA: 0x00036EC4 File Offset: 0x000350C4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_KYXM_Attachment");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00036F24 File Offset: 0x00035124
		public bool Add(OA_KYXM_Attachment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_KYXM_Attachment(");
			stringBuilder.Append("ID,ProjectID,Attachment,CoverImage,CreateDate,AttachName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ProjectID,@Attachment,@CoverImage,@CreateDate,@AttachName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
				new SqlParameter("@CoverImage", SqlDbType.NVarChar, 256),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@AttachName", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ProjectID;
			array[2].Value = model.Attachment;
			array[3].Value = model.CoverImage;
			array[4].Value = model.CreateDate;
			array[5].Value = model.AttachName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00037050 File Offset: 0x00035250
		public bool Update(OA_KYXM_Attachment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_KYXM_Attachment set ");
			stringBuilder.Append("ProjectID=@ProjectID,");
			stringBuilder.Append("Attachment=@Attachment,");
			stringBuilder.Append("CoverImage=@CoverImage,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("AttachName=@AttachName");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
				new SqlParameter("@CoverImage", SqlDbType.NVarChar, 256),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@AttachName", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ProjectID;
			array[1].Value = model.Attachment;
			array[2].Value = model.CoverImage;
			array[3].Value = model.CreateDate;
			array[4].Value = model.AttachName;
			array[5].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x000371A0 File Offset: 0x000353A0
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Attachment ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00037208 File Offset: 0x00035408
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Attachment ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00037254 File Offset: 0x00035454
		public OA_KYXM_Attachment GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ProjectID,Attachment,CoverImage,CreateDate,AttachName from OA_KYXM_Attachment ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new OA_KYXM_Attachment();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000372F4 File Offset: 0x000354F4
		public OA_KYXM_Attachment DataRowToModel(DataRow row)
		{
			OA_KYXM_Attachment oa_KYXM_Attachment = new OA_KYXM_Attachment();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_KYXM_Attachment.ID = new Guid(row["ID"].ToString());
				}
				if (row["ProjectID"] != null && row["ProjectID"].ToString() != "")
				{
					oa_KYXM_Attachment.ProjectID = new Guid(row["ProjectID"].ToString());
				}
				if (row["Attachment"] != null)
				{
					oa_KYXM_Attachment.Attachment = row["Attachment"].ToString();
				}
				if (row["CoverImage"] != null)
				{
					oa_KYXM_Attachment.CoverImage = row["CoverImage"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					oa_KYXM_Attachment.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["AttachName"] != null)
				{
					oa_KYXM_Attachment.AttachName = row["AttachName"].ToString();
				}
			}
			return oa_KYXM_Attachment;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00037448 File Offset: 0x00035648
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ProjectID,Attachment,CoverImage,CreateDate,AttachName ");
			stringBuilder.Append(" FROM OA_KYXM_Attachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000374A4 File Offset: 0x000356A4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ProjectID,Attachment,CoverImage,CreateDate,AttachName ");
			stringBuilder.Append(" FROM OA_KYXM_Attachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0003753C File Offset: 0x0003573C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_KYXM_Attachment ");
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

		// Token: 0x06000332 RID: 818 RVA: 0x00037598 File Offset: 0x00035798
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
			stringBuilder.Append(")AS Row, T.*  from OA_KYXM_Attachment T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0003764C File Offset: 0x0003584C
		public bool DeleteByProjectId(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_Attachment ");
			stringBuilder.Append(" where ProjectID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
