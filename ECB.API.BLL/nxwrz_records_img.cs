using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000067 RID: 103
	public class nxwrz_records_img
	{
		// Token: 0x060006F3 RID: 1779 RVA: 0x000687D0 File Offset: 0x000669D0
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

		// Token: 0x060006F4 RID: 1780 RVA: 0x00068838 File Offset: 0x00066A38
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

		// Token: 0x060006F5 RID: 1781 RVA: 0x000689F8 File Offset: 0x00066BF8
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

		// Token: 0x060006F6 RID: 1782 RVA: 0x00068C00 File Offset: 0x00066E00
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

		// Token: 0x060006F7 RID: 1783 RVA: 0x00068C80 File Offset: 0x00066E80
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_records_img ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00068CDC File Offset: 0x00066EDC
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

		// Token: 0x060006F9 RID: 1785 RVA: 0x00068D94 File Offset: 0x00066F94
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

		// Token: 0x060006FA RID: 1786 RVA: 0x00069048 File Offset: 0x00067248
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

		// Token: 0x060006FB RID: 1787 RVA: 0x000690B0 File Offset: 0x000672B0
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

		// Token: 0x060006FC RID: 1788 RVA: 0x0006915C File Offset: 0x0006735C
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

		// Token: 0x060006FD RID: 1789 RVA: 0x000691D0 File Offset: 0x000673D0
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

		// Token: 0x060006FE RID: 1790 RVA: 0x00069294 File Offset: 0x00067494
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
