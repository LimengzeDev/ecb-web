using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XWRZ.Model;
using YunEdu.DBUtility;

namespace XWRZ.BLL
{
	// Token: 0x0200000A RID: 10
	public class xwrz_records_img
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00005A0B File Offset: 0x00003C0B
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "xwrz_records_img");
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00005A1C File Offset: 0x00003C1C
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xwrz_records_img");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005A7C File Offset: 0x00003C7C
		public int Add(xwrz_records_img model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xwrz_records_img(");
			stringBuilder.Append("ColumnId,ColumnPath,RecordId,ImgUrl,UploadTime,userid)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@RecordId,@ImgUrl,@UploadTime,@userid)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RecordId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@userid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RecordId;
			array[3].Value = model.ImgUrl;
			array[4].Value = model.UploadTime;
			array[5].Value = model.userid;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005BBC File Offset: 0x00003DBC
		public bool Update(xwrz_records_img model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xwrz_records_img set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RecordId=@RecordId,");
			stringBuilder.Append("ImgUrl=@ImgUrl,");
			stringBuilder.Append("UploadTime=@UploadTime,");
			stringBuilder.Append("userid=@userid");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RecordId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@userid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RecordId;
			array[3].Value = model.ImgUrl;
			array[4].Value = model.UploadTime;
			array[5].Value = model.userid;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005D3C File Offset: 0x00003F3C
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_records_img ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005DA4 File Offset: 0x00003FA4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_records_img ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005DF0 File Offset: 0x00003FF0
		public xwrz_records_img GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,RecordId,ImgUrl,UploadTime,userid from xwrz_records_img ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new xwrz_records_img();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005E90 File Offset: 0x00004090
		public xwrz_records_img DataRowToModel(DataRow row)
		{
			xwrz_records_img xwrz_records_img = new xwrz_records_img();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xwrz_records_img.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xwrz_records_img.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					xwrz_records_img.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					xwrz_records_img.RecordId = int.Parse(row["RecordId"].ToString());
				}
				if (row["ImgUrl"] != null && row["ImgUrl"].ToString() != "")
				{
					xwrz_records_img.ImgUrl = new Guid(row["ImgUrl"].ToString());
				}
				if (row["UploadTime"] != null && row["UploadTime"].ToString() != "")
				{
					xwrz_records_img.UploadTime = new DateTime?(DateTime.Parse(row["UploadTime"].ToString()));
				}
				if (row["userid"] != null && row["userid"].ToString() != "")
				{
					xwrz_records_img.userid = new Guid(row["userid"].ToString());
				}
			}
			return xwrz_records_img;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000606C File Offset: 0x0000426C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,RecordId,ImgUrl,UploadTime,userid ");
			stringBuilder.Append(" FROM xwrz_records_img ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000060C8 File Offset: 0x000042C8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,RecordId,ImgUrl,UploadTime,userid ");
			stringBuilder.Append(" FROM xwrz_records_img ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006160 File Offset: 0x00004360
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xwrz_records_img ");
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

		// Token: 0x06000063 RID: 99 RVA: 0x000061BC File Offset: 0x000043BC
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
			stringBuilder.Append(")AS Row, T.*  from xwrz_records_img T ");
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
