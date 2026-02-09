using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000010 RID: 16
	public class nxwrz_records_img
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_records_img");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000D428 File Offset: 0x0000B628
		public bool Add(nxwrz_records_img model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_records_img(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,RecordId,ImgUrl,UserId,UploadTime,ClassId,ItemId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RecordId,@ImgUrl,@UserId,@UploadTime,@ClassId,@ItemId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 256),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RecordId;
			array[4].Value = model.ImgUrl;
			array[5].Value = model.UserId;
			array[6].Value = model.UploadTime;
			array[7].Value = model.ClassId;
			array[8].Value = model.ItemId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
		public bool Update(nxwrz_records_img model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_records_img set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RecordId=@RecordId,");
			stringBuilder.Append("ImgUrl=@ImgUrl,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UploadTime=@UploadTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ItemId=@ItemId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 256),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RecordId;
			array[3].Value = model.ImgUrl;
			array[4].Value = model.UserId;
			array[5].Value = model.UploadTime;
			array[6].Value = model.Id;
			array[7].Value = model.ClassId;
			array[8].Value = model.ItemId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_records_img ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000D870 File Offset: 0x0000BA70
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_records_img ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000D8CC File Offset: 0x0000BACC
		public nxwrz_records_img GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_records_img ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_records_img nxwrz_records_img = new nxwrz_records_img();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_records_img result;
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

		// Token: 0x060000E2 RID: 226 RVA: 0x0000D984 File Offset: 0x0000BB84
		public nxwrz_records_img DataRowToModel(DataRow row)
		{
			nxwrz_records_img nxwrz_records_img = new nxwrz_records_img();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_records_img.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_records_img.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_records_img.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					nxwrz_records_img.RecordId = new Guid(row["RecordId"].ToString());
				}
				if (row["ImgUrl"] != null)
				{
					nxwrz_records_img.ImgUrl = row["ImgUrl"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					nxwrz_records_img.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UploadTime"] != null && row["UploadTime"].ToString() != "")
				{
					nxwrz_records_img.UploadTime = new DateTime?(DateTime.Parse(row["UploadTime"].ToString()));
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_records_img.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					nxwrz_records_img.ItemId = new Guid(row["ItemId"].ToString());
				}
			}
			return nxwrz_records_img;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000DC38 File Offset: 0x0000BE38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM nxwrz_records_img ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" *");
			stringBuilder.Append(" FROM nxwrz_records_img ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_records_img ");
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

		// Token: 0x060000E6 RID: 230 RVA: 0x0000DDC0 File Offset: 0x0000BFC0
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_records_img T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000DE84 File Offset: 0x0000C084
		public nxwrz_records_img GetModel(DateTime Time, Guid ItemId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_records_img ");
			stringBuilder.AppendFormat(" where ClassId='{0}' and datediff(day,UploadTime,'{1}')=0 and ItemId='{2}'", ClassId, Time.ToString("yyyy-MM-dd"), ItemId);
			nxwrz_records_img nxwrz_records_img = new nxwrz_records_img();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			nxwrz_records_img result;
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
	}
}
